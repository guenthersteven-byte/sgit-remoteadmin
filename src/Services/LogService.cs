// ═══════════════════════════════════════════════════════
// LogService.cs - v1.0
// ═══════════════════════════════════════════════════════
// 
// Projekt: Bilderrahmen-WindowsAdmin
// Zweck: Einfaches Logging-System
// Erstellt: 2025-12-09
// 
// ═══════════════════════════════════════════════════════

using System.IO;

namespace BilderrahmenAdmin.Services;

/// <summary>
/// Statischer Logging-Service
/// </summary>
public static class LogService
{
    private static string _logPath = "logs/app.log";
    private static readonly object _lock = new();

    /// <summary>
    /// Initialisiert den Log-Service
    /// </summary>
    public static void Initialize(string logPath)
    {
        _logPath = logPath;
        
        // Sicherstellen dass Log-Verzeichnis existiert
        var logDir = Path.GetDirectoryName(logPath);
        if (!string.IsNullOrEmpty(logDir) && !Directory.Exists(logDir))
        {
            Directory.CreateDirectory(logDir);
        }
    }

    /// <summary>
    /// Schreibt Info-Log
    /// </summary>
    public static void Info(string context, string message)
    {
        WriteLog("INFO", context, message);
    }

    /// <summary>
    /// Schreibt Debug-Log
    /// </summary>
    public static void Debug(string context, string message)
    {
        #if DEBUG
        WriteLog("DEBUG", context, message);
        #endif
    }

    /// <summary>
    /// Schreibt Warning-Log
    /// </summary>
    public static void Warning(string context, string message)
    {
        WriteLog("WARN", context, message);
    }

    /// <summary>
    /// Schreibt Error-Log
    /// </summary>
    public static void Error(string context, string message)
    {
        WriteLog("ERROR", context, message);
    }

    /// <summary>
    /// Schreibt Exception-Log
    /// </summary>
    public static void Exception(string context, Exception ex)
    {
        WriteLog("ERROR", context, $"{ex.Message}\n{ex.StackTrace}");
    }

    /// <summary>
    /// Interne Log-Schreibfunktion (Thread-safe)
    /// </summary>
    private static void WriteLog(string level, string context, string message)
    {
        try
        {
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var logEntry = $"[{timestamp}] [{level}] [{context}] {message}";

            lock (_lock)
            {
                File.AppendAllText(_logPath, logEntry + Environment.NewLine);
            }

            // Auch in Debug-Output schreiben
            System.Diagnostics.Debug.WriteLine(logEntry);
        }
        catch
        {
            // Logging sollte nie die App crashen
        }
    }
}
