using System;

namespace VoiceFrameApp.Services;

public interface IVoiceActivityDetector
{
    event Action<bool>? SpeakingChanged;

    void Start();
    void Stop();
}