using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Gress;
using YoutubeDownloader.Core.Utils;
using YoutubeExplode;
using YoutubeExplode.Converter;
using YoutubeExplode.Videos;
using YoutubeExplode.Videos.ClosedCaptions;

namespace YoutubeDownloader.Core.Downloading;

public class EnhancedVideoDownloader(IReadOnlyList<Cookie>? initialCookies = null) : IDisposable
{
    private readonly YoutubeClient _youtube = new(Http.Client, initialCookies ?? []);

    public async Task<IReadOnlyList<EnhancedVideoDownloadOption>> GetDownloadOptionsAsync(
        VideoId videoId,
        bool includeLanguageSpecificAudioStreams = true,
        CancellationToken cancellationToken = default
    )
    {
        var manifest = await _youtube.Videos.Streams.GetManifestAsync(videoId, cancellationToken);
        return EnhancedVideoDownloadOption.ResolveAll(manifest, includeLanguageSpecificAudioStreams);
    }

    public async Task DownloadVideoAsync(
        string filePath,
        IVideo video,
        EnhancedVideoDownloadOption downloadOption,
        bool includeSubtitles = true,
        string? ffmpegPath = null,
        IProgress<Percentage>? progress = null,
        CancellationToken cancellationToken = default
    )
    {
        // Include subtitles in the output container
        var trackInfos = new List<ClosedCaptionTrackInfo>();
        if (includeSubtitles && !downloadOption.IsAudioOnly)
        {
            var manifest = await _youtube.Videos.ClosedCaptions.GetManifestAsync(
                video.Id,
                cancellationToken
            );

            trackInfos.AddRange(manifest.Tracks);
        }

        var dirPath = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(dirPath))
            Directory.CreateDirectory(dirPath);

        // Build conversion request with enhanced options
        var conversionRequestBuilder = new ConversionRequestBuilder(filePath)
            .SetFFmpegPath(ffmpegPath ?? FFmpeg.TryGetCliFilePath() ?? "ffmpeg")
            .SetContainer(downloadOption.Container);

        // Apply audio quality settings if specified
        if (!string.IsNullOrWhiteSpace(downloadOption.AudioQuality))
        {
            conversionRequestBuilder = ApplyAudioQuality(conversionRequestBuilder, downloadOption.AudioQuality);
        }

        // Set appropriate preset based on format
        var preset = DetermineOptimalPreset(downloadOption);
        conversionRequestBuilder = conversionRequestBuilder.SetPreset(preset);

        await _youtube.Videos.DownloadAsync(
            downloadOption.StreamInfos,
            trackInfos,
            conversionRequestBuilder.Build(),
            progress?.ToDoubleBased(),
            cancellationToken
        );
    }

    private static ConversionRequestBuilder ApplyAudioQuality(
        ConversionRequestBuilder builder,
        string audioQuality
    )
    {
        return audioQuality.ToLower() switch
        {
            "320kbps" => builder.SetAudioBitrate(320),
            "256kbps" => builder.SetAudioBitrate(256),
            "128kbps" => builder.SetAudioBitrate(128),
            "high" => builder.SetAudioBitrate(192),
            "lossless" => builder,
            _ => builder
        };
    }

    private static ConversionPreset DetermineOptimalPreset(EnhancedVideoDownloadOption downloadOption)
    {
        // Use appropriate presets for different use cases
        if (downloadOption.IsAudioOnly)
        {
            // For audio, prioritize quality over speed
            return ConversionPreset.Medium;
        }

        // For video, balance quality and file size
        return ConversionPreset.Medium;
    }

    public void Dispose() => _youtube.Dispose();
}
