// ═══════════════════════════════════════════════════════
// ViewModelBase.cs - v1.0
// ═══════════════════════════════════════════════════════
// 
// Projekt: Bilderrahmen-WindowsAdmin
// Zweck: Basisklasse für alle ViewModels (MVVM)
// Erstellt: 2025-12-09
// 
// ═══════════════════════════════════════════════════════

using CommunityToolkit.Mvvm.ComponentModel;

namespace BilderrahmenAdmin.Helpers;

/// <summary>
/// Basisklasse für alle ViewModels
/// Nutzt CommunityToolkit.Mvvm für INotifyPropertyChanged
/// </summary>
public abstract class ViewModelBase : ObservableObject
{
    private bool _isBusy;
    private string _statusMessage = string.Empty;

    /// <summary>
    /// Zeigt an ob gerade eine Operation läuft
    /// </summary>
    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    /// <summary>
    /// Status-Nachricht für die UI
    /// </summary>
    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    /// <summary>
    /// Setzt Status-Nachricht und IsBusy
    /// </summary>
    protected void SetStatus(string message, bool busy = false)
    {
        StatusMessage = message;
        IsBusy = busy;
    }

    /// <summary>
    /// Wird aufgerufen wenn die View geladen wird
    /// </summary>
    public virtual void OnLoaded() { }

    /// <summary>
    /// Wird aufgerufen wenn die View entladen wird
    /// </summary>
    public virtual void OnUnloaded() { }
}
