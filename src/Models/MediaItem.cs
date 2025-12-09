// ═══════════════════════════════════════════════════════
// MediaItem.cs - v1.0
// ═══════════════════════════════════════════════════════
// 
// Projekt: Bilderrahmen-WindowsAdmin
// Zweck: Model für Bild/Video-Dateien im Player
// Erstellt: 2025-12-09
// 
// ═══════════════════════════════════════════════════════

using System.IO;

namespace BilderrahmenAdmin.Models;

/// <summary>
/// Repräsentiert ein Medien-Element (Bild oder Video)
/// </summary>
public class MediaItem
{
    public string FullPath { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string Extension { get; set; } = string.Empty;
    public MediaType Type { get; set; } = MediaType.Image;
    public long FileSize { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime ModifiedAt { get; set; }
    
    /// <summary>
    /// Erstellt MediaItem aus Dateipfad
    /// </summary>
    public static MediaItem FromFile(string filePath)
    {
        var fileInfo = new FileInfo(filePath);
        var extension = fileInfo.Extension.ToLowerInvariant();
        
        return new MediaItem
        {
            FullPath = filePath,
            FileName = fileInfo.Name,
            Extension = extension,
            Type = GetMediaType(extension),
            FileSize = fileInfo.Exists ? fileInfo.Length : 0,
            CreatedAt = fileInfo.Exists ? fileInfo.CreationTime : DateTime.Now,
            ModifiedAt = fileInfo.Exists ? fileInfo.LastWriteTime : DateTime.Now
        };
    }
    
    /// <summary>
    /// Ermittelt MediaType anhand der Dateiendung
    /// </summary>
    private static MediaType GetMediaType(string extension)
    {
        return extension switch
        {
            ".mp4" or ".mkv" or ".avi" or ".mov" or ".wmv" or ".webm" => MediaType.Video,
            ".gif" => MediaType.AnimatedImage,
            _ => MediaType.Image
        };
    }
    
    /// <summary>
    /// Prüft ob es ein Video ist
    /// </summary>
    public bool IsVideo => Type == MediaType.Video;
    
    /// <summary>
    /// Prüft ob es ein Bild ist (inkl. animierte GIFs)
    /// </summary>
    public bool IsImage => Type == MediaType.Image || Type == MediaType.AnimatedImage;
}

/// <summary>
/// Medien-Typen
/// </summary>
public enum MediaType
{
    Image,
    AnimatedImage,
    Video
}
