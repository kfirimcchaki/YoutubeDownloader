using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace YoutubeDownloader.Core.Downloading;

public class DownloadOrganizationService
{
    private readonly string _baseDownloadPath;
    private readonly OrganizationMethod _organizationMethod;

    public DownloadOrganizationService(
        string baseDownloadPath, 
        OrganizationMethod organizationMethod = OrganizationMethod.ByType
    )
    {
        _baseDownloadPath = baseDownloadPath;
        _organizationMethod = organizationMethod;
    }

    public string GetOrganizedPath(
        string videoTitle, 
        string containerName, 
        string? channelName = null,
        DateTime? uploadDate = null
    )
    {
        var sanitizedTitle = SanitizeFileName(videoTitle);
        var extension = $".{containerName.ToLower()}";
        
        string targetDirectory = _baseDownloadPath;
        var subDirectory = _organizationMethod switch
        {
            OrganizationMethod.ByType => Path.Combine(_baseDownloadPath, 
                containerName.ToLower() == "mp3" || containerName.ToLower() == "flac" || 
                containerName.ToLower() == "wav" ? "Audio" : "Video"),
            
            OrganizationMethod.ByChannel => string.IsNullOrWhiteSpace(channelName) 
                ? _baseDownloadPath 
                : Path.Combine(_baseDownloadPath, SanitizeFileName(channelName)),
            
            OrganizationMethod.ByDate => uploadDate.HasValue 
                ? Path.Combine(_baseDownloadPath, uploadDate.Value.ToString("yyyy-MM-dd")) 
                : _baseDownloadPath,
            
            OrganizationMethod.ByYear => uploadDate.HasValue 
                ? Path.Combine(_baseDownloadPath, uploadDate.Value.ToString("yyyy")) 
                : _baseDownloadPath,
            
            OrganizationMethod.Flat => _baseDownloadPath,
            
            _ => _baseDownloadPath
        };

        if (!Directory.Exists(subDirectory))
            Directory.CreateDirectory(subDirectory);

        var fileName = $"{sanitizedTitle}{extension}";
        var fullPath = Path.Combine(subDirectory, fileName);

        // Handle duplicate filenames
        var counter = 1;
        while (File.Exists(fullPath))
        {
            fileName = $"{sanitizedTitle} ({counter}){extension}";
            fullPath = Path.Combine(subDirectory, fileName);
            counter++;
        }

        return fullPath;
    }

    private static string SanitizeFileName(string fileName)
    {
        var invalidChars = Path.GetInvalidFileNameChars();
        var sanitized = new string(fileName.Where(c => !invalidChars.Contains(c)).ToArray());
        return Regex.Replace(sanitized, @"\s+", " ").Trim();
    }

    public enum OrganizationMethod
    {
        Flat,           // All files in one directory
        ByType,         // Audio/Video folders
        ByChannel,      // Folder per channel
        ByDate,         // Folder per date (yyyy-MM-dd)
        ByYear          // Folder per year
    }
}
