### liberty-pre - zapret Launcher (DPI bypass)

Читать на [Русском](README.md) языке

### What is this?
Implementation of a launcher for winws2.exe or nfqws2 (DPI bypass tool) in C#, with profile support.  
A locally working tool designed to restore free information exchange and open access to YouTube, Discord, etc.  
Currently in development.

_This project is created solely to restore stable access to common educational, communication, gaming, and media platforms. The tool is not intended to bypass restrictions on dangerous or malicious resources. The author assumes no liability for any misuse of this software._

### How does it work?
Checks for everything necessary, the presence of an existing process, the interface language and OS.  
Reads the specified configuration file with startup arguments, then runs winws2.exe with administrator rights in a minimized window.  
If we are on Linux, we also check for sudo, it asks for a password and nfqws2 starts.  
By default, reads the configuration (profile) `default.cfg`  
When you first launch the program, it `automatically` creates the necessary shortcuts with configurations in the same directory.  
To run with an custom configuration, run liberty-pre with the argument `-c config_name.cfg`  
For example, create a shortcut to liberty-pre.exe with the argument `liberty-pre.exe -c discord.cfg` to use only for Discord.

### Localization
The program automatically detects OS language:  
- If the system language is **Russian**, messages are shown in **Russian**.  
- For any other system language messages are shown in **English** only.

### OS compatibility
#### Full Windows support:
- Windows 8.1 - 11 64bit
- Windows 11 24H2 ARM64 with testsigning enabled `bcdedit /set {current} testsigning on`
- separate build for outdated Windows 7 SP1 64bit (build 7601) and [WMF 5.1 (PowerShell 5.1)](https://download.microsoft.com/download/6/F/5/6F5FF66C-6775-42B0-86C4-47D41F2DA187/Win7AndW2K8R2-KB3191566-x64.zip)

#### Linux / Mono support (in development):
- *ubuntu 20.04+ amd64 and aarch64
- Debian 11+ amd64 and aarch64
- actual Arch /Manjaro

### What for?
Convenient and why not.  
Just an alternative implementation.

### How to use?
Download the latest [release](https://github.com/Mr-Precise/liberty-pre/releases/latest), unpack and run, shortcuts to other profiles will be created automatically.  
Go through / switch profiles with a delay until the required sites start working.  
If your provider intercepts or replaces DNS requests, use encrypted DNS ([DoT](https://en.wikipedia.org/wiki/DNS_over_TLS)/[DoH](https://en.wikipedia.org/wiki/DNS_over_HTTPS)).  
- The shortcut named `liberty-pre - STOP` stops the process and terminates the WinDivert driver.  
- The shortcut named `liberty-pre - SWITCH ipset mode` is used to switch the ipset file. Command-line argument `--ipset`  
This ipset switch has two states: full (with a valid network list) and stub (IPs from the TEST-NET-3 range).  
- The shortcut named `liberty-pre SWITCH - Extended Ports` (separately `TCP` and `UDP`) is used to switch the extended port filtering mode (1024-65535), mainly for games.  
- The shortcut named `liberty-pre SWITCH - hidden mode` used to switch to the invisible/hidden mode of operation.  
- The shortcut named `liberty-pre SWITCH - hostlist-auto` used to switch the autohostlist mode (automatic unblock sites). It works slowly, but in rare cases it can help.  
- The shortcut named `liberty-pre SWITCH - Games Fake` (and the same for `Discord Fake`) is intended to switch the active fake for UDP traffic of games and Discord voice.  

Linux (for advanced users): install mono, run liberty-pre-linux.sh  
Linux: run `liberty-pre-linux.sh` with the `--install` command line option to install a .desktop file for integration into the application menu:
```sh
cd path/to/liberty-pre/
./liberty-pre-linux.sh --install
```

### Caution:
💯 The executable files that is in the bin directory, for example winws2.exe, is taken from the original repository [github.com/bol-van/zapret](https://github.com/bol-van/zapret). It is not safe to use from other places / authors.  

⚠️ Why might antivirus software react to winws2 (WinDivert)?  
The Windows component winws2.exe requires the WinDivert driver to function. This driver is necessary to intercept and modify network traffic for bypassing blocks, as Windows lacks built-in equivalents to Linux's iptables/nftables.

WinDivert is a legitimate and signed tool. However, its capability to hook into the network stack is a technique also used by some malware. Therefore, antivirus software and Windows Defender often classify such drivers as hacking tools or Potentially Unwanted Programs (PUPs).

This is normal. The driver itself is not a virus. To ensure the zapret component works without interference, simply add the program's folder to your antivirus exclusion list. [Details](https://github.com/bol-van/zapret-win-bundle?tab=readme-ov-file#antivirus-warning).

### How to compile?
Install git:  
Ubuntu / Debian: `sudo apt install git` / Windows: [git-scm.com/downloads/win](https://git-scm.com/downloads/win)  
Recursively clone the source code:  
`git clone --recursive https://github.com/Mr-Precise/liberty-pre`  
Use Visual Studio, Visual Studio Code + C# extension or Monodevelop/Dotdevelop for build  
Requirements: .net framework (msbuild) or Mono (xbuild) if on Linux/macOS.  
For successful build and use on Linux, Ubuntu 20.04/22.04 LTS and mono nightly (6.13) versions are required.  
You can look into [.github/workflows/build.yml](.github/workflows/build.yml#L24)  
Example:
```sh
sudo gpg --homedir /tmp --no-default-keyring --keyring /usr/share/keyrings/mono-official-archive-keyring.gpg --keyserver hkp://keyserver.ubuntu.com:80 --recv-keys 3FA7E0328081BFF6A14DA29AA6A19B38D3D831EF
echo "deb [arch=amd64 signed-by=/usr/share/keyrings/mono-official-archive-keyring.gpg] https://download.mono-project.com/repo/ubuntu nightly-focal main" | sudo tee /etc/apt/sources.list.d/mono-official-nightly.list
echo "deb [arch=amd64 signed-by=/usr/share/keyrings/mono-official-archive-keyring.gpg] https://download.mono-project.com/repo/ubuntu preview-focal main" | sudo tee /etc/apt/sources.list.d/mono-official-preview.list
sudo apt install mono-complete nuget git
git clone --recursive https://github.com/Mr-Precise/liberty-pre
cd liberty-pre
nuget restore
xbuild /p:Configuration=Release liberty-pre.sln
```

### Contributing
This is a hobby project focused on simplicity and cross-platform compatibility.
Contributions are welcome!  
If possible, please keep compatibility with .NET Framework 4.5 / Mono (C# 7.3-8) and try to avoid unnecessary complexity.  
If you're unsure about a change, feel free to discuss it first.

### Used components from repositories and thanks:
* [github.com/bol-van/zapret](https://github.com/bol-van/zapret) - components
* [github.com/Flowseal/zapret-discord-youtube](https://github.com/Flowseal/zapret-discord-youtube) - idea and lists of domains / IP networks
* [github.com/basil00/WinDivert](https://github.com/basil00/WinDivert) - for the great driver
