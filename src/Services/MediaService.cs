// ═══════════════════════════════════════════════════════
// MediaService.cs - v1.0
// ═══════════════════════════════════════════════════════
// 
// Projekt: Bilderrahmen-WindowsAdmin
// Zweck: Verwaltet Medien-Dateien für den Bilderrahmen-Player
// Erstellt: 2025-12-09
// 
// ═══════════════════════════════════════════════════════

using System.IO;
using BilderrahmenAdmin.Models;

namespace BilderrahmenAdmin.Services;

/// <summary>
/// Service für Medien-Verwaltung (Bilder/Videos)
/// </summary>
public class MediaService
{
    private List<MediaItem> _mediaItems = [];
    private int _currentIndex = -1;
    private readonly Random _random = new();
    private FileSystemWatcher? _watcher;

    public event EventHandler<List<MediaItem>>? MediaListChanged;
    public event EventHandler<string>? FileAdded;
    public event EventHandler<string>? FileRemoved;

    /// <summary>
    /// Aktuelle Medien-Liste
    /// </summary>
    public IReadOnlyList<MediaItem> MediaItems => _mediaItems.AsReadOnly();

    /// <summary>
    /// Aktuelles Item
    /// </summary>
    public MediaItem? CurrentItem => 
        _currentIndex >= 0 && _currentIndex < _mediaItems.Count 
            ? _mediaItems[_currentIndex] 
            : null;

    /// <summary>
    /// Aktueller Index
    /// </summary>
    public int CurrentIndex => _currentIndex;

    /// <summary>
    /// Anzahl der Medien
    /// </summary>
    public int Count => _mediaItems.Count;

    /// <summary>
    /// Lädt alle Medien aus dem angegebenen Pfad
    /// </summary>
    public void LoadFromPath(string path, string[] extensions)
    {
        _mediaItems.Clear();
        _currentIndex = -1;

        if (!Directory.Exists(path))
        {
            LogService.Warning("MediaService", $"Verzeichnis existiert nicht: {path}");
            return;
        }

        try
        {
            var files = Directory.GetFiles(path, "*.*", SearchOption.TopDirectoryOnly)
                .Where(f => extensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
                .OrderBy(f => f)
                .ToList();

            foreach (var file in files)
            {
                _mediaItems.Add(MediaItem.FromFile(file));
            }

            if (_mediaItems.Count > 0)
            {
                _currentIndex = 0;
            }

            LogService.Info("MediaService", $"{_mediaItems.Count} Medien geladen aus: {path}");
            MediaListChanged?.Invoke(this, _mediaItems);
        }
        catch (Exception ex)
        {
            LogService.Error("MediaService", $"Fehler beim Laden: {ex.Message}");
        }
    }

    /// <summary>
    /// Geht zum nächsten Medium
    /// </summary>
    public MediaItem? Next(bool shuffle = false)
    {
        if (_mediaItems.Count == 0) return null;

        if (shuffle)
        {
            _currentIndex = _random.Next(_mediaItems.Count);
        }
        else
        {
            _currentIndex = (_currentIndex + 1) % _mediaItems.Count;
        }

        return CurrentItem;
    }

    /// <summary>
    /// Geht zum vorherigen Medium
    /// </summary>
    public MediaItem? Previous()
    {
        if (_mediaItems.Count == 0) return null;

        _currentIndex = _currentIndex - 1 < 0 
            ? _mediaItems.Count - 1 
            : _currentIndex - 1;

        return CurrentItem;
    }

    /// <summary>
    /// Springt zu einem bestimmten Index
    /// </summary>
    public MediaItem? GoTo(int index)
    {
        if (index < 0 || index >= _mediaItems.Count) return null;
        
        _currentIndex = index;
        return CurrentItem;
    }

    /// <summary>
    /// Startet FileWatcher für Live-Updates
    /// </summary>
    public void StartWatching(string path, string[] extensions)
    {
        StopWatching();

        if (!Directory.Exists(path)) return;

        _watcher = new FileSystemWatcher(path)
        {
            NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite,
            EnableRaisingEvents = true
        };

        _watcher.Created += (s, e) =>
        {
            if (extensions.Contains(Path.GetExtension(e.FullPath).ToLowerInvariant()))
            {
                var item = MediaItem.FromFile(e.FullPath);
                _mediaItems.Add(item);
                FileAdded?.Invoke(this, e.FullPath);
                LogService.Debug("MediaService", $"Datei hinzugefügt: {e.Name}");
            }
        };

        _watcher.Deleted += (s, e) =>
        {
            var item = _mediaItems.FirstOrDefault(m => m.FullPath == e.FullPath);
            if (item != null)
            {
                _mediaItems.Remove(item);
                if (_currentIndex >= _mediaItems.Count)
                {
                    _currentIndex = Math.Max(0, _mediaItems.Count - 1);
                }
                FileRemoved?.Invoke(this, e.FullPath);
                LogService.Debug("MediaService", $"Datei entfernt: {e.Name}");
            }
        };

        LogService.Info("MediaService", $"FileWatcher gestartet für: {path}");
    }

    /// <summary>
    /// Stoppt den FileWatcher
    /// </summary>
    public void StopWatching()
    {
        if (_watcher != null)
        {
            _watcher.EnableRaisingEvents = false;
            _watcher.Dispose();
            _watcher = null;
            LogService.Debug("MediaService", "FileWatcher gestoppt");
        }
    }

    /// <summary>
    /// Mischt die Liste zufällig
    /// </summary>
    public void Shuffle()
    {
        var currentPath = CurrentItem?.FullPath;
        _mediaItems = _mediaItems.OrderBy(_ => _random.Next()).ToList();
        
        // Aktuellen Index wiederfinden
        if (currentPath != null)
        {
            _currentIndex = _mediaItems.FindIndex(m => m.FullPath == currentPath);
        }
        
        MediaListChanged?.Invoke(this, _mediaItems);
    }
}
