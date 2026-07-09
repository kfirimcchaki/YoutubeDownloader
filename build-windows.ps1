# YouTube Downloader - Windows 64-bit Build Script
# Run this script in PowerShell as Administrator

param(
    [string]$Configuration = "Release",
    [string]$Runtime = "win-x64",
    [string]$OutputDir = "./publish/win-x64",
    [bool]$SelfContained = $true,
    [bool]$SingleFile = $false,
    [bool]$ReadyToRun = $true
)

Write-Host "==================================================" -ForegroundColor Cyan
Write-Host "  YouTube Downloader - Windows 64-bit Builder" -ForegroundColor Cyan
Write-Host "==================================================" -ForegroundColor Cyan
Write-Host ""

# Check if .NET SDK is installed
Write-Host "Checking .NET SDK installation..." -ForegroundColor Yellow
try {
    $dotnetVersion = dotnet --version
    Write-Host "✓ .NET SDK found: $dotnetVersion" -ForegroundColor Green
} catch {
    Write-Host "✗ .NET SDK not found. Please install .NET 8.0 SDK or later." -ForegroundColor Red
    Write-Host "Download from: https://dotnet.microsoft.com/download" -ForegroundColor Yellow
    exit 1
}

# Clean previous builds
Write-Host ""
Write-Host "Cleaning previous builds..." -ForegroundColor Yellow
if (Test-Path $OutputDir) {
    Remove-Item -Path $OutputDir -Recurse -Force
    Write-Host "✓ Cleaned output directory" -ForegroundColor Green
}

# Restore dependencies
Write-Host ""
Write-Host "Restoring NuGet packages..." -ForegroundColor Yellow
dotnet restore
if ($LASTEXITCODE -ne 0) {
    Write-Host "✗ Failed to restore packages" -ForegroundColor Red
    exit 1
}
Write-Host "✓ Packages restored" -ForegroundColor Green

# Build the application
Write-Host ""
Write-Host "Building application..." -ForegroundColor Yellow
Write-Host "  Configuration: $Configuration" -ForegroundColor Gray
Write-Host "  Runtime: $Runtime" -ForegroundColor Gray
Write-Host "  Self-contained: $SelfContained" -ForegroundColor Gray
Write-Host "  Single file: $SingleFile" -ForegroundColor Gray
Write-Host "  ReadyToRun: $ReadyToRun" -ForegroundColor Gray

$publishArgs = @(
    "publish",
    "YoutubeDownloader/YoutubeDownloader.csproj",
    "-c", $Configuration,
    "-r", $Runtime,
    "-o", $OutputDir,
    "--self-contained", $SelfContained.ToString().ToLower(),
    "-p:PublishSingleFile=$SingleFile",
    "-p:PublishReadyToRun=$ReadyToRun"
)

dotnet @publishArgs
if ($LASTEXITCODE -ne 0) {
    Write-Host "✗ Build failed" -ForegroundColor Red
    exit 1
}
Write-Host "✓ Build completed successfully" -ForegroundColor Green

# Download FFmpeg for Windows
Write-Host ""
Write-Host "Downloading FFmpeg..." -ForegroundColor Yellow
$ffmpegUrl = "https://github.com/BtbN/FFmpeg-Builds/releases/download/latest/ffmpeg-master-latest-win64-gpl.zip"
$ffmpegZip = "$OutputDir\ffmpeg.zip"
$ffmpegExe = "$OutputDir\ffmpeg.exe"

if (-not (Test-Path $ffmpegExe)) {
    try {
        Invoke-WebRequest -Uri $ffmpegUrl -OutFile $ffmpegZip -ErrorAction Stop
        Write-Host "✓ FFmpeg downloaded" -ForegroundColor Green
        
        # Extract FFmpeg
        Write-Host "Extracting FFmpeg..." -ForegroundColor Yellow
        Expand-Archive -Path $ffmpegZip -DestinationPath "$OutputDir\ffmpeg-temp" -Force
        
        # Find and copy ffmpeg.exe
        $ffmpegBinary = Get-ChildItem -Path "$OutputDir\ffmpeg-temp" -Filter "ffmpeg.exe" -Recurse | Select-First 1
        if ($ffmpegBinary) {
            Copy-Item -Path $ffmpegBinary.FullName -Destination $ffmpegExe -Force
            Write-Host "✓ FFmpeg extracted" -ForegroundColor Green
        }
        
        # Cleanup
        Remove-Item -Path $ffmpegZip -Force
        Remove-Item -Path "$OutputDir\ffmpeg-temp" -Recurse -Force
        
    } catch {
        Write-Host "⚠ Could not download FFmpeg automatically" -ForegroundColor Yellow
        Write-Host "  Please download manually from: https://ffmpeg.org/download.html" -ForegroundColor Gray
        Write-Host "  and place ffmpeg.exe in: $OutputDir" -ForegroundColor Gray
    }
} else {
    Write-Host "✓ FFmpeg already present" -ForegroundColor Green
}

# Create launcher script
Write-Host ""
Write-Host "Creating launcher..." -ForegroundColor Yellow
$launcherContent = @"
@echo off
chcp 65001 > nul
echo Starting YouTube Downloader...
"$OutputDir\YoutubeDownloader.exe" %*
"@
Set-Content -Path "$OutputDir\Launch YouTube Downloader.bat" -Value $launcherContent
Write-Host "✓ Launcher created" -ForegroundColor Green

# Create README
Write-Host ""
Write-Host "Creating distribution README..." -ForegroundColor Yellow
$readmeContent = @"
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

Build Date: $(Get-Date -Format "yyyy-MM-dd HH:mm:ss")
"@
Set-Content -Path "$OutputDir\README.txt" -Value $readmeContent
Write-Host "✓ README created" -ForegroundColor Green

# Summary
Write-Host ""
Write-Host "==================================================" -ForegroundColor Cyan
Write-Host "  BUILD COMPLETE!" -ForegroundColor Green
Write-Host "==================================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Output directory: $OutputDir" -ForegroundColor White
Write-Host ""
Write-Host "Files created:" -ForegroundColor Yellow
Get-ChildItem -Path $OutputDir -File | ForEach-Object {
    Write-Host "  - $($_.Name) ($('{0:N2}' -f ($_.Length / 1MB)) MB)" -ForegroundColor Gray
}
Write-Host ""
Write-Host "To distribute:" -ForegroundColor Yellow
Write-Host "  1. Zip the contents of: $OutputDir" -ForegroundColor Gray
Write-Host "  2. Share the zip file with users" -ForegroundColor Gray
Write-Host "  3. Users extract and run YoutubeDownloader.exe" -ForegroundColor Gray
Write-Host ""
Write-Host "Press any key to exit..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
