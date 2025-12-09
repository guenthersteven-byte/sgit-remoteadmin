// ═══════════════════════════════════════════════════════
// PlayerViewModel.cs - v1.0
// ═══════════════════════════════════════════════════════
// 
// Projekt: Bilderrahmen-WindowsAdmin
// Zweck: ViewModel für den Bilderrahmen-Player
// Erstellt: 2025-12-09
// 
// ═══════════════════════════════════════════════════════

using System.Windows.Threading;
using System.Windows.Media;
using CommunityToolkit.Mvvm.Input;
using BilderrahmenAdmin.Helpers;
using BilderrahmenAdmin.Models;
using BilderrahmenAdmin.Services;

namespace BilderrahmenAdmin.ViewModels;

/// <summary>
/// ViewModel für Bilderrahmen-Player
/// </summary>
public partial class PlayerViewModel : ViewModelBase
{
    private readonly MediaService _mediaService;
    private readonly DispatcherTimer _timer;
    
    private MediaItem? _currentMedia;
    private bool _isPlaying;
    private bool _soundEnabled;
    private bool _shuffle;
    private Stretch _stretchMode = Stretch.Uniform;
    private int _intervalSeconds;
    private string _mediaPath = string.Empty;
    private string _currentInfo = string.Empty;

    #region Properties

    /// <summary>
    /// Aktuelles Medium (Bild/Video)
    /// </summary>
    public MediaItem? CurrentMedia
    {
        get => _currentMedia;
        set => SetProperty(ref _currentMedia, value);
    }

    /// <summary>
    /// Slideshow läuft
    /// </summary>
    public bool IsPlaying
    {
        get => _isPlaying;
        set
        {
            if (SetProperty(ref _isPlaying, value))
            {
                if (value) _timer.Start();
                else _timer.Stop();
            }
        }
    }

    /// <summary>
    /// Sound aktiviert
    /// </summary>
    public bool SoundEnabled
    {
        get => _soundEnabled;
        set
        {
            if (SetProperty(ref _soundEnabled, value))
            {
                App.ConfigService.UpdatePlayerSettings(p => p.SoundEnabled = value);
            }
        }
    }

    /// <summary>
    /// Zufällige Reihenfolge
    /// </summary>
    public bool Shuffle
    {
        get => _shuffle;
        set
        {
            if (SetProperty(ref _shuffle, value))
            {
                App.ConfigService.UpdatePlayerSettings(p => p.Shuffle = value);
            }
        }
    }

    /// <summary>
    /// Stretch-Modus für Bilder/Videos
    /// </summary>
    public Stretch StretchMode
    {
        get => _stretchMode;
        set => SetProperty(ref _stretchMode, value);
    }

    /// <summary>
    /// Wechsel-Intervall in Sekunden
    /// </summary>
    public int IntervalSeconds
    {
        get => _intervalSeconds;
        set
        {
            if (SetProperty(ref _intervalSeconds, value))
            {
                _timer.Interval = TimeSpan.FromSeconds(value);
                App.ConfigService.UpdatePlayerSettings(p => p.IntervalSeconds = value);
            }
        }
    }

    /// <summary>
    /// Medien-Pfad
    /// </summary>
    public string MediaPath
    {
        get => _mediaPath;
        set => SetProperty(ref _mediaPath, value);
    }

    /// <summary>
    /// Info-Anzeige (z.B. "Bild 3 von 25")
    /// </summary>
    public string CurrentInfo
    {
        get => _currentInfo;
        set => SetProperty(ref _currentInfo, value);
    }

    /// <summary>
    /// Anzahl der Medien
    /// </summary>
    public int MediaCount => _mediaService.Count;

    #endregion

    public PlayerViewModel()
    {
        _mediaService = new MediaService();
        _timer = new DispatcherTimer();
        _timer.Tick += OnTimerTick;

        // Settings laden
        LoadSettings();
    }

    /// <summary>
    /// Lädt Einstellungen aus Config
    /// </summary>
    private void LoadSettings()
    {
        var settings = App.ConfigService.Settings.Player;
        
        _mediaPath = settings.MediaPath;
        _soundEnabled = settings.SoundEnabled;
        _shuffle = settings.Shuffle;
        _intervalSeconds = settings.IntervalSeconds;
        
        _timer.Interval = TimeSpan.FromSeconds(_intervalSeconds);
        
        // Medien laden
        LoadMedia();
    }

    /// <summary>
    /// Lädt Medien aus dem konfigurierten Pfad
    /// </summary>
    private void LoadMedia()
    {
        var settings = App.ConfigService.Settings.Player;
        _mediaService.LoadFromPath(settings.MediaPath, settings.SupportedExtensions);
        _mediaService.StartWatching(settings.MediaPath, settings.SupportedExtensions);
        
        CurrentMedia = _mediaService.CurrentItem;
        UpdateInfo();
        OnPropertyChanged(nameof(MediaCount));
    }

    /// <summary>
    /// Timer-Tick - nächstes Medium (nur für Bilder)
    /// </summary>
    private void OnTimerTick(object? sender, EventArgs e)
    {
        // Bei Videos wird der Timer pausiert - MediaEnded triggert Wechsel
        if (CurrentMedia?.IsVideo == true) return;
        NextMedia();
    }

    /// <summary>
    /// Pausiert den Timer während ein Video läuft
    /// </summary>
    public void PauseTimerForVideo()
    {
        // Timer läuft weiter, aber OnTimerTick ignoriert bei Videos
        LogService.Debug("PlayerVM", "Video gestartet - Timer ignoriert bis Video endet");
    }

    /// <summary>
    /// Aktualisiert die Info-Anzeige
    /// </summary>
    private void UpdateInfo()
    {
        if (_mediaService.Count > 0)
        {
            CurrentInfo = $"Bild {_mediaService.CurrentIndex + 1} von {_mediaService.Count}";
        }
        else
        {
            CurrentInfo = "Keine Medien gefunden";
        }
    }

    #region Commands

    /// <summary>
    /// Play/Pause Toggle
    /// </summary>
    [RelayCommand]
    private void PlayPause()
    {
        IsPlaying = !IsPlaying;
        LogService.Debug("PlayerVM", $"Slideshow {(IsPlaying ? "gestartet" : "pausiert")}");
    }

    /// <summary>
    /// Nächstes Medium
    /// </summary>
    [RelayCommand]
    private void NextMedia()
    {
        CurrentMedia = _mediaService.Next(Shuffle);
        UpdateInfo();
    }

    /// <summary>
    /// Vorheriges Medium
    /// </summary>
    [RelayCommand]
    private void PreviousMedia()
    {
        CurrentMedia = _mediaService.Previous();
        UpdateInfo();
    }

    /// <summary>
    /// Ordner auswählen
    /// </summary>
    [RelayCommand]
    private void BrowseFolder()
    {
        var dialog = new Microsoft.Win32.OpenFolderDialog
        {
            Title = "Medien-Ordner auswählen",
            InitialDirectory = MediaPath
        };

        if (dialog.ShowDialog() == true)
        {
            MediaPath = dialog.FolderName;
            App.ConfigService.UpdatePlayerSettings(p => p.MediaPath = dialog.FolderName);
            LoadMedia();
        }
    }

    /// <summary>
    /// Medien neu laden
    /// </summary>
    [RelayCommand]
    private void RefreshMedia()
    {
        LoadMedia();
        SetStatus($"{MediaCount} Medien geladen");
    }

    /// <summary>
    /// Sound Toggle
    /// </summary>
    [RelayCommand]
    private void ToggleSound()
    {
        SoundEnabled = !SoundEnabled;
    }

    /// <summary>
    /// Shuffle Toggle
    /// </summary>
    [RelayCommand]
    private void ToggleShuffle()
    {
        Shuffle = !Shuffle;
        if (Shuffle)
        {
            _mediaService.Shuffle();
        }
    }

    #endregion

    public override void OnLoaded()
    {
        LogService.Debug("PlayerVM", "Player View geladen");
    }

    public override void OnUnloaded()
    {
        IsPlaying = false;
        _mediaService.StopWatching();
    }
}
