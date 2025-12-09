// ═══════════════════════════════════════════════════════
// ConfigService.cs - v1.0
// ═══════════════════════════════════════════════════════
// 
// Projekt: Bilderrahmen-WindowsAdmin
// Zweck: Lädt und verwaltet die Konfiguration
// Erstellt: 2025-12-09
// 
// ═══════════════════════════════════════════════════════

using System.IO;
using Microsoft.Extensions.Configuration;
using BilderrahmenAdmin.Models;
using System.Text.Json;

namespace BilderrahmenAdmin.Services;

/// <summary>
/// Service für Konfigurations-Management
/// </summary>
public class ConfigService
{
    private readonly IConfiguration _configuration;
    private readonly string _configPath;
    
    public AppSettings Settings { get; set; }

    public ConfigService(IConfiguration configuration)
    {
        _configuration = configuration;
        _configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
        Settings = new AppSettings();
        LoadSettings();
    }

    /// <summary>
    /// Lädt Einstellungen aus appsettings.json
    /// </summary>
    public void LoadSettings()
    {
        try
        {
            _configuration.Bind(Settings);
            LogService.Debug("ConfigService", "Settings geladen");
        }
        catch (Exception ex)
        {
            LogService.Error("ConfigService", $"Fehler beim Laden der Settings: {ex.Message}");
            Settings = new AppSettings(); // Fallback auf Defaults
        }
    }

    /// <summary>
    /// Speichert aktuelle Einstellungen in appsettings.json
    /// </summary>
    public bool SaveSettings()
    {
        try
        {
            var options = new JsonSerializerOptions 
            { 
                WriteIndented = true 
            };
            
            var json = JsonSerializer.Serialize(Settings, options);
            File.WriteAllText(_configPath, json);
            
            LogService.Info("ConfigService", "Settings gespeichert");
            return true;
        }
        catch (Exception ex)
        {
            LogService.Error("ConfigService", $"Fehler beim Speichern: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Aktualisiert Player-Einstellungen
    /// </summary>
    public void UpdatePlayerSettings(Action<PlayerSettings> updateAction)
    {
        updateAction(Settings.Player);
        SaveSettings();
    }

    /// <summary>
    /// Aktualisiert Window-Einstellungen
    /// </summary>
    public void UpdateWindowSettings(double width, double height, double left, double top)
    {
        if (Settings.Window.RememberPosition)
        {
            Settings.Window.Width = width;
            Settings.Window.Height = height;
            Settings.Window.Left = left;
            Settings.Window.Top = top;
            SaveSettings();
        }
    }
}
