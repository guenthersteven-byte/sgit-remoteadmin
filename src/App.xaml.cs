// ═══════════════════════════════════════════════════════
// App.xaml.cs - v1.0
// ═══════════════════════════════════════════════════════
// 
// Projekt: Bilderrahmen-WindowsAdmin
// Zweck: Application Entry Point und Konfiguration
// Erstellt: 2025-12-09
// 
// ═══════════════════════════════════════════════════════

using System.Windows;
using Microsoft.Extensions.Configuration;
using BilderrahmenAdmin.Services;

namespace BilderrahmenAdmin;

public partial class App : Application
{
    public static IConfiguration Configuration { get; private set; } = null!;
    public static ConfigService ConfigService { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Konfiguration laden
        var builder = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

        Configuration = builder.Build();
        ConfigService = new ConfigService(Configuration);

        // Logging initialisieren
        LogService.Initialize(ConfigService.Settings.Logging.LogPath);
        LogService.Info("Application", "Bilderrahmen-WindowsAdmin gestartet");
    }

    protected override void OnExit(ExitEventArgs e)
    {
        LogService.Info("Application", "Bilderrahmen-WindowsAdmin beendet");
        base.OnExit(e);
    }
}
