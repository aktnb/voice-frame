using System;

namespace VoiceFrameApp.Services;

public interface IVoiceActivityDetector
{
    event Action<bool>? SpeakingChanged;
    event Action<float>? VolumeChanged;

    float Threshold { get; set; }

    void Start();
    void Stop();
}