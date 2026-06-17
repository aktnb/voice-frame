namespace VoiceFrameApp.Models;

public class AppSettings
{
    public string? ClosedImagePath { get; set; }
    public string? HalfOpenImagePath { get; set; }
    public string? OpenImagePath { get; set; }
    public float Threshold { get; set; } = 0.02f;
    public int DeviceIndex { get; set; } = -1;
}
