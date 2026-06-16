using VoiceFrameApp.Models;

namespace VoiceFrameApp.Services;

public class CharacterImageService
{
    public CharacterImages GetDefaultCharacter()
    {
        return new CharacterImages
        {
            ClosedImagePath = "avares://VoiceFrameApp/Assets/Characters/default_closed.png",
            OpenImagePath = "avares://VoiceFrameApp/Assets/Characters/default_open.png"
        };
    }
}