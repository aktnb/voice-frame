using System;
using System.Threading;

namespace VoiceFrameApp.Services;

public class DummyVoiceActivityDetector : IVoiceActivityDetector
{
    public event Action<bool>? SpeakingChanged;
    public event Action<float>? VolumeChanged;

    public float Threshold { get; set; } = 0.02f;

    private Timer? _timer;
    private bool _isSpeaking;

    public void Start()
    {
        _timer = new Timer(_ =>
        {
            _isSpeaking = !_isSpeaking;
            SpeakingChanged?.Invoke(_isSpeaking);
        }, null, 0, 500);
    }

    public void Stop()
    {
        _timer?.Dispose();
        _timer = null;
    }
}