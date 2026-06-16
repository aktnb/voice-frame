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

        _voiceActivityDetector = new DummyVoiceActivityDetector();
        _voiceActivityDetector.SpeakingChanged += isSpeaking =>
        {
            Character.SetSpeaking(isSpeaking);
        };

        _voiceActivityDetector.Start();
    }
}