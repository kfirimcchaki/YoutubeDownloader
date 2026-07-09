namespace YoutubeDownloader.Core.Downloading;

public enum EnhancedVideoQualityPreference
{
    // Existing options
    Highest,
    UpTo8K,
    UpTo4K,
    UpTo1440p,
    UpTo1080p,
    UpTo720p,
    UpTo480p,
    UpTo360p,
    Lowest,
    
    // Audio-specific preferences
    AudioHighestQuality,
    AudioHighQuality,
    AudioMediumQuality,
    AudioLowQuality,
    
    // Special options
    SmallestFileSize,
    BestQualitySmallestSize
}
