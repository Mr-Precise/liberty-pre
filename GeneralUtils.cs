using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace libertypre
{
    public class GeneralUtils
    {
        // Путь к реестру для параметров TCP и имя ключа для опций TCP 1323 (timestamps)
        // Registry path for TCP parameters and key name for TCP 1323 options (timestamps)
        private const string registryPath = @"SYSTEM\CurrentControlSet\Services\Tcpip\Parameters";
        private const string keyName = "Tcp1323Opts";

        [DllImport("libc", EntryPoint = "getuid")]
        private static extern uint GetLibcUid();

        [DllImport("libc", EntryPoint = "getgid")]
        private static extern uint GetLibcGid();

        // Выполнение команды с захватом вывода
        // Execute command with output capture
        public static string RunCommandReadToEnd(string command, string args)
        {
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = command,
                Arguments = args,
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            Process process = Process.Start(psi);
            process.WaitForExit();
            return process.StandardOutput.ReadToEnd();
        }

        // Выполнение команды от имени администратора
        // Execute command as administrator
        private static void RunWindowsCommandAsAdmin(string command, string args)
        {
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = command,
                Arguments = args,
                UseShellExecute = true,     // Требуется для runas / Required for runas
                Verb = "runas",             // Запуск с повышенными привилегиями / Run with elevated privileges
                CreateNoWindow = true
            };
            Process.Start(psi);
        }

        // Остановка и удаление служб / драйверов
        // Stop and remove services / drivers
        public static void StopRemoveWidowsSevice()
        {
            try
            {
                Process[] processes = Process.GetProcessesByName("winws2");
                foreach (Process proc in processes)
                {
                    // Принудительно завершаем процесс winws2
                    // Force terminate winws2 process
                    proc.Kill();
                    proc.WaitForExit(1000);
                }

                // Останавливаем и удаляем службы через cmd (да, так не красиво делать...)
                // Stop and delete services via cmd (yeah, it's not good to do that...)
                RunWindowsCommandAsAdmin("cmd", $"/c net stop WinDivert & sc delete WinDivert & net stop WinDivert14 & sc delete WinDivert14 & net stop Monkey & sc delete Monkey");
                LocaleUtils.WriteTr("StopRemoveDrv");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            Thread.Sleep(3000); // Пауза на всякий случай / Pause just in case
        }

        // Метод для проверки и включение TCP timestamps, если он отключен
        // Нужен для обхода проблем с ERR_SSL_PROTOCOL_ERROR или SSL_ERROR_NO_CYPHER_OVERLAP
        // Method to check and enable TCP timestamps if it is disabled
        // Needed to bypass issues with ERR_SSL_PROTOCOL_ERROR or SSL_ERROR_NO_CYPHER_OVERLAP
        public static void CheckAndEnableTcpTimestamps()
        {
            try
            {
                var key = Registry.LocalMachine.OpenSubKey(registryPath, writable: false);
                if (key == null)
                {
                    // Если ключ реестра не найден, предупреждаем и включаем timestamps по умолчанию
                    // If the registry key is not found, warn and enable timestamps by default
                    LocaleUtils.WriteTr("WarnRegTcpTimestampsKeyNotFound");
                    EnableTimestamps();
                    return;
                }

                // Получаем значение из реестра
                // Get the value from the registry
                object valueObj = key.GetValue(keyName);

                int value;

                // Если значение отсутствует (null), считаем его 0 (disabled)
                // If the value is missing (null), we consider it 0 (disabled)
                if (valueObj == null)
                {
                    value = 0;
                }
                else
                {
                    // Преобразуем значение в int (на всякий случай)
                    // Convert the value to int (just in case)
                    value = Convert.ToInt32(valueObj);
                }

                // Проверяем бит 1 (timestamps): если (value & 2) != 2, то отключено
                // Check bit 1 (timestamps): if (value & 2) != 2, then it's disabled
                bool timestampsEnabled = (value & 2) == 2;

                if (!timestampsEnabled)
                {
                    // Предупреждаем, показываем значение и включаем
                    // Warn, show the value and enable
                    LocaleUtils.WriteTr("WarnTcpTimestampsIsDisabled", value);
                    EnableTimestamps();
                }
            }
            catch (Exception ex)
            {
                LocaleUtils.WriteTr("ErrorRegCheckTcpTimestamps", ex.Message);
            }
        }

        // Включение TCP timestamps через netsh с правами администратора
        // Enable TCP timestamps via netsh with administrator privileges
        private static void EnableTimestamps()
        {
            if (!File.Exists(Path.Combine(MainClass.basePath, "ignore_tcp_timestamps")))
            {
                RunWindowsCommandAsAdmin("cmd", $"/c netsh interface tcp set global timestamps=enabled");
                LocaleUtils.WriteTr("InfoEnabledTcpTimestamps");
            }
            else
            {
                // Если файл ignore_tcp_timestamps существует, то не включаем
                // (для продвинутых юзеров, которые знают о проблеме и не хотят включать timestamps по какой-то причине)
                // If the ignore_tcp_timestamps file exists, then do not enable
                // (for advanced users who are aware of the issue and do not want to enable timestamps for some reason)
                LocaleUtils.WriteTr("InfoTcpTimestampsEnableSkipped");
            }
        }

        // Проверка, находится ли каталог в облачной синхронизации с Cloud Files API
        // Check if the directory is inside a cloud-synced folder using Cloud Files API
        public static bool IsCloudSyncedDirectory(string targetPath)
        {
            if (string.IsNullOrEmpty(targetPath))
            {
                return false;
            }

            try
            {
                string fullPath = Path.GetFullPath(targetPath);

                // Проверка через переменные окружения OneDrive
                // Check via OneDrive environment variables
                string[] oneDriveEnvVars = { "OneDrive", "OneDriveConsumer", "OneDriveCommercial" };
                foreach (string envVar in oneDriveEnvVars)
                {
                    string odPath = Environment.GetEnvironmentVariable(envVar);
                    if (!string.IsNullOrEmpty(odPath))
                    {
                        string cleanOdPath = Path.GetFullPath(odPath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
                        string normalizedTarget = fullPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
                        if (normalizedTarget.StartsWith(cleanOdPath, StringComparison.OrdinalIgnoreCase))
                        {
                            return true;
                        }
                    }
                }

                // Проверка проблемных облачных провайдеров
                // Check problematic cloud providers
                char sep = Path.DirectorySeparatorChar;
                string[] cloudMarkers =
                {
                    sep + "OneDrive",
                    sep + "Google Drive",
                    sep + "GoogleDrive",
                    sep + "iCloudDrive"
                };

                foreach (string marker in cloudMarkers)
                {
                    if (fullPath.IndexOf(marker, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        return true;
                    }
                }

                // Точечная проверка атрибутов WinDivert и winws2
                // Targeted attribute check WinDivert and winws2
                FileAttributes dirAttrs = File.GetAttributes(fullPath);
                if ((dirAttrs & FileAttributes.ReparsePoint) != 0 || (dirAttrs & FileAttributes.Offline) != 0)
                {
                    return true;
                }

                string[] appdrvCandidates =
                {
                    Path.Combine(fullPath, "bin", "WinDivert64.sys"),
                    Path.Combine(fullPath, "bin", "winws2.exe"),
                };

                foreach (string driverPath in appdrvCandidates)
                {
                    if (File.Exists(driverPath))
                    {
                        FileAttributes drvAttrs = File.GetAttributes(driverPath);
                        if ((drvAttrs & FileAttributes.ReparsePoint) != 0 || (drvAttrs & FileAttributes.Offline) != 0)
                        {
                            return true;
                        }
                    }
                }
            }
            catch
            {
                // Игнорируем ошибки доступа при проверке атрибутов
                // Ignore access errors when checking attributes
            }

            return false;
        }

        // Проверка наличия дисплейного сервера (X11 или Wayland) в Linux
        // Check for display server (X11 or Wayland) presence in Linux
        public static bool HasDisplayServer()
        {
            if (!IsLinux())
            {
                return true;
            }

            var sessionType = Environment.GetEnvironmentVariable("XDG_SESSION_TYPE");
            if (sessionType == "x11" || sessionType == "wayland")
            {
                return true;
            }

            return !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("DISPLAY")) ||
                   !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("WAYLAND_DISPLAY"));
        }

        // Получение аргумента --uid для Linux, если процесс запущен через sudo
        // Get --uid argument for Linux if the process is run via sudo
        public static string GetLinuxUidGidArg()
        {
            string sudoUid = Environment.GetEnvironmentVariable("SUDO_UID");
            string sudoGid = Environment.GetEnvironmentVariable("SUDO_GID");

            if (!string.IsNullOrEmpty(sudoUid) && !string.IsNullOrEmpty(sudoGid))
            {
                if (uint.TryParse(sudoUid, out uint parsedUid) && uint.TryParse(sudoGid, out uint parsedGid))
                {
                    if (parsedUid > 0)
                    {
                        return string.Format("--uid={0}:{1}", parsedUid, parsedGid);
                    }
                }
            }

            try
            {
                // Если переменные окружения SUDO_UID и SUDO_GID не установлены, пробуем получить uid/gid через libc
                // If the environment variables SUDO_UID and SUDO_GID are not set, try to get uid/gid via libc
                uint uid = GetLibcUid();
                uint gid = GetLibcGid();

                if (uid > 0)
                {
                    return string.Format("--uid={0}:{1}", uid, gid);
                }
            }
            catch
            {
                // Игнорируем ошибки при вызове GetLibcUid/GetLibcGid
                // Ignore errors when calling GetLibcUid/GetLibcGid
            }
            // Если uid не удалось определить, возвращаем значение по умолчанию (1000:1000)
            // If uid could not be determined, return the default value (1000:1000)
            return "--uid=1000:1000";
        }

        // Получение архитектуры системы для Windows и Linux
        // Get system architecture for Windows and Linux
        public static bool IsArmArchitecture(bool isWindows)
        {
            if (isWindows)
            {
                // В .net framework ниже 4.8 на arm64 используется эмуляция, так что лучше полагаться на переменные окружения
                // In .net framework below 4.8 on arm64, emulation is used, so it's better to rely on environment variables
                string arch = Environment.GetEnvironmentVariable("PROCESSOR_ARCHITECTURE_W6432")
                              ?? Environment.GetEnvironmentVariable("PROCESSOR_ARCHITECTURE");
                return arch != null && arch.IndexOf("ARM", StringComparison.OrdinalIgnoreCase) >= 0;
            }
            else
            {
                // Пробуем выполнить uname -m чтобы проверить архитектуру в Linux
                // Try to execute uname -m to check architecture in Linux
                string unameOutput = RunCommandReadToEnd("uname", "-m").Trim();
                if (!string.IsNullOrEmpty(unameOutput))
                {
                    return unameOutput.IndexOf("aarch64", StringComparison.OrdinalIgnoreCase) >= 0
                            || unameOutput.IndexOf("arm64", StringComparison.OrdinalIgnoreCase) >= 0
                            || (unameOutput.StartsWith("armv") && unameOutput.Contains("64"));
                }
                return false;
            }
        }

        // Проверка запущен ли процесс
        // Check if process is running
        public static bool IsProcessRunningBool(string processName)
        {
            if (IsLinux())
            {
                try
                {
                    // Используем pgrep -x для точного поиска процесса по имени
                    // Use pgrep -x for exact process name search
                    string pgrepOutput = RunCommandReadToEnd("pgrep", $"-x {processName}");
                    return !string.IsNullOrEmpty(pgrepOutput.Trim());
                }
                catch
                {
                    return false;
                }
            }
            else if (IsMacOS())
            {
                try
                {
                    var startInfo = new ProcessStartInfo
                    {
                        FileName = "ps",
                        Arguments = "-ax", // a - все пользователи, x - процессы без терминала / a - all users, x - processes without terminal
                        RedirectStandardOutput = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    };

                    var process = Process.Start(startInfo);
                    if (process == null)
                    {
                        return false;
                    }

                    // Читаем весь вывод команды ps
                    string output = process.StandardOutput.ReadToEnd();
                    process.WaitForExit();

                    // Ищем имя процесса в общем списке
                    // но процессы часто ищут без учета регистра.
                    // StringComparison.OrdinalIgnoreCase полезен, так как macOS регистрозависима в путях, 
                    // Look for the process name in the overall list
                    // StringComparison.OrdinalIgnoreCase is useful since macOS is case-sensitive in paths,
                    // but processes are often searched case-insensitively.
                    return output.IndexOf(processName, StringComparison.OrdinalIgnoreCase) >= 0;
                }
                catch
                {
                    return false;
                }
            }
            else
            {
                Process[] processes = Process.GetProcessesByName(processName);
                return processes.Length > 0;
            }
        }

        // Выполнение команды через sudo
        // Execute command via sudo
        public static bool RunLinuxSudoCommandReadToEnd(string command)
        {
            try
            {
                var process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "sudo",
                        Arguments = command,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        StandardOutputEncoding = System.Text.Encoding.UTF8,
                        StandardErrorEncoding = System.Text.Encoding.UTF8
                    }
                };

                process.Start();
                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();
                process.WaitForExit(3000);

                if (process.ExitCode != 0)
                {
                    if (!string.IsNullOrEmpty(error))
                        LocaleUtils.WriteTr("ErrorCommandFailed", command, error);
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                LocaleUtils.WriteTr("ErrorSudoCommandFailed", command, ex.Message);
                return false;
            }
        }

        // Проверка наличия команды в Linux
        // Check for command availability in Linux
        public static bool UnixCommandExists(string command)
        {
            return RunCommandReadToEnd("which", command).Length > 0;
        }

        // Проверка, работает ли система под Linux
        // Check if system is running Linux
        public static bool IsLinux()
        {
            if (Environment.OSVersion.Platform != PlatformID.Unix)
            {
                return false;
            }
            // Проверяем наличие файла, характерного для Linux
            // Check for a file characteristic of Linux
            return File.Exists("/proc/sys/kernel/ostype");
        }

        // Проверка, работает ли система под macOS
        // Check if system is running macOS
        public static bool IsMacOS()
        {
            if (Environment.OSVersion.Platform != PlatformID.Unix)
            {
                return false;
            }
            // Проверяем наличие каталога, характерного для macOS
            // Check for a directory characteristic of macOS
            return Directory.Exists("/System/Library");
        }

        // Комбо-проверка, Linux или macOS
        // Combo check, Linux or macOS
        public static bool IsLinuxOrMacOS()
        {
            return IsMacOS() || IsLinux();
        }
    }
}
