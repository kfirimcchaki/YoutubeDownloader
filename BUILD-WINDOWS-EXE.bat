@echo off
chcp 65001 > nul
REM ===================================================
REM   YouTube Downloader - One-Click Windows Builder
REM   Double-click this file to build the Windows EXE
REM ===================================================

echo.
echo ===================================================
echo   YouTube Downloader - Windows 64-bit Builder
echo   Enhanced Version 2.0
echo ===================================================
echo.

REM Check if running as administrator
net session >nul 2>&1
if %errorLevel% == 0 (
    echo [✓] Running as Administrator
) else (
    echo [!] Not running as Administrator
    echo     Some features may not work properly
    echo     Right-click and select "Run as Administrator" for best results
    echo.
    pause
)

REM Check if .NET SDK is installed
echo Checking .NET SDK...
dotnet --version >nul 2>&1
if %errorLevel% neq 0 (
    echo.
    echo [X] .NET SDK not found!
    echo.
    echo Please install .NET 8.0 SDK or later from:
    echo https://dotnet.microsoft.com/download/dotnet/8.0
    echo.
    echo Press any key to open download page...
    pause >nul
    start https://dotnet.microsoft.com/download/dotnet/8.0
    exit /b 1
)
echo [✓] .NET SDK found
echo.

REM Set build variables
set CONFIG=Release
set RUNTIME=win-x64
set OUTPUT=.\YoutubeDownloader-Windows

REM Create output directory
if not exist "%OUTPUT%" (
    mkdir "%OUTPUT%"
)

echo ===================================================
echo   Starting Build Process...
echo ===================================================
echo.
echo Build Configuration:
echo   - Configuration: %CONFIG%
echo   - Runtime: %RUNTIME%
echo   - Output: %OUTPUT%
echo   - Self-contained: Yes (no .NET install required)
echo.
echo This may take 5-10 minutes depending on your system...
echo.
pause

REM Step 1: Clean
echo [1/4] Cleaning previous builds...
if exist "%OUTPUT%" (
    rmdir /s /q "%OUTPUT%"
)
dotnet clean >nul 2>&1
echo [✓] Clean complete
echo.

REM Step 2: Restore
echo [2/4] Restoring NuGet packages...
dotnet restore
if %errorLevel% neq 0 (
    echo [X] Restore failed!
    echo Please check your internet connection and try again.
    pause
    exit /b 1
)
echo [✓] Restore complete
echo.

REM Step 3: Build
echo [3/4] Building application (this takes the longest)...
echo Please wait...
dotnet publish YoutubeDownloader/YoutubeDownloader.csproj ^
    -c %CONFIG% ^
    -r %RUNTIME% ^
    -o "%OUTPUT%" ^
    --self-contained true ^
    -p:PublishSingleFile=false ^
    -p:PublishReadyToRun=true

if %errorLevel% neq 0 (
    echo [X] Build failed!
    echo.
    echo Possible causes:
    echo   1. Insufficient disk space
    echo   2. Antivirus blocking the build
    echo   3. Corrupted NuGet packages
    echo.
    echo Try:
    echo   1. Free up disk space (need ~2GB)
    echo   2. Temporarily disable antivirus
    echo   3. Delete "bin" and "obj" folders and retry
    echo.
    pause
    exit /b 1
)
echo [✓] Build complete
echo.

REM Step 4: Create launcher
echo [4/4] Creating launcher and documentation...

REM Create launcher batch file
echo @echo off > "%OUTPUT%\Run Youtube Downloader.bat"
echo chcp 65001 ^> nul >> "%OUTPUT%\Run Youtube Downloader.bat"
echo echo Starting YouTube Downloader... >> "%OUTPUT%\Run Youtube Downloader.bat"
echo start "" "%%~dp0YoutubeDownloader.exe" %%* >> "%OUTPUT%\Run Youtube Downloader.bat"

REM Create README
(
echo YouTube Downloader - Enhanced Edition v2.0
echo ==========================================
echo.
echo INSTALLATION:
echo   1. This folder contains everything you need
echo   2. Double-click "YoutubeDownloader.exe" to start
echo   3. Or use "Run Youtube Downloader.bat" for convenience
echo.
echo REQUIREMENTS:
echo   - Windows 10 or 11 (64-bit^)
echo   - No additional software needed (self-contained^)
echo.
echo FEATURES:
echo   ✓ Downloads from YouTube (videos, playlists, channels^)
echo   ✓ Multiple formats: MP3, FLAC, WAV, M4A, OPUS, MP4, etc.
echo   ✓ Quality options: 8K, 4K, 1080p, 720p, and more
echo   ✓ Batch downloads with queue management
echo   ✓ Automatic file organization
echo   ✓ Subtitle and thumbnail embedding
echo.
echo USAGE:
echo   1. Open YoutubeDownloader.exe
echo   2. Paste a YouTube URL (video, playlist, or channel^)
echo   3. Select format and quality
echo   4. Click Download
echo.
echo TROUBLESHOOTING:
echo   - If download fails, check your internet connection
echo   - Run as Administrator if you get permission errors
echo   - Add to antivirus exceptions if blocked
echo   - Ensure you have at least 1GB free disk space
echo.
echo FOR MORE HELP:
echo   Visit: https://github.com/kfirimcchaki/YoutubeDownloader
echo.
echo Build Date: %date% %time%
echo.
) > "%OUTPUT%\README.txt"

echo [✓] Launcher and documentation created
echo.

REM Summary
echo ===================================================
echo   BUILD COMPLETE!
echo ===================================================
echo.
echo Your Windows executable is ready!
echo.
echo Location: %CD%\%OUTPUT%
echo.
echo Files created:
dir "%OUTPUT%" /b | findstr /v "^\."
echo.
echo To use:
echo   1. Open the folder: %OUTPUT%
echo   2. Double-click: YoutubeDownloader.exe
echo   3. Start downloading!
echo.
echo To share with others:
echo   1. Zip the entire "%OUTPUT%" folder
echo   2. Send the ZIP file
echo   3. They extract and run YoutubeDownloader.exe
echo.
echo Press any key to open the output folder...
pause >nul
start "" "%OUTPUT%"
