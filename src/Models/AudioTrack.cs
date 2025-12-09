// ═══════════════════════════════════════════════════════
// AudioTrack.cs - v1.0
// ═══════════════════════════════════════════════════════

namespace BilderrahmenAdmin.Models;

/// <summary>
/// Audio-Track Informationen
/// </summary>
public class AudioTrack
{
    public int TrackNumber { get; set; }
    public string FullPath { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Artist { get; set; } = string.Empty;
    public string Album { get; set; } = string.Empty;
    public TimeSpan Duration { get; set; }
    
    public string DurationText => Duration.TotalHours >= 1 
        ? Duration.ToString(@"h\:mm\:ss") 
        : Duration.ToString(@"m\:ss");
}
