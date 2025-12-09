// ═══════════════════════════════════════════════════════
// AdminViewModel.cs - v1.0
// ═══════════════════════════════════════════════════════
// 
// Projekt: Bilderrahmen-WindowsAdmin
// Zweck: ViewModel für Windows-Admin-Tools
// Erstellt: 2025-12-09
// 
// ═══════════════════════════════════════════════════════

using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using BilderrahmenAdmin.Helpers;
using BilderrahmenAdmin.Models;
using BilderrahmenAdmin.Services;

namespace BilderrahmenAdmin.ViewModels;

/// <summary>
/// ViewModel für Windows-Admin-Tools
/// </summary>
public partial class AdminViewModel : ViewModelBase
{
    private readonly AdminService _adminService;
    private CancellationTokenSource? _scanCts;
    
    private SystemInfo? _systemInfo;
    private string _networkHost = "google.com";
    private string _networkResult = string.Empty;
    private string _sysinternalsStatus = string.Empty;
    private string _cleanupStatus = string.Empty;
    private string _scanSubnet = "192.168.1";
    private string _scanProgress = string.Empty;
    private string _remoteHost = string.Empty;
    private string _remoteUser = string.Empty;
    private string _remoteCommand = string.Empty;
    private string _remoteResult = string.Empty;

    #region Properties

    /// <summary>
    /// System-Informationen
    /// </summary>
    public SystemInfo? SystemInfo
    {
        get => _systemInfo;
        set => SetProperty(ref _systemInfo, value);
    }

    /// <summary>
    /// Sysinternals Status
    /// </summary>
    public string SysinternalsStatus
    {
        get => _sysinternalsStatus;
        set => SetProperty(ref _sysinternalsStatus, value);
    }

    /// <summary>
    /// Cleanup Status
    /// </summary>
    public string CleanupStatus
    {
        get => _cleanupStatus;
        set => SetProperty(ref _cleanupStatus, value);
    }

    /// <summary>
    /// Netzwerk-Host für Diagnose
    /// </summary>
    public string NetworkHost
    {
        get => _networkHost;
        set => SetProperty(ref _networkHost, value);
    }

    /// <summary>
    /// Subnet für Scanner
    /// </summary>
    public string ScanSubnet
    {
        get => _scanSubnet;
        set => SetProperty(ref _scanSubnet, value);
    }

    /// <summary>
    /// Scan-Fortschritt
    /// </summary>
    public string ScanProgress
    {
        get => _scanProgress;
        set => SetProperty(ref _scanProgress, value);
    }

    /// <summary>
    /// Gefundene Geräte
    /// </summary>
    public ObservableCollection<NetworkDevice> FoundDevices { get; } = [];

    /// <summary>
    /// Netzwerk-Ergebnis
    /// </summary>
    public string NetworkResult
    {
        get => _networkResult;
        set => SetProperty(ref _networkResult, value);
    }

    /// <summary>
    /// Remote-Host für PSExec
    /// </summary>
    public string RemoteHost
    {
        get => _remoteHost;
        set => SetProperty(ref _remoteHost, value);
    }

    /// <summary>
    /// Remote-User für PSExec
    /// </summary>
    public string RemoteUser
    {
        get => _remoteUser;
        set => SetProperty(ref _remoteUser, value);
    }

    /// <summary>
    /// Remote-Befehl
    /// </summary>
    public string RemoteCommand
    {
        get => _remoteCommand;
        set => SetProperty(ref _remoteCommand, value);
    }

    /// <summary>
    /// Remote-Ergebnis
    /// </summary>
    public string RemoteResult
    {
        get => _remoteResult;
        set => SetProperty(ref _remoteResult, value);
    }

    /// <summary>
    /// Liste der Dienste
    /// </summary>
    public ObservableCollection<ServiceInfo> Services { get; } = [];

    /// <summary>
    /// Liste der Prozesse
    /// </summary>
    public ObservableCollection<ProcessInfo> Processes { get; } = [];

    #endregion

    public AdminViewModel()
    {
        _adminService = new AdminService();
    }

    public override void OnLoaded()
    {
        RefreshSystemInfo();
    }

    #region Commands

    /// <summary>
    /// Aktualisiert System-Informationen
    /// </summary>
    [RelayCommand]
    private void RefreshSystemInfo()
    {
        IsBusy = true;
        StatusMessage = "Lade System-Informationen...";

        try
        {
            SystemInfo = _adminService.GetSystemInfo();
            StatusMessage = "System-Info geladen";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Fehler: {ex.Message}";
            LogService.Error("AdminVM", ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Lädt Dienste-Liste
    /// </summary>
    [RelayCommand]
    private void LoadServices()
    {
        IsBusy = true;
        Services.Clear();

        try
        {
            foreach (var service in _adminService.GetServices())
            {
                Services.Add(service);
            }
            StatusMessage = $"{Services.Count} Dienste geladen";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Fehler: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Lädt Prozess-Liste
    /// </summary>
    [RelayCommand]
    private void LoadProcesses()
    {
        IsBusy = true;
        Processes.Clear();

        try
        {
            foreach (var process in _adminService.GetProcesses())
            {
                Processes.Add(process);
            }
            StatusMessage = $"{Processes.Count} Prozesse geladen";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Fehler: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Führt Ping aus
    /// </summary>
    [RelayCommand]
    private async Task DoPingAsync()
    {
        if (string.IsNullOrWhiteSpace(NetworkHost)) return;
        NetworkResult = $"Pinging {NetworkHost}...";
        var result = await _adminService.RunNetworkCommandAsync("ping", NetworkHost);
        NetworkResult = result;
    }

    /// <summary>
    /// Führt Traceroute aus
    /// </summary>
    [RelayCommand]
    private async Task DoTracertAsync()
    {
        if (string.IsNullOrWhiteSpace(NetworkHost)) return;
        NetworkResult = $"Traceroute zu {NetworkHost}...";
        var result = await _adminService.RunNetworkCommandAsync("tracert", NetworkHost);
        NetworkResult = result;
    }

    /// <summary>
    /// Führt NSLookup aus
    /// </summary>
    [RelayCommand]
    private async Task DoNslookupAsync()
    {
        if (string.IsNullOrWhiteSpace(NetworkHost)) return;
        NetworkResult = $"DNS-Lookup für {NetworkHost}...";
        var result = await _adminService.RunNetworkCommandAsync("nslookup", NetworkHost);
        NetworkResult = result;
    }

    /// <summary>
    /// Zeigt ARP-Tabelle
    /// </summary>
    [RelayCommand]
    private async Task ShowArpTableAsync()
    {
        NetworkResult = "Lade ARP-Tabelle...";
        var result = await _adminService.RunNetworkCommandAsync("arp", "-a");
        NetworkResult = result;
    }

    /// <summary>
    /// Zeigt Netstat
    /// </summary>
    [RelayCommand]
    private async Task ShowNetstatAsync()
    {
        NetworkResult = "Lade Verbindungen...";
        var result = await _adminService.RunNetworkCommandAsync("netstat", "-an");
        NetworkResult = result;
    }

    /// <summary>
    /// Zeigt IP-Konfiguration
    /// </summary>
    [RelayCommand]
    private async Task ShowIpConfigAsync()
    {
        NetworkResult = "Lade IP-Konfiguration...";
        var result = await _adminService.RunNetworkCommandAsync("ipconfig", "/all");
        NetworkResult = result;
    }

    /// <summary>
    /// Öffnet Task-Manager
    /// </summary>
    [RelayCommand]
    private void OpenTaskManager() => _adminService.OpenTool("taskmgr");

    /// <summary>
    /// Öffnet Geräte-Manager
    /// </summary>
    [RelayCommand]
    private void OpenDeviceManager() => _adminService.OpenTool("devmgmt");

    /// <summary>
    /// Öffnet Dienste
    /// </summary>
    [RelayCommand]
    private void OpenServices() => _adminService.OpenTool("services");

    /// <summary>
    /// Öffnet Datenträgerverwaltung
    /// </summary>
    [RelayCommand]
    private void OpenDiskManagement() => _adminService.OpenTool("diskmgmt");

    /// <summary>
    /// Öffnet CMD
    /// </summary>
    [RelayCommand]
    private void OpenCmd() => _adminService.OpenTool("cmd");

    /// <summary>
    /// Öffnet PowerShell (User)
    /// </summary>
    [RelayCommand]
    private void OpenPowerShellUser() => _adminService.OpenTool("powershell");

    /// <summary>
    /// Öffnet PowerShell (Admin)
    /// </summary>
    [RelayCommand]
    private void OpenPowerShellAdmin() => _adminService.OpenToolAsAdmin("powershell");

    /// <summary>
    /// Öffnet Registry Editor
    /// </summary>
    [RelayCommand]
    private void OpenRegistry() => _adminService.OpenTool("regedit");

    /// <summary>
    /// Öffnet Netzwerkverbindungen
    /// </summary>
    [RelayCommand]
    private void OpenNetworkConnections() => _adminService.OpenTool("ncpa");

    /// <summary>
    /// Öffnet Systemsteuerung
    /// </summary>
    [RelayCommand]
    private void OpenControlPanel() => _adminService.OpenTool("control");

    #endregion

    #region Sysinternals Commands

    /// <summary>
    /// Öffnet Process Explorer
    /// </summary>
    [RelayCommand]
    private async Task OpenProcessExplorerAsync() => await LaunchSysinternalsTool("procexp64.exe", "procexp.exe");

    /// <summary>
    /// Öffnet TCPView
    /// </summary>
    [RelayCommand]
    private async Task OpenTcpViewAsync() => await LaunchSysinternalsTool("tcpview64.exe", "tcpview.exe");

    /// <summary>
    /// Öffnet Autoruns
    /// </summary>
    [RelayCommand]
    private async Task OpenAutorunsAsync() => await LaunchSysinternalsTool("autoruns64.exe", "autoruns.exe");

    /// <summary>
    /// Öffnet Process Monitor
    /// </summary>
    [RelayCommand]
    private async Task OpenProcMonAsync() => await LaunchSysinternalsTool("procmon64.exe", "procmon.exe");

    /// <summary>
    /// Öffnet BGInfo
    /// </summary>
    [RelayCommand]
    private async Task OpenBgInfoAsync() => await LaunchSysinternalsTool("bginfo64.exe", "bginfo.exe");

    /// <summary>
    /// Öffnet Disk2vhd
    /// </summary>
    [RelayCommand]
    private async Task OpenDisk2VhdAsync() => await LaunchSysinternalsTool("disk2vhd64.exe", "disk2vhd.exe");

    /// <summary>
    /// Startet Sysinternals Tool (lädt bei Bedarf herunter)
    /// </summary>
    private async Task LaunchSysinternalsTool(string tool64, string tool32)
    {
        SysinternalsStatus = $"Starte {tool64}...";
        
        var result = await _adminService.LaunchSysinternalsToolAsync(tool64, tool32);
        
        SysinternalsStatus = result.Success 
            ? $"✓ {tool64} gestartet" 
            : $"✗ {result.Message}";
    }

    #endregion

    #region Cleanup Commands (User Context)

    [RelayCommand]
    private async Task CleanTempFilesAsync()
    {
        CleanupStatus = "Lösche Temp-Dateien...";
        var result = await _adminService.CleanupAsync(CleanupType.UserTemp);
        CleanupStatus = result;
    }

    [RelayCommand]
    private async Task CleanOldDownloadsAsync()
    {
        CleanupStatus = "Lösche alte Downloads (>30 Tage)...";
        var result = await _adminService.CleanupAsync(CleanupType.OldDownloads);
        CleanupStatus = result;
    }

    [RelayCommand]
    private async Task CleanBrowserCacheAsync()
    {
        CleanupStatus = "Lösche Browser-Cache...";
        var result = await _adminService.CleanupAsync(CleanupType.BrowserCache);
        CleanupStatus = result;
    }

    [RelayCommand]
    private async Task EmptyRecycleBinAsync()
    {
        CleanupStatus = "Leere Papierkorb...";
        var result = await _adminService.CleanupAsync(CleanupType.RecycleBin);
        CleanupStatus = result;
    }

    [RelayCommand]
    private async Task CleanRecentFilesAsync()
    {
        CleanupStatus = "Lösche Recent Files...";
        var result = await _adminService.CleanupAsync(CleanupType.RecentFiles);
        CleanupStatus = result;
    }

    [RelayCommand]
    private async Task CleanThumbnailCacheAsync()
    {
        CleanupStatus = "Lösche Thumbnail Cache...";
        var result = await _adminService.CleanupAsync(CleanupType.ThumbnailCache);
        CleanupStatus = result;
    }

    #endregion

    #region Cleanup Commands (Admin Context)

    [RelayCommand]
    private async Task CleanWindowsTempAsync()
    {
        CleanupStatus = "Lösche Windows Temp (Admin)...";
        var result = await _adminService.CleanupAsAdminAsync(CleanupType.WindowsTemp);
        CleanupStatus = result;
    }

    [RelayCommand]
    private async Task CleanPrefetchAsync()
    {
        CleanupStatus = "Lösche Prefetch (Admin)...";
        var result = await _adminService.CleanupAsAdminAsync(CleanupType.Prefetch);
        CleanupStatus = result;
    }

    [RelayCommand]
    private async Task CleanWindowsUpdateAsync()
    {
        CleanupStatus = "Bereinige Windows Update Cache (Admin)...";
        var result = await _adminService.CleanupAsAdminAsync(CleanupType.WindowsUpdate);
        CleanupStatus = result;
    }

    [RelayCommand]
    private void OpenDiskCleanup() => _adminService.OpenToolAsAdmin("cleanmgr");

    #endregion

    #region Network Scanner Commands

    /// <summary>
    /// Startet Netzwerk-Scan
    /// </summary>
    [RelayCommand]
    private async Task StartNetworkScanAsync()
    {
        if (string.IsNullOrWhiteSpace(ScanSubnet)) return;

        _scanCts = new CancellationTokenSource();
        FoundDevices.Clear();
        ScanProgress = "Scan läuft...";

        try
        {
            await foreach (var device in _adminService.ScanNetworkAsync(ScanSubnet, _scanCts.Token))
            {
                System.Windows.Application.Current.Dispatcher.Invoke(() =>
                {
                    FoundDevices.Add(device);
                    ScanProgress = $"Gefunden: {FoundDevices.Count} Geräte";
                });
            }
            ScanProgress = $"✓ Fertig: {FoundDevices.Count} Geräte gefunden";
        }
        catch (OperationCanceledException)
        {
            ScanProgress = $"⏹ Abgebrochen: {FoundDevices.Count} Geräte gefunden";
        }
        catch (Exception ex)
        {
            ScanProgress = $"✗ Fehler: {ex.Message}";
        }
    }

    /// <summary>
    /// Stoppt Netzwerk-Scan
    /// </summary>
    [RelayCommand]
    private void StopNetworkScan()
    {
        _scanCts?.Cancel();
    }

    #endregion

    #region PSExec Commands

    /// <summary>
    /// Öffnet Remote CMD
    /// </summary>
    [RelayCommand]
    private async Task OpenRemoteCmdAsync()
    {
        if (string.IsNullOrWhiteSpace(RemoteHost))
        {
            RemoteResult = "✗ Bitte Remote-PC angeben";
            return;
        }

        RemoteResult = $"Verbinde zu {RemoteHost}...";
        var result = await _adminService.RunPsExecAsync(RemoteHost, RemoteUser, "cmd", interactive: true);
        RemoteResult = result;
    }

    /// <summary>
    /// Öffnet Remote PowerShell
    /// </summary>
    [RelayCommand]
    private async Task OpenRemotePowerShellAsync()
    {
        if (string.IsNullOrWhiteSpace(RemoteHost))
        {
            RemoteResult = "✗ Bitte Remote-PC angeben";
            return;
        }

        RemoteResult = $"Verbinde zu {RemoteHost}...";
        var result = await _adminService.RunPsExecAsync(RemoteHost, RemoteUser, "powershell", interactive: true);
        RemoteResult = result;
    }

    /// <summary>
    /// Remote Neustart
    /// </summary>
    [RelayCommand]
    private async Task RemoteRestartAsync()
    {
        if (string.IsNullOrWhiteSpace(RemoteHost))
        {
            RemoteResult = "✗ Bitte Remote-PC angeben";
            return;
        }

        RemoteResult = $"Neustart von {RemoteHost}...";
        var result = await _adminService.RunPsExecAsync(RemoteHost, RemoteUser, "shutdown /r /t 30 /c \"Neustart durch sgit-remoteAdmin\"");
        RemoteResult = result;
    }

    /// <summary>
    /// Remote Shutdown
    /// </summary>
    [RelayCommand]
    private async Task RemoteShutdownAsync()
    {
        if (string.IsNullOrWhiteSpace(RemoteHost))
        {
            RemoteResult = "✗ Bitte Remote-PC angeben";
            return;
        }

        RemoteResult = $"Herunterfahren von {RemoteHost}...";
        var result = await _adminService.RunPsExecAsync(RemoteHost, RemoteUser, "shutdown /s /t 30 /c \"Shutdown durch sgit-remoteAdmin\"");
        RemoteResult = result;
    }

    /// <summary>
    /// Führt Remote-Befehl aus
    /// </summary>
    [RelayCommand]
    private async Task ExecuteRemoteAsync()
    {
        if (string.IsNullOrWhiteSpace(RemoteHost))
        {
            RemoteResult = "✗ Bitte Remote-PC angeben";
            return;
        }

        if (string.IsNullOrWhiteSpace(RemoteCommand))
        {
            RemoteResult = "✗ Bitte Befehl eingeben";
            return;
        }

        RemoteResult = $"Führe aus auf {RemoteHost}: {RemoteCommand}";
        var result = await _adminService.RunPsExecAsync(RemoteHost, RemoteUser, RemoteCommand);
        RemoteResult = result;
    }

    #endregion
}
