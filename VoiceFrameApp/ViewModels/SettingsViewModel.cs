using System;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using CommunityToolkit.Mvvm.ComponentModel;
using VoiceFrameApp.Models;

namespace VoiceFrameApp.ViewModels;

public partial class SettingsViewModel : ViewModelBase
{
    private readonly CharacterImages _defaults;

    [ObservableProperty] private string? _closedImagePath;
    [ObservableProperty] private string? _halfOpenImagePath;
    [ObservableProperty] private string? _openImagePath;

    [ObservableProperty] private Bitmap? _closedPreview;
    [ObservableProperty] private Bitmap? _halfOpenPreview;
    [ObservableProperty] private Bitmap? _openPreview;

    public SettingsViewModel(AppSettings settings, CharacterImages defaults)
    {
        _defaults = defaults;
        _closedImagePath = settings.ClosedImagePath;
        _halfOpenImagePath = settings.HalfOpenImagePath;
        _openImagePath = settings.OpenImagePath;

        ClosedPreview = LoadPreview(_closedImagePath, _defaults.ClosedImagePath);
        HalfOpenPreview = LoadPreview(_halfOpenImagePath, _defaults.HalfOpenImagePath);
        OpenPreview = LoadPreview(_openImagePath, _defaults.OpenImagePath);
    }

    partial void OnClosedImagePathChanged(string? value)
        => ClosedPreview = LoadPreview(value, _defaults.ClosedImagePath);

    partial void OnHalfOpenImagePathChanged(string? value)
        => HalfOpenPreview = LoadPreview(value, _defaults.HalfOpenImagePath);

    partial void OnOpenImagePathChanged(string? value)
        => OpenPreview = LoadPreview(value, _defaults.OpenImagePath);

    public AppSettings ToAppSettings() => new AppSettings
    {
        ClosedImagePath = string.IsNullOrEmpty(ClosedImagePath) ? null : ClosedImagePath,
        HalfOpenImagePath = string.IsNullOrEmpty(HalfOpenImagePath) ? null : HalfOpenImagePath,
        OpenImagePath = string.IsNullOrEmpty(OpenImagePath) ? null : OpenImagePath,
    };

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
