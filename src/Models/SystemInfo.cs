// ═══════════════════════════════════════════════════════
// SystemInfo.cs - v1.0
// ═══════════════════════════════════════════════════════
// 
// Projekt: Bilderrahmen-WindowsAdmin
// Zweck: Models für System-Informationen (Admin-Tool)
// Erstellt: 2025-12-09
// 
// ═══════════════════════════════════════════════════════

namespace BilderrahmenAdmin.Models;

/// <summary>
/// System-Informationen
/// </summary>
public class SystemInfo
{
    public string ComputerName { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string OsVersion { get; set; } = string.Empty;
    public string OsBuild { get; set; } = string.Empty;
    public string DomainInfo { get; set; } = string.Empty;
    public string LogonServer { get; set; } = string.Empty;
    public string JoinType { get; set; } = string.Empty;
    public int ProcessorCount { get; set; }
    public string ProcessorName { get; set; } = string.Empty;
    public long TotalMemoryMB { get; set; }
    public long AvailableMemoryMB { get; set; }
    public double MemoryUsagePercent { get; set; }
    public TimeSpan Uptime { get; set; }
    public List<DiskInfo> Disks { get; set; } = [];
    public List<NetworkInfo> Networks { get; set; } = [];
}

/// <summary>
/// Festplatten-Informationen
/// </summary>
public class DiskInfo
{
    public string Name { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string DriveType { get; set; } = string.Empty;
    public string FileSystem { get; set; } = string.Empty;
    public long TotalSizeGB { get; set; }
    public long FreeSpaceGB { get; set; }
    public double UsagePercent { get; set; }
}

/// <summary>
/// Netzwerk-Informationen
/// </summary>
public class NetworkInfo
{
    public string Name { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;
    public string MacAddress { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public long SpeedMbps { get; set; }
}

/// <summary>
/// Windows-Dienst Informationen
/// </summary>
public class ServiceInfo
{
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string StartType { get; set; } = string.Empty;
    public string Account { get; set; } = string.Empty;
}

/// <summary>
/// Prozess-Informationen
/// </summary>
public class ProcessInfo
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double CpuPercent { get; set; }
    public long MemoryMB { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
}

/// <summary>
/// Gefundenes Netzwerk-Gerät
/// </summary>
public class NetworkDevice
{
    public string IpAddress { get; set; } = string.Empty;
    public string MacAddress { get; set; } = string.Empty;
    public string Hostname { get; set; } = string.Empty;
    public int ResponseTime { get; set; }
}
