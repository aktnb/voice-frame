using System;
using System.Collections.Generic;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using VoiceFrameApp.Models;

namespace VoiceFrameApp.ViewModels;

public partial class CharacterViewModel : ViewModelBase
{
    private readonly Bitmap[] _frames;
    private readonly DispatcherTimer _talkTimer;
    private readonly Random _random = new();
    private int _frameIndex;

    [ObservableProperty]
    private Bitmap? _currentImage;

    public CharacterViewModel(CharacterImages images)
    {
        _frames = BuildFrames(images);

        _talkTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(150) };
        _talkTimer.Tick += OnTalkTimerTick;

        CurrentImage = _frames[0];
    }

    public void SetSpeaking(bool isSpeaking)
    {
        if (isSpeaking)
        {
            if (!_talkTimer.IsEnabled)
            {
                _frameIndex = 0;
                _talkTimer.Start();
            }
        }
        else
        {
            _talkTimer.Stop();
            _frameIndex = 0;
            CurrentImage = _frames[0];
        }
    }

    private void OnTalkTimerTick(object? sender, EventArgs e)
    {
        _frameIndex = NextFrame();

        CurrentImage = _frames[_frameIndex];
        _talkTimer.Interval = TimeSpan.FromMilliseconds(_random.Next(80, 250));
    }

    private int NextFrame()
    {
        // Closed (index 0) の重みを 1、それ以外を 3 にして選択確率を下げる
        int totalWeight = 0;
        for (int i = 0; i < _frames.Length; i++)
        {
            if (i == _frameIndex) continue;
            totalWeight += i == 0 ? 1 : 3;
        }

        int roll = _random.Next(totalWeight);
        int cumulative = 0;
        for (int i = 0; i < _frames.Length; i++)
        {
            if (i == _frameIndex) continue;
            cumulative += i == 0 ? 1 : 3;
            if (roll < cumulative) return i;
        }

        return _frames.Length - 1;
    }

    private static Bitmap[] BuildFrames(CharacterImages images)
    {
        var frames = new List<Bitmap> { LoadBitmap(images.ClosedImagePath) };

        if (images.HalfOpenImagePath is not null)
            frames.Add(LoadBitmap(images.HalfOpenImagePath));

        frames.Add(LoadBitmap(images.OpenImagePath));
        return frames.ToArray();
    }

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
