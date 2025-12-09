// ═══════════════════════════════════════════════════════
// MainWindow.xaml.cs - v1.0
// ═══════════════════════════════════════════════════════

using System.Windows;
using BilderrahmenAdmin.Services;

namespace BilderrahmenAdmin.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        
        // Fensterposition aus Settings laden
        LoadWindowPosition();
        
        Closing += MainWindow_Closing;
    }

    private void LoadWindowPosition()
    {
        var settings = App.ConfigService.Settings.Window;
        
        if (settings.RememberPosition)
        {
            Width = settings.Width;
            Height = settings.Height;
            Left = settings.Left;
            Top = settings.Top;
        }
    }

    private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        // Fensterposition speichern
        App.ConfigService.UpdateWindowSettings(
            ActualWidth, 
            ActualHeight, 
            Left, 
            Top
        );
        
        LogService.Info("MainWindow", "Fenster geschlossen");
    }
}
