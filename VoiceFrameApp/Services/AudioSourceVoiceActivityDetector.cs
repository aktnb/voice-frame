using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using PortAudioSharp;

namespace VoiceFrameApp.Services;

public class AudioSourceVoiceActivityDetector : IVoiceActivityDetector, IDisposable
{
    public event Action<bool>? SpeakingChanged;
    public event Action<float>? VolumeChanged;

    private static readonly TimeSpan HoldDuration = TimeSpan.FromMilliseconds(400);

    private readonly int _deviceIndex;
    public float Threshold { get; set; }
    private Stream? _stream;
    private Stream.Callback? _callbackRef;
    private bool _isSpeaking;
    private bool _initialized;
    private long _lastActiveTicks;

    /// <summary>
    /// 利用可能な入力デバイスを列挙する。Start() を呼ぶ前に使用する。
    /// </summary>
    public static IReadOnlyList<(int Index, string Name)> GetInputDevices()
    {
        PortAudio.Initialize();
        try
        {
            var result = new List<(int, string)>();
            for (int i = 0; i < PortAudio.DeviceCount; i++)
            {
                DeviceInfo info = PortAudio.GetDeviceInfo(i);
                if (info.maxInputChannels > 0)
                    result.Add((i, info.name));
            }
            return result;
        }
        finally
        {
            PortAudio.Terminate();
        }
    }

    /// <param name="deviceIndex">入力デバイスのインデックス。-1 でシステムデフォルト</param>
    /// <param name="threshold">発話判定 RMS 閾値 (0.0〜1.0)</param>
    public AudioSourceVoiceActivityDetector(int deviceIndex = -1, float threshold = 0.02f)
    {
        _deviceIndex = deviceIndex;
        Threshold = threshold;
    }

    public void Start()
    {
        if (_initialized) return;

        PortAudio.Initialize();
        _initialized = true;

        try
        {
            int device = _deviceIndex < 0 ? PortAudio.DefaultInputDevice : _deviceIndex;
            DeviceInfo deviceInfo = PortAudio.GetDeviceInfo(device);

            StreamParameters inputParams = new()
            {
                device = device,
                channelCount = 1,
                sampleFormat = SampleFormat.Float32,
                suggestedLatency = deviceInfo.defaultLowInputLatency,
            };

            _callbackRef = OnAudioData;
            _stream = new Stream(inputParams, null, 16000, 512, StreamFlags.ClipOff, _callbackRef, IntPtr.Zero);
            _stream.Start();
        }
        catch
        {
            PortAudio.Terminate();
            _initialized = false;
            throw;
        }
    }

    public void Stop()
    {
        _stream?.Stop();
        _stream?.Dispose();
        _stream = null;
        _callbackRef = null;

        if (_isSpeaking)
        {
            _isSpeaking = false;
            SpeakingChanged?.Invoke(false);
        }

        if (_initialized)
        {
            PortAudio.Terminate();
            _initialized = false;
        }
    }

    private StreamCallbackResult OnAudioData(
        IntPtr input, IntPtr output, uint frameCount,
        ref StreamCallbackTimeInfo timeInfo, StreamCallbackFlags statusFlags,
        IntPtr userData)
    {
        float rms = CalculateRms(input, (int)frameCount);

        VolumeChanged?.Invoke(rms);

        if (rms > Threshold)
            Interlocked.Exchange(ref _lastActiveTicks, DateTime.UtcNow.Ticks);

        long elapsed = DateTime.UtcNow.Ticks - Interlocked.Read(ref _lastActiveTicks);
        bool speaking = elapsed < HoldDuration.Ticks;

        if (speaking != _isSpeaking)
        {
            _isSpeaking = speaking;
            SpeakingChanged?.Invoke(_isSpeaking);
        }

        return StreamCallbackResult.Continue;
    }

    private static float CalculateRms(IntPtr buffer, int frameCount)
    {
        var samples = new float[frameCount];
        Marshal.Copy(buffer, samples, 0, frameCount);

        float sum = 0;
        foreach (float s in samples)
            sum += s * s;

        return frameCount > 0 ? MathF.Sqrt(sum / frameCount) : 0f;
    }

    public void Dispose() => Stop();
}
