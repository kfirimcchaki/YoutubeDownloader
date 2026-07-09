#!/bin/bash

# YouTube Downloader - Cross-Platform Build Script for Windows
# This script builds the Windows 64-bit version from Linux or macOS

set -e

echo "=================================================="
echo "  YouTube Downloader - Windows 64-bit Builder"
echo "=================================================="
echo ""

# Colors
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
CYAN='\033[0;36m'
NC='\033[0m' # No Color

# Configuration
CONFIGURATION="Release"
RUNTIME="win-x64"
OUTPUT_DIR="./publish/win-x64"
SELF_CONTAINED="true"

# Check if .NET SDK is installed
echo -e "${YELLOW}Checking .NET SDK installation...${NC}"
if ! command -v dotnet &> /dev/null; then
    echo -e "${RED}✗ .NET SDK not found. Please install .NET 8.0 SDK or later.${NC}"
    echo "Download from: https://dotnet.microsoft.com/download"
    exit 1
fi
DOTNET_VERSION=$(dotnet --version)
echo -e "${GREEN}✓ .NET SDK found: $DOTNET_VERSION${NC}"
echo ""

# Clean previous builds
echo -e "${YELLOW}Cleaning previous builds...${NC}"
if [ -d "$OUTPUT_DIR" ]; then
    rm -rf "$OUTPUT_DIR"
    echo -e "${GREEN}✓ Cleaned output directory${NC}"
fi
echo ""

# Restore dependencies
echo -e "${YELLOW}Restoring NuGet packages...${NC}"
dotnet restore
if [ $? -ne 0 ]; then
    echo -e "${RED}✗ Failed to restore packages${NC}"
    exit 1
fi
echo -e "${GREEN}✓ Packages restored${NC}"
echo ""

# Build the application
echo -e "${YELLOW}Building application...${NC}"
echo "  Configuration: $CONFIGURATION"
echo "  Runtime: $RUNTIME"
echo "  Self-contained: $SELF_CONTAINED"
echo ""

dotnet publish YoutubeDownloader/YoutubeDownloader.csproj \
    -c "$CONFIGURATION" \
    -r "$RUNTIME" \
    -o "$OUTPUT_DIR" \
    --self-contained "$SELF_CONTAINED"

if [ $? -ne 0 ]; then
    echo -e "${RED}✗ Build failed${NC}"
    exit 1
fi
echo -e "${GREEN}✓ Build completed successfully${NC}"
echo ""

# Create launcher script for Windows
echo -e "${YELLOW}Creating Windows launcher...${NC}"
cat > "$OUTPUT_DIR/Launch YouTube Downloader.bat" << 'EOF'
@echo off
chcp 65001 > nul
echo Starting YouTube Downloader...
"%~dp0YoutubeDownloader.exe" %*
EOF
echo -e "${GREEN}✓ Launcher created${NC}"
echo ""

# Create README
echo -e "${YELLOW}Creating distribution README...${NC}"
cat > "$OUTPUT_DIR/README.txt" << 'EOF'
YouTube Downloader - Windows 64-bit
=====================================

INSTALLATION:
1. Extract all files to a folder of your choice
2. Run "YoutubeDownloader.exe" or use the "Launch YouTube Downloader.bat"

REQUIREMENTS:
- Windows 10/11 64-bit
- (Optional) FFmpeg for advanced format conversion

USAGE:
1. Paste YouTube URL (video, playlist, or channel)
2. Select desired format and quality
3. Click Download

FEATURES:
- Supports MP3, FLAC, WAV, M4A, OPUS, and more
- Video qualities up to 8K
- Batch downloads
- Automatic organization
- Subtitle embedding

TROUBLESHOOTING:
- If download fails, check your internet connection
- Run as Administrator if you get permission errors
- Ensure FFmpeg.exe is in the same directory for best results

For more help, visit:
https://github.com/kfirimcchaki/YoutubeDownloader
EOF
echo -e "${GREEN}✓ README created${NC}"
echo ""

# Summary
echo -e "${CYAN}==================================================${NC}"
echo -e "${GREEN}  BUILD COMPLETE!${NC}"
echo -e "${CYAN}==================================================${NC}"
echo ""
echo -e "Output directory: ${YELLOW}$OUTPUT_DIR${NC}"
echo ""

# List created files
echo -e "${YELLOW}Files created:${NC}"
ls -lh "$OUTPUT_DIR" | tail -n +2 | head -20
echo ""

echo -e "${YELLOW}To distribute:${NC}"
echo "  1. Zip the contents of: $OUTPUT_DIR"
echo "  2. Share the zip file with users"
echo "  3. Users extract and run YoutubeDownloader.exe"
echo ""

# Create distribution zip if zip is available
if command -v zip &> /dev/null; then
    echo -e "${YELLOW}Creating distribution ZIP...${NC}"
    ZIP_NAME="YoutubeDownloader-Windows-x64-$(date +%Y%m%d).zip"
    cd "$OUTPUT_DIR" && zip -r "../$ZIP_NAME" ./* && cd - > /dev/null
    echo -e "${GREEN}✓ Distribution ZIP created: $ZIP_NAME${NC}"
    echo ""
fi

echo "Build script completed successfully!"
echo ""
read -p "Press Enter to continue..."
