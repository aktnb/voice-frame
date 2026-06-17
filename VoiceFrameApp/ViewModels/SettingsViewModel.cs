using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using VoiceFrameApp.Models;
using VoiceFrameApp.Services;

namespace VoiceFrameApp.ViewModels;

public partial class SettingsViewModel : ViewModelBase, IDisposable
{
    private const double DbMin = -60.0;
    private const double DbMax = 0.0;

    private readonly CharacterImages _defaults;
    private readonly IVoiceActivityDetector _detector;
    private readonly float _originalThreshold;

    [ObservableProperty] private string? _closedImagePath;
    [ObservableProperty] private string? _halfOpenImagePath;
    [ObservableProperty] private string? _openImagePath;
    [ObservableProperty] private string? _blinkClosedImagePath;
    [ObservableProperty] private string? _blinkHalfOpenImagePath;
    [ObservableProperty] private string? _blinkOpenImagePath;

    [ObservableProperty] private Bitmap? _closedPreview;
    [ObservableProperty] private Bitmap? _halfOpenPreview;
    [ObservableProperty] private Bitmap? _openPreview;
    [ObservableProperty] private Bitmap? _blinkClosedPreview;
    [ObservableProperty] private Bitmap? _blinkHalfOpenPreview;
    [ObservableProperty] private Bitmap? _blinkOpenPreview;

    [ObservableProperty] private double _currentVolumeDb = DbMin;
    [ObservableProperty] private double _thresholdDb;
    [ObservableProperty] private bool _isAboveThreshold;
    [ObservableProperty] private double _blinkProbabilityPercent;

    [ObservableProperty] private AudioDeviceItem? _selectedDevice;
    public IReadOnlyList<AudioDeviceItem> AvailableDevices { get; }

    public SettingsViewModel(AppSettings settings, CharacterImages defaults, IVoiceActivityDetector detector,
        IReadOnlyList<(int Index, string Name)> devices)
    {
        _defaults = defaults;
        _detector = detector;
        _originalThreshold = detector.Threshold;

        _closedImagePath = settings.ClosedImagePath;
        _halfOpenImagePath = settings.HalfOpenImagePath;
        _openImagePath = settings.OpenImagePath;
        _blinkClosedImagePath = settings.BlinkClosedImagePath;
        _blinkHalfOpenImagePath = settings.BlinkHalfOpenImagePath;
        _blinkOpenImagePath = settings.BlinkOpenImagePath;
        _blinkProbabilityPercent = ClampBlinkFrequency(settings.BlinkProbability) * 100.0;
        _thresholdDb = LinearToDb(settings.Threshold);

        var allDevices = new List<AudioDeviceItem> { new AudioDeviceItem(-1, "デフォルト（システム）") };
        allDevices.AddRange(devices.Select(d => new AudioDeviceItem(d.Index, d.Name)));
        AvailableDevices = allDevices;
        _selectedDevice = AvailableDevices.FirstOrDefault(d => d.Index == settings.DeviceIndex) ?? AvailableDevices[0];

        ClosedPreview = LoadPreview(_closedImagePath);
        HalfOpenPreview = LoadPreview(_halfOpenImagePath);
        OpenPreview = LoadPreview(_openImagePath);
        BlinkClosedPreview = LoadPreview(_blinkClosedImagePath);
        BlinkHalfOpenPreview = LoadPreview(_blinkHalfOpenImagePath);
        BlinkOpenPreview = LoadPreview(_blinkOpenImagePath);

        _detector.VolumeChanged += OnVolumeChanged;
    }

    partial void OnClosedImagePathChanged(string? value)
        => ClosedPreview = LoadPreview(value);

    partial void OnHalfOpenImagePathChanged(string? value)
        => HalfOpenPreview = LoadPreview(value);

    partial void OnOpenImagePathChanged(string? value)
        => OpenPreview = LoadPreview(value);

    partial void OnBlinkClosedImagePathChanged(string? value)
        => BlinkClosedPreview = LoadPreview(value);

    partial void OnBlinkHalfOpenImagePathChanged(string? value)
        => BlinkHalfOpenPreview = LoadPreview(value);

    partial void OnBlinkOpenImagePathChanged(string? value)
        => BlinkOpenPreview = LoadPreview(value);

    partial void OnCurrentVolumeDbChanged(double value)
        => IsAboveThreshold = value > ThresholdDb;

    partial void OnThresholdDbChanged(double value)
    {
        _detector.Threshold = (float)DbToLinear(value);
        IsAboveThreshold = CurrentVolumeDb > value;
    }

    public AppSettings ToAppSettings() => new AppSettings
    {
        ClosedImagePath = string.IsNullOrEmpty(ClosedImagePath) ? null : ClosedImagePath,
        HalfOpenImagePath = string.IsNullOrEmpty(HalfOpenImagePath) ? null : HalfOpenImagePath,
        OpenImagePath = string.IsNullOrEmpty(OpenImagePath) ? null : OpenImagePath,
        BlinkClosedImagePath = string.IsNullOrEmpty(BlinkClosedImagePath) ? null : BlinkClosedImagePath,
        BlinkHalfOpenImagePath = string.IsNullOrEmpty(BlinkHalfOpenImagePath) ? null : BlinkHalfOpenImagePath,
        BlinkOpenImagePath = string.IsNullOrEmpty(BlinkOpenImagePath) ? null : BlinkOpenImagePath,
        BlinkProbability = (float)Math.Clamp(BlinkProbabilityPercent / 100.0, 0.0, 2.0),
        Threshold = (float)DbToLinear(ThresholdDb),
        DeviceIndex = SelectedDevice?.Index ?? -1,
    };

    public void RevertThreshold()
        => ThresholdDb = LinearToDb(_originalThreshold);

    public void UseDefaultClosedImage()
        => ClosedImagePath = _defaults.ClosedImagePath;

    public void UseDefaultHalfOpenImage()
        => HalfOpenImagePath = _defaults.HalfOpenImagePath;

    public void UseDefaultOpenImage()
        => OpenImagePath = _defaults.OpenImagePath;

    public void UseDefaultBlinkClosedImage()
        => BlinkClosedImagePath = _defaults.BlinkClosedImagePath;

    public void UseDefaultBlinkHalfOpenImage()
        => BlinkHalfOpenImagePath = _defaults.BlinkHalfOpenImagePath;

    public void UseDefaultBlinkOpenImage()
        => BlinkOpenImagePath = _defaults.BlinkOpenImagePath;

    private void OnVolumeChanged(float volume)
    {
        double db = Math.Max(DbMin, LinearToDb(volume));
        Dispatcher.UIThread.Post(() => CurrentVolumeDb = db);
    }

    public void Dispose()
        => _detector.VolumeChanged -= OnVolumeChanged;

    private static double LinearToDb(float linear)
        => linear > 0f ? 20.0 * Math.Log10(linear) : DbMin;

    private static double DbToLinear(double db)
        => Math.Pow(10.0, db / 20.0);

    private static float ClampBlinkFrequency(float value)
        => Math.Clamp(value, 0.0f, 2.0f);

    private static Bitmap? LoadPreview(string? path)
    {
        if (string.IsNullOrEmpty(path)) return null;
        try
        {
            if (path.StartsWith("avares://"))
            {
                using var stream = AssetLoader.Open(new Uri(path));
                return new Bitmap(stream);
            }
            return new Bitmap(path);
        }
        catch
        {
            return null;
        }
    }
}
