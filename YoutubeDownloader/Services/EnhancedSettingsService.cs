using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json.Serialization;

namespace YoutubeDownloader.Services;

public class EnhancedSettingsService
{
    public string LastContainer { get; set; } = "mp4";
    public string LastAudioContainer { get; set; } = "mp3";
    public string PreferredAudioQuality { get; set; } = "320kbps";
    public string OrganizationMethod { get; set; } = "ByType";
    public bool AutoEmbedSubtitles { get; set; } = true;
    public bool AutoEmbedThumbnails { get; set; } = true;
    public bool SkipExistingFiles { get; set; } = true;
    public int MaxConcurrentDownloads { get; set; } = 3;
    public bool UseHardwareAcceleration { get; set; } = true;
    public string PreferredVideoQuality { get; set; } = "UpTo1080p";
    public Dictionary<string, string> FormatPreferences { get; set; } = new()
    {
        { "Audio", "mp3_320kbps" },
        { "Video", "mp4_1080p" }
    };
    
    [JsonIgnore]
    public string BaseDownloadPath { get; set; } = 
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", "YouTubeDownloads");

    public void Save()
    {
        // Implementation depends on existing settings service
        // This is a placeholder for the enhanced settings
    }

    public void Load()
    {
        // Implementation depends on existing settings service
        // This is a placeholder for the enhanced settings
    }
}
