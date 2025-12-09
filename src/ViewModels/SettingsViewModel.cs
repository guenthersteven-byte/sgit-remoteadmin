// ═══════════════════════════════════════════════════════
// SettingsViewModel.cs - v1.0
// ═══════════════════════════════════════════════════════
// 
// Projekt: Bilderrahmen-WindowsAdmin
// Zweck: ViewModel für Einstellungen
// Erstellt: 2025-12-09
// 
// ═══════════════════════════════════════════════════════

using CommunityToolkit.Mvvm.Input;
using BilderrahmenAdmin.Helpers;
using BilderrahmenAdmin.Services;

namespace BilderrahmenAdmin.ViewModels;

/// <summary>
/// ViewModel für Einstellungen
/// </summary>
public partial class SettingsViewModel : ViewModelBase
{
    // Player Settings
    private string _mediaPath = string.Empty;
    private int _intervalSeconds;
    private bool _soundEnabled;
    private bool _shuffle;
    private bool _showFilename;

    // Admin Settings
    private bool _showSystemTray;
    private bool _startMinimized;
    private bool _autoStart;

    // Theme Settings
    private string _themeName = string.Empty;
    private string _primaryColor = string.Empty;
    private string _accentColor = string.Empty;
    private bool _darkMode;

    #region Player Properties

    public string MediaPath
    {
        get => _mediaPath;
        set => SetProperty(ref _mediaPath, value);
    }

    public int IntervalSeconds
    {
        get => _intervalSeconds;
        set => SetProperty(ref _intervalSeconds, value);
    }

    public bool SoundEnabled
    {
        get => _soundEnabled;
        set => SetProperty(ref _soundEnabled, value);
    }

    public bool Shuffle
    {
        get => _shuffle;
        set => SetProperty(ref _shuffle, value);
    }

    public bool ShowFilename
    {
        get => _showFilename;
        set => SetProperty(ref _showFilename, value);
    }

    #endregion

    #region Admin Properties

    public bool ShowSystemTray
    {
        get => _showSystemTray;
        set => SetProperty(ref _showSystemTray, value);
    }

    public bool StartMinimized
    {
        get => _startMinimized;
        set => SetProperty(ref _startMinimized, value);
    }

    public bool AutoStart
    {
        get => _autoStart;
        set => SetProperty(ref _autoStart, value);
    }

    #endregion

    #region Theme Properties

    public string ThemeName
    {
        get => _themeName;
        set => SetProperty(ref _themeName, value);
    }

    public string PrimaryColor
    {
        get => _primaryColor;
        set => SetProperty(ref _primaryColor, value);
    }

    public string AccentColor
    {
        get => _accentColor;
        set => SetProperty(ref _accentColor, value);
    }

    public bool DarkMode
    {
        get => _darkMode;
        set => SetProperty(ref _darkMode, value);
    }

    #endregion

    public SettingsViewModel()
    {
        LoadSettings();
    }

    /// <summary>
    /// Lädt alle Einstellungen
    /// </summary>
    private void LoadSettings()
    {
        var settings = App.ConfigService.Settings;

        // Player
        _mediaPath = settings.Player.MediaPath;
        _intervalSeconds = settings.Player.IntervalSeconds;
        _soundEnabled = settings.Player.SoundEnabled;
        _shuffle = settings.Player.Shuffle;
        _showFilename = settings.Player.ShowFilename;

        // Admin
        _showSystemTray = settings.Admin.ShowSystemTray;
        _startMinimized = settings.Admin.StartMinimized;
        _autoStart = settings.Admin.AutoStart;

        // Theme
        _themeName = settings.Theme.Name;
        _primaryColor = settings.Theme.PrimaryColor;
        _accentColor = settings.Theme.AccentColor;
        _darkMode = settings.Theme.DarkMode;
    }

    /// <summary>
    /// Speichert alle Einstellungen
    /// </summary>
    [RelayCommand]
    private void SaveSettings()
    {
        var settings = App.ConfigService.Settings;

        // Player
        settings.Player.MediaPath = MediaPath;
        settings.Player.IntervalSeconds = IntervalSeconds;
        settings.Player.SoundEnabled = SoundEnabled;
        settings.Player.Shuffle = Shuffle;
        settings.Player.ShowFilename = ShowFilename;

        // Admin
        settings.Admin.ShowSystemTray = ShowSystemTray;
        settings.Admin.StartMinimized = StartMinimized;
        settings.Admin.AutoStart = AutoStart;

        // Theme
        settings.Theme.Name = ThemeName;
        settings.Theme.PrimaryColor = PrimaryColor;
        settings.Theme.AccentColor = AccentColor;
        settings.Theme.DarkMode = DarkMode;

        if (App.ConfigService.SaveSettings())
        {
            StatusMessage = "✓ Einstellungen gespeichert";
            LogService.Info("SettingsVM", "Settings gespeichert");
        }
        else
        {
            StatusMessage = "✗ Fehler beim Speichern";
        }
    }

    /// <summary>
    /// Setzt alle Einstellungen zurück
    /// </summary>
    [RelayCommand]
    private void ResetSettings()
    {
        App.ConfigService.Settings = new Models.AppSettings();
        App.ConfigService.SaveSettings();
        LoadSettings();
        StatusMessage = "Einstellungen zurückgesetzt";
    }

    /// <summary>
    /// Ordner-Dialog für MediaPath
    /// </summary>
    [RelayCommand]
    private void BrowseMediaPath()
    {
        var dialog = new Microsoft.Win32.OpenFolderDialog
        {
            Title = "Medien-Ordner auswählen",
            InitialDirectory = MediaPath
        };

        if (dialog.ShowDialog() == true)
        {
            MediaPath = dialog.FolderName;
        }
    }
}
