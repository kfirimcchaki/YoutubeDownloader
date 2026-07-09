using System;
using System.Collections.Generic;
using System.Linq;
using PowerKit.Extensions;
using YoutubeExplode.Videos.Streams;

namespace YoutubeDownloader.Core.Downloading;

public partial record EnhancedVideoDownloadOption(
    Container Container,
    bool IsAudioOnly,
    IReadOnlyList<IStreamInfo> StreamInfos,
    string DisplayName,
    string? AudioQuality = null
)
{
    public VideoQuality? VideoQuality { get; } =
        StreamInfos.OfType<IVideoStreamInfo>().MaxBy(s => s.VideoQuality)?.VideoQuality;

    public bool IsVideoUpscaled { get; } =
        StreamInfos.OfType<IVideoStreamInfo>().Any(s => s.IsVideoUpscaled);
}

public partial record EnhancedVideoDownloadOption
{
    internal static IReadOnlyList<EnhancedVideoDownloadOption> ResolveAll(
        StreamManifest manifest,
        bool includeLanguageSpecificAudioStreams = true
    )
    {
        IEnumerable<EnhancedVideoDownloadOption> GetVideoAndAudioOptions()
        {
            var videoStreamInfos = manifest
                .GetVideoStreams()
                .OrderByDescending(v => v.VideoQuality);

            foreach (var videoStreamInfo in videoStreamInfos)
            {
                // Muxed stream
                if (videoStreamInfo is MuxedStreamInfo)
                {
                    yield return new EnhancedVideoDownloadOption(
                        videoStreamInfo.Container,
                        false,
                        [videoStreamInfo],
                        $"{videoStreamInfo.Container.Name} (Muxed)",
                        null
                    );
                }
                // Separate audio + video stream
                else
                {
                    var audioStreamInfos = manifest
                        .GetAudioStreams()
                        .OrderByDescending(s => s.Container == videoStreamInfo.Container)
                        .ThenByDescending(s => s is AudioOnlyStreamInfo)
                        .ThenByDescending(s => s.Bitrate)
                        .ToArray();

                    // Prefer language-specific audio streams, if available and if allowed
                    var languageSpecificAudioStreamInfos = includeLanguageSpecificAudioStreams
                        ? audioStreamInfos
                            .Where(s => s.AudioLanguage is not null)
                            .DistinctBy(s => s.AudioLanguage)
                            .OrderByDescending(s => s.IsAudioLanguageDefault)
                            .ToArray()
                        : [];

                    // If there are language-specific streams, include them all
                    if (languageSpecificAudioStreamInfos.Any())
                    {
                        yield return new EnhancedVideoDownloadOption(
                            videoStreamInfo.Container,
                            false,
                            [videoStreamInfo, .. languageSpecificAudioStreamInfos],
                            $"{videoStreamInfo.Container.Name} (Multi-Audio)",
                            null
                        );
                    }
                    // If there are no language-specific streams, download the single best quality audio stream
                    else
                    {
                        var audioStreamInfo = audioStreamInfos
                            .OrderByDescending(s => s.IsAudioLanguageDefault ?? true)
                            .FirstOrDefault();

                        if (audioStreamInfo is not null)
                        {
                            yield return new EnhancedVideoDownloadOption(
                                videoStreamInfo.Container,
                                false,
                                [videoStreamInfo, audioStreamInfo],
                                $"{videoStreamInfo.Container.Name} (Video+Audio)",
                                null
                            );
                        }
                    }
                }
            }
        }

        IEnumerable<EnhancedVideoDownloadOption> GetAudioOnlyOptions()
        {
            var audioStreamInfo = manifest
                .GetAudioStreams()
                .OrderByDescending(s => s.IsAudioLanguageDefault ?? true)
                .ThenByDescending(s => s is AudioOnlyStreamInfo)
                .ThenByDescending(s => s.Bitrate)
                .FirstOrDefault();

            if (audioStreamInfo is not null)
            {
                // High-quality audio formats
                yield return new EnhancedVideoDownloadOption(
                    Container.Mp3,
                    true,
                    [audioStreamInfo],
                    "MP3 (320kbps High Quality)",
                    "320kbps"
                );

                yield return new EnhancedVideoDownloadOption(
                    Container.Mp3,
                    true,
                    [audioStreamInfo],
                    "MP3 (256kbps Medium Quality)",
                    "256kbps"
                );

                yield return new EnhancedVideoDownloadOption(
                    Container.Mp3,
                    true,
                    [audioStreamInfo],
                    "MP3 (128kbps Standard)",
                    "128kbps"
                );

                // Lossless and high-quality formats
                yield return new EnhancedVideoDownloadOption(
                    new Container("flac"),
                    true,
                    [audioStreamInfo],
                    "FLAC (Lossless)",
                    "Lossless"
                );

                yield return new EnhancedVideoDownloadOption(
                    new Container("wav"),
                    true,
                    [audioStreamInfo],
                    "WAV (Lossless PCM)",
                    "Lossless"
                );

                // Modern efficient formats
                yield return new EnhancedVideoDownloadOption(
                    new Container("opus"),
                    true,
                    [audioStreamInfo],
                    "OPUS (Efficient)",
                    "High"
                );

                yield return new EnhancedVideoDownloadOption(
                    Container.Mp4,
                    true,
                    [audioStreamInfo],
                    "M4A (AAC)",
                    "High"
                );

                yield return new EnhancedVideoDownloadOption(
                    new Container("ogg"),
                    true,
                    [audioStreamInfo],
                    "OGG Vorbis",
                    "High"
                );

                // Additional formats
                yield return new EnhancedVideoDownloadOption(
                    new Container("aac"),
                    true,
                    [audioStreamInfo],
                    "AAC (Raw)",
                    "High"
                );

                yield return new EnhancedVideoDownloadOption(
                    new Container("aiff"),
                    true,
                    [audioStreamInfo],
                    "AIFF (Lossless)",
                    "Lossless"
                );

                // WebM (original)
                yield return new EnhancedVideoDownloadOption(
                    Container.WebM,
                    true,
                    [audioStreamInfo],
                    "WebM (Original)",
                    audioStreamInfo.Bitrate.ToString()
                );
            }
        }

        // Deduplicate download options
        var comparer = EqualityComparer<EnhancedVideoDownloadOption>.Create(
            (x, y) =>
                x?.VideoQuality == y?.VideoQuality
                && x?.IsVideoUpscaled == y?.IsVideoUpscaled
                && x?.Container == y?.Container
                && x?.DisplayName == y?.DisplayName,
            x => HashCode.Combine(x.VideoQuality, x.IsVideoUpscaled, x.Container, x.DisplayName)
        );

        var options = new HashSet<EnhancedVideoDownloadOption>(comparer);

        options.AddRange(GetVideoAndAudioOptions());
        options.AddRange(GetAudioOnlyOptions());

        return options.ToArray();
    }
}
