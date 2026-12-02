using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace libertypre
{
    class MainClass
    {
        // Базовые пути приложения
        // Application base paths
        public static string basePath = AppDomain.CurrentDomain.BaseDirectory;
        private static string bindirPath = Path.Combine(basePath, "bin");
        private static string bindirArm64Path = Path.Combine(bindirPath, "arm64");
        private static string configsPath = Path.Combine(basePath, "configs");
        public static string dataPath = Path.Combine(basePath, "data");
        private static string toolDPIexe;

        // Константы для замены Extended Ports (GameFilter)
        // Extended Ports (GameFilter) replacement constants
        private const string ExtendedPortsEnabled = "1024-65535";
        private const string ExtendedPortsDisabled = "12";

        public static void Main(string[] args)
        {
            // Устанавливаем кодировку консоли для поддержки UTF-8
            // Set console encoding for UTF-8 support
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            string configFileArg = null;

            // Как ни странно, обработка аргументов командной строки
            // Command line arguments processing
            for (int i = 0; i < args.Length; i++)
            {
                string arg = args[i];

                if (arg == "-h" || arg == "--help")
                {
                    ShowHelp();
                    return;
                }
                else if (arg == "-s" || arg == "--stop")
                {
                    if (!GeneralUtils.IsLinux())
                    {
                        // Остановка служб и драйверов (Windows)
                        // Stop services and drivers (Windows)
                        GeneralUtils.StopRemoveWidowsSevice();
                    }
                    else
                    {
                        // Остановка процессов и очистка правил (Linux)
                        // Stop processes and clean rules (Linux)
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        LinuxNetUtils.StopAll();
                        Console.ForegroundColor = ConsoleColor.Green;
                        LocaleUtils.WriteTr("InfoAllStopAndCleanRules");
                        Console.ResetColor();
                        Thread.Sleep(2000);
                        return;
                    }
                    return;
                }
                else if (arg == "-v")
                {
                    // Показываем версию
                    // Show version
                    ShowVersion();
                    return;
                }
                else if (arg == "--extended-ports-tcp")
                {
                    // Переключение режима расширенных портов для TCP
                    // Toggle extended ports mode for TCP
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    ExtendedPortsFilterUtils.ToggleTcpMode();
                    Console.ForegroundColor = ConsoleColor.Green;
                    ShowExtendedPortsModeStatus();
                    Console.ResetColor();
                    Thread.Sleep(3000);
                    return;
                }
                else if (arg == "--extended-ports-udp")
                {
                    // Переключение расширенного режима портов для UDP
                    // Toggle extended ports mode for UDP
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    ExtendedPortsFilterUtils.ToggleUdpMode();
                    Console.ForegroundColor = ConsoleColor.Green;
                    ShowExtendedPortsModeStatus();
                    Console.ResetColor();
                    Thread.Sleep(3000);
                    return;
                }
                else if (arg == "--extended-ports")
                {
                    // Переключение расширенного режима портов (комбинированный переключатель)
                    // Toggle extended ports mode (combined toggle switch)
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    ExtendedPortsFilterUtils.ToggleCombinedMode();
                    Console.ForegroundColor = ConsoleColor.Green;
                    ShowExtendedPortsModeStatus();
                    Console.ResetColor();
                    Thread.Sleep(3000);
                    return;
                }
                else if (arg == "--ipset")
                {
                    // Переключение режима ipset файла
                    // Ipset file mode switch
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    IpsetSwitchUtils.IpsetSwitchNext();
                    Console.ForegroundColor = ConsoleColor.Green;
                    ShowIpsetStatus();
                    Console.ResetColor();
                    Thread.Sleep(3000);
                    return;
                }
                else if (arg == "--hidden")
                {
                    // Обработка аргумента --hidden (переключатель)
                    // Handle --hidden argument (toggle switch)
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    HiddenModeSwchUtils.ToggleHiddenMode();
                    Console.ForegroundColor = ConsoleColor.Green;
                    if (HiddenModeSwchUtils.GetHiddenModeStatus())
                    {
                        LocaleUtils.WriteTr("InfoHiddenMode");
                    }
                    Console.ResetColor();
                    Thread.Sleep(3000);
                    return;
                }
                else if (arg == "--hostlist-auto")
                {
                    // Обработка аргумента --hostlist-auto (переключатель)
                    // Handle --hostlist-auto argument (toggle switch)
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    AutoHostlistSwitchUtils.Toggle();
                    Console.ForegroundColor = ConsoleColor.Green;
                    ShowHostlistAutoStatus();
                    Console.ResetColor();
                    Thread.Sleep(3000);
                    return;
                }
                else if (arg == "--games-blob")
                {
                    // Выбор активного Fake файла для игр
                    // Select Active Fake file for games
                    BlobSwitchUtils.InteractiveSelectFake("games");
                    Thread.Sleep(2000);
                    return;
                }
                else if (arg == "--discord-blob")
                {
                    // Выбор активного Fake файла для Discord
                    // Select Active Fake file for Discord
                    BlobSwitchUtils.InteractiveSelectFake("discord");
                    Thread.Sleep(2000);
                    return;
                }
                else if (arg == "-c" && i + 1 < args.Length)
                {
                    // Следующий аргумент это имя файла конфигурации
                    // Next argument is the name of the configuration file
                    configFileArg = args[i + 1];
                    // Пропускаем следующий аргумент, т.к. он уже обработан
                    // Skip the next argument because it has already been processed
                    i++;
                }
                else if (arg.StartsWith("-"))
                {
                    // Неизвестный аргумент
                    // Unknown argument
                    LocaleUtils.WriteTr("WarningCmdUnknownArgument", arg);
                    ShowHelp();
                    return;
                }
            }

            // Проверка окружения перед запуском
            // Environment check before startup
            if (!CheckConfigureEnvironment())
            {
                return;
            }

            // Запуск фоновых задач
            // Start background tasks
            Task.Run(() => UpdCheck.CheckForUpdAsync());

            // Создание ярлыков в фоновом режиме (Windows)
            // Create shortcuts in background (Windows)
            if (!GeneralUtils.IsLinuxOrMacOS())
            {
                Task.Run(() => ShortcutUtils.CreateShortcutsAsync());
            }

            // Определение файла конфигурации
            // Determine configuration file
            string configFile = GetConfigFile(configFileArg);
            if (!File.Exists(configFile))
            {
                return;
            }

            // Парсинг конфигурационного файла в аргументы
            // Parse configuration file to arguments
            string toolarguments = ParseConfigFile(configFile);
            if (string.IsNullOrEmpty(toolarguments))
            {
                LocaleUtils.WriteTr("ErrorConfigEmpty");
                return;
            }

            // Выводим статус расширенного режима портов
            // Displaying the status of Extended Ports mode
            ShowExtendedPortsModeStatus();

            // Добавление флага --daemon для скрытого режима (Windows)
            // Add --daemon flag for hidden mode (Windows)
            if (!GeneralUtils.IsLinux() && HiddenModeSwchUtils.GetHiddenModeStatus())
            {
                if (!toolarguments.Contains("--daemon"))
                {
                    toolarguments = "--daemon " + toolarguments;
                }
                LocaleUtils.WriteTr("InfoHiddenMode");
            }

            // Добавляем аргумент --uid= для передачи идентификатора пользователя (Linux)
            // Нужно для корректной работы nqfws2 при запуске через sudo (он понижает себе права до обычного пользователя)
            // Add the --uid= argument to pass the user id (Linux)
            // This is necessary for the correct operation of nqfws2 when running via sudo (it lowers its rights to a regular user)
            if (GeneralUtils.IsLinux())
            {
                if (!toolarguments.Contains("--uid"))
                {
                    toolarguments = GeneralUtils.GetLinuxUidGidArg() + " " + toolarguments;
                }
            }


            // Выводим статус активных Fake файлов
            // Displaying the status of active Fake files
            ShowActiveFakeStatus();

            // Выводим статус использования ipset листа
            // Displaying the status of using the ipset list
            ShowIpsetStatus();

            // Выводим статус hostlist-auto
            // Displaying the status of hostlist-auto
            ShowHostlistAutoStatus();

            // Запуск основной утилиты (winws2 / nfqws2)
            // Start main utility (winws2 / nfqws2)
            StartUnified(toolDPIexe, toolarguments, configFile);

            // Ожидание завершения фоновых задач
            // Wait for background tasks completion
            if (!GeneralUtils.IsLinuxOrMacOS())
            {
                ShortcutUtils.ShortcutCrDone.WaitOne();
            }

            UpdCheck.DoneEvent.WaitOne();
            Thread.Sleep(3000); // Финализация / Finalization
        }

        // Вывод справки
        // Display usage help
        private static void ShowHelp()
        {
            LocaleUtils.WriteTr("ShowHelp");
        }

        // Вывод информации о версии и авторе
        // Display version and author information 
        private static void ShowVersion()
        {
            string version = Assembly.GetExecutingAssembly().GetName().Version.ToString();
            string author = "Precise";
            string projectUrl = "https://github.com/Mr-Precise/liberty-pre";

            LocaleUtils.WriteTr("ShowVersion", version, author, projectUrl);
        }

        // Проверка и настройка окружения
        // Check and configure environment
        private static bool CheckConfigureEnvironment()
        {
            // Проверка существования каталога bin
            // Check bin directory existence
            if (!Directory.Exists(bindirPath))
            {
                LocaleUtils.WriteTr("ErrorBinNotFound", "");
                Console.ReadKey();
                return false;
            }

            // Проверка / создание каталога configs
            // Check / create configs directory
            if (!Directory.Exists(configsPath))
            {
                LocaleUtils.WriteTr("ErrorConfDirNotFound");
                Directory.CreateDirectory(configsPath);
                return false;
            }

            // Проверка / создание каталога data
            // Check / create data directory
            if (!Directory.Exists(dataPath))
            {
                LocaleUtils.WriteTr("ErrorDataDirNotFound");
                Directory.CreateDirectory(dataPath);
                return false;
            }

            // Обработка Linux-специфичных настроек
            // Handle Linux-specific settings
            if (GeneralUtils.IsLinux())
            {
                LocaleUtils.WriteTr("WarningLinux");

                if (!GeneralUtils.UnixCommandExists("sudo"))
                {
                    LocaleUtils.WriteTr("ErrorSudoNotFound");
                }

                // Проверка зависимостей Linux
                // Check Linux dependencies
                if (!LinuxNetUtils.CheckLinuxDependencies())
                {
                    Console.ReadKey();
                    return false;
                }

                // Если nfqws2 не найден в системе, используем встроенный в зависимости от архитектуры
                // If nfqws2 is not found in the system, use the built-in one depending on the architecture
                if (!GeneralUtils.UnixCommandExists("nfqws2"))
                {
                    if (GeneralUtils.IsArmArchitecture(false))
                    {
                        // Для arm64 проверяем наличие каталога bin/arm64
                        // For arm64, check for the presence of the bin/arm64 directory
                        if (!Directory.Exists(bindirArm64Path))
                        {
                            LocaleUtils.WriteTr("ErrorBinNotFound", " (arm64)");
                            Console.ReadKey();
                            return false;
                        }

                        // Для arm64 используем nfqws2 из bin/arm64
                        // For arm64, use nfqws2 from bin/arm64
                        toolDPIexe = Path.Combine(bindirArm64Path, "nfqws2");
                        LocaleUtils.WriteTr("InfoUsedNfqws", " (arm64)");
                    }
                    else
                    {
                        toolDPIexe = Path.Combine(bindirPath, "nfqws2");
                        LocaleUtils.WriteTr("InfoUsedNfqws", " (x86_64)");
                    }
                }
                else
                {
                    // Используем nfqws2 из path системы
                    // Use nfqws2 from system path
                    toolDPIexe = "nfqws2";
                    LocaleUtils.WriteTr("InfoUsedNfqws", " (system)");
                }

                // Проверяем на всякий случай существование nfqws2
                // Just in case, check the existence of nfqws2
                if (!File.Exists(toolDPIexe))
                {
                    LocaleUtils.WriteTr("ErrorNfqwsNotFound", toolDPIexe);
                    Console.ReadKey();
                    return false;
                }

                // Подготовка для запуска (Linux)
                // Preparation for launch (Linux)
                if (!LinuxNetUtils.PrepareForLaunch())
                {
                    return false;
                }
            }

            // Обработка macOS-специфичных настроек
            // Handle macOS-specific settings
            if (GeneralUtils.IsMacOS())
            {
                LocaleUtils.WriteTr("WarningMacOS");

                // Попытка использовать tpws в macOS
                // Attempt to use tpws on macOS
                toolDPIexe = Path.Combine(bindirPath, "tpws");
                LocaleUtils.WriteTr("InfoUsedTpwsMacOS");
            }

            // Предупреждение при запуске из облачных папок (Windows)
            // Warning when running from cloud-synced folders (Windows)
            if (!GeneralUtils.IsLinuxOrMacOS() && GeneralUtils.IsCloudSyncedDirectory(basePath))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                LocaleUtils.WriteTr("WarningCloudDirectory", basePath);
                Console.ResetColor();
            }

            // Проверка и включение TCP timestamps, если он отключен (Windows)
            // Check and enable TCP timestamps if it is disabled (Windows)
            if (!GeneralUtils.IsLinuxOrMacOS())
            {
                GeneralUtils.CheckAndEnableTcpTimestamps();
            }

            // Настройка и проверка существования winws2.exe в зависимоссти от архитектуры (Windows)
            // Set and check winws2.exe existence depending on architecture (Windows)
            if (!GeneralUtils.IsLinuxOrMacOS())
            {
                if (GeneralUtils.IsArmArchitecture(true))
                {
                    // Проверяем наличие каталога bin/arm64
                    // Check for the presence of the bin/arm64 directory
                    if (!Directory.Exists(bindirArm64Path))
                    {
                        LocaleUtils.WriteTr("ErrorBinNotFound", " (arm64)");
                        Console.ReadKey();
                        return false;
                    }

                    // Для arm64 используем winws2.exe из bin/arm64
                    // For arm64, use winws2.exe from bin/arm64
                    toolDPIexe = Path.Combine(bindirArm64Path, "winws2.exe");
                }
                else
                {
                    // По умолчанию x86 64-бит, используем winws2.exe из bin
                    // By default x86 64-bit, use winws2.exe from bin
                    toolDPIexe = Path.Combine(bindirPath, "winws2.exe");
                }

                if (!File.Exists(toolDPIexe))
                {
                    LocaleUtils.WriteTr("ErrorWinwsNotFound", toolDPIexe);
                    Console.ReadKey();
                    return false;
                }
            }
            return true;
        }

        // Метод для вывода статуса (с локализацией) активных Fake файлов
        // Method for displaying status (with localization) of Active Fake files
        private static void ShowActiveFakeStatus()
        {
            LocaleUtils.WriteTr("InfoActiveFakeStatus", BlobSwitchUtils.GetGamesBlob(), BlobSwitchUtils.GetDiscordBlob());
        }

        // Метод для вывода статуса (с локализацей) использования ipset листа
        // Method for displaying status (with localization) using ipset list
        private static void ShowIpsetStatus()
        {
            string statusKey = IpsetSwitchUtils.IpsetSwitchStatus() ? "IpsetStatusEnabled" : "IpsetStatusStub";
            LocaleUtils.WriteTr("InfoUseIpsetFile", LocaleUtils.GetStrTr(statusKey));
        }

        // Метод для вывода статуса (с локализацей) использования расширенного режима портов
        // Method for displaying status (with localization) using extended ports mode
        private static void ShowExtendedPortsModeStatus()
        {
            bool tcp = ExtendedPortsFilterUtils.GetTcpModeStatus();
            bool udp = ExtendedPortsFilterUtils.GetUdpModeStatus();

            string tcpStatus = tcp ? LocaleUtils.GetStrTr("ExtendedPortsTcpEnabled") : LocaleUtils.GetStrTr("ExtendedPortsTcpDisabled");
            string udpStatus = udp ? LocaleUtils.GetStrTr("ExtendedPortsUdpEnabled") : LocaleUtils.GetStrTr("ExtendedPortsUdpDisabled");

            LocaleUtils.WriteTr("InfoExtendedPortsModeFilter", tcpStatus, udpStatus);
        }

        // Метод для вывода статуса (с локализацей) использования hostlist-auto
        // Method for displaying status (with localization) using hostlist-auto
        private static void ShowHostlistAutoStatus()
        {
            bool enabled = AutoHostlistSwitchUtils.GetStatus();
            string status = enabled ? LocaleUtils.GetStrTr("HostlistAutoStatusEnabled") : LocaleUtils.GetStrTr("HostlistAutoStatusDisabled");
            LocaleUtils.WriteTr("InfoHostlistAutoStatus", status);
        }

        // Определение файла конфигурации на основе аргументов
        // Determine configuration file based on arguments
        private static string GetConfigFile(string cfgName = null)
        {
            if (string.IsNullOrEmpty(cfgName))
            {
                LocaleUtils.WriteTr("WarningConfigFileNotSpecified");
                if (GeneralUtils.IsLinux())
                {
                    // Отдельная конфигурация для Linux
                    // Separate configuration for Linux
                    return Path.Combine(configsPath, "linux.cfg");
                }
                else if (GeneralUtils.IsMacOS())
                {
                    // Отдельная конфигурация для macOS
                    // Separate configuration for macOS
                    return Path.Combine(configsPath, "macos.cfg");
                }
                else
                {
                    // default.cfg если ничего не выбрано
                    // default.cfg if nothing is selected
                    return Path.Combine(configsPath, "default.cfg");
                }
            }

            string fullPath = Path.Combine(configsPath, cfgName);
            if (File.Exists(fullPath))
            {
                return fullPath;
            }

            // Пробуем добавить расширение .cfg если его нет
            // Try adding .cfg extension if it's not there
            if (string.IsNullOrEmpty(Path.GetExtension(cfgName)))
            {
                fullPath = Path.Combine(configsPath, cfgName + ".cfg");
                if (File.Exists(fullPath))
                {
                    return fullPath;
                }
            }

            if (!File.Exists(fullPath))
            {
                LocaleUtils.WriteTr("ErrorConfigFileNotFound", cfgName);

                // Выводим список доступных конфигурационных файлов
                // Display a list of available configuration files
                LocaleUtils.WriteTr("InfoAvailableConfigFiles");
                foreach (string file in Directory.GetFiles(configsPath, "*.cfg"))
                {
                    Console.WriteLine($"  {Path.GetFileName(file)}");
                }
                Console.ReadKey();
            }
            return fullPath;
        }

        // Парсинг конфигурационного файла в строку аргументов
        // Parse configuration file to arguments into one string
        private static string ParseConfigFile(string configFile)
        {
            // Определяем, включен ли расширенный режим портов
            // Determine if the extended ports mode is enabled
            bool tcpMode = ExtendedPortsFilterUtils.GetTcpModeStatus();
            bool udpMode = ExtendedPortsFilterUtils.GetUdpModeStatus();

            string tcpReplacement = tcpMode ? ExtendedPortsEnabled : ExtendedPortsDisabled;
            string udpReplacement = udpMode ? ExtendedPortsEnabled : ExtendedPortsDisabled;

            // Получаем строку аргумента для hostlist-auto
            // Get the argument string for hostlist-auto
            string hostlistAutoArg = AutoHostlistSwitchUtils.GetArgumentString();

            return string.Join(" ", File.ReadAllLines(configFile)
                .Select(line => line.Trim())
                .Where(line => !string.IsNullOrEmpty(line) && !line.StartsWith("#"))
                .Select(line => line.Replace("@ExtendedPortsTCP@", tcpReplacement))
                .Select(line => line.Replace("@ExtendedPortsUDP@", udpReplacement))
                .Select(line => line.Replace("@Hostlist_Auto@", hostlistAutoArg))
                .Select(line => line.Replace("@GAMES_BLOB@", BlobSwitchUtils.GetGamesBlob()))
                .Select(line => line.Replace("@DISCORD_BLOB@", BlobSwitchUtils.GetDiscordBlob())));
        }

        // Унифицированный запуск утилиты
        // Unified utility startup
        private static void StartUnified(string toolprogram, string toolarguments, string configFile)
        {
            string lastToolProgram = toolprogram;
            string lastToolArguments = toolarguments;
            bool shellexToggle = true;

            // Название процесса для проверки запущенных утилит
            // Process name for checking running utilities
            string processName = "winws2";

            // Настройка для Linux
            // Setup for Linux
            if (GeneralUtils.IsLinux())
            {
                processName = "nfqws2";
                shellexToggle = false;
                lastToolProgram = "sudo"; // Требуются права root / Requires root 
                lastToolArguments = $"{toolprogram} {toolarguments}";
            }
            if (GeneralUtils.IsMacOS())
            {
                shellexToggle = false;
                processName = "tpws";
            }

            // Проверка, не запущена ли утилита уже
            // Check if utility is already running
            if (GeneralUtils.IsProcessRunningBool(processName))
            {
                LocaleUtils.WriteTr("WarningAldeadyRunning");
                if (GeneralUtils.IsLinux())
                {
                    LinuxNetUtils.StopAll();
                }
                else
                {
                    GeneralUtils.StopRemoveWidowsSevice();
                }
            }

            // Настройка параметров запуска процесса
            // Configure process startup parameters
            var UniStartInfo = new ProcessStartInfo();
            UniStartInfo.FileName = lastToolProgram;
            UniStartInfo.Arguments = lastToolArguments;
            UniStartInfo.UseShellExecute = shellexToggle;
            UniStartInfo.WorkingDirectory = dataPath;

            // Настройки для Windows (права администратора)
            // Settings for Windows (administrator rights)
            if (!GeneralUtils.IsLinuxOrMacOS())
            {
                UniStartInfo.Verb = "runas";
                UniStartInfo.WindowStyle = ProcessWindowStyle.Minimized;
            }

            try
            {
                LocaleUtils.WriteTr("DoneWinwsStarted", Path.GetFileName(configFile));
                if (GeneralUtils.IsLinux())
                {
                    Thread.Sleep(2000);
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    LocaleUtils.WriteTr("WarningLinuxRootPassword");
                    Console.ResetColor();

                    // Синхронный запуск с ожиданием sudo (Linux)
                    // Synchronous startup with waiting sudo (Linux)
                    Process uni = Process.Start(UniStartInfo);
                    uni.WaitForExit(); // TODO

                    // На всякий случай даем время процессу запуститься
                    // Just in case, we give the process time to start normally
                    Thread.Sleep(3000);

                    // Проверяем, запустился ли nfqws2
                    // Check if nfqws2 has started
                    if (!LinuxNetUtils.VerifyNfqwsRunning())
                    {
                        LocaleUtils.WriteTr("ErrorFirstVerifyNfqwsRun");
                        LinuxNetUtils.StopAll();
                        return;
                    }

                    // Настраиваем nftables правила
                    // Set up nftables rules
                    if (LinuxNetUtils.ConfigureNftablesRules())
                    {
                        LocaleUtils.WriteTr("InfoSuccessRunWithRules");

                        // Ожидаем / перехватываем Ctrl+C
                        // Wait for / catching Ctrl+C
                        ManualResetEvent exitEvent = new ManualResetEvent(false);
                        Console.CancelKeyPress += (sender, e) =>
                        {
                            e.Cancel = true;
                            exitEvent.Set();
                        };

                        exitEvent.WaitOne();

                        // Очищаем правила перед выходом
                        // Clear the rules before exiting
                        LinuxNetUtils.StopAll();
                        LocaleUtils.WriteTr("InfoCleanupComletedExit");
                    }
                    else
                    {
                        LocaleUtils.WriteTr("ErrorConfigureNftExit");
                        LinuxNetUtils.StopAll();
                    }
                }
                else
                {
                    // Запускаем winws2 (Windows)
                    // Run winws2 (Windows)
                    LocaleUtils.WriteTr("InfoWinwsMinimized");
                    Process.Start(UniStartInfo);
                }
            }
            catch (Exception ex)
            {
                // Странная проблема при запуске winws2 или nfqws2
                // Strange problems when starting winws2 or nfqws2
                if (!GeneralUtils.IsLinuxOrMacOS() && ex is Win32Exception win32Ex && win32Ex.NativeErrorCode == 1223)
                {
                    // Код 1223 = ERROR_CANCELLED (пользователь отменил UAC или блокировка Defender)
                    // Code 1223 = ERROR_CANCELLED (user canceled UAC or Defender block)
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    LocaleUtils.WriteTr("ErrorDefenderBlock", basePath);
                    Console.ResetColor();
                    Console.ReadKey();
                }
                else
                {
                    LocaleUtils.WriteTr("ErrorProblemStartToolDPI", ex.Message);
                    if (GeneralUtils.IsLinux())
                    {
                        LinuxNetUtils.StopAll();
                    }
                    Console.ReadKey();
                }
            }
        }
    }
}
