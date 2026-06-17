using System;
using System.Collections.Generic;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using VoiceFrameApp.Models;

namespace VoiceFrameApp.ViewModels;

public partial class CharacterViewModel : ViewModelBase, IDisposable
{
    private readonly Bitmap?[] _frames;
    private readonly Bitmap?[] _blinkFrames;
    private readonly double _blinkFrequency;
    private readonly DispatcherTimer _talkTimer;
    private readonly DispatcherTimer _blinkTimer;
    private readonly DispatcherTimer _blinkEndTimer;
    private readonly Random _random = new();
    private int _frameIndex;
    private bool _isBlinking;

    [ObservableProperty]
    private Bitmap? _currentImage;

    public CharacterViewModel(CharacterImages images)
    {
        (_frames, _blinkFrames) = BuildFrames(images);
        _blinkFrequency = Math.Clamp(images.BlinkProbability, 0.0f, 2.0f);

        _talkTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(150) };
        _talkTimer.Tick += OnTalkTimerTick;

        _blinkTimer = new DispatcherTimer();
        _blinkTimer.Tick += OnBlinkTimerTick;

        _blinkEndTimer = new DispatcherTimer();
        _blinkEndTimer.Tick += OnBlinkEndTimerTick;

        _frameIndex = FirstAvailableFrameIndex();
        CurrentImage = _frames[_frameIndex];

        if (HasBlinkFrames)
            ScheduleNextBlink();
    }

    private bool HasBlinkFrames => Array.Exists(_blinkFrames, frame => frame is not null);
    private bool HasFrames => Array.Exists(_frames, frame => frame is not null);

    public void SetSpeaking(bool isSpeaking)
    {
        if (isSpeaking)
        {
            if (!_talkTimer.IsEnabled)
            {
                _frameIndex = FirstAvailableFrameIndex();
                _talkTimer.Start();
            }
        }
        else
        {
            _talkTimer.Stop();
            _frameIndex = FirstAvailableFrameIndex();
            if (!_isBlinking)
                CurrentImage = _frames[_frameIndex];
        }
    }

    private void OnTalkTimerTick(object? sender, EventArgs e)
    {
        _frameIndex = NextFrame();

        if (!_isBlinking)
            CurrentImage = _frames[_frameIndex];
        _talkTimer.Interval = TimeSpan.FromMilliseconds(_random.Next(80, 250));
    }

    private void OnBlinkTimerTick(object? sender, EventArgs e)
    {
        _blinkTimer.Stop();

        var blinkFrame = _blinkFrames[_frameIndex];
        if (blinkFrame is null || _random.NextDouble() > BlinkChance)
        {
            ScheduleNextBlink();
            return;
        }

        _isBlinking = true;
        CurrentImage = blinkFrame;
        _blinkEndTimer.Interval = TimeSpan.FromMilliseconds(_random.Next(90, 170));
        _blinkEndTimer.Start();
    }

    private void OnBlinkEndTimerTick(object? sender, EventArgs e)
    {
        _blinkEndTimer.Stop();
        _isBlinking = false;
        CurrentImage = _frames[_frameIndex];
        ScheduleNextBlink();
    }

    private void ScheduleNextBlink()
    {
        if (!HasBlinkFrames || _blinkFrequency <= 0.0) return;

        _blinkTimer.Interval = TimeSpan.FromMilliseconds(
            _random.Next(ScaledBlinkInterval(2500), ScaledBlinkInterval(6500)));
        _blinkTimer.Start();
    }

    private double BlinkChance => Math.Min(1.0, _blinkFrequency);

    private int ScaledBlinkInterval(int milliseconds)
    {
        if (_blinkFrequency <= 1.0)
            return milliseconds;

        var acceleration = 1.0 + ((_blinkFrequency - 1.0) * 2.5);
        return Math.Max(250, (int)(milliseconds / acceleration));
    }

    private int NextFrame()
    {
        if (!HasFrames)
            return _frameIndex;

        // Closed (index 0) の重みを 1、それ以外を 3 にして選択確率を下げる
        int totalWeight = 0;
        for (int i = 0; i < _frames.Length; i++)
        {
            if (_frames[i] is null) continue;
            if (i == _frameIndex) continue;
            totalWeight += i == 0 ? 1 : 3;
        }

        if (totalWeight == 0)
            return _frameIndex;

        int roll = _random.Next(totalWeight);
        int cumulative = 0;
        for (int i = 0; i < _frames.Length; i++)
        {
            if (_frames[i] is null) continue;
            if (i == _frameIndex) continue;
            cumulative += i == 0 ? 1 : 3;
            if (roll < cumulative) return i;
        }

        return FirstAvailableFrameIndex();
    }

    private int FirstAvailableFrameIndex()
    {
        for (int i = 0; i < _frames.Length; i++)
        {
            if (_frames[i] is not null)
                return i;
        }

        return 0;
    }

    public void Dispose()
    {
        _talkTimer.Stop();
        _talkTimer.Tick -= OnTalkTimerTick;
        _blinkTimer.Stop();
        _blinkTimer.Tick -= OnBlinkTimerTick;
        _blinkEndTimer.Stop();
        _blinkEndTimer.Tick -= OnBlinkEndTimerTick;
    }

    private static (Bitmap?[] Frames, Bitmap?[] BlinkFrames) BuildFrames(CharacterImages images)
    {
        var frames = new[]
        {
            LoadOptionalBitmap(images.ClosedImagePath),
            LoadOptionalBitmap(images.HalfOpenImagePath),
            LoadOptionalBitmap(images.OpenImagePath),
        };
        var blinkFrames = new[]
        {
            LoadOptionalBitmap(images.BlinkClosedImagePath),
            LoadOptionalBitmap(images.BlinkHalfOpenImagePath),
            LoadOptionalBitmap(images.BlinkOpenImagePath),
        };

        return (frames, blinkFrames);
    }

    private static Bitmap? LoadOptionalBitmap(string? path)
        => string.IsNullOrEmpty(path) ? null : LoadBitmap(path);

    private static Bitmap LoadBitmap(string path)
    {
        if (path.StartsWith("avares://"))
        {
            using var stream = AssetLoader.Open(new Uri(path));
            return new Bitmap(stream);
        }

        return new Bitmap(path);
    }
}
