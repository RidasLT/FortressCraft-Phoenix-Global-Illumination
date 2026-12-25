# Extraction manifest

Version 0.1.0, extracted on 2026-12-24 from `FortressCraft-Phoenix-Ultra-GI`, combined version 0.3.17 (`AstraF11/Cave0317`). The source project was not changed. [EXTRACTION_MANIFEST.csv](EXTRACTION_MANIFEST.csv) lists every file except the two manifest files, with its origin and the SHA-256 of both copies. Documents written for this project carry no hash. It describes the state of 0.1.0 and is not updated for later versions.

| Class | Files | Meaning |
| --- | ---: | --- |
| identical | 140 | Byte-identical to the source |
| renamed | 9 | Only namespaces and class names replaced, by a mechanical list |
| adapted | 39 | Changed for the smaller scope, the new identity or the new paths |
| new | 22 | Written for this project |

## Origins

| Here | From |
| --- | --- |
| `src/gi/`, `src/exposure/`, `src/settings/`, `src/menu/`, `src/diagnostics/`, `src/Mod.cs` | `Cave0317/GI`, `Cave0317/src` |
| `src/shaders/PhoenixUltraGI/` | `Cave0317/PhoenixUltraGI`, all identical |
| `src/shaders/prebuilt/` | Unity builder output of 0.3.13, identical. SHA-256 `CBA7B912E6B96BFF7F063EAF2141A61E3CA87529589E27A66E3D1C08474999A1` |
| `src/shaders/loader/` | `tools/PhoenixShaderBuilder/RuntimeReference` |
| `tests/` | The suites of `Cave0317` and `tools/PhoenixLive/Test.ps1`; reference kernels from the logs of 0.3.8, 0.3.9, 0.3.11, 0.3.12 and 0.3.13 |
| `tools/` | `Cave0317/Package.py`, `tools/release`, `tools/PhoenixLive`, the Unity builder project without caches |
| `docs/research/`, `docs/design/` | Reports 0.3.7–0.3.17, two knowledge pages, two design references |

In the GI engine only 12 lines differ from 0.3.17: settings file name, object names, log prefix and indicator titles. The transport, the kernels and the composite are the same.

## Left out

| Component | Files |
| --- | --- |
| Reflections, Surface Lighting | `Reflections.cs`, `Highlights.cs`, `Softness.cs`, `SoftnessPass.cs` |
| Spot and point lights | `Intensity.cs`, `ShadowOptions.cs`, `SpotIntegration.cs` |
| Colors, Lighting, Atmosphere, Post Processing | `GraphicsSetup.cs` and most of `GraphicsPanel.cs` |
| Control Center host | `Controls.cs`, `Preferences.cs`, `Capture.cs`, `ShareItems.cs` |
| Old stand-alone GI mod | `GI/DevPanel.cs`, `GI/Probe.csproj`, `GI/mod.config` |
| Tests of the above | `Cave0317/tests/`, `Regression.ps1` |
| Not needed | `Cave034`–`Cave0316`, GI 0.3–0.6 probes, releases, logs, archives, Workshop files, Unity caches |

GI still reads the game's own spot, point and sun lights. That code is part of `src/gi/`.

## Dependencies

| Needed for | Dependency |
| --- | --- |
| Running | The game. Nothing else |
| Building | .NET SDK, assemblies of the installed game (read only, not copied) |
| Tests | PowerShell 7, Python 3, Visual Studio 2019 Build Tools, Windows SDK, a D3D11 GPU, HDRP package sources of a local Unity 6000.2.7f2 |
| New shader bundle | Unity 6000.2.7f2 with the project in `tools/ShaderBuilder` |

No build, test or run step reads a file of the source project.
