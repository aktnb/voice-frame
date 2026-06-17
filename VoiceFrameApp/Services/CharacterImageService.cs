using VoiceFrameApp.Models;

namespace VoiceFrameApp.Services;

public class CharacterImageService
{
    public CharacterImages GetDefaultCharacter()
    {
        return new CharacterImages
        {
            ClosedImagePath = "avares://VoiceFrameApp/Assets/Characters/default_closed_2.png",
            HalfOpenImagePath = "avares://VoiceFrameApp/Assets/Characters/default_half_2.png",
            OpenImagePath = "avares://VoiceFrameApp/Assets/Characters/default_open_2.png",
            BlinkClosedImagePath = "avares://VoiceFrameApp/Assets/Characters/default_closed_blink.png",
        };
    }
}
