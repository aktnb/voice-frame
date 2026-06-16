using Avalonia.Threading;
using VoiceFrameApp.Services;

namespace VoiceFrameApp.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IVoiceActivityDetector _voiceActivityDetector;

    public CharacterViewModel Character { get; }

    public MainWindowViewModel()
    {
        var imageService = new CharacterImageService();
        var images = imageService.GetDefaultCharacter();

        Character = new CharacterViewModel(images);

        _voiceActivityDetector = new AudioSourceVoiceActivityDetector();
        _voiceActivityDetector.SpeakingChanged += isSpeaking =>
        {
            Dispatcher.UIThread.Post(() => Character.SetSpeaking(isSpeaking));
        };

        _voiceActivityDetector.Start();
    }
}