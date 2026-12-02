using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace libertypre
{
    public class ShortcutUtils
    {
        // Событие завершения создания ярлыков
        // Shortcut creation completion event
        public static ManualResetEvent ShortcutCrDone = new ManualResetEvent(false);
        private static string selfPath = Assembly.GetExecutingAssembly().Location;

        private static string cachedPsPath = null;
        private static bool psSearched = false;

        // Получить путь к PowerShell (с кешированием)
        // Get the path to PowerShell (with caching)
        private static string GetPowerShellPath()
        {
            if (!psSearched)
            {
                cachedPsPath = FindPowerShellPath();
                psSearched = true;
            }

            return cachedPsPath;
        }

        // Метод для поиска пути к PowerShell для экзотических случаев
        // Method to find the path to PowerShell for exotic cases
        private static string FindPowerShellPath()
        {
            string winDir = Environment.GetFolderPath(Environment.SpecialFolder.Windows);

            // Обход WOW64 для AnyCPU (Prefer 32-bit) / x86 на 64-битной ОС (x64 и ARM64)
            // Bypass WOW64 for AnyCPU (Prefer 32-bit) / x86 on 64-bit OS (x64 and ARM64)
            if (Environment.Is64BitOperatingSystem && !Environment.Is64BitProcess && !string.IsNullOrEmpty(winDir))
            {
                string sysnativePs = Path.Combine(winDir, @"Sysnative\WindowsPowerShell\v1.0\powershell.exe");
                if (File.Exists(sysnativePs))
                {
                    return sysnativePs;
                }
            }

            // Штатный System32 (нативный x86, x64 или ARM64)
            // Standard System32 (native x86, x64, or ARM64)
            string sysDir = Environment.GetFolderPath(Environment.SpecialFolder.System);
            if (!string.IsNullOrEmpty(sysDir))
            {
                string defaultPs = Path.Combine(sysDir, @"WindowsPowerShell\v1.0\powershell.exe");
                if (File.Exists(defaultPs))
                {
                    return defaultPs;
                }
            }

            // Поиск powershell.exe и pwsh.exe в PATH (с очисткой кавычек и пробелов)
            // Search for powershell.exe and pwsh.exe in PATH (with trimming quotes and spaces)
            string[] exeNames = { "powershell.exe", "pwsh.exe" };
            string pathEnv = Environment.GetEnvironmentVariable("PATH");
            if (!string.IsNullOrEmpty(pathEnv))
            {
                string[] dirs = pathEnv.Split(Path.PathSeparator);
                foreach (string rawDir in dirs)
                {
                    if (string.IsNullOrWhiteSpace(rawDir))
                    {
                        continue;
                    }

                    string dir = rawDir.Trim(' ', '"');
                    if (dir.Length == 0)
                    {
                        continue;
                    }

                    foreach (string exe in exeNames)
                    {
                        try
                        {
                            string candidate = Path.Combine(dir, exe);
                            if (File.Exists(candidate))
                            {
                                return candidate;
                            }
                        }
                        catch
                        {
                            // Игнорируем некорректные записи в PATH
                            // Ignore invalid entries in PATH
                        }
                    }
                }
            }

            // Резервная проверка стандартного пути установки PowerShell 7 (x64 / ARM64)
            // Fallback check for standard PowerShell 7 installation path (x64 / ARM64)
            string progFiles = Environment.GetEnvironmentVariable("ProgramW6432");
            if (string.IsNullOrEmpty(progFiles))
            {
                progFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            }

            if (!string.IsNullOrEmpty(progFiles))
            {
                // Проверка стандартного пути установки PowerShell 7 (x64 / ARM64)
                // Check standard PowerShell 7 installation path (x64 / ARM64)
                string pwsh7 = Path.Combine(progFiles, @"PowerShell\7\pwsh.exe");
                if (File.Exists(pwsh7))
                {
                    return pwsh7;
                }
            }

            return null;
        }

        // Формирование фрагмента PowerShell-скрипта для одного ярлыка (если он ещё не существует)
        // Build a PowerShell script snippet for a single shortcut (if it does not exist yet)
        private static string BuildShortcutSnippet(string shortcutName, string targetPath, string arguments, string index = null)
        {
            string shortcutFullPath = Path.Combine(MainClass.basePath, shortcutName);

            if (File.Exists(shortcutFullPath))
            {
                return null;
            }

            string safeShortcutPath = shortcutFullPath.Replace("'", "''");
            string safeTargetPath = targetPath.Replace("'", "''");
            string safeWorkDir = (Path.GetDirectoryName(targetPath) ?? string.Empty).Replace("'", "''");
            string safeArgs = (arguments ?? string.Empty).Replace("'", "''");

            var sb = new StringBuilder();
            sb.AppendLine($"$Shortcut = $WshShell.CreateShortcut('{safeShortcutPath}');");
            sb.AppendLine($"$Shortcut.TargetPath = '{safeTargetPath}';");
            sb.AppendLine($"$Shortcut.Arguments = '{safeArgs}';");
            sb.AppendLine($"$Shortcut.WorkingDirectory = '{safeWorkDir}';");

            // Добавляем иконку, если индекс указан
            // Add icon if index specified
            if (!string.IsNullOrEmpty(index))
            {
                string safeIcon = (targetPath + index).Replace("'", "''");
                sb.AppendLine($"$Shortcut.IconLocation = '{safeIcon}';");
            }

            sb.AppendLine("$Shortcut.Save();");
            return sb.ToString();
        }

        // Разбиение списка фрагментов на пакеты не длиннее maxRawChunkChars (защита от лимита 32 767 символов CreateProcessW)
        // Split snippets into batches not exceeding maxRawChunkChars (protects against CreateProcessW 32,767-char limit)
        private static List<string> BuildScriptBatches(IEnumerable<string> snippets, int maxRawChunkChars = 4000)
        {
            const string header = "$WshShell = New-Object -ComObject WScript.Shell;";
            var batches = new List<string>();
            var currentBatch = new StringBuilder(header);

            foreach (string snippet in snippets)
            {
                if (string.IsNullOrEmpty(snippet))
                {
                    continue;
                }

                // Если добавление следующего ярлыка превысит порог, закрываем текущую пачку и начинаем новую
                // If adding the next shortcut exceeds the threshold, flush the current batch and start a new one
                if (currentBatch.Length > header.Length && currentBatch.Length + snippet.Length > maxRawChunkChars)
                {
                    batches.Add(currentBatch.ToString());
                    currentBatch.Clear();
                    currentBatch.Append(header);
                }

                currentBatch.Append(snippet);
            }

            if (currentBatch.Length > header.Length)
            {
                batches.Add(currentBatch.ToString());
            }

            return batches;
        }

        // Создание всех ярлыков асинхронно пакетами
        // Create all shortcuts asynchronously in batches
        public static async Task CreateShortcutsAsync()
        {
            try
            {
                string psPath = GetPowerShellPath();
                if (string.IsNullOrEmpty(psPath))
                {
                    LocaleUtils.WriteTr("WarningPowerShellNotFound");
                    return;
                }

                // Собираем фрагменты только для отсутствующих ярлыков
                // Collect snippets only for missing shortcuts
                var snippets = new List<string>
                {
                    BuildShortcutSnippet("liberty-pre STOP.lnk", selfPath, "--stop", ",1"),
                    BuildShortcutSnippet("liberty-pre SWITCH - ipset mode.lnk", selfPath, "--ipset", ",2"),
                    BuildShortcutSnippet("liberty-pre SWITCH - hidden mode.lnk", selfPath, "--hidden", ",2"),
                    BuildShortcutSnippet("liberty-pre SWITCH - Extended Ports.lnk", selfPath, "--extended-ports", ",2"),
                    BuildShortcutSnippet("liberty-pre SWITCH - Extended Ports TCP.lnk", selfPath, "--extended-ports-tcp", ",2"),
                    BuildShortcutSnippet("liberty-pre SWITCH - Extended Ports UDP.lnk", selfPath, "--extended-ports-udp", ",2"),
                    BuildShortcutSnippet("liberty-pre SWITCH - hostlist-auto.lnk", selfPath, "--hostlist-auto", ",2"),
                    BuildShortcutSnippet("liberty-pre SWITCH - Games Fake.lnk", selfPath, "--games-blob", ",2"),
                    BuildShortcutSnippet("liberty-pre SWITCH - Discord Fake.lnk", selfPath, "--discord-blob", ",2"),
                    // custom
                    BuildShortcutSnippet("liberty-pre discord.lnk", selfPath, "-c discord.cfg"),
                    // similar / customized / from Flowseal/zapret-discord-youtube
                    BuildShortcutSnippet("liberty-pre ALT.lnk", selfPath, "-c ALT.cfg"),
                    BuildShortcutSnippet("liberty-pre ALT2.lnk", selfPath, "-c ALT2.cfg"),
                    BuildShortcutSnippet("liberty-pre ALT3.lnk", selfPath, "-c ALT3.cfg"),
                    BuildShortcutSnippet("liberty-pre ALT4.lnk", selfPath, "-c ALT4.cfg"),
                    BuildShortcutSnippet("liberty-pre ALT5.lnk", selfPath, "-c ALT5.cfg"),
                    BuildShortcutSnippet("liberty-pre ALT6.lnk", selfPath, "-c ALT6.cfg"),
                    BuildShortcutSnippet("liberty-pre ALT7.lnk", selfPath, "-c ALT7.cfg"),
                    BuildShortcutSnippet("liberty-pre ALT8.lnk", selfPath, "-c ALT8.cfg"),
                    BuildShortcutSnippet("liberty-pre ALT9.lnk", selfPath, "-c ALT9.cfg"),
                    BuildShortcutSnippet("liberty-pre ALT10.lnk", selfPath, "-c ALT10.cfg"),
                    BuildShortcutSnippet("liberty-pre ALT11.lnk", selfPath, "-c ALT11.cfg"),
                    BuildShortcutSnippet("liberty-pre ALT12.lnk", selfPath, "-c ALT12.cfg"),
                    BuildShortcutSnippet("liberty-pre ALT13.lnk", selfPath, "-c ALT13.cfg"),
                    BuildShortcutSnippet("liberty-pre ALT14.lnk", selfPath, "-c ALT14.cfg"),
                    BuildShortcutSnippet("liberty-pre fake tls auto.lnk", selfPath, "-c fake_tls_auto.cfg"),
                    BuildShortcutSnippet("liberty-pre fake tls auto alt.lnk", selfPath, "-c fake_tls_auto_alt.cfg"),
                    BuildShortcutSnippet("liberty-pre fake tls auto alt2.lnk", selfPath, "-c fake_tls_auto_alt2.cfg"),
                    BuildShortcutSnippet("liberty-pre fake tls auto alt3.lnk", selfPath, "-c fake_tls_auto_alt3.cfg"),
                    BuildShortcutSnippet("liberty-pre simple fake.lnk", selfPath, "-c simple_fake.cfg"),
                    BuildShortcutSnippet("liberty-pre simple fake alt.lnk", selfPath, "-c simple_fake_alt.cfg"),
                    BuildShortcutSnippet("liberty-pre simple fake alt2.lnk", selfPath, "-c simple_fake_alt2.cfg"),
                    BuildShortcutSnippet("liberty-pre exp.lnk", selfPath, "-c exp.cfg")
                };

                // Разбиваем фрагменты на пакеты и выполняем их в PowerShell
                // Split snippets into batches and execute them in PowerShell
                List<string> batches = BuildScriptBatches(snippets, 4000);

                // Если все ярлыки уже на месте, PowerShell не запускаем
                // If all shortcuts already exist, do not launch PowerShell
                if (batches.Count == 0)
                {
                    return;
                }

                await Task.Run(() =>
                {
                    foreach (string batchScript in batches)
                    {
                        // Кодируем скрипт в Base64 для безопасной передачи в PowerShell
                        // Encode the script in Base64 for safe passing to PowerShell
                        string encoded = Convert.ToBase64String(Encoding.Unicode.GetBytes(batchScript));

                        var psi = new ProcessStartInfo
                        {
                            FileName = psPath,
                            Arguments = $"-NoProfile -ExecutionPolicy Bypass -EncodedCommand {encoded}",
                            UseShellExecute = false,
                            CreateNoWindow = true,
                            WindowStyle = ProcessWindowStyle.Hidden
                        };

                        using (Process process = Process.Start(psi))
                        {
                            // Ждём завершения процесса с таймаутом 15 секунд
                            // Wait for the process to exit with a 15 second timeout
                            process?.WaitForExit(15000);
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                LocaleUtils.WriteTr("CreateShortcutsFailed", ex.Message);
            }
            finally
            {
                // Сигнализируем о завершении события
                // Signal completion of the event
                ShortcutCrDone.Set();
            }
        }
    }
}
