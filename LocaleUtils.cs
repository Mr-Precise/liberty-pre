using System;
using System.Collections.Generic;
using System.Globalization;

namespace libertypre
{
    public class LocaleUtils
    {
        // Словарь для хранения переводов
        // Dictionary for storing translations
        private static Dictionary<string, string> _translations;

        // Статический конструктор для инициализации словаря переводов
        // Static constructor for initializing translation dictionary
        static LocaleUtils()
        {
            _translations = new Dictionary<string, string>();

            _translations.Add("en_ErrorConfigFileNotFound", "[Error]: Configuration file {0} not found!");
            _translations.Add("ru_ErrorConfigFileNotFound", "[Ошибка]: Файл конфигурации {0} не найден!");

            _translations.Add("en_InfoAvailableConfigFiles", "[Info]: List of available configuration files:");
            _translations.Add("ru_InfoAvailableConfigFiles", "[Информация]: Список доступных конфигурационных файлов:");

            _translations.Add("en_ErrorConfigEmpty", "[Error]: Configuration file is empty or contains only comments.");
            _translations.Add("ru_ErrorConfigEmpty", "[Ошибка]: Конфигурационный файл пуст или содержит только комментарии.");

            _translations.Add("en_WarningLinux", "[Warning]: Linux version is used. Recommended for advanced users.");
            _translations.Add("ru_WarningLinux", "[Предупреждение]: Используется версия для Linux. Рекомендуется для продвинутых пользователей.");

            _translations.Add("en_WarningMacOS", "[Warning]: macOS version not supported. Recommended for advanced users.");
            _translations.Add("ru_WarningMacOS", "[Предупреждение]: Версия для macOS не поддерживается. Рекомендуется для продвинутых пользователей.");

            _translations.Add("en_WarningCmdUnknownArgument", "[Warning]: Unknown argument: {0}");
            _translations.Add("ru_WarningCmdUnknownArgument", "[Предупреждение]: Неизвестный аргумент: {0}");

            _translations.Add("en_WarningLinuxRootPassword", "[Linux]: (root access) Enter sudo password: ");
            _translations.Add("ru_WarningLinuxRootPassword", "[Linux]: (root доступ) Введите пароль sudo: ");

            _translations.Add("en_ErrorSudoNotFound", "[Error]: Requires sudo to work properly.");
            _translations.Add("ru_ErrorSudoNotFound", "[Ошибка]: Для правильной работы требуется sudo.");

            _translations.Add("en_ErrorBinNotFound", "[Error]: The bin{0} directory not found.");
            _translations.Add("ru_ErrorBinNotFound", "[Ошибка]: Каталог bin{0} не найден.");

            _translations.Add("en_ErrorConfDirNotFound", "[Error]: The configs directory not found.");
            _translations.Add("ru_ErrorConfDirNotFound", "[Ошибка]: Каталог configs не найден.");

            _translations.Add("en_DataDirNotFound", "[Error]: The data directory not found.");
            _translations.Add("ru_DataDirNotFound", "[Ошибка]: Каталог data не найден.");

            _translations.Add("en_ErrorWinwsNotFound", "[Error]: File winws2.exe not found in {0}.");
            _translations.Add("ru_ErrorWinwsNotFound", "[Ошибка]: Файл winws2.exe не найден в {0}.");

            _translations.Add("en_ErrorNfqwsNotFound", "[Error]: File nfqws2 not found in {0}.");
            _translations.Add("ru_ErrorNfqwsNotFound", "[Ошибка]: Файл nfqws2 не найден в {0}.");

            _translations.Add("en_WarningConfigFileNotSpecified", "[Warning]: Configuration file not specified, loading default.");
            _translations.Add("ru_WarningConfigFileNotSpecified", "[Предупреждение]: Конфигурационный файл не указан, загружаем по умолчанию.");

            _translations.Add("en_InfoUsedNfqws", "[Info]: Linux / Used nfqws2{0} (nftables).");
            _translations.Add("ru_InfoUsedNfqws", "[Информация]: Linux / Используется nfqws2{0} (nftables).");

            _translations.Add("en_InfoHiddenMode", "[Info]: The hidden / invisible mode of operation (daemon) is used.");
            _translations.Add("ru_InfoHiddenMode", "[Информация]: Используется скрытый / невидимый режим работы (daemon).");

            _translations.Add("en_InfoEnablingHiddenMode", "[Info]: Enabling hidden mode... (the hidden_mode file is created).");
            _translations.Add("ru_InfoEnablingHiddenMode", "[Информация]: Включение скрытого режима... (создание файла hidden_mode).");

            _translations.Add("en_InfoDisablingHiddenMode", "[Info]: Disabling hidden mode... (deleting the hidden_mode file).");
            _translations.Add("ru_InfoDisablingHiddenMode", "[Информация]: Выключние скрытого режима... (удаление файла hidden_mode).");

            _translations.Add("en_InfoUsedTpwsMacOS", "[Info]: macOS / Used tpws, limited in functionality.");
            _translations.Add("ru_InfoUsedTpwsMacOS", "[Информация]: macOS / Используется tpws, ограниченная по функционалу.");

            _translations.Add("en_WarningAldeadyRunning", "[Warning]: The process has already been running, is being restarting!");
            _translations.Add("ru_WarningAldeadyRunning", "[Предупреждение]: Процесс уже был запущен, выполняется перезапуск!");

            _translations.Add("en_DoneWinwsStarted", "[Done]: Started with configuration: {0}");
            _translations.Add("ru_DoneWinwsStarted", "[Готово]: Запущено с конфигурацией: {0}");

            _translations.Add("en_InfoWinwsMinimized", "[Info]: winws2 is minimized, this window will close itself in 3 seconds...");
            _translations.Add("ru_InfoWinwsMinimized", "[Информация]: winws2 теперь свёрнут, это окно само закроется через 3 секунды...");

            _translations.Add("en_ErrorProblemStartToolDPI", "[Error]: Problems starting winws2.exe or nfqws2: {0}");
            _translations.Add("ru_ErrorProblemStartToolDPI", "[Ошибка]: Проблемы при запуске winws2.exe или nfqws2: {0}");

            _translations.Add("en_ShowVersion",
                "liberty-pre zapret launcher {0}\n" +
                "Author:  {1}\n" +
                "Project: {2}");
            _translations.Add("ru_ShowVersion",
                "liberty-pre zapret лаунчер {0}\n" +
                "Автор:  {1}\n" +
                "Проект: {2}");

            _translations.Add("en_ShowHelp",
                "liberty-pre.exe -c <config>.cfg\n" +
                "Launch examples:\n" +
                "  liberty-pre.exe -c discord.cfg\n" +
                "  liberty-pre.exe -c general.cfg\n" +
                "Note: by default file used is default.cfg\n" +
                "Arguments:\n" +
                "  -h, --help       Show help\n" +
                "  -c               Configuration file name (in the configs directory)\n" +
                "  -s, --stop       Stop winws2 / nfqws2 and delete WinDivert Service + clean rules\n" +
                "  --ipset          Switch ipset file mode (full or stub)\n" +
                "  --extended-ports Combo-switch extended ports mode (port filtering 1024-65535)\n" +
                "  --extended-ports-tcp  Separate mode for TCP\n" +
                "  --extended-ports-udp  Separate mode for UDP\n" +
                "  --hidden         Switch hidden / invisible  mode of operation (daemon)\n" +
                "  --hostlist-auto  Switch hostlist-auto mode (dynamic domain list)\n" +
                "  --games-blob     Select active Fake file for games\n" +
                "  --discord-blob   Select active Fake file for Discord\n" +
                "  -v               Show version");
            _translations.Add("ru_ShowHelp",
                "liberty-pre.exe -c <конфиг>.cfg\n" +
                "Примеры запуска:\n" +
                "  liberty-pre.exe -c discord.cfg\n" +
                "  liberty-pre.exe -c general.cfg\n" +
                "Примечание: по умолчанию читается файл default.cfg\n" +
                "Аргументы:\n" +
                "  -h, --help       Показать справку\n" +
                "  -c               Имя файла конфигурации (в каталоге configs)\n" +
                "  -s, --stop       Остановить winws2 / nfqws2 и удалить WinDivert сервис + очистка правил\n" +
                "  --ipset          Переключатель режима работы ipset (полный или заглушка)\n" +
                "  --extended-ports Комбо-переключатель расширенного режима портов (фильтрация портов 1024-65535)\n" +
                "  --extended-ports-tcp  Отдельный режим для TCP\n" +
                "  --extended-ports-udp  Отдельный режим для UDP\n" +
                "  --hidden         Переключатель скрытого / невидимого режима работы (daemon)\n" +
                "  --hostlist-auto  Переключатель режима hostlist-auto (динамический список доменов)\n" +
                "  --games-blob     Выбор активного Fake файла для игр\n" +
                "  --discord-blob   Выбор активного Fake файла для Discord\n" +
                "  -v               Показать версию");

            _translations.Add("en_CreateShortcutsFailed", "[Error]: Error while creating shortcuts (.lnk): {0}");
            _translations.Add("ru_CreateShortcutsFailed", "[Ошибка]: Ошибка при создании ярлыков (.lnk): {0}");

            _translations.Add("en_UpdCheckFailed", "[Error]: Error when checking updates: {0}");
            _translations.Add("ru_UpdCheckFailed", "[Ошибка]: Ошибка при проверке обновлений: {0}");

            _translations.Add("en_UpdCheckLocal", "Local version: ");
            _translations.Add("ru_UpdCheckLocal", "Локальная версия: ");

            _translations.Add("en_UpdCheckRemote", ", Remote version (GitHub): ");
            _translations.Add("ru_UpdCheckRemote", ", Удаленная версия (GinHub): ");

            _translations.Add("en_UpdCheckLatest", "[UPD]: You have the latest version.");
            _translations.Add("ru_UpdCheckLatest", "[UPD]: У вас актуальная версия.");

            _translations.Add("en_StopRemoveDrv", "[Done]: winws2 is stopped + WinDivert unload.");
            _translations.Add("ru_StopRemoveDrv", "[Готово]: winws2 завершен + выгружен WinDivert.");

            _translations.Add("en_UpdateSkip", "[UPD]: Update notifications disabled by user.");
            _translations.Add("ru_UpdateSkip", "[UPD]: Уведомления об обновлениях отключены пользователем.");

            _translations.Add("en_UpdateAvailableDialog", "Update Available");
            _translations.Add("ru_UpdateAvailableDialog", "Доступно обновление");

            _translations.Add("en_UpdateAvailableDialogNew",
                "new version available\n\n" +
                "[Yes] - Open update page in browser\n" +
                "[No] - Not now, ask later\n" +
                "[Cancel] - DO NOT ask again at all\n\n" +
                "Your choice:");
            _translations.Add("ru_UpdateAvailableDialogNew",
                "доступна новая версия\n\n" +
                "[Да] - Открыть страницу обновления в браузере\n" +
                "[Нет] - Не сейчас, спросить потом\n" +
                "[Отмена] - Больше НЕ спрашивать вообще\n\n" +
                "Ваш выбор:");

            _translations.Add("en_UpdateDeferred", "[UPD]: Update notifications disabled. Delete update_deferral file to re-enable.");
            _translations.Add("ru_UpdateDeferred", "[UPD]: Уведомления об обновлениях отключены. Удалите файл update_deferral для включения.");

            _translations.Add("en_UpdCheckNoDisplay", "[UPD]: New version {0} available. Visit {1} to download. (No display server)");
            _translations.Add("ru_UpdCheckNoDisplay", "[UPD]: Доступна новая версия {0}. Посетите {1} для загрузки. (Нет дисплейного сервера)");

            _translations.Add("en_UpdCheckPrimaryFailed", "[UPD]: Primary source failed, trying fallback...");
            _translations.Add("ru_UpdCheckPrimaryFailed", "[UPD]: Основной источник недоступен, пробуем запасной...");

            _translations.Add("en_UpdCheckPrimaryError", "[UPD]: Primary error: {0}");
            _translations.Add("ru_UpdCheckPrimaryError", "[UPD]: Ошибка основного источника: {0}");

            _translations.Add("en_UpdCheckFallbackUsed", "[UPD]: Using fallback source (Cloudflare Workers)");
            _translations.Add("ru_UpdCheckFallbackUsed", "[UPD]: Используется запасной источник (Cloudflare Workers)");

            _translations.Add("en_UpdCheckBothFailed", "[UPD]: Both primary and fallback sources failed.");
            _translations.Add("ru_UpdCheckBothFailed", "[UPD]: Оба источника (основной и запасной) недоступны.");

            _translations.Add("en_UpdCheckFallbackError", "[UPD]: Fallback error: {0}");
            _translations.Add("ru_UpdCheckFallbackError", "[UPD]: Ошибка запасного источника: {0}");

            _translations.Add("en_InfoUseIpsetFile", "[Info]: Use ipset file: {0}");
            _translations.Add("ru_InfoUseIpsetFile", "[Информация]: Используется ipset файл: {0}");

            _translations.Add("en_IpsetStatusEnabled", "Enabled");
            _translations.Add("ru_IpsetStatusEnabled", "Включено");

            _translations.Add("en_IpsetStatusStub", "Stub");
            _translations.Add("ru_IpsetStatusStub", "Заглушка");

            _translations.Add("en_InfoGoDisableIpset", "[Info]: Disabling ipset (use a stub)");
            _translations.Add("ru_InfoGoDisableIpset", "[Информация]: Выключаем ipset (используем заглушку)");

            _translations.Add("en_InfoGoUseIpset", "[Info]: Using the full ipset list file...");
            _translations.Add("ru_InfoGoUseIpset", "[Информация]: Используем полноценный файл листа ipset...");

            _translations.Add("en_InfoIpsetDownloading", "[Info]: Downloading ipset list of networks...");
            _translations.Add("ru_InfoIpsetDownloading", "[Информация]: Скачиваем ipset лист сетей...");

            _translations.Add("en_InfoIpsetUpdateOk", "[Info]: ipset list has been successfully updated!");
            _translations.Add("ru_InfoIpsetUpdateOk", "[Информация]: Список ipset успешно обновлен!");

            _translations.Add("en_ErrorIpsetUpdate", "[Error]: Error updating ipset list: {0}");
            _translations.Add("ru_ErrorIpsetUpdate", "[Ошибка]: Ошибка обновления ipset листа: {0}");

            _translations.Add("en_InfoEnablingHostlistAuto", "[Info]: Enabling hostlist-auto mode (file hostlist_auto created).");
            _translations.Add("ru_InfoEnablingHostlistAuto", "[Информация]: Включение режима hostlist-auto (создан файл hostlist_auto).");

            _translations.Add("en_InfoDisablingHostlistAuto", "[Info]: Disabling hostlist-auto mode (file hostlist_auto deleted).");
            _translations.Add("ru_InfoDisablingHostlistAuto", "[Информация]: Выключение режима hostlist-auto (удален файл hostlist_auto).");

            _translations.Add("en_InfoHostlistAutoFileCreated", "[Info]: hostlist-auto.txt created in data directory.");
            _translations.Add("ru_InfoHostlistAutoFileCreated", "[Информация]: Файл hostlist-auto.txt создан в каталоге data.");

            _translations.Add("en_InfoHostlistAutoStatus", "[Info]: Hostlist-auto mode: {0}");
            _translations.Add("ru_InfoHostlistAutoStatus", "[Информация]: Режим hostlist-auto: {0}");

            _translations.Add("en_HostlistAutoStatusEnabled", "Enabled");
            _translations.Add("ru_HostlistAutoStatusEnabled", "Включён");

            _translations.Add("en_HostlistAutoStatusDisabled", "Disabled");
            _translations.Add("ru_HostlistAutoStatusDisabled", "Выключен");

            _translations.Add("en_HostlistAutoFileComment",
                "# This file is used for --hostlist-auto\n" +
                "# You may safely clear this file.\n");
            _translations.Add("ru_HostlistAutoFileComment",
                "# Этот файл используется для --hostlist-auto\n" +
                "# Вы можете безопасно очистить этот файл.\n");

            _translations.Add("en_ErrorCreatingHostlistAutoFile", "[Error]: Could not create hostlist-auto.txt: {0}");
            _translations.Add("ru_ErrorCreatingHostlistAutoFile", "[Ошибка]: Не удалось создать hostlist-auto.txt: {0}");

            _translations.Add("en_InfoEnablingExtendedPortsTcp", "[Info]: Enabling... extended ports mode TCP (file extended_ports_tcp created).");
            _translations.Add("ru_InfoEnablingExtendedPortsTcp", "[Информация]: Включение... расширенного режима портов TCP (создание файла extended_ports_tcp).");

            _translations.Add("en_InfoDisablingExtendedPortsTcp", "[Info]: Disabling... extended ports mode TCP (file extended_ports_tcp deleted).");
            _translations.Add("ru_InfoDisablingExtendedPortsTcp", "[Информация]: Выключение... расширенного режима портов TCP (удаление файла extended_ports_tcp).");

            _translations.Add("en_InfoEnablingExtendedPortsUdp", "[Info]: Enabling... extended ports mode UDP (file extended_ports_udp created).");
            _translations.Add("ru_InfoEnablingExtendedPortsUdp", "[Информация]: Включение... расширенного режима портов UDP (создание файла extended_ports_udp).");

            _translations.Add("en_InfoDisablingExtendedPortsUdp", "[Info]: Disabling... extended ports mode UDP (file extended_ports_udp deleted).");
            _translations.Add("ru_InfoDisablingExtendedPortsUdp", "[Информация]: Выключение... расширенного режима портов UDP (удаление файла extended_ports_udp).");

            _translations.Add("en_InfoEnablingExtendedPortsBoth", "[Info]: Enabling... extended ports mode (both TCP and UDP).");
            _translations.Add("ru_InfoEnablingExtendedPortsBoth", "[Информация]: Включение... расширенного режима портов (оба TCP и UDP).");

            _translations.Add("en_InfoDisablingExtendedPortsBoth", "[Info]: Disabling... extended ports mode (both TCP and UDP).");
            _translations.Add("ru_InfoDisablingExtendedPortsBoth", "[Информация]: Выключение... расширенного режима портов (оба TCP и UDP).");

            _translations.Add("en_ExtendedPortsTcpEnabled", "TCP enabled (ports 1024-65535)");
            _translations.Add("ru_ExtendedPortsTcpEnabled", "TCP включён (порты 1024-65535)");

            _translations.Add("en_ExtendedPortsTcpDisabled", "TCP disabled");
            _translations.Add("ru_ExtendedPortsTcpDisabled", "TCP выключен");

            _translations.Add("en_ExtendedPortsUdpEnabled", "UDP enabled (ports 1024-65535)");
            _translations.Add("ru_ExtendedPortsUdpEnabled", "UDP включён (порты 1024-65535)");

            _translations.Add("en_ExtendedPortsUdpDisabled", "UDP disabled");
            _translations.Add("ru_ExtendedPortsUdpDisabled", "UDP выключен");

            _translations.Add("en_InfoExtendedPortsModeFilter", "[Info]: Extended ports mode (games mode) - {0}, {1}");
            _translations.Add("ru_InfoExtendedPortsModeFilter", "[Информация]: Расширенный режим портов (games mode) - {0}, {1}");

            _translations.Add("en_ErrorMissingCommand", "[Error]: Missing required command: {0}");
            _translations.Add("ru_ErrorMissingCommand", "[Ошибка]: Отсутствует необходимая команда: {0}");

            _translations.Add("en_InfoInstallUtilityHelp",
                "Please install: sudo apt install nftables procps (Debian / Ubuntu)\n" +
                "                sudo dnf install nftables procps-ng (Fedora / RHEL)\n" +
                "                sudo pacman -S nftables procps-ng (Arch / Manjaro)");
            _translations.Add("ru_InfoInstallUtilityHelp",
                "Пожалуйста, установите: sudo apt install nftables procps (Debian / Ubuntu)\n" +
                "                        sudo dnf install nftables procps-ng (Fedora / RHEL)\n" +
                "                        sudo pacman -S nftables procps-ng (Arch / Manjaro)");

            _translations.Add("en_ErrorCommandFailed", "[Warning]: Command failed: {0}\nError: {1}");
            _translations.Add("ru_ErrorCommandFailed", "[Предупреждение]: Команда не выполнена: {0}\nОшибка: {1}");

            _translations.Add("en_ErrorSudoCommandFailed", "[Error]: Failed to run sudo command: '{0}': {1}");
            _translations.Add("ru_ErrorSudoCommandFailed", "[Ошибка]: Не удалось запустить команду sudo: '{0}': {1}");

            _translations.Add("en_WarnPkillNfqws", "[Warning]: Failed to stop nfqws2 with pkill, trying sudo...");
            _translations.Add("ru_WarnPkillNfqws", "[Предупреждение]: Не удалось остановить nfqws2 с помощью pkill, пробуем через sudo...");

            _translations.Add("en_ErrorStopNfqws", "[Error]: Error stopping nfqws2: {0}");
            _translations.Add("ru_ErrorStopNfqws", "[Ошибка]: Ошибка остановки nfqws2: {0}");

            _translations.Add("en_InfoNftExtendedPortsEnabled", "[Info]: nftables - extended ports mode ({0}) enabled (1024-65535)");
            _translations.Add("ru_InfoNftExtendedPortsEnabled", "[Информация]: nftables - включен режим расширенных портов ({0}) (1024-65535)");

            _translations.Add("en_InfoNfqwsAlreadyRunning",
                "[Warning]: nfqws2 process is already running\n" +
                "[Info]: Stopping existing process and cleaning rules...");
            _translations.Add("ru_InfoNfqwsAlreadyRunning",
                "[Предупреждение]: Процесс nfqws2 уже запущен\n" +
                "[Информация]: Остановка существующих процессов и очистка правил...");

            _translations.Add("en_InfoVerifyNfqwsRun", "[Info]: nfqws2 is running.");
            _translations.Add("ru_InfoVerifyNfqwsRun", "[Информация]: nfqws2 запущен.");

            _translations.Add("en_ErrorVerifyNfqwsRun", "[Error]: (check) nfqws2 failed to start.");
            _translations.Add("ru_ErrorVerifyNfqwsRun", "[Ошибка]: (проверка) Не удалось запустить nfqws2.");

            _translations.Add("en_ErrorFirstVerifyNfqwsRun", "[Error]: nfqws2 failed to start. Please check sudo permissions.");
            _translations.Add("ru_ErrorFirstVerifyNfqwsRun", "[Ошибка]: Не удалось запустить nfqws2. Пожалуйста, проверьте права sudo.");

            _translations.Add("en_ErrorConfigureNft", "[Error]: Failed to configure nftables: {0}");
            _translations.Add("ru_ErrorConfigureNft", "[Ошибка]: Не удалось настроить nftables: {0}");

            _translations.Add("en_ErrorConfigureNftExit", "[Error]: Failed to configure nftables. Stopping...");
            _translations.Add("ru_ErrorConfigureNftExit", "[Ошибка]: Не удалось настроить nftables. Остановка...");

            _translations.Add("en_InfoCurrentNftCofig", "[Info]: Current nftables configuration:");
            _translations.Add("ru_InfoCurrentNftCofig", "[Информация]: Текущая конфигурация nftables:");

            _translations.Add("en_InfoAddedTcpPortRules", "[Info]: Added TCP rules for ports: {0}");
            _translations.Add("ru_InfoAddedTcpPortRules", "[Информация]: Добавлены TCP правила для портов: {0}");

            _translations.Add("en_InfoAddedUdpPortRules", "[Info]: Added UDP rules for ports: {0}");
            _translations.Add("ru_InfoAddedUdpPortRules", "[Информация]: Добавлены UDP правила для портов: {0}");

            _translations.Add("en_WarnAddTcpRulesFailed", "[Warning]: Failed to add TCP rules");
            _translations.Add("ru_WarnAddTcpRulesFailed", "[Предупреждение]: Не удалось добавить правила TCP.");

            _translations.Add("en_WarnAddUdpRulesFailed", "[Warning]: Failed to add UDP rules");
            _translations.Add("ru_WarnAddUdpRulesFailed", "[Предупреждение]: Не удалось добавить правила UDP.");

            _translations.Add("en_ErrorCreateNftChain", "[Error]: Failed to create nft chain.");
            _translations.Add("ru_ErrorCreateNftChain", "[Ошибка]: не удалось создать цепочку nft.");

            _translations.Add("en_ErrorCreateNftTable", "[Error]: Failed to create nft table.");
            _translations.Add("ru_ErrorCreateNftTable", "[Ошибка]: не удалось создать таблицу nft.");

            _translations.Add("en_InfoStoppingNfqws", "[Info]: Stopping nfqw2 process...");
            _translations.Add("ru_InfoStoppingNfqws", "[Информация]: Останавливаем процесс nfqws2...");

            _translations.Add("en_SuccessNfqwsStopped", "[Success]: nfqws2 stopped.");
            _translations.Add("ru_SuccessNfqwsStopped", "[Успешно]: nfqws2 остановлен.");

            _translations.Add("en_InfoCleaningNftRules", "[Info]: Cleaning nftables rules...");
            _translations.Add("ru_InfoCleaningNftRules", "[Информация]: Очищаем правила nftables...");

            _translations.Add("en_SuccessNftRulesRemoved", "[Success]: nftables rules removed.");
            _translations.Add("ru_SuccessNftRulesRemoved", "[Успешно]: Правила nftables удалены.");

            _translations.Add("en_ErrorCleanNftRules", "[Error]: Error cleaning nftable rules: {0}");
            _translations.Add("ru_ErrorCleanNftRules", "[Ошибка]: Ошибка очистки nftable правил: {0}");

            _translations.Add("en_InfoSettingNftRules", "[Info]: Setting up nftables rules...");
            _translations.Add("ru_InfoSettingNftRules", "[Информация]: Настраиваем правила nftables...");

            _translations.Add("en_InfoAllStopAndCleanRules", "[Info]: All processes stopped and rules cleaned.");
            _translations.Add("ru_InfoAllStopAndCleanRules", "[Информация]: Все процессы остановлены и правила очищены.");

            _translations.Add("en_SuccessNftRulesConfigured", "[Success]: nftables rules configured.");
            _translations.Add("ru_SuccessNftRulesConfigured", "[Успешно]: Правила nftables настроены.");

            _translations.Add("en_InfoSuccessRunWithRules",
                "[Success]: liberty-pre is running with nftables rules\n" +
                "[Info]: Press Ctrl+C to stop (rules will be cleaned automatically).");
            _translations.Add("ru_InfoSuccessRunWithRules",
                "[Успешно]: liberty-pre запущен с nftables правилами\n" +
                "[Информация]: Нажмите Ctrl+C, чтобы остановить (правила будут очищены автоматически).");

            _translations.Add("en_InfoCleanupComletedExit", "[Info]: Cleanup completed. Exiting.");
            _translations.Add("ru_InfoCleanupComletedExit", "[Информация]: Очистка завершена. Выход.");

            _translations.Add("en_WarnTcpTimestampsIsDisabled", "[Warning]: TCP timestamps disabled (value: {0}). Enabling...");
            _translations.Add("ru_WarnTcpTimestampsIsDisabled", "[Предупреждение]: TCP timestamps отключен (значение: {0}). Включаем...");

            _translations.Add("en_WarnRegTcpTimestampsKeyNotFound", "[Warning]: TCP timestamps registry key not found. Assuming disabled - enabling...");
            _translations.Add("ru_WarnRegTcpTimestampsKeyNotFound", "[Предупреждение]: Ключ реестра TCP timestamps не найден. Предполагаем что отключен - включаем...");

            _translations.Add("en_ErrorRegCheckTcpTimestamps", "[Error]: Error when checking TCP timestamps value in registry: {0}");
            _translations.Add("ru_ErrorRegCheckTcpTimestamps", "[Ошибка]: Ошибка при проверке значения TCP timestamps в реестре: {0}");

            _translations.Add("en_InfoEnabledTcpTimestamps", "[Info]: TCP timestamps enabling completed.");
            _translations.Add("ru_InfoEnabledTcpTimestamps", "[Информация]: Включение TCP timestamps выполнено.");

            _translations.Add("en_InfoTcpTimestampsEnableSkipped", "[Info]: TCP timestamps enabling skipped (for advanced users).");
            _translations.Add("ru_InfoTcpTimestampsEnableSkipped", "[Информация]: Включение TCP timestamps пропущено (для продвинутых пользователей).");

            _translations.Add("en_ErrorDefenderBlock", "\n[Error]: winws2.exe launch was blocked by SmartScreen / Microsoft Defender, or the UAC prompt was canceled.\n" +
                "Possible solution: Add the application folder to Microsoft Defender exclusions and/or check launch permissions.\n" +
                "1. Open \"Windows Security\" (Windows Defender Security Center on older systems) -> \"Virus & threat protection\" -> \"Manage settings\".\n" +
                "2. Scroll down to \"Exclusions\" and click \"Add or remove exclusions\".\n" +
                "3. Click \"Add an exclusion\" -> \"Folder\", then select: \n{0}\n" +
                "4. Restart the program.");
            _translations.Add("ru_ErrorDefenderBlock", "\n[Ошибка]: Запуск winws2.exe был заблокирован SmartScreen / Microsoft Defender или Вы отменили UAC запрос.\n" +
                "Возможное решение: Добавьте папку с приложением в исключения Microsoft Defender и/или проверьте права на запуск.\n" +
                "1. Откройте \"Безопасность Windows\" (или \"Центр безопасности Защитника Windows\" в старых версиях) -> \"Защита от вирусов и угроз\" -> \"Управление настройками\".\n" +
                "2. Прокрутите вниз до раздела \"Исключения\" и нажмите \"Добавление или удаление исключений\".\n" +
                "3. Нажмите \"Добавить исключение\" -> \"Папка\" и выберите: \n{0}\n" +
                "4. Перезапустите программу.");


            _translations.Add("en_InfoActiveFakeStatus", "[Info]: Active Fake - Games: {0}, Discord: {1}");
            _translations.Add("ru_InfoActiveFakeStatus", "[Информация]: Активный Fake - Игры: {0}, Discord: {1}");

            _translations.Add("en_InfoFakeSelectHeader", "Select active Fake for - [{0}]:");
            _translations.Add("ru_InfoFakeSelectHeader", "Выберите активный Fake файл для - [{0}]:");

            _translations.Add("en_FakeTargetGames", "GAMES");
            _translations.Add("ru_FakeTargetGames", "ИГРЫ");

            _translations.Add("en_FakeTargetDiscord", "DISCORD");
            _translations.Add("ru_FakeTargetDiscord", "DISCORD");

            _translations.Add("en_FakeTableHeader", " #  | Fake Name            | Active for");
            _translations.Add("ru_FakeTableHeader", " #  | Имя Fake             | Активен для");

            _translations.Add("en_FakeSelectPrompt", "Enter number: ");
            _translations.Add("ru_FakeSelectPrompt", "Введите номер и нажмите Enter: ");

            _translations.Add("en_DoneFakeSwitched", "[Done]: Active Fake for [{0}] set to: {1}");
            _translations.Add("ru_DoneFakeSwitched", "[Готово]: Активный Fake файл для [{0}] установлен: {1}");

            _translations.Add("en_ErrorFakeListEmpty", "[Error]: No available Fake (.bin) files found in data/load-blobs.lua!");
            _translations.Add("ru_ErrorFakeListEmpty", "[Ошибка]: В data/load-blobs.lua не найдено доступных Fake (.bin) файлов!");

            _translations.Add("en_ErrorFakeInvalidChoice", "[Error]: Invalid Fake number: {0}");
            _translations.Add("ru_ErrorFakeInvalidChoice", "[Ошибка]: Неверный номер Fake: {0}");

            _translations.Add("en_WarningPowerShellNotFound", "[Warning]: PowerShell not found on the system, shortcut creation skipped.");
            _translations.Add("ru_WarningPowerShellNotFound", "[Предупреждение]: PowerShell не найден в системе, создание ярлыков пропущено.");

            _translations.Add("en_WarningCloudDirectory", "[Warning] Possible, the application is running from a cloud-synced folder ({0}).\n Cloud sync (OneDrive, Google Drive or iCloud) may block WinDivert driver loading and config access.\n It is recommended to move the folder to a local root path, example C:\\liberty-pre");
            _translations.Add("ru_WarningCloudDirectory", "[Внимание] Вероятно, программа запущена из облачной папки ({0}).\n Синхронизация (OneDrive, Google Drive или iCloud) может блокировать загрузку драйвера WinDivert и работу конфигов.\n Рекомендуется переместить папку в корень диска, например C:\\liberty-pre");
        }

        // Метод для вывода переведенного текста с форматированием
        // Method for outputting translated text with formattin
        public static void WriteTr(string textKey, params object[] args)
        {
            // Определение текущей культуры
            // Determine current culture
            var culture = CultureInfo.CurrentCulture.Name;

            string translationKey;
            // Выбор языка на основе культуры (ru или en)
            // Select language based on culture (ru or en)
            if (culture.StartsWith("ru"))
            {
                translationKey = $"ru_{textKey}";
            }
            else
            {
                translationKey = $"en_{textKey}";
            }

            // Поиск перевода в словаре
            // Search for translation in dictionary
            if (_translations.ContainsKey(translationKey))
            {
                string translatedText = _translations[translationKey];
                // Форматирование строки с аргументами
                // Format string with arguments
                Console.WriteLine(string.Format(translatedText, args));
            }
            else
            {
                // Fallback: вывод оригинального ключа / output of the original key
                Console.WriteLine(string.Format(textKey, args));
            }
        }

        // Метод для получения переведенной строки (без вывода в консоль)
        // Method for getting translated string (without console output)
        public static string GetStrTr(string textKey)
        {
            var culture = CultureInfo.CurrentCulture.Name;

            string translationKey;
            if (culture.StartsWith("ru"))
            {
                translationKey = $"ru_{textKey}";
            }
            else
            {
                translationKey = $"en_{textKey}";
            }

            // Если перевод не найден, возвращаем ключ
            // If translation not found, return the key
            if (!_translations.ContainsKey(translationKey))
            {
                return textKey;
            }
            string translated = _translations[translationKey];
            return translated;
        }
    }
}
