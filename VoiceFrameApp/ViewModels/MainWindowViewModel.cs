using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using VoiceFrameApp.Models;
using VoiceFrameApp.Services;
using VoiceFrameApp.Views;

namespace VoiceFrameApp.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private IVoiceActivityDetector _voiceActivityDetector;
    private readonly SettingsService _settingsService;
    private readonly CharacterImageService _imageService;
    private readonly IReadOnlyList<(int Index, string Name)> _audioDevices;
    private int _currentDeviceIndex;

    [ObservableProperty]
    private CharacterViewModel _character;

    public MainWindowViewModel()
    {
        _settingsService = new SettingsService();
        _imageService = new CharacterImageService();

        _audioDevices = AudioSourceVoiceActivityDetector.GetInputDevices();

        var settings = _settingsService.Load();
        if (!_settingsService.Exists)
            settings = ApplyDefaultImages(settings);

        var images = BuildCharacterImages(settings);
        _character = new CharacterViewModel(images);

        _currentDeviceIndex = settings.DeviceIndex;
        _voiceActivityDetector = new AudioSourceVoiceActivityDetector(
            deviceIndex: settings.DeviceIndex, threshold: settings.Threshold);
        _voiceActivityDetector.SpeakingChanged += OnSpeakingChanged;
        _voiceActivityDetector.Start();
    }

    private void OnSpeakingChanged(bool isSpeaking)
        => Dispatcher.UIThread.Post(() => Character.SetSpeaking(isSpeaking));

    public async Task OpenSettings(Window owner)
    {
        var settings = _settingsService.Load();
        if (!_settingsService.Exists)
            settings = ApplyDefaultImages(settings);

        var settingsVm = new SettingsViewModel(
            settings, _imageService.GetDefaultCharacter(), _voiceActivityDetector, _audioDevices);
        var dialog = new SettingsWindow { DataContext = settingsVm };

        var result = await dialog.ShowDialog<bool>(owner);
        settingsVm.Dispose();
        if (!result) return;

        var newSettings = settingsVm.ToAppSettings();
        _settingsService.Save(newSettings);

        if (newSettings.DeviceIndex != _currentDeviceIndex)
        {
            _voiceActivityDetector.SpeakingChanged -= OnSpeakingChanged;
            _voiceActivityDetector.Stop();
            (_voiceActivityDetector as System.IDisposable)?.Dispose();

            _voiceActivityDetector = new AudioSourceVoiceActivityDetector(
                deviceIndex: newSettings.DeviceIndex, threshold: newSettings.Threshold);
            _voiceActivityDetector.SpeakingChanged += OnSpeakingChanged;
            _voiceActivityDetector.Start();
            _currentDeviceIndex = newSettings.DeviceIndex;
        }

        var oldCharacter = Character;
        oldCharacter.SetSpeaking(false);
        oldCharacter.Dispose();

        var newImages = BuildCharacterImages(newSettings);
        Character = new CharacterViewModel(newImages);
    }

    private CharacterImages BuildCharacterImages(AppSettings settings)
    {
        return new CharacterImages
        {
            ClosedImagePath = string.IsNullOrEmpty(settings.ClosedImagePath) ? null : settings.ClosedImagePath,
            HalfOpenImagePath = string.IsNullOrEmpty(settings.HalfOpenImagePath) ? null : settings.HalfOpenImagePath,
            OpenImagePath = string.IsNullOrEmpty(settings.OpenImagePath) ? null : settings.OpenImagePath,
            BlinkClosedImagePath = string.IsNullOrEmpty(settings.BlinkClosedImagePath) ? null : settings.BlinkClosedImagePath,
            BlinkHalfOpenImagePath = string.IsNullOrEmpty(settings.BlinkHalfOpenImagePath) ? null : settings.BlinkHalfOpenImagePath,
            BlinkOpenImagePath = string.IsNullOrEmpty(settings.BlinkOpenImagePath) ? null : settings.BlinkOpenImagePath,
            BlinkProbability = settings.BlinkProbability,
        };
    }

    private AppSettings ApplyDefaultImages(AppSettings settings)
    {
        var defaults = _imageService.GetDefaultCharacter();
        settings.ClosedImagePath = defaults.ClosedImagePath;
        settings.HalfOpenImagePath = defaults.HalfOpenImagePath;
        settings.OpenImagePath = defaults.OpenImagePath;
        settings.BlinkClosedImagePath = defaults.BlinkClosedImagePath;
        settings.BlinkHalfOpenImagePath = defaults.BlinkHalfOpenImagePath;
        settings.BlinkOpenImagePath = defaults.BlinkOpenImagePath;
        return settings;
    }
}
