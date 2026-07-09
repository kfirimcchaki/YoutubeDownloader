# Enhanced YouTube Downloader

A feature-rich, cross-platform YouTube video and audio downloader with support for multiple formats and quality options.

## 🎯 Key Enhancements

### 📱 Additional Audio Formats
- **MP3**: 320kbps (High Quality), 256kbps (Medium), 128kbps (Standard)
- **Lossless**: FLAC, WAV, AIFF
- **Efficient**: OPUS, OGG Vorbis
- **Apple**: M4A (AAC)
- **Raw**: AAC
- **Original**: WebM

### 🎥 Extended Video Quality Options
- **8K** (4320p) - Highest quality
- **4K** (2160p) - Ultra HD
- **1440p** - Quad HD
- **1080p** - Full HD
- **720p** - HD
- **480p** - SD
- **360p** - Low quality
- **Smart Options**: Best Quality/Smallest Size, Smallest File Size

### 📁 Improved Organization
- **By Type**: Separate Audio/Video folders
- **By Channel**: Organize by YouTube channel name
- **By Date**: Group by upload date (YYYY-MM-DD)
- **By Year**: Group by year
- **Flat**: All files in one directory
- **Smart Duplicate Handling**: Automatically rename duplicates

### ⚡ Advanced Features
- **Batch Downloads**: Queue multiple downloads with concurrent processing
- **Hardware Acceleration**: Optional GPU acceleration for faster encoding
- **Smart Skip**: Skip existing files to save time
- **Auto-Embed**: Automatically embed subtitles and thumbnails
- **Progress Tracking**: Real-time progress for all downloads
- **Error Recovery**: Robust error handling and retry logic

## 🚀 Building for Windows 64-bit

### Prerequisites
- .NET 8.0 SDK or later
- Windows 10/11 64-bit
- FFmpeg (included in release)

### Build Instructions

#### Option 1: Using the provided build script (Recommended)
```powershell
# Run as Administrator
.\build-windows.ps1
```

#### Option 2: Manual build
```bash
# Restore dependencies
dotnet restore

# Build the application
dotnet publish YoutubeDownloader/YoutubeDownloader.csproj -c Release -r win-x64 --self-contained true -o ./publish/win-x64
```

#### Option 3: Using Visual Studio
1. Open `YoutubeDownloader.slnx`
2. Set configuration to `Release`
3. Set platform to `x64`
4. Build > Publish Selection
5. Choose `FolderProfile` targeting `win-x64`

## 📦 Distribution Package Contents

The Windows 64-bit package includes:
- `YoutubeDownloader.exe` - Main executable
- `ffmpeg.exe` - Video/audio converter
- `*.dll` - Required .NET assemblies
- `wwwroot/` - Web assets (if applicable)
- `README.txt` - Quick start guide

## 🎨 Usage Examples

### Command Line (Future Enhancement)
```bash
# Download best quality MP3
YoutubeDownloader.exe --url "https://youtube.com/watch?v=..." --format mp3 --quality 320

# Download 1080p MP4 with subtitles
YoutubeDownloader.exe --url "https://youtube.com/watch?v=..." --format mp4 --quality 1080p --subtitles

# Batch download from playlist
YoutubeDownloader.exe --playlist "https://youtube.com/playlist?list=..." --format mp3 --quality 320
```

### GUI Features
1. **Paste URL**: Automatically detects video, playlist, or channel
2. **Format Selection**: Choose from all supported formats
3. **Quality Presets**: Quick select buttons for common quality settings
4. **Organization**: Choose how to organize downloaded files
5. **Queue Management**: Add multiple downloads and monitor progress
6. **Settings**: Configure defaults and behavior

## 🔧 Configuration

### Settings Location
- Windows: `%APPDATA%\YoutubeDownloader\`
- Settings are automatically saved and restored

### Key Settings
- **Download Path**: Where files are saved
- **Organization Method**: How files are organized
- **Preferred Format**: Default audio/video format
- **Quality Preference**: Default quality selection
- **Concurrent Downloads**: Number of simultaneous downloads
- **Hardware Acceleration**: Use GPU for encoding (if available)

## 🐛 Troubleshooting

### Common Issues

1. **"FFmpeg not found"**
   - Download FFmpeg and place in the same directory as the executable
   - Or set the path in Settings

2. **"Access Denied"**
   - Run as Administrator
   - Check antivirus isn't blocking the application

3. **"Download failed"**
   - Check internet connection
   - Verify the URL is correct
   - Try a different format/quality

4. **Slow downloads**
   - Reduce concurrent downloads
   - Check hardware acceleration settings
   - Try a lower quality setting

## 📝 Release Notes

### Version 2.0.0 (Enhanced)
- ✅ Added 10+ new audio formats
- ✅ Added 8K and 4K video support
- ✅ Improved file organization
- ✅ Added batch download queue
- ✅ Enhanced progress tracking
- ✅ Better error handling
- ✅ Windows 64-bit optimized build

### Previous Version Features
- YouTube video/playlist/channel download
- Search by keywords
- Subtitle embedding
- Media tag injection
- Multiple theme support

## 📄 License

This project is licensed under the MIT License - see the [LICENSE.txt](License.txt) file for details.

## 🙏 Acknowledgments

- **YoutubeExplode** - YouTube API interaction
- **Avalonia** - Cross-platform UI framework
- **FFmpeg** - Media processing
- **Community Contributors** - Bug reports and feature requests

## 📧 Support

For issues, feature requests, or questions:
1. Check the [Issues](https://github.com/kfirimcchaki/YoutubeDownloader/issues) page
2. Review the [Wiki](https://github.com/kfirimcchaki/YoutubeDownloader/wiki)
3. Join our [Discord Community](https://discord.gg/2SUWKFnHSm)

---

**Note**: This enhanced version maintains all original features while adding significant improvements to format support, organization, and user experience.
