// ═══════════════════════════════════════════════════════
// MainViewModel.cs - v1.0
// ═══════════════════════════════════════════════════════
// 
// Projekt: Bilderrahmen-WindowsAdmin
// Zweck: ViewModel für das Hauptfenster (Navigation)
// Erstellt: 2025-12-09
// 
// ═══════════════════════════════════════════════════════

using CommunityToolkit.Mvvm.Input;
using BilderrahmenAdmin.Helpers;

namespace BilderrahmenAdmin.ViewModels;

/// <summary>
/// ViewModel für MainWindow - Navigation zwischen Tabs
/// </summary>
public partial class MainViewModel : ViewModelBase
{
    private ViewModelBase? _currentViewModel;
    private int _selectedTabIndex;

    // Sub-ViewModels
    public PlayerViewModel PlayerVM { get; }
    public AudioViewModel AudioVM { get; }
    public AdminViewModel AdminVM { get; }
    public SettingsViewModel SettingsVM { get; }

    /// <summary>
    /// Aktuell angezeigtes ViewModel
    /// </summary>
    public ViewModelBase? CurrentViewModel
    {
        get => _currentViewModel;
        set => SetProperty(ref _currentViewModel, value);
    }

    /// <summary>
    /// Ausgewählter Tab-Index
    /// </summary>
    public int SelectedTabIndex
    {
        get => _selectedTabIndex;
        set
        {
            if (SetProperty(ref _selectedTabIndex, value))
            {
                OnTabChanged(value);
            }
        }
    }

    /// <summary>
    /// App-Titel
    /// </summary>
    public string Title => $"Bilderrahmen Admin v{App.ConfigService.Settings.Theme.Name}";

    public MainViewModel()
    {
        // Sub-ViewModels initialisieren
        PlayerVM = new PlayerViewModel();
        AudioVM = new AudioViewModel();
        AdminVM = new AdminViewModel();
        SettingsVM = new SettingsViewModel();

        // Start mit Player-Tab
        CurrentViewModel = PlayerVM;
        _selectedTabIndex = 0;
    }

    /// <summary>
    /// Wird bei Tab-Wechsel aufgerufen
    /// </summary>
    private void OnTabChanged(int tabIndex)
    {
        CurrentViewModel = tabIndex switch
        {
            0 => PlayerVM,
            1 => AudioVM,
            2 => AdminVM,
            3 => SettingsVM,
            _ => PlayerVM
        };

        CurrentViewModel.OnLoaded();
        Services.LogService.Debug("MainViewModel", $"Tab gewechselt zu: {tabIndex}");
    }

    /// <summary>
    /// Navigiert zum Player-Tab
    /// </summary>
    [RelayCommand]
    private void GoToPlayer() => SelectedTabIndex = 0;

    /// <summary>
    /// Navigiert zum Audio-Tab
    /// </summary>
    [RelayCommand]
    private void GoToAudio() => SelectedTabIndex = 1;

    /// <summary>
    /// Navigiert zum Admin-Tab
    /// </summary>
    [RelayCommand]
    private void GoToAdmin() => SelectedTabIndex = 2;

    /// <summary>
    /// Navigiert zum Settings-Tab
    /// </summary>
    [RelayCommand]
    private void GoToSettings() => SelectedTabIndex = 3;
}
