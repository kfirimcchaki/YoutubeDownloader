@echo off
chcp 65001 > nul
REM YouTube Downloader - Windows 64-bit Build Script (Batch Version)
REM Run this script as Administrator

echo ==================================================
echo   YouTube Downloader - Windows 64-bit Builder
echo ==================================================
echo.

REM Check if .NET SDK is installed
echo Checking .NET SDK installation...
dotnet --version > nul 2>&1
if %errorlevel% neq 0 (
    echo [X] .NET SDK not found. Please install .NET 8.0 SDK or later.
    echo Download from: https://dotnet.microsoft.com/download
    pause
    exit /b 1
)
echo [✓] .NET SDK found
echo.

REM Set variables
set CONFIGURATION=Release
set RUNTIME=win-x64
set OUTPUT_DIR=.\publish\win-x64
set SELF_CONTAINED=true

REM Clean previous builds
echo Cleaning previous builds...
if exist "%OUTPUT_DIR%" (
    rmdir /s /q "%OUTPUT_DIR%"
    echo [✓] Cleaned output directory
)
echo.

REM Restore dependencies
echo Restoring NuGet packages...
dotnet restore
if %errorlevel% neq 0 (
    echo [X] Failed to restore packages
    pause
    exit /b 1
)
echo [✓] Packages restored
echo.

REM Build the application
echo Building application...
echo   Configuration: %CONFIGURATION%
echo   Runtime: %RUNTIME%
echo   Self-contained: %SELF_CONTAINED%
echo.

dotnet publish YoutubeDownloader/YoutubeDownloader.csproj -c %CONFIGURATION% -r %RUNTIME% -o "%OUTPUT_DIR%" --self-contained %SELF_CONTAINED%
if %errorlevel% neq 0 (
    echo [X] Build failed
    pause
    exit /b 1
)
echo [✓] Build completed successfully
echo.

REM Create launcher
echo Creating launcher...
echo @echo off > "%OUTPUT_DIR%\Launch YouTube Downloader.bat"
echo chcp 65001 ^> nul >> "%OUTPUT_DIR%\Launch YouTube Downloader.bat"
echo echo Starting YouTube Downloader... >> "%OUTPUT_DIR%\Launch YouTube Downloader.bat"
echo "%OUTPUT_DIR%\YoutubeDownloader.exe" %%* >> "%OUTPUT_DIR%\Launch YouTube Downloader.bat"
echo [✓] Launcher created
echo.

REM Summary
echo ==================================================
echo   BUILD COMPLETE!
echo ==================================================
echo.
echo Output directory: %OUTPUT_DIR%
echo.
echo To run the application:
echo   %OUTPUT_DIR%\YoutubeDownloader.exe
echo.
echo To distribute:
echo   1. Zip the contents of %OUTPUT_DIR%
echo   2. Share the zip file
echo   3. Users extract and run YoutubeDownloader.exe
echo.
pause
