namespace VoiceFrameApp.Models;

public class CharacterImages
{
    public string? ClosedImagePath { get; set; }
    public string? HalfOpenImagePath { get; set; }
    public string? OpenImagePath { get; set; }
    public string? BlinkClosedImagePath { get; set; }
    public string? BlinkHalfOpenImagePath { get; set; }
    public string? BlinkOpenImagePath { get; set; }
    public float BlinkProbability { get; set; } = 1.0f;
}
