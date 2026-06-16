using VoiceFrameApp.Models;

namespace VoiceFrameApp.Services;

public class CharacterImageService
{
    public CharacterImages GetDefaultCharacter()
    {
        return new CharacterImages
        {
            ClosedImagePath = "avares://VoiceFrameApp/Assets/Characters/default_closed.png",
            HalfOpenImagePath = "avares://VoiceFrameApp/Assets/Characters/default_half.png",
            OpenImagePath = "avares://VoiceFrameApp/Assets/Characters/default_open.png"
        };
    }
}