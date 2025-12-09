// ═══════════════════════════════════════════════════════
// AdminService.cs - v1.0
// ═══════════════════════════════════════════════════════
// 
// Projekt: Bilderrahmen-WindowsAdmin
// Zweck: Windows-Administrations-Funktionen
// Erstellt: 2025-12-09
// 
// ═══════════════════════════════════════════════════════

using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Http;
using System.Diagnostics;
using System.Management;
using System.ServiceProcess;
using System.Net.NetworkInformation;
using BilderrahmenAdmin.Models;

namespace BilderrahmenAdmin.Services;

/// <summary>
/// Service für Windows-Administration
/// </summary>
public class AdminService
{
    /// <summary>
    /// Holt System-Informationen
    /// </summary>
    public SystemInfo GetSystemInfo()
    {
        var info = new SystemInfo
        {
            ComputerName = Environment.MachineName,
            UserName = Environment.UserName,
            OsVersion = Environment.OSVersion.ToString(),
            ProcessorCount = Environment.ProcessorCount,
            Uptime = TimeSpan.FromMilliseconds(Environment.TickCount64)
        };

        // Domain / Logon Server Info
        try
        {
            info.LogonServer = Environment.GetEnvironmentVariable("LOGONSERVER")?.Replace("\\\\", "") ?? "Lokal";
            info.DomainInfo = Environment.UserDomainName;
            
            // Join-Typ ermitteln (Azure AD, Hybrid, On-Prem, Workgroup)
            info.JoinType = GetJoinType();
        }
        catch (Exception ex)
        {
            LogService.Error("AdminService", $"Domain-Info Fehler: {ex.Message}");
            info.JoinType = "Unbekannt";
        }

        // RAM Info via WMI
        try
        {
            using var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_ComputerSystem");
            foreach (var obj in searcher.Get())
            {
                info.TotalMemoryMB = Convert.ToInt64(obj["TotalPhysicalMemory"]) / (1024 * 1024);
            }

            using var perfSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_OperatingSystem");
            foreach (var obj in perfSearcher.Get())
            {
                info.AvailableMemoryMB = Convert.ToInt64(obj["FreePhysicalMemory"]) / 1024;
            }

            info.MemoryUsagePercent = Math.Round(
                (1 - (double)info.AvailableMemoryMB / info.TotalMemoryMB) * 100, 1);
        }
        catch (Exception ex)
        {
            LogService.Error("AdminService", $"RAM-Info Fehler: {ex.Message}");
        }

        // Disk Info
        info.Disks = GetDiskInfo();
        
        // Network Info
        info.Networks = GetNetworkInfo();

        return info;
    }

    /// <summary>
    /// Ermittelt den Join-Typ des Geräts
    /// </summary>
    private string GetJoinType()
    {
        try
        {
            // Prüfe auf Azure AD Join
            using var dsregKey = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\CloudDomainJoin\JoinInfo");
            bool isAzureADJoined = dsregKey?.GetSubKeyNames().Length > 0;
            
            // Prüfe auf Domain Join
            using var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_ComputerSystem");
            bool isDomainJoined = false;
            string domain = "";
            
            foreach (var obj in searcher.Get())
            {
                isDomainJoined = (bool)obj["PartOfDomain"];
                domain = obj["Domain"]?.ToString() ?? "";
            }
            
            if (isAzureADJoined && isDomainJoined)
                return $"🔗 Hybrid (AD + Azure AD)";
            else if (isAzureADJoined)
                return "☁️ Azure AD Only";
            else if (isDomainJoined)
                return $"🏢 On-Prem AD ({domain})";
            else
                return "💻 Workgroup";
        }
        catch
        {
            return "Unbekannt";
        }
    }

    /// <summary>
    /// Holt Festplatten-Informationen
    /// </summary>
    public List<DiskInfo> GetDiskInfo()
    {
        var disks = new List<DiskInfo>();

        foreach (var drive in DriveInfo.GetDrives())
        {
            if (drive.IsReady)
            {
                disks.Add(new DiskInfo
                {
                    Name = drive.Name,
                    Label = drive.VolumeLabel,
                    DriveType = drive.DriveType.ToString(),
                    FileSystem = drive.DriveFormat,
                    TotalSizeGB = drive.TotalSize / (1024 * 1024 * 1024),
                    FreeSpaceGB = drive.AvailableFreeSpace / (1024 * 1024 * 1024),
                    UsagePercent = Math.Round(
                        (1 - (double)drive.AvailableFreeSpace / drive.TotalSize) * 100, 1)
                });
            }
        }

        return disks;
    }

    /// <summary>
    /// Holt Netzwerk-Informationen
    /// </summary>
    public List<NetworkInfo> GetNetworkInfo()
    {
        var networks = new List<NetworkInfo>();

        foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (ni.NetworkInterfaceType != NetworkInterfaceType.Loopback)
            {
                var ipProps = ni.GetIPProperties();
                var ipAddress = ipProps.UnicastAddresses
                    .FirstOrDefault(a => a.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)?
                    .Address.ToString() ?? "N/A";

                networks.Add(new NetworkInfo
                {
                    Name = ni.Name,
                    IpAddress = ipAddress,
                    MacAddress = ni.GetPhysicalAddress().ToString(),
                    Status = ni.OperationalStatus.ToString(),
                    SpeedMbps = ni.Speed / 1_000_000
                });
            }
        }

        return networks;
    }

    /// <summary>
    /// Holt alle Windows-Dienste
    /// </summary>
    public List<ServiceInfo> GetServices()
    {
        var services = new List<ServiceInfo>();

        foreach (var sc in ServiceController.GetServices())
        {
            services.Add(new ServiceInfo
            {
                Name = sc.ServiceName,
                DisplayName = sc.DisplayName,
                Status = sc.Status.ToString(),
                StartType = sc.StartType.ToString()
            });
        }

        return services.OrderBy(s => s.DisplayName).ToList();
    }

    /// <summary>
    /// Startet einen Dienst
    /// </summary>
    public bool StartService(string serviceName)
    {
        try
        {
            using var sc = new ServiceController(serviceName);
            if (sc.Status == ServiceControllerStatus.Stopped)
            {
                sc.Start();
                sc.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(30));
                LogService.Info("AdminService", $"Dienst gestartet: {serviceName}");
                return true;
            }
            return false;
        }
        catch (Exception ex)
        {
            LogService.Error("AdminService", $"Start-Fehler {serviceName}: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Stoppt einen Dienst
    /// </summary>
    public bool StopService(string serviceName)
    {
        try
        {
            using var sc = new ServiceController(serviceName);
            if (sc.Status == ServiceControllerStatus.Running)
            {
                sc.Stop();
                sc.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(30));
                LogService.Info("AdminService", $"Dienst gestoppt: {serviceName}");
                return true;
            }
            return false;
        }
        catch (Exception ex)
        {
            LogService.Error("AdminService", $"Stop-Fehler {serviceName}: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Holt laufende Prozesse
    /// </summary>
    public List<ProcessInfo> GetProcesses()
    {
        return Process.GetProcesses()
            .Select(p => new ProcessInfo
            {
                Id = p.Id,
                Name = p.ProcessName,
                MemoryMB = p.WorkingSet64 / (1024 * 1024),
                Status = p.Responding ? "Running" : "Not Responding"
            })
            .OrderByDescending(p => p.MemoryMB)
            .Take(50)
            .ToList();
    }

    /// <summary>
    /// Führt Ping aus
    /// </summary>
    public async Task<(bool Success, long RoundtripMs, string Status)> PingAsync(string host)
    {
        try
        {
            using var ping = new Ping();
            var reply = await ping.SendPingAsync(host, 5000);
            return (reply.Status == IPStatus.Success, reply.RoundtripTime, reply.Status.ToString());
        }
        catch (Exception ex)
        {
            return (false, 0, ex.Message);
        }
    }

    /// <summary>
    /// Führt Netzwerk-Befehl aus und gibt Output zurück
    /// </summary>
    public async Task<string> RunNetworkCommandAsync(string command, string args)
    {
        return await Task.Run(() =>
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = command,
                    Arguments = args,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var process = Process.Start(psi);
                if (process == null) return "Fehler: Prozess konnte nicht gestartet werden";

                // Timeout für lang laufende Befehle (tracert)
                var timeoutTask = Task.Delay(30000);
                var outputTask = process.StandardOutput.ReadToEndAsync();
                var errorTask = process.StandardError.ReadToEndAsync();

                process.WaitForExit(30000);

                var output = outputTask.Result;
                var error = errorTask.Result;

                if (!string.IsNullOrEmpty(error) && string.IsNullOrEmpty(output))
                    return $"Fehler: {error}";

                return string.IsNullOrEmpty(output) ? "Keine Ausgabe" : output.Trim();
            }
            catch (Exception ex)
            {
                LogService.Error("AdminService", $"Network-Command Fehler: {ex.Message}");
                return $"Fehler: {ex.Message}";
            }
        });
    }

    /// <summary>
    /// Öffnet Windows-Tool
    /// </summary>
    public void OpenTool(string tool)
    {
        var toolPath = tool.ToLower() switch
        {
            "taskmgr" => "taskmgr.exe",
            "devmgmt" => "devmgmt.msc",
            "services" => "services.msc",
            "diskmgmt" => "diskmgmt.msc",
            "cmd" => "cmd.exe",
            "powershell" => "powershell.exe",
            "control" => "control.exe",
            "ncpa" => "ncpa.cpl",
            "cleanmgr" => "cleanmgr.exe",
            _ => tool
        };

        try
        {
            Process.Start(new ProcessStartInfo(toolPath) { UseShellExecute = true });
            LogService.Info("AdminService", $"Tool geöffnet: {toolPath}");
        }
        catch (Exception ex)
        {
            LogService.Error("AdminService", $"Tool-Fehler: {ex.Message}");
        }
    }

    /// <summary>
    /// Öffnet Windows-Tool als Admin
    /// </summary>
    public void OpenToolAsAdmin(string tool)
    {
        var toolPath = tool.ToLower() switch
        {
            "powershell" => "powershell.exe",
            "cmd" => "cmd.exe",
            "cleanmgr" => "cleanmgr.exe",
            _ => tool
        };

        try
        {
            Process.Start(new ProcessStartInfo(toolPath) 
            { 
                UseShellExecute = true,
                Verb = "runas"
            });
            LogService.Info("AdminService", $"Tool als Admin geöffnet: {toolPath}");
        }
        catch (Exception ex)
        {
            LogService.Error("AdminService", $"Admin-Tool-Fehler: {ex.Message}");
        }
    }

    #region Sysinternals

    private static readonly string SysinternalsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "sgit-remoteAdmin", "Sysinternals");

    private const string SysinternalsDownloadUrl = 
        "https://download.sysinternals.com/files/SysinternalsSuite.zip";

    /// <summary>
    /// Startet ein Sysinternals Tool (lädt bei Bedarf herunter)
    /// </summary>
    public async Task<(bool Success, string Message)> LaunchSysinternalsToolAsync(string tool64, string tool32)
    {
        try
        {
            // Prüfe ob Sysinternals existiert
            if (!Directory.Exists(SysinternalsPath) || !Directory.GetFiles(SysinternalsPath, "*.exe").Any())
            {
                var downloadResult = await DownloadSysinternalsAsync();
                if (!downloadResult.Success)
                    return downloadResult;
            }

            // Finde das Tool (64-bit bevorzugt)
            var toolPath = Path.Combine(SysinternalsPath, tool64);
            if (!File.Exists(toolPath))
            {
                toolPath = Path.Combine(SysinternalsPath, tool32);
            }

            if (!File.Exists(toolPath))
            {
                return (false, $"Tool nicht gefunden: {tool64}");
            }

            // Starte das Tool
            Process.Start(new ProcessStartInfo(toolPath) { UseShellExecute = true });
            LogService.Info("AdminService", $"Sysinternals gestartet: {toolPath}");
            return (true, "OK");
        }
        catch (Exception ex)
        {
            LogService.Error("AdminService", $"Sysinternals-Fehler: {ex.Message}");
            return (false, ex.Message);
        }
    }

    /// <summary>
    /// Lädt Sysinternals Suite herunter
    /// </summary>
    private async Task<(bool Success, string Message)> DownloadSysinternalsAsync()
    {
        try
        {
            LogService.Info("AdminService", "Lade Sysinternals Suite herunter...");

            // Erstelle Verzeichnis
            Directory.CreateDirectory(SysinternalsPath);

            var zipPath = Path.Combine(SysinternalsPath, "SysinternalsSuite.zip");

            // Download
            using var client = new HttpClient();
            client.Timeout = TimeSpan.FromMinutes(5);
            var response = await client.GetAsync(SysinternalsDownloadUrl);
            response.EnsureSuccessStatusCode();

            await using var fs = File.Create(zipPath);
            await response.Content.CopyToAsync(fs);
            fs.Close();

            // Entpacken
            ZipFile.ExtractToDirectory(zipPath, SysinternalsPath, true);

            // Cleanup
            File.Delete(zipPath);

            LogService.Info("AdminService", "Sysinternals Suite installiert");
            return (true, "Sysinternals installiert");
        }
        catch (Exception ex)
        {
            LogService.Error("AdminService", $"Download-Fehler: {ex.Message}");
            return (false, $"Download fehlgeschlagen: {ex.Message}");
        }
    }

    #endregion

    #region Cleanup

    /// <summary>
    /// Führt Cleanup im User-Context aus
    /// </summary>
    public async Task<string> CleanupAsync(CleanupType type)
    {
        return await Task.Run(() =>
        {
            long freedBytes = 0;
            int deletedFiles = 0;

            try
            {
                switch (type)
                {
                    case CleanupType.UserTemp:
                        (deletedFiles, freedBytes) = CleanDirectory(Path.GetTempPath());
                        break;

                    case CleanupType.OldDownloads:
                        var downloads = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
                        (deletedFiles, freedBytes) = CleanOldFiles(downloads, 30);
                        break;

                    case CleanupType.BrowserCache:
                        (deletedFiles, freedBytes) = CleanBrowserCaches();
                        break;

                    case CleanupType.RecycleBin:
                        EmptyRecycleBinNative();
                        return "✓ Papierkorb geleert";

                    case CleanupType.RecentFiles:
                        var recent = Environment.GetFolderPath(Environment.SpecialFolder.Recent);
                        (deletedFiles, freedBytes) = CleanDirectory(recent);
                        break;

                    case CleanupType.ThumbnailCache:
                        var thumbCache = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), 
                            "Microsoft", "Windows", "Explorer");
                        (deletedFiles, freedBytes) = CleanFiles(thumbCache, "thumbcache_*.db");
                        break;
                }

                var freedMB = freedBytes / (1024.0 * 1024.0);
                LogService.Info("AdminService", $"Cleanup {type}: {deletedFiles} Dateien, {freedMB:F1} MB");
                return $"✓ {deletedFiles} Dateien gelöscht ({freedMB:F1} MB)";
            }
            catch (Exception ex)
            {
                LogService.Error("AdminService", $"Cleanup-Fehler: {ex.Message}");
                return $"✗ Fehler: {ex.Message}";
            }
        });
    }

    /// <summary>
    /// Führt Cleanup im Admin-Context aus
    /// </summary>
    public async Task<string> CleanupAsAdminAsync(CleanupType type)
    {
        return await Task.Run(() =>
        {
            try
            {
                string script = type switch
                {
                    CleanupType.WindowsTemp => "Remove-Item -Path 'C:\\Windows\\Temp\\*' -Recurse -Force -ErrorAction SilentlyContinue; Write-Host 'Windows Temp bereinigt'",
                    CleanupType.Prefetch => "Remove-Item -Path 'C:\\Windows\\Prefetch\\*' -Force -ErrorAction SilentlyContinue; Write-Host 'Prefetch bereinigt'",
                    CleanupType.WindowsUpdate => "Stop-Service -Name wuauserv -Force -ErrorAction SilentlyContinue; Remove-Item -Path 'C:\\Windows\\SoftwareDistribution\\Download\\*' -Recurse -Force -ErrorAction SilentlyContinue; Start-Service -Name wuauserv; Write-Host 'Windows Update Cache bereinigt'",
                    _ => ""
                };

                if (string.IsNullOrEmpty(script))
                    return "✗ Unbekannter Cleanup-Typ";

                var psi = new ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = $"-NoProfile -ExecutionPolicy Bypass -Command \"{script}\"",
                    UseShellExecute = true,
                    Verb = "runas"
                };

                Process.Start(psi);
                LogService.Info("AdminService", $"Admin-Cleanup gestartet: {type}");
                return $"✓ {type} wird ausgeführt (Admin-Fenster)";
            }
            catch (Exception ex)
            {
                LogService.Error("AdminService", $"Admin-Cleanup-Fehler: {ex.Message}");
                return $"✗ Fehler: {ex.Message}";
            }
        });
    }

    private (int files, long bytes) CleanDirectory(string path)
    {
        int files = 0;
        long bytes = 0;

        if (!Directory.Exists(path)) return (0, 0);

        foreach (var file in Directory.GetFiles(path, "*", SearchOption.AllDirectories))
        {
            try
            {
                var fi = new FileInfo(file);
                bytes += fi.Length;
                fi.Delete();
                files++;
            }
            catch { /* Datei in Verwendung */ }
        }

        foreach (var dir in Directory.GetDirectories(path))
        {
            try { Directory.Delete(dir, true); }
            catch { }
        }

        return (files, bytes);
    }

    private (int files, long bytes) CleanOldFiles(string path, int daysOld)
    {
        int files = 0;
        long bytes = 0;
        var cutoff = DateTime.Now.AddDays(-daysOld);

        if (!Directory.Exists(path)) return (0, 0);

        foreach (var file in Directory.GetFiles(path))
        {
            try
            {
                var fi = new FileInfo(file);
                if (fi.LastWriteTime < cutoff)
                {
                    bytes += fi.Length;
                    fi.Delete();
                    files++;
                }
            }
            catch { }
        }

        return (files, bytes);
    }

    private (int files, long bytes) CleanFiles(string path, string pattern)
    {
        int files = 0;
        long bytes = 0;

        if (!Directory.Exists(path)) return (0, 0);

        foreach (var file in Directory.GetFiles(path, pattern))
        {
            try
            {
                var fi = new FileInfo(file);
                bytes += fi.Length;
                fi.Delete();
                files++;
            }
            catch { }
        }

        return (files, bytes);
    }

    private (int files, long bytes) CleanBrowserCaches()
    {
        int totalFiles = 0;
        long totalBytes = 0;
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

        // Chrome
        var chromePath = Path.Combine(localAppData, "Google", "Chrome", "User Data", "Default", "Cache");
        var (f, b) = CleanDirectory(chromePath);
        totalFiles += f; totalBytes += b;

        // Edge
        var edgePath = Path.Combine(localAppData, "Microsoft", "Edge", "User Data", "Default", "Cache");
        (f, b) = CleanDirectory(edgePath);
        totalFiles += f; totalBytes += b;

        // Firefox
        var firefoxPath = Path.Combine(localAppData, "Mozilla", "Firefox", "Profiles");
        if (Directory.Exists(firefoxPath))
        {
            foreach (var profile in Directory.GetDirectories(firefoxPath))
            {
                var cache = Path.Combine(profile, "cache2");
                (f, b) = CleanDirectory(cache);
                totalFiles += f; totalBytes += b;
            }
        }

        return (totalFiles, totalBytes);
    }

    [System.Runtime.InteropServices.DllImport("Shell32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
    private static extern uint SHEmptyRecycleBin(IntPtr hwnd, string pszRootPath, uint dwFlags);

    private void EmptyRecycleBinNative()
    {
        const uint SHERB_NOCONFIRMATION = 0x00000001;
        const uint SHERB_NOPROGRESSUI = 0x00000002;
        const uint SHERB_NOSOUND = 0x00000004;
        SHEmptyRecycleBin(IntPtr.Zero, null!, SHERB_NOCONFIRMATION | SHERB_NOPROGRESSUI | SHERB_NOSOUND);
    }

    #endregion

    #region Network Scanner

    /// <summary>
    /// Scannt Subnet nach aktiven Geräten
    /// </summary>
    public async IAsyncEnumerable<NetworkDevice> ScanNetworkAsync(
        string subnet, 
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct = default)
    {
        var tasks = new List<Task<NetworkDevice?>>();
        
        // Parallel Pings für 1-254
        for (int i = 1; i <= 254; i++)
        {
            if (ct.IsCancellationRequested) yield break;
            
            var ip = $"{subnet}.{i}";
            tasks.Add(PingAndResolveAsync(ip, ct));
        }

        // Ergebnisse sammeln sobald verfügbar
        while (tasks.Count > 0)
        {
            var completed = await Task.WhenAny(tasks);
            tasks.Remove(completed);
            
            var result = await completed;
            if (result != null)
            {
                yield return result;
            }
        }
    }

    private async Task<NetworkDevice?> PingAndResolveAsync(string ip, CancellationToken ct)
    {
        try
        {
            using var ping = new Ping();
            var reply = await ping.SendPingAsync(ip, 500);
            
            if (reply.Status != IPStatus.Success) return null;

            var device = new NetworkDevice
            {
                IpAddress = ip,
                ResponseTime = (int)reply.RoundtripTime
            };

            // MAC aus ARP holen
            device.MacAddress = GetMacFromArp(ip);

            // Hostname auflösen (mit Timeout)
            try
            {
                var hostTask = Dns.GetHostEntryAsync(ip);
                if (await Task.WhenAny(hostTask, Task.Delay(1000, ct)) == hostTask)
                {
                    device.Hostname = hostTask.Result.HostName;
                }
            }
            catch { /* Hostname nicht auflösbar */ }

            return device;
        }
        catch
        {
            return null;
        }
    }

    private string GetMacFromArp(string ip)
    {
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = "arp",
                Arguments = $"-a {ip}",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = Process.Start(psi);
            if (process == null) return "";

            var output = process.StandardOutput.ReadToEnd();
            process.WaitForExit(1000);

            // Parse ARP output für MAC
            var lines = output.Split('\n');
            foreach (var line in lines)
            {
                if (line.Contains(ip))
                {
                    var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length >= 2)
                    {
                        // MAC ist normalerweise das zweite Element
                        var mac = parts.FirstOrDefault(p => 
                            p.Contains('-') && p.Length >= 11);
                        if (!string.IsNullOrEmpty(mac))
                            return mac.ToUpper();
                    }
                }
            }
        }
        catch { }
        return "";
    }

    #endregion

    #region PSExec

    /// <summary>
    /// Führt PSExec-Befehl aus
    /// </summary>
    public async Task<string> RunPsExecAsync(string remoteHost, string? user, string command, bool interactive = false)
    {
        return await Task.Run(() =>
        {
            try
            {
                var psExecPath = GetPsExecPath();
                if (string.IsNullOrEmpty(psExecPath))
                    return "✗ PsExec nicht gefunden. Bitte Sysinternals herunterladen.";

                // Argumente aufbauen
                var args = $"\\\\{remoteHost} -accepteula";
                
                if (!string.IsNullOrWhiteSpace(user))
                    args += $" -u {user}";

                if (interactive)
                    args += " -i";

                args += $" {command}";

                var psi = new ProcessStartInfo
                {
                    FileName = psExecPath,
                    Arguments = args,
                    UseShellExecute = interactive,
                    CreateNoWindow = !interactive,
                    RedirectStandardOutput = !interactive,
                    RedirectStandardError = !interactive
                };

                if (interactive)
                {
                    Process.Start(psi);
                    return $"✓ Verbindung zu {remoteHost} gestartet";
                }

                using var process = Process.Start(psi);
                if (process == null) return "✗ Prozess konnte nicht gestartet werden";

                var output = process.StandardOutput.ReadToEnd();
                var error = process.StandardError.ReadToEnd();
                process.WaitForExit(30000);

                if (!string.IsNullOrEmpty(error) && string.IsNullOrEmpty(output))
                    return $"✗ {error.Trim()}";

                return string.IsNullOrEmpty(output) 
                    ? $"✓ Befehl ausgeführt auf {remoteHost}" 
                    : $"✓ {output.Trim()}";
            }
            catch (Exception ex)
            {
                LogService.Error("AdminService", $"PSExec Fehler: {ex.Message}");
                return $"✗ Fehler: {ex.Message}";
            }
        });
    }

    /// <summary>
    /// Findet PSExec.exe
    /// </summary>
    private string? GetPsExecPath()
    {
        var localPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "sgit-remoteAdmin", "Sysinternals", "PsExec.exe");
        
        if (File.Exists(localPath))
            return localPath;

        // Alternativ: PsExec64.exe
        var localPath64 = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "sgit-remoteAdmin", "Sysinternals", "PsExec64.exe");
        
        if (File.Exists(localPath64))
            return localPath64;

        return null;
    }

    #endregion
}

/// <summary>
/// Cleanup-Typen
/// </summary>
public enum CleanupType
{
    UserTemp,
    OldDownloads,
    BrowserCache,
    RecycleBin,
    RecentFiles,
    ThumbnailCache,
    WindowsTemp,
    Prefetch,
    WindowsUpdate
}
