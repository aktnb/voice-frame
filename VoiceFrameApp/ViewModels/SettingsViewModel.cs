using System;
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

    [ObservableProperty] private Bitmap? _closedPreview;
    [ObservableProperty] private Bitmap? _halfOpenPreview;
    [ObservableProperty] private Bitmap? _openPreview;

    [ObservableProperty] private double _currentVolumeDb = DbMin;
    [ObservableProperty] private double _thresholdDb;
    [ObservableProperty] private bool _isAboveThreshold;

    public SettingsViewModel(AppSettings settings, CharacterImages defaults, IVoiceActivityDetector detector)
    {
        _defaults = defaults;
        _detector = detector;
        _originalThreshold = detector.Threshold;

        _closedImagePath = settings.ClosedImagePath;
        _halfOpenImagePath = settings.HalfOpenImagePath;
        _openImagePath = settings.OpenImagePath;
        _thresholdDb = LinearToDb(settings.Threshold);

        ClosedPreview = LoadPreview(_closedImagePath, _defaults.ClosedImagePath);
        HalfOpenPreview = LoadPreview(_halfOpenImagePath, _defaults.HalfOpenImagePath);
        OpenPreview = LoadPreview(_openImagePath, _defaults.OpenImagePath);

        _detector.VolumeChanged += OnVolumeChanged;
    }

    partial void OnClosedImagePathChanged(string? value)
        => ClosedPreview = LoadPreview(value, _defaults.ClosedImagePath);

    partial void OnHalfOpenImagePathChanged(string? value)
        => HalfOpenPreview = LoadPreview(value, _defaults.HalfOpenImagePath);

    partial void OnOpenImagePathChanged(string? value)
        => OpenPreview = LoadPreview(value, _defaults.OpenImagePath);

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
        Threshold = (float)DbToLinear(ThresholdDb),
    };

    public void RevertThreshold()
        => ThresholdDb = LinearToDb(_originalThreshold);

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

    private static Bitmap? LoadPreview(string? path, string? defaultPath)
    {
        var actual = string.IsNullOrEmpty(path) ? defaultPath : path;
        if (string.IsNullOrEmpty(actual)) return null;
        try
        {
            if (actual.StartsWith("avares://"))
            {
                using var stream = AssetLoader.Open(new Uri(actual));
                return new Bitmap(stream);
            }
            return new Bitmap(actual);
        }
        catch
        {
            return null;
        }
    }
}
