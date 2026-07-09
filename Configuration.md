# YouTube Downloader - Enhanced Configuration Guide

## Table of Contents
1. [Audio Format Options](#audio-format-options)
2. [Video Quality Settings](#video-quality-settings)
3. [Organization Methods](#organization-methods)
4. [Advanced Settings](#advanced-settings)
5. [FFmpeg Configuration](#ffmpeg-configuration)
6. [Batch Download Settings](#batch-download-settings)

---

## Audio Format Options

### MP3 (MPEG Audio Layer III)
- **320kbps** - Highest quality, ~2.4MB/min, best for audiophiles
- **256kbps** - High quality, ~1.9MB/min, good balance
- **192kbps** - Medium quality, ~1.4MB/min, decent compression
- **128kbps** - Standard quality, ~1MB/min, smallest MP3 size

**Best for**: Maximum compatibility with all devices

### Lossless Formats

#### FLAC (Free Lossless Audio Codec)
- **Quality**: 100% lossless
- **Size**: ~5-10MB/min (varies by source)
- **Features**: Supports metadata, fast seeking
- **Best for**: Archiving, audiophile listening

#### WAV (Waveform Audio)
- **Quality**: 100% lossless, uncompressed
- **Size**: ~10MB/min (fixed)
- **Features**: Universal compatibility, no encoding
- **Best for**: Professional editing, maximum compatibility

#### AIFF (Audio Interchange File Format)
- **Quality**: 100% lossless
- **Size**: ~10MB/min (fixed)
- **Features**: Apple's lossless format
- **Best for**: Apple ecosystem users

### Modern Efficient Formats

#### OPUS
- **Quality**: Excellent at low bitrates
- **Size**: ~1-3MB/min (variable)
- **Features**: Best-in-class compression, supports variable bitrate
- **Best for**: Streaming, low-bandwidth scenarios

#### OGG Vorbis
- **Quality**: High quality, open format
- **Size**: ~2-4MB/min
- **Features**: Open source, no patents
- **Best for**: Open-source enthusiasts

### Apple Ecosystem

#### M4A (AAC in MP4 container)
- **Quality**: High (AAC encoding)
- **Size**: ~2-5MB/min
- **Features**: Native Apple support, metadata
- **Best for**: iPhone, iPad, Mac users

#### AAC (Raw AAC)
- **Quality**: High
- **Size**: ~2-5MB/min
- **Features**: Advanced Audio Coding, no container
- **Best for**: Specific use cases requiring raw AAC

### Original Format
#### WebM (VP9/Opus)
- **Quality**: Original YouTube quality
- **Size**: Variable
- **Features**: Open format, YouTube's native format
- **Best for**: Preserving original quality

---

## Video Quality Settings

### Resolution Options

| Quality | Resolution | FPS | Approx. Size/Min | Best For |
|---------|-----------|-----|------------------|----------|
| 8K | 7680x4320 | 24/30/60 | ~100-200MB | Future-proofing, massive screens |
| 4K | 3840x2160 | 24/30/60 | ~50-100MB | Large screens, high detail |
| 1440p | 2560x1440 | 24/30/60 | ~30-50MB | Quad HD monitors |
| 1080p | 1920x1080 | 24/30/60 | ~15-30MB | Standard HD, most displays |
| 720p | 1280x720 | 24/30/60 | ~8-15MB | HD, smaller files |
| 480p | 854x480 | 24/30 | ~5-8MB | SD, slower connections |
| 360p | 640x360 | 24/30 | ~3-5MB | Low bandwidth |

### Smart Quality Options

#### Best Quality/Smallest Size
- Analyzes all available formats
- Selects the best quality that doesn't exceed reasonable file size
- Good for: Balancing quality and storage

#### Smallest File Size
- Always selects the smallest available format
- Good for: Mobile data, limited storage

---

## Organization Methods

### 1. Flat (No Organization)
```
Downloads/
├── Video1.mp4
├── Video2.mp3
└── Video3.webm
```
**Best for**: Few downloads, simple use

### 2. By Type
```
Downloads/
├── Audio/
│   ├── Song1.mp3
│   └── Song2.flac
└── Video/
    ├── Movie1.mp4
    └── Movie2.mkv
```
**Best for**: Separating music and videos

### 3. By Channel
```
Downloads/
├── ChannelName1/
│   ├── Video1.mp4
│   └── Video2.mp3
└── ChannelName2/
    └── Video3.mp4
```
**Best for**: Following specific creators

### 4. By Date
```
Downloads/
├── 2024-01-15/
│   └── Video1.mp4
├── 2024-01-16/
│   └── Video2.mp3
└── 2024-01-17/
    └── Video3.mp4
```
**Best for**: Chronological organization

### 5. By Year
```
Downloads/
├── 2023/
│   ├── Video1.mp4
│   └── Video2.mp3
└── 2024/
    └── Video3.mp4
```
**Best for**: Long-term archiving

---

## Advanced Settings

### Download Settings

#### Concurrent Downloads (1-10)
- **1-2**: Safest for slow connections
- **3-5**: Good balance for most users
- **6+**: Fast connections, may trigger YouTube limits

#### Hardware Acceleration
- **Enabled**: Uses GPU for encoding (faster)
- **Disabled**: Uses CPU only (more compatible)

#### Skip Existing Files
- **Enabled**: Doesn't re-download existing files
- **Disabled**: Always downloads, may create duplicates

### Subtitle Settings

#### Auto-Embed Subtitles
- **Enabled**: Automatically includes available subtitles
- **Disabled**: No subtitles included

#### Subtitle Languages
- Configure preferred subtitle languages
- Fallback to English if preferred not available

### Thumbnail Settings

#### Auto-Embed Thumbnails
- **Enabled**: Includes video thumbnail in media file
- **Disabled**: No thumbnail embedded

---

## FFmpeg Configuration

### Windows Installation
1. Download from: https://github.com/BtbN/FFmpeg-Builds/releases
2. Extract `ffmpeg.exe` to application directory
3. Or set custom path in Settings

### Linux Installation
```bash
# Ubuntu/Debian
sudo apt update
sudo apt install ffmpeg

# Fedora
sudo dnf install ffmpeg

# Arch
sudo pacman -S ffmpeg
```

### macOS Installation
```bash
# Using Homebrew
brew install ffmpeg

# Using MacPorts
sudo port install ffmpeg
```

### Verify Installation
```bash
ffmpeg -version
```

### Custom FFmpeg Path
Set in application settings or environment variable:
```bash
# Linux/macOS
export FFMPEG_PATH="/usr/local/bin/ffmpeg"

# Windows (PowerShell)
$env:FFMPEG_PATH = "C:\ffmpeg\bin\ffmpeg.exe"
```

---

## Batch Download Settings

### Queue Management
- **Maximum Queue Size**: Unlimited (recommended: 100)
- **Auto-Start**: Begin downloads immediately when added
- **Auto-Retry**: Retry failed downloads (3 attempts)

### Priority Settings
1. **High Priority**: Download immediately
2. **Normal Priority**: Standard queue order
3. **Low Priority**: Download when queue is empty

### Post-Download Actions
- **Shutdown**: Turn off computer when queue completes
- **Sleep**: Put computer to sleep when queue completes
- **Notification**: Show desktop notification
- **Email**: Send email when queue completes (future feature)

---

## Performance Tips

### For Best Performance
1. Use SSD for download directory
2. Enable hardware acceleration
3. Limit concurrent downloads to 3-5
4. Use wired internet connection
5. Close unnecessary applications

### For Slow Connections
1. Limit concurrent downloads to 1-2
2. Use lower quality settings
3. Enable "Skip Existing Files"
4. Schedule downloads for off-peak hours

### For Mobile/Metered Connections
1. Set maximum quality to 720p or lower
2. Use efficient formats (OPUS, 128kbps MP3)
3. Disable auto-download features
4. Monitor data usage

---

## Troubleshooting

### Common Issues

#### "Format not available"
- YouTube doesn't provide that format for this video
- Try a different format or quality

#### "Download failed"
- Check internet connection
- Verify video isn't private/deleted
- Try different format

#### "FFmpeg not found"
- Install FFmpeg (see FFmpeg Configuration)
- Set correct path in settings

#### "Access Denied"
- Run as Administrator (Windows)
- Check file permissions
- Disable antivirus temporarily

#### "Too many requests"
- YouTube rate limiting
- Wait 5-10 minutes
- Reduce concurrent downloads

---

## File Naming Templates

Available variables:
- `{title}` - Video title
- `{id}` - YouTube video ID
- `{author}` - Channel name
- `{upload_date}` - Upload date (YYYY-MM-DD)
- `{quality}` - Video quality
- `{container}` - File format

Example templates:
- `{title}.{container}` - Simple (default)
- `{author} - {title}.{container}` - With channel name
- `{upload_date} - {title}.{container}` - With date
- `{title} [{quality}].{container}` - With quality label

---

For more help, visit: https://github.com/kfirimcchaki/YoutubeDownloader/wiki
