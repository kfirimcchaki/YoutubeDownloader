using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Gress;

namespace YoutubeDownloader.Core.Downloading;

public class DownloadManager
{
    private readonly EnhancedVideoDownloader _downloader;
    private readonly DownloadOrganizationService _organizationService;
    private readonly Queue<DownloadTask> _downloadQueue;
    private readonly int _maxConcurrentDownloads;
    private bool _isProcessing;

    public event EventHandler<DownloadProgressEventArgs>? ProgressChanged;
    public event EventHandler<DownloadCompletedEventArgs>? DownloadCompleted;
    public event EventHandler<DownloadFailedEventArgs>? DownloadFailed;

    public DownloadManager(
        DownloadOrganizationService organizationService,
        int maxConcurrentDownloads = 3
    )
    {
        _downloader = new EnhancedVideoDownloader();
        _organizationService = organizationService;
        _downloadQueue = new Queue<DownloadTask>();
        _maxConcurrentDownloads = maxConcurrentDownloads;
    }

    public void QueueDownload(DownloadTask task)
    {
        _downloadQueue.Enqueue(task);
        if (!_isProcessing)
            StartProcessing();
    }

    public void QueueDownloads(IEnumerable<DownloadTask> tasks)
    {
        foreach (var task in tasks)
            _downloadQueue.Enqueue(task);
        
        if (!_isProcessing)
            StartProcessing();
    }

    private async void StartProcessing()
    {
        _isProcessing = true;
        var activeDownloads = new List<Task>();

        while (_downloadQueue.Count > 0 || activeDownloads.Any())
        {
            // Start new downloads if we have capacity
            while (activeDownloads.Count < _maxConcurrentDownloads && _downloadQueue.Count > 0)
            {
                var task = _downloadQueue.Dequeue();
                var downloadTask = ProcessDownloadAsync(task);
                activeDownloads.Add(downloadTask);
            }

            // Wait for at least one download to complete
            var completedTask = await Task.WhenAny(activeDownloads);
            activeDownloads.Remove(completedTask);

            try
            {
                await completedTask;
            }
            catch
            {
                // Error already handled in ProcessDownloadAsync
            }
        }

        _isProcessing = false;
    }

    private async Task ProcessDownloadAsync(DownloadTask task)
    {
        try
        {
            // Organize the download path
            var organizedPath = _organizationService.GetOrganizedPath(
                task.Video.Title,
                task.DownloadOption.Container.Name,
                task.Video.Author?.Title,
                task.Video.UploadDate?.DateTimeOffset
            );

            // Create directory if it doesn't exist
            var directory = Path.GetDirectoryName(organizedPath);
            if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            // Set up progress reporting
            var progress = new Progress<Percentage>(p =>
            {
                ProgressChanged?.Invoke(this, new DownloadProgressEventArgs(task, p));
            });

            // Perform the download
            await _downloader.DownloadVideoAsync(
                organizedPath,
                task.Video,
                task.DownloadOption,
                task.IncludeSubtitles,
                task.FFmpegPath,
                progress,
                task.CancellationToken
            );

            DownloadCompleted?.Invoke(this, new DownloadCompletedEventArgs(task, organizedPath));
        }
        catch (Exception ex)
        {
            DownloadFailed?.Invoke(this, new DownloadFailedEventArgs(task, ex));
        }
    }

    public void CancelAll()
    {
        foreach (var task in _downloadQueue)
            task.CancellationTokenSource.Cancel();
        
        _downloadQueue.Clear();
    }
}

public class DownloadTask
{
    public IVideo Video { get; set; }
    public EnhancedVideoDownloadOption DownloadOption { get; set; }
    public bool IncludeSubtitles { get; set; }
    public string? FFmpegPath { get; set; }
    public CancellationTokenSource CancellationTokenSource { get; set; }

    public CancellationToken CancellationToken => CancellationTokenSource.Token;

    public DownloadTask(IVideo video, EnhancedVideoDownloadOption downloadOption)
    {
        Video = video;
        DownloadOption = downloadOption;
        CancellationTokenSource = new CancellationTokenSource();
        IncludeSubtitles = true;
    }
}

public class DownloadProgressEventArgs : EventArgs
{
    public DownloadTask Task { get; }
    public Percentage Progress { get; }

    public DownloadProgressEventArgs(DownloadTask task, Percentage progress)
    {
        Task = task;
        Progress = progress;
    }
}

public class DownloadCompletedEventArgs : EventArgs
{
    public DownloadTask Task { get; }
    public string FilePath { get; }

    public DownloadCompletedEventArgs(DownloadTask task, string filePath)
    {
        Task = task;
        FilePath = filePath;
    }
}

public class DownloadFailedEventArgs : EventArgs
{
    public DownloadTask Task { get; }
    public Exception Exception { get; }

    public DownloadFailedEventArgs(DownloadTask task, Exception exception)
    {
        Task = task;
        Exception = exception;
    }
}
