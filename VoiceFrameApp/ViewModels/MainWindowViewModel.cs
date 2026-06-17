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
    private readonly IVoiceActivityDetector _voiceActivityDetector;
    private readonly SettingsService _settingsService;
    private readonly CharacterImageService _imageService;

    [ObservableProperty]
    private CharacterViewModel _character;

    public MainWindowViewModel()
    {
        _settingsService = new SettingsService();
        _imageService = new CharacterImageService();

        var settings = _settingsService.Load();
        var images = BuildCharacterImages(settings);
        _character = new CharacterViewModel(images);

        _voiceActivityDetector = new AudioSourceVoiceActivityDetector(threshold: settings.Threshold);
        _voiceActivityDetector.SpeakingChanged += isSpeaking =>
        {
            Dispatcher.UIThread.Post(() => Character.SetSpeaking(isSpeaking));
        };

        _voiceActivityDetector.Start();
    }

    public async Task OpenSettings(Window owner)
    {
        var settings = _settingsService.Load();
        var settingsVm = new SettingsViewModel(settings, _imageService.GetDefaultCharacter(), _voiceActivityDetector);
        var dialog = new SettingsWindow { DataContext = settingsVm };

        var result = await dialog.ShowDialog<bool>(owner);
        settingsVm.Dispose();
        if (!result) return;

        var newSettings = settingsVm.ToAppSettings();
        _settingsService.Save(newSettings);

        var oldCharacter = Character;
        oldCharacter.SetSpeaking(false);

        var newImages = BuildCharacterImages(newSettings);
        Character = new CharacterViewModel(newImages);
    }

    private CharacterImages BuildCharacterImages(AppSettings settings)
    {
        var defaults = _imageService.GetDefaultCharacter();
        return new CharacterImages
        {
            ClosedImagePath = string.IsNullOrEmpty(settings.ClosedImagePath) ? defaults.ClosedImagePath : settings.ClosedImagePath,
            HalfOpenImagePath = string.IsNullOrEmpty(settings.HalfOpenImagePath) ? defaults.HalfOpenImagePath : settings.HalfOpenImagePath,
            OpenImagePath = string.IsNullOrEmpty(settings.OpenImagePath) ? defaults.OpenImagePath : settings.OpenImagePath,
        };
    }
}
