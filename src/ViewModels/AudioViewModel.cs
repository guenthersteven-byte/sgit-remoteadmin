// ═══════════════════════════════════════════════════════
// AudioViewModel.cs - v1.0
// ═══════════════════════════════════════════════════════

using System.Collections.ObjectModel;
using System.IO;
using CommunityToolkit.Mvvm.Input;
using BilderrahmenAdmin.Helpers;
using BilderrahmenAdmin.Models;
using BilderrahmenAdmin.Services;

namespace BilderrahmenAdmin.ViewModels;

/// <summary>
/// ViewModel für Audio-Player
/// </summary>
public partial class AudioViewModel : ViewModelBase
{
    private static readonly string[] AudioExtensions = [".mp3", ".wav", ".wma", ".flac", ".aac", ".ogg", ".m4a"];
    private readonly Random _random = new();
    
    private AudioTrack? _currentTrack;
    private AudioTrack? _selectedTrack;
    private bool _isPlaying;
    private bool _shuffle;
    private bool _repeat;
    private double _volume = 50;
    private double _position;
    private double _duration;
    private string _audioPath = string.Empty;
    private int _currentIndex;

    #region Properties

    public ObservableCollection<AudioTrack> AudioFiles { get; } = [];

    public AudioTrack? CurrentTrack
    {
        get => _currentTrack;
        set => SetProperty(ref _currentTrack, value);
    }

    public AudioTrack? SelectedTrack
    {
        get => _selectedTrack;
        set
        {
            if (SetProperty(ref _selectedTrack, value) && value != null)
            {
                PlayTrack(value);
            }
        }
    }

    public bool IsPlaying
    {
        get => _isPlaying;
        set => SetProperty(ref _isPlaying, value);
    }

    public bool Shuffle
    {
        get => _shuffle;
        set => SetProperty(ref _shuffle, value);
    }

    public bool Repeat
    {
        get => _repeat;
        set => SetProperty(ref _repeat, value);
    }

    public double Volume
    {
        get => _volume;
        set => SetProperty(ref _volume, Math.Clamp(value, 0, 100));
    }

    public double Position
    {
        get => _position;
        set => SetProperty(ref _position, value);
    }

    public double Duration
    {
        get => _duration;
        set
        {
            if (SetProperty(ref _duration, value))
                OnPropertyChanged(nameof(DurationText));
        }
    }

    public string AudioPath
    {
        get => _audioPath;
        set => SetProperty(ref _audioPath, value);
    }

    public string PositionText => TimeSpan.FromSeconds(Position).ToString(@"m\:ss");
    public string DurationText => TimeSpan.FromSeconds(Duration).ToString(@"m\:ss");

    #endregion

    public AudioViewModel()
    {
        LoadSettings();
    }

    private void LoadSettings()
    {
        // Standard-Pfad: Musik-Ordner
        AudioPath = Environment.GetFolderPath(Environment.SpecialFolder.MyMusic);
        LoadAudioFiles();
    }

    private void LoadAudioFiles()
    {
        AudioFiles.Clear();
        
        if (!Directory.Exists(AudioPath)) return;

        try
        {
            var files = Directory.GetFiles(AudioPath)
                .Where(f => AudioExtensions.Contains(Path.GetExtension(f).ToLower()))
                .OrderBy(f => f)
                .ToList();

            int trackNum = 1;
            foreach (var file in files)
            {
                var track = new AudioTrack
                {
                    TrackNumber = trackNum++,
                    FullPath = file,
                    FileName = Path.GetFileName(file),
                    Title = Path.GetFileNameWithoutExtension(file),
                    Artist = "Unbekannt",
                    Album = Path.GetFileName(Path.GetDirectoryName(file) ?? "")
                };

                // Versuche Titel/Artist aus Dateinamen zu parsen (Format: "Artist - Title")
                var name = Path.GetFileNameWithoutExtension(file);
                if (name.Contains(" - "))
                {
                    var parts = name.Split(" - ", 2);
                    track.Artist = parts[0].Trim();
                    track.Title = parts[1].Trim();
                }

                AudioFiles.Add(track);
            }

            if (AudioFiles.Count > 0)
            {
                CurrentTrack = AudioFiles[0];
                _currentIndex = 0;
            }

            SetStatus($"{AudioFiles.Count} Audio-Dateien geladen");
        }
        catch (Exception ex)
        {
            LogService.Error("AudioVM", $"Fehler beim Laden: {ex.Message}");
            SetStatus($"Fehler: {ex.Message}");
        }
    }

    private void PlayTrack(AudioTrack track)
    {
        _currentIndex = AudioFiles.IndexOf(track);
        CurrentTrack = track;
        Position = 0;
        IsPlaying = true;
    }

    /// <summary>
    /// Position vom View aktualisieren (ohne PropertyChanged zu triggern)
    /// </summary>
    public void UpdatePosition(double seconds)
    {
        _position = seconds;
        OnPropertyChanged(nameof(Position));
        OnPropertyChanged(nameof(PositionText));
    }

    /// <summary>
    /// Track beendet - nächster Track oder Repeat
    /// </summary>
    public void OnTrackEnded()
    {
        if (Repeat)
        {
            Position = 0;
            IsPlaying = true;
        }
        else
        {
            Next();
        }
    }

    #region Commands

    [RelayCommand]
    private void PlayPause()
    {
        if (CurrentTrack == null && AudioFiles.Count > 0)
        {
            CurrentTrack = AudioFiles[0];
            _currentIndex = 0;
        }
        
        IsPlaying = !IsPlaying;
    }

    [RelayCommand]
    private void Next()
    {
        if (AudioFiles.Count == 0) return;

        if (Shuffle)
        {
            _currentIndex = _random.Next(AudioFiles.Count);
        }
        else
        {
            _currentIndex = (_currentIndex + 1) % AudioFiles.Count;
        }

        CurrentTrack = AudioFiles[_currentIndex];
        Position = 0;
        
        if (IsPlaying)
            OnPropertyChanged(nameof(CurrentTrack)); // Trigger reload
    }

    [RelayCommand]
    private void Previous()
    {
        if (AudioFiles.Count == 0) return;

        // Wenn > 3 Sekunden gespielt, zum Anfang springen
        if (Position > 3)
        {
            Position = 0;
            return;
        }

        _currentIndex = _currentIndex <= 0 ? AudioFiles.Count - 1 : _currentIndex - 1;
        CurrentTrack = AudioFiles[_currentIndex];
        Position = 0;
    }

    [RelayCommand]
    private void BrowseFolder()
    {
        var dialog = new Microsoft.Win32.OpenFolderDialog
        {
            Title = "Audio-Ordner auswählen",
            InitialDirectory = AudioPath
        };

        if (dialog.ShowDialog() == true)
        {
            AudioPath = dialog.FolderName;
            LoadAudioFiles();
        }
    }

    [RelayCommand]
    private void Refresh()
    {
        LoadAudioFiles();
    }

    #endregion

    public override void OnLoaded()
    {
        LogService.Debug("AudioVM", "Audio View geladen");
    }

    public override void OnUnloaded()
    {
        IsPlaying = false;
    }
}
