# Third-Party Notices

This project is licensed under the MIT License. It also references third-party
packages and assets with their own license terms. This file summarizes the
license metadata used by the project and should be kept in distributed builds.

This is a notice file, not legal advice.

## Runtime and Application Dependencies

| Component | Version | License | Notes |
| --- | --- | --- | --- |
| Avalonia | 12.0.4 | MIT | UI framework. NuGet metadata declares MIT. |
| Avalonia.Desktop | 12.0.4 | MIT | Desktop integration for Avalonia. NuGet metadata declares MIT. |
| Avalonia.Themes.Fluent | 12.0.4 | MIT | Fluent theme for Avalonia. NuGet metadata declares MIT. |
| Avalonia.Fonts.Inter | 12.0.4 | MIT | Avalonia package metadata declares MIT. The bundled Inter font itself is commonly distributed under the SIL Open Font License; keep the upstream package notices when redistributing. |
| CommunityToolkit.Mvvm | 8.4.2 | MIT | MVVM helpers. NuGet metadata declares MIT. |
| PortAudioSharp2 | 1.0.6 | Not declared in local NuGet metadata | .NET wrapper for PortAudio. The package metadata in the local NuGet cache does not declare a license expression or license URL. Verify upstream license terms before public binary distribution. |
| org.k2fsa.portaudio.runtime.osx-arm64 | 1.0.6 | Apache-2.0 | Native PortAudio runtime package. NuGet metadata declares Apache-2.0. |
| org.k2fsa.portaudio.runtime.osx-x64 | 1.0.6 | Apache-2.0 | Native PortAudio runtime package. NuGet metadata declares Apache-2.0. |
| org.k2fsa.portaudio.runtime.win-x64 | 1.0.6 | Apache-2.0 | Native PortAudio runtime package. NuGet metadata declares Apache-2.0. |

## Development-Only Dependency

| Component | Version | License | Notes |
| --- | --- | --- | --- |
| AvaloniaUI.DiagnosticsSupport | 2.2.1 | Not declared in local NuGet metadata | Development diagnostics package. The project excludes this package from non-Debug builds via `IncludeAssets`/`PrivateAssets` conditions. Verify upstream terms if distributing Debug builds or tooling. |

## License Text References

- MIT License: https://licenses.nuget.org/MIT
- Apache License 2.0: https://licenses.nuget.org/Apache-2.0
- SIL Open Font License 1.1: https://openfontlicense.org/open-font-license-official-text/

## Source Metadata References

- Avalonia: https://github.com/AvaloniaUI/Avalonia
- CommunityToolkit.Mvvm: https://github.com/CommunityToolkit/dotnet
- PortAudioSharp2 and k2-fsa PortAudio runtime packages: https://github.com/csukuangfj/PortAudioSharp2
- PortAudio: https://github.com/PortAudio/portaudio
