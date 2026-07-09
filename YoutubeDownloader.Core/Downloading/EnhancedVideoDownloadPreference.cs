using System;
using System.Collections.Generic;
using System.Linq;
using YoutubeExplode.Videos.Streams;

namespace YoutubeDownloader.Core.Downloading;

public record EnhancedVideoDownloadPreference(
    Container PreferredContainer,
    EnhancedVideoQualityPreference PreferredVideoQuality,
    string? PreferredAudioQuality = null
)
{
    public EnhancedVideoDownloadOption? TryGetBestOption(IReadOnlyList<EnhancedVideoDownloadOption> options)
    {
        // Handle audio-only formats with quality preferences
        if (PreferredContainer.IsAudioOnly)
        {
            return PreferredVideoQuality switch
            {
                EnhancedVideoQualityPreference.AudioHighestQuality =>
                    options.FirstOrDefault(o => o.Container == PreferredContainer && 
                        (o.AudioQuality == "320kbps" || o.AudioQuality == "Lossless")),
                
                EnhancedVideoQualityPreference.AudioHighQuality =>
                    options.FirstOrDefault(o => o.Container == PreferredContainer && 
                        (o.AudioQuality == "256kbps" || o.AudioQuality == "High")),
                
                EnhancedVideoQualityPreference.AudioMediumQuality =>
                    options.FirstOrDefault(o => o.Container == PreferredContainer && 
                        o.AudioQuality == "128kbps"),
                
                EnhancedVideoQualityPreference.AudioLowQuality =>
                    options.LastOrDefault(o => o.Container == PreferredContainer),
                
                _ => options.FirstOrDefault(o => o.Container == PreferredContainer)
            };
        }

        var orderedOptions = options.OrderBy(o => o.VideoQuality).ToArray();

        var preferredOption = PreferredVideoQuality switch
        {
            EnhancedVideoQualityPreference.Highest => orderedOptions.LastOrDefault(o =>
                o.Container == PreferredContainer
            ),

            EnhancedVideoQualityPreference.UpTo8K => orderedOptions
                .Where(o => o.VideoQuality?.MaxHeight <= 4320)
                .LastOrDefault(o => o.Container == PreferredContainer),

            EnhancedVideoQualityPreference.UpTo4K => orderedOptions
                .Where(o => o.VideoQuality?.MaxHeight <= 2160)
                .LastOrDefault(o => o.Container == PreferredContainer),

            EnhancedVideoQualityPreference.UpTo1440p => orderedOptions
                .Where(o => o.VideoQuality?.MaxHeight <= 1440)
                .LastOrDefault(o => o.Container == PreferredContainer),

            EnhancedVideoQualityPreference.UpTo1080p => orderedOptions
                .Where(o => o.VideoQuality?.MaxHeight <= 1080)
                .LastOrDefault(o => o.Container == PreferredContainer),

            EnhancedVideoQualityPreference.UpTo720p => orderedOptions
                .Where(o => o.VideoQuality?.MaxHeight <= 720)
                .LastOrDefault(o => o.Container == PreferredContainer),

            EnhancedVideoQualityPreference.UpTo480p => orderedOptions
                .Where(o => o.VideoQuality?.MaxHeight <= 480)
                .LastOrDefault(o => o.Container == PreferredContainer),

            EnhancedVideoQualityPreference.UpTo360p => orderedOptions
                .Where(o => o.VideoQuality?.MaxHeight <= 360)
                .LastOrDefault(o => o.Container == PreferredContainer),

            EnhancedVideoQualityPreference.Lowest => orderedOptions.FirstOrDefault(o =>
                o.Container == PreferredContainer
            ),

            EnhancedVideoQualityPreference.SmallestFileSize => orderedOptions
                .Where(o => o.Container == PreferredContainer)
                .OrderBy(o => o.StreamInfos.Sum(s => s.Size?.TotalBytes ?? 0))
                .FirstOrDefault(),

            EnhancedVideoQualityPreference.BestQualitySmallestSize => orderedOptions
                .Where(o => o.Container == PreferredContainer)
                .OrderByDescending(o => o.VideoQuality)
                .ThenBy(o => o.StreamInfos.Sum(s => s.Size?.TotalBytes ?? 0))
                .FirstOrDefault(),

            _ => throw new InvalidOperationException(
                $"Unknown video quality preference '{PreferredVideoQuality}'."
            ),
        };

        return preferredOption
            ?? orderedOptions.FirstOrDefault(o => o.Container == PreferredContainer);
    }
}
