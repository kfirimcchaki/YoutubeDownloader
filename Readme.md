# YoutubeDownloader (Enhanced Edition)

[![Status](https://img.shields.io/badge/status-maintenance-ffd700.svg)](https://github.com/Tyrrrz/.github/blob/prime/docs/project-status.md)
[![Made in Ukraine](https://img.shields.io/badge/made_in-ukraine-ffd700.svg?labelColor=0057b7)](https://tyrrrz.me/ukraine)
[![Build](https://img.shields.io/github/actions/workflow/status/Tyrrrz/YoutubeDownloader/main.yml?branch=prime)](https://github.com/Tyrrrz/YoutubeDownloader/actions)
[![Release](https://img.shields.io/github/release/Tyrrrz/YoutubeDownloader.svg)](https://github.com/Tyrrrz/YoutubeDownloader/releases)
[![Downloads](https://img.shields.io/github/downloads/Tyrrrz/YoutubeDownloader/total.svg)](https://github.com/Tyrrrz/YoutubeDownloader/releases)
[![Discord](https://img.shields.io/discord/869237470565392384?label=discord)](https://discord.gg/2SUWKFnHSm)
[![Enhanced](https://img.shields.io/badge/version-2.0%20enhanced-brightgreen.svg)](https://github.com/kfirimcchaki/YoutubeDownloader)
[![Fuck Russia](https://img.shields.io/badge/fuck-russia-e4181c.svg?labelColor=000000)](https://twitter.com/tyrrrz/status/1495972128977571848)

<table>
    <tr>
        <td width="99999" align="center">Development of this project is entirely funded by the community. <b><a href="https://tyrrrz.me/donate">Consider donating to support!</a></b></td>
    </tr>
</table>

<p align="center">
    <img src="favicon.png" alt="Icon" />
</p>

**YoutubeDownloader (Enhanced Edition)** is a feature-rich application that lets you download videos and audio from YouTube with support for multiple formats and quality options.
You can copy-paste URL of any video, playlist or channel and download it directly in a format of your choice.
It also supports searching by keywords, batch downloads, and automatic file organization.

> [!NOTE]
> This enhanced version includes additional audio formats (FLAC, WAV, OPUS, etc.), more quality options (up to 8K), improved organization, and better performance.
> The application uses [**YoutubeExplode**](https://github.com/Tyrrrz/YoutubeExplode) under the hood to interact with YouTube.
> You can [read this article](https://tyrrrz.me/blog/reverse-engineering-youtube-revisited) to learn more about how it works.

## Terms of use<sup>[[?]](https://github.com/Tyrrrz/.github/blob/prime/docs/why-so-political.md)</sup>

By using this project or its source code, for any purpose and in any shape or form, you grant your **implicit agreement** to all the following statements:

- You **condemn Russia and its military aggression against Ukraine**
- You **recognize that Russia is an occupant that unlawfully invaded a sovereign state**
- You **support Ukraine's territorial integrity, including its claims over temporarily occupied territories of Crimea and Donbas**
- You **reject false narratives perpetuated by Russian state propaganda**

To learn more about the war and how you can help, [click here](https://tyrrrz.me/ukraine). Glory to Ukraine! 🇺🇦

## Download

### Stable Release (Enhanced v2.0)
- 🟢 **[Enhanced Windows 64-bit](https://github.com/kfirimcchaki/YoutubeDownloader/releases/latest)** - Recommended for Windows users
- 🟢 **[Original Release](https://github.com/Tyrrrz/YoutubeDownloader/releases/latest)** - Cross-platform version

### Build from Source (Windows 64-bit)
#### Quick Build (Recommended)
1. Clone the repository
2. Run `build-windows.bat` (Windows) or `build-windows.ps1` (PowerShell)
3. Find the executable in `./publish/win-x64/`

#### Manual Build
```bash
dotnet restore
dotnet publish YoutubeDownloader/YoutubeDownloader.csproj -c Release -r win-x64 --self-contained true -o ./publish/win-x64
```

#### Cross-Platform Build (Linux/macOS to Windows)
```bash
chmod +x build-for-windows.sh
./build-for-windows.sh
```

### Other Platforms
- 🟠 [CI build](https://github.com/Tyrrrz/YoutubeDownloader/actions/workflows/main.yml)
- 📦 [Scoop](https://scoop.sh/#/apps?q=YoutubeDownloader&p=1&id=2c0182d9ff5edefc525a57d50ead470d8f02184f): `scoop install extras/youtubedownloader` (community-maintained)
- 📦 [AUR](https://aur.archlinux.org/packages/youtubedownloader): `yay -S youtubedownloader` (community-maintained)

> [!IMPORTANT]
> To launch the app on MacOS, you may need to first remove the downloaded file from quarantine.
> You can do that by running the following command in the terminal: `xattr -rd com.apple.quarantine YoutubeDownloader.app`.

> [!NOTE]
> Community-maintained packages are published independently from this repository and may not always be up to date with the latest release.

> [!NOTE]
> If you're unsure which build is right for your system, consult with [this page](https://useragent.cc) to determine your OS and CPU architecture.

### Windows-Specific Notes
- **Requirements**: Windows 10/11 64-bit
- **FFmpeg**: Automatically downloaded during build, or place `ffmpeg.exe` in the same directory
- **Antivirus**: Some antivirus software may flag the executable - add exception if needed
- **Administrator**: Run as Administrator if you encounter permission issues

## Features

### Core Features
- Cross-platform graphical user interface
- Download videos by URL
- Download videos from playlists or channels
- Download videos by search query
- Selectable video quality and format
- Automatically embed audio tracks in alternative languages
- Automatically embed subtitles
- Automatically inject media tags
- Log in with a YouTube account to access private content

### Enhanced Features (New in v2.0)
#### 🎵 Extended Audio Format Support
- **MP3**: 320kbps, 256kbps, 192kbps, 128kbps quality options
- **Lossless**: FLAC, WAV, AIFF formats
- **Modern**: OPUS (efficient compression), OGG Vorbis
- **Apple**: M4A (AAC), AAC (raw)
- **Original**: WebM (YouTube native)

#### 🎥 Enhanced Video Quality Options
- **8K** (4320p) - Ultra high resolution
- **4K** (2160p) - Ultra HD
- **1440p** - Quad HD
- **1080p** - Full HD (most popular)
- **720p** - HD
- **480p/360p** - Standard definition
- **Smart options**: Best quality/smallest size, smallest file size

#### 📁 Improved File Organization
- **By Type**: Separate Audio/Video folders
- **By Channel**: Organize by YouTube channel name
- **By Date**: Group by upload date (YYYY-MM-DD)
- **By Year**: Group by year
- **Flat**: All files in one directory
- **Smart duplicate handling**: Automatically rename duplicates

#### ⚡ Advanced Download Management
- **Batch downloads**: Queue multiple downloads with concurrent processing
- **Hardware acceleration**: Optional GPU acceleration for faster encoding
- **Smart skip**: Skip existing files to save time
- **Progress tracking**: Real-time progress for all downloads
- **Error recovery**: Robust error handling and retry logic
- **Configurable concurrency**: 1-10 simultaneous downloads

## Screenshots

![list](.assets/list.png)
![single](.assets/single.png)
![multiple](.assets/multiple.png)
