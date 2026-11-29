using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace libertypre
{
    public class BlobSwitchUtils
    {
        // Файл для хранения выбранных Fake бинарников
        // File for storing selected Fake binaries
        private static string blob_switchFlagFile = Path.Combine(MainClass.basePath, "blob_switch.txt");

        // Путь к Lua-скрипту со списком Fake
        // Path to the Lua script with the list of Fakes
        private static string loadBlobsLuaFile = Path.Combine(MainClass.dataPath, "load-blobs.lua");

        // Значения по умолчанию
        // Default values
        private const string DefaultGamesBlob = "quic_google";
        private const string DefaultDiscordBlob = "quic_google";

        // Ключи для хранения в файле
        // Keys for storing in file
        private const string KeyGames = "GAMES";
        private const string KeyDiscord = "DISCORD";

        // Получение текущего активного Fake для игр
        // Get current active Fake for games
        public static string GetGamesBlob()
        {
            return GetValidatedBlob(KeyGames, DefaultGamesBlob);
        }

        // Получение текущего активного Fake для Discord
        // Get current active Fake for Discord
        public static string GetDiscordBlob()
        {
            return GetValidatedBlob(KeyDiscord, DefaultDiscordBlob);
        }

        // Получение актуального списка доступных имен из load-blobs.lua
        // Get actual list of available names from load-blobs.lua
        public static List<string> GetBlobList()
        {
            return ParseAvailableBlobsFromLua().Keys.ToList();
        }

        // Переключение активного Fake по номеру (начиная с 1)
        // Switch active Fake by index (1-based)
        public static bool SwitchBlobByIndex(string target, int oneBasedIndex)
        {
            List<string> available = GetBlobList();
            if (oneBasedIndex < 1 || oneBasedIndex > available.Count)
            {
                return false;
            }

            string selectedName = available[oneBasedIndex - 1];
            string key = NormalizeTargetKey(target);
            SaveBlobSelection(key, selectedName);
            return true;
        }

        // Интерактивный выбор активного Fake через таблицу
        // Interactive active Fake selection via table
        public static void InteractiveSelectFake(string target)
        {
            List<string> names = GetBlobList();

            if (names.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                LocaleUtils.WriteTr("ErrorFakeListEmpty");
                Console.ResetColor();
                return;
            }

            string currentGames = GetGamesBlob();
            string currentDiscord = GetDiscordBlob();
            string normalizedTarget = NormalizeTargetKey(target);
            string targetLabel = normalizedTarget == KeyGames
                ? LocaleUtils.GetStrTr("FakeTargetGames")
                : LocaleUtils.GetStrTr("FakeTargetDiscord");

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            LocaleUtils.WriteTr("InfoFakeSelectHeader", targetLabel);
            Console.ResetColor();

            string separator = new string('-', 44);
            Console.WriteLine(separator);
            Console.WriteLine(LocaleUtils.GetStrTr("FakeTableHeader"));
            Console.WriteLine(separator);

            for (int i = 0; i < names.Count; i++)
            {
                string name = names[i];
                List<string> marks = new List<string>();

                if (name == currentGames)
                {
                    marks.Add(LocaleUtils.GetStrTr("FakeTargetGames"));
                }
                if (name == currentDiscord)
                {
                    marks.Add(LocaleUtils.GetStrTr("FakeTargetDiscord"));
                }

                string activeMark = marks.Count > 0 ? "[" + string.Join(", ", marks) + "]" : "";
                if (marks.Count > 0)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }

                // Выводим строку таблицы с выравниванием
                // Output the table row with alignment
                Console.WriteLine(string.Format(" {0,-2} | {1,-20} | {2}", i + 1, name, activeMark));
                Console.ResetColor();
            }

            Console.WriteLine(separator);
            Console.Write(LocaleUtils.GetStrTr("FakeSelectPrompt"));

            string input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                return;
            }

            // Очищаем пробелы и случайную точку после числа
            // Trim spaces and possible trailing dot after number
            string cleanInput = input.Trim().TrimEnd('.');

            if (int.TryParse(cleanInput, out int index) && SwitchBlobByIndex(normalizedTarget, index))
            {
                Console.ForegroundColor = ConsoleColor.Green;
                string applied = normalizedTarget == KeyGames ? GetGamesBlob() : GetDiscordBlob();
                LocaleUtils.WriteTr("DoneFakeSwitched", targetLabel, applied);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                LocaleUtils.WriteTr("ErrorFakeInvalidChoice", input.Trim());
            }
            Console.ResetColor();
        }

        // Разбор блока local blobs = { ... } из load-blobs.lua
        // Parse local blobs = { ... } block from load-blobs.lua
        private static Dictionary<string, string> ParseAvailableBlobsFromLua()
        {
            var result = new Dictionary<string, string>(StringComparer.Ordinal);

            if (!File.Exists(loadBlobsLuaFile))
            {
                return result;
            }

            string content = File.ReadAllText(loadBlobsLuaFile);

            Match tableMatch = Regex.Match(content, @"local\s+blobs\s*=\s*\{(?<body>[\s\S]*?)\}", RegexOptions.Multiline);
            if (!tableMatch.Success)
            {
                return result;
            }

            // Извлекаем тело таблицы и разбиваем на строки
            // Extract the table body and split into lines
            string body = tableMatch.Groups["body"].Value;
            Regex lineRegex = new Regex(@"^\s*([a-zA-Z0-9_]+)\s*=\s*""([^""]+\.bin)""", RegexOptions.Compiled);

            string[] lines = body.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string rawLine in lines)
            {
                int commentIdx = rawLine.IndexOf("--", StringComparison.Ordinal);
                string cleanLine = (commentIdx >= 0 ? rawLine.Substring(0, commentIdx) : rawLine).Trim();

                if (string.IsNullOrEmpty(cleanLine))
                {
                    continue;
                }

                Match m = lineRegex.Match(cleanLine);
                if (!m.Success)
                {
                    continue;
                }

                string varName = m.Groups[1].Value;
                string binFileName = m.Groups[2].Value;

                // Оставляем только те, которые начинаются с "quic_" или "stun"
                // Keep only those that start with "quic_" or "stun"
                if (!varName.StartsWith("quic_", StringComparison.OrdinalIgnoreCase) &&
                    !varName.StartsWith("stun", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string fullBinPath = Path.Combine(MainClass.dataPath, binFileName);
                if (File.Exists(fullBinPath))
                {
                    result[varName] = binFileName;
                }
            }

            return result;
        }

        // Чтение и валидация выбранного Fake
        // Read and validate selected Fake
        private static string GetValidatedBlob(string key, string fallbackDefault)
        {
            List<string> available = GetBlobList();
            Dictionary<string, string> saved = ReadSettingsFile();

            if (saved.TryGetValue(key, out string savedBlob) && available.Contains(savedBlob))
            {
                return savedBlob;
            }

            if (available.Contains(fallbackDefault))
            {
                return fallbackDefault;
            }

            return available.Count > 0 ? available[0] : fallbackDefault;
        }

        // Нормализация цели ("games" / "discord")
        // Normalize target ("games" / "discord")
        private static string NormalizeTargetKey(string target)
        {
            if (!string.IsNullOrEmpty(target) &&
                target.Trim().Equals("discord", StringComparison.OrdinalIgnoreCase))
            {
                return KeyDiscord;
            }
            return KeyGames;
        }

        // Чтение blob_switch.txt
        // Read blob_switch.txt
        private static Dictionary<string, string> ReadSettingsFile()
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            if (!File.Exists(blob_switchFlagFile))
            {
                return dict;
            }

            try
            {
                foreach (string line in File.ReadAllLines(blob_switchFlagFile))
                {
                    string trimmed = line.Trim();
                    if (string.IsNullOrEmpty(trimmed) || trimmed.StartsWith("#"))
                    {
                        continue;
                    }

                    int sep = trimmed.IndexOf('=');
                    if (sep > 0)
                    {
                        string k = trimmed.Substring(0, sep).Trim();
                        string v = trimmed.Substring(sep + 1).Trim();
                        dict[k] = v;
                    }
                }
            }
            catch
            {
            }

            return dict;
        }

        // Сохранение blob_switch.txt
        // Save blob_switch.txt
        private static void SaveBlobSelection(string key, string blobName)
        {
            Dictionary<string, string> settings = ReadSettingsFile();
            settings[key] = blobName;

            if (!settings.ContainsKey(KeyGames))
            {
                settings[KeyGames] = GetGamesBlob();
            }
            if (!settings.ContainsKey(KeyDiscord))
            {
                settings[KeyDiscord] = GetDiscordBlob();
            }

            var lines = new List<string>
            {
                string.Format("{0}={1}", KeyGames, settings[KeyGames]),
                string.Format("{0}={1}", KeyDiscord, settings[KeyDiscord])
            };

            File.WriteAllLines(blob_switchFlagFile, lines);
        }
    }
}
