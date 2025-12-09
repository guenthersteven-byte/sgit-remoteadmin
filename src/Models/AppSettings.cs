// ═══════════════════════════════════════════════════════
// AppSettings.cs - v1.0
// ═══════════════════════════════════════════════════════
// 
// Projekt: Bilderrahmen-WindowsAdmin
// Zweck: Konfigurationsmodell für appsettings.json
// Erstellt: 2025-12-09
// 
// ═══════════════════════════════════════════════════════

namespace BilderrahmenAdmin.Models;

/// <summary>
/// Root-Konfiguration - entspricht appsettings.json
/// </summary>
public class AppSettings
{
    public PlayerSettings Player { get; set; } = new();
    public AdminSettings Admin { get; set; } = new();
    public ThemeSettings Theme { get; set; } = new();
    public WindowSettings Window { get; set; } = new();
    public LoggingSettings Logging { get; set; } = new();
}

/// <summary>
/// Bilderrahmen-Player Einstellungen
/// </summary>
public class PlayerSettings
{
    public string MediaPath { get; set; } = @"C:\Users\SG\Pictures\Bilderrahmen";
    public string[] SupportedExtensions { get; set; } = [".jpg", ".jpeg", ".png", ".gif", ".mp4", ".mkv", ".avi"];
    public int IntervalSeconds { get; set; } = 10;
    public bool SoundEnabled { get; set; } = false;
    public bool Shuffle { get; set; } = false;
    public string TransitionEffect { get; set; } = "Fade";
    public string StretchMode { get; set; } = "Uniform";
    public bool ShowFilename { get; set; } = false;
}

/// <summary>
/// Admin-Tool Einstellungen
/// </summary>
public class AdminSettings
{
    public bool ShowSystemTray { get; set; } = true;
    public bool StartMinimized { get; set; } = false;
    public bool AutoStart { get; set; } = false;
    public bool CheckUpdates { get; set; } = false;
}

/// <summary>
/// Theme / Branding Einstellungen
/// </summary>
public class ThemeSettings
{
    public string Name { get; set; } = "sgiT";
    public string PrimaryColor { get; set; } = "#1A3503";
    public string AccentColor { get; set; } = "#43D240";
    public bool DarkMode { get; set; } = true;
}

/// <summary>
/// Fenster-Einstellungen
/// </summary>
public class WindowSettings
{
    public bool RememberPosition { get; set; } = true;
    public double Width { get; set; } = 1024;
    public double Height { get; set; } = 768;
    public double Left { get; set; } = 100;
    public double Top { get; set; } = 100;
}

/// <summary>
/// Logging-Einstellungen
/// </summary>
public class LoggingSettings
{
    public string LogLevel { get; set; } = "Information";
    public string LogPath { get; set; } = "logs/app.log";
    public int MaxFileSizeMB { get; set; } = 10;
    public int RetainDays { get; set; } = 7;
}
