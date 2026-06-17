# VoiceFrame

VoiceFrame is a desktop avatar viewer that switches character images based on microphone input. It is built with Avalonia UI and .NET.

## Features

- Displays a transparent, border-only character window.
- Detects voice activity from the selected input device.
- Switches mouth images while speaking.
- Supports optional blink images for each mouth state.
- Lets you configure image paths, blink frequency, input device, and voice threshold.
- Allows each image slot to be set, cleared, or restored to the built-in default.

## Requirements

- .NET 10 SDK
- macOS or Windows
- A microphone or audio input device

## Build

```bash
dotnet build VoiceFrameApp/VoiceFrameApp.csproj
```

## Run

```bash
dotnet run --project VoiceFrameApp/VoiceFrameApp.csproj
```

## Usage

Right-click the character window to open the context menu.

- `設定`: Open settings.
- `終了`: Exit the app.

In settings, the character image grid has two rows:

- Top row: normal mouth images.
- Bottom row: blink images.

Each image slot has three controls:

- `...`: Choose an image file.
- `×`: Clear the image assignment.
- `↩`: Restore the built-in default for that slot, if one exists.

Blink frequency can be adjusted from `0%` to `200%`.

## Settings

Settings are stored as JSON under the user's application data directory:

- Windows: `%APPDATA%\VoiceFrameApp\settings.json`
- macOS: `~/Library/Application Support/VoiceFrameApp/settings.json`

On first launch, the app uses the built-in default character images. After a settings file exists, cleared image slots remain cleared until changed or restored.

## License

This project is licensed under the MIT License. See [LICENSE](LICENSE).

Third-party dependencies have their own license terms. See
[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
