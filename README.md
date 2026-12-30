# 🔶 FortressCraft Phoenix — Global Illumination

**English** | [Lietuvių][lt]

<p align="center">
  <img src="docs/images/artwork/phoenix-gi-workshop-cover.jpg" alt="Phoenix Global Illumination cover artwork" width="560">
</p>

This lighting mod for FortressCraft Phoenix adds bounced light, lets your eyes gradually adjust to the dark and reduces glare from glowing plants. The repository includes the source code, tests, research, documentation and links to stable packages.

**Project author: Ridas**

| | |
| --- | --- |
| Stable GitHub release | **0.1.5** · Development Edition and Public Edition |
| Game | FortressCraft Phoenix 1.00d Early Access, Unity 6000.2.7f2, HDRP 17.2 |
| Download | [GitHub Releases](https://github.com/RidasLT/FortressCraft-Phoenix-Global-Illumination/releases) |
| Steam Workshop | [Phoenix Global Illumination](https://steamcommunity.com/sharedfiles/filedetails/?id=3862933689) |
| Documentation | [docs/README.md](docs/README.md) |

## Contents

- [📌 Project status](#-project-status)
- [✨ Key features](#-key-features)
- [🔬 Development and diagnostics](#-development-and-diagnostics)
- [🖼️ Image gallery](#️-image-gallery)
- [🏗️ Architecture](#️-architecture)
- [📂 Project structure](#-project-structure)
- [🖥️ Test system](#️-test-system)
- [🧪 Test conditions](#-test-conditions)
- [📊 Performance and test results](#-performance-and-test-results)
- [📥 Download and installation](#-download-and-installation)
- [🎮 Controls](#-controls)
- [🛠️ Building from source](#️-building-from-source)
- [📦 Version history](#-version-history)
- [⚠️ Known limitations](#️-known-limitations)
- [🗺️ Future development](#️-future-development)
- [👤 Project author](#-project-author)

## 📌 Project status

| Item | Status |
| --- | --- |
| 0.1.5 Development Edition | ✅ Stable, tested in game and approved on 2026-12-25 |
| 0.1.5 Public Edition | ✅ Stable, tested in game and approved on 2026-12-25 |
| Development | ⏸️ Paused after 0.1.5 |
| Sustained 60 FPS at 4K | ❌ Not achieved |

This overview covers the two GitHub releases. See [project status](PROJECT_STATUS.md) for subsequent work and [resuming the project](PROJECT_RESUME.md) for the next steps.

## ✨ Key features

All effects are off on first installation. Enable the ones you want.

| Feature | What it does |
| --- | --- |
| 🌐 **Global Illumination** | Light bounces off blocks, tinting nearby surfaces. GI is calculated in the block world up to 52 m around the player. |
| 💡 **GI Light Falloff** | Controls how much bounced light fades with distance (0–100%). |
| 👁️ **Eye Adaptation** | Gradually brightens the view in darkness and returns it to normal in bright light. |
| 🌙 **Natural Vision** | Reduces colour saturation in darkness and briefly dazzles you as you step into the light. Works with Eye Adaptation. |
| 🌟 **Adaptive Light Glare** | Reveals the colour and texture of glowing plants as you approach. |
| 🔆 **Glare Reduction** | Sets how much glare to remove (0–100%). |
| 📏 **Activation Distance** | Sets the distance at which glare starts to fade (3–20 m). |
| 🎛️ **Graphics Settings** | Adjust GI intensity, ray count (8–128), resolution (50–100%), distance, softness and stability. |
| 🔗 **Share Settings** | Copy a settings code to share with another player. |
| 🔄 **Restore Game Defaults** | Resets this mod’s settings to their defaults. |
| 🚀 **Automatic initialization** | Applies saved settings when the world loads. |
| 💾 **Settings persistence** | Keeps your settings between game launches. |
| 🧭 **Improved menu and input** | The menu remembers its position and lets you walk while it is open. **Mod Enabled** switches off the entire mod without losing your settings. |

## 🔬 Development and diagnostics

These tools are **exclusive to the Development Edition**. The Public Edition DLL excludes their code at compile time.

| Feature | What it does |
| --- | --- |
| 🧪 **Live Tuning** | A PC tool adjusts permitted settings while the game runs. Only the player can enable it, manually, for each session. |
| 💬 **Live Message** | Displays test messages in the game. |
| 🔢 **Live Response** | Lets you answer using the numeric keypad without leaving the game. |
| 🔒 **Stay Still** | Locks movement and the camera for consistent comparisons. |
| 🔍 **Automated visual comparisons** | Compares images from the same location using two setting values and measures the difference. |
| 📸 **Screenshot capture** | Captures a frame without messages and records all settings at that moment. |
| ⏱️ **Performance measurements** | Records frame, GPU and CPU times. |
| 🗂️ **Session management** | Tracks each session by name, status and time limits. |
| ↩️ **Automatic restoration** | Restores the original values when the session ends. |
| 🛑 **Emergency STOP** | NUM 0 immediately releases movement and the camera. STOP ends the session. |

See the [Live Tuning architecture](docs/technical/LIVE_TUNING_ARCHITECTURE.md) for details.

## 🖼️ Image gallery

These in-game screenshots were captured at 4K on an RTX 4090. They have been cropped and resized without changing the colours. See the [image catalogue](docs/images/README.md) for versions and test conditions.

**Global Illumination, OFF and ON**

![Red lamp in a cave with GI off and on](docs/images/gameplay/01-gi-off-on.jpg)

**Adaptive Light Glare at OFF, 50% and 100%**

![Glowing mushroom at three Glare Reduction settings](docs/images/gameplay/07-glare-mushroom.jpg)

| Cave with GI enabled | Violet plant with glare reduction OFF and at 100% |
| --- | --- |
| ![Cave with glowing plants](docs/images/gameplay/02-gi-on-cave.jpg) | ![Violet plant](docs/images/gameplay/06-glare-violet-plant.jpg) |
| **Eye Adaptation and Natural Vision, OFF and ON** | **GI Light Falloff at 0% and 100%** |
| ![Eye Adaptation and Natural Vision](docs/images/gameplay/08-eye-adaptation-natural-vision.jpg) | ![GI Light Falloff](docs/images/gameplay/09-gi-light-falloff.jpg) |

<details>
<summary>More gameplay screenshots</summary>

![Red light on walls with GI off and on](docs/images/gameplay/03-gi-red-lamp.jpg)
![Violet plant with GI off and on](docs/images/gameplay/04-gi-violet-plant.jpg)
![Green light with GI off and on](docs/images/gameplay/05-gi-green-torch.jpg)

</details>

<details>
<summary>Technical test images</summary>

**GI Stability at 0%, 50% and 100%** (0.1.2-d3, in game). Noise fell from 6.4% to 2.0%.
![GI Stability comparison](docs/images/testing/01-gi-stability-0-50-100.jpg)

**Curved edges in the diagnostic view** (0.1.2-d1, in game). The cause remains unknown.
![Diagnostic frames showing curved edges](docs/images/testing/02-indirect-view-edges.jpg)

**Sunlight on the hall floor** (in-game bug in 0.1.2-d3, fixed in 0.1.2-d5).
![Hall floor before and after the fix](docs/images/testing/03-sun-in-hall-before-after.jpg)

**GI Light Falloff at 0% and 100%** (0.1.4-d2, in game, camera locked).
![Live GI Light Falloff comparison](docs/images/testing/04-falloff-live-0-100.jpg)

**Failed test** (0.1.5-d3, in game). At 100% the mushroom was too dark. Fixed in 0.1.5.
![Mushroom dimmed too far](docs/images/testing/05-glare-mushroom-too-dark-d3.jpg)

**Glare Reduction in steps** (0.1.5-d3, in game).
![Glare Reduction steps on a violet plant](docs/images/testing/06-glare-steps-d3.jpg)

**GPU regression, tunnel with Falloff at 0%, 50% and 100%** (0.1.5, offline test scene).
![GPU regression tunnel](docs/images/testing/07-gpu-falloff-tunnel-0-50-100.jpg)

**GPU regression, cave, doorway, sand and snow** (0.1.5, offline test scenes).
![GPU regression scenes](docs/images/testing/08-gpu-regression-scenes.jpg)

</details>

**Promotional artwork** (illustration, separate from the gameplay screenshots)

<p align="center">
  <img src="docs/images/artwork/phoenix-gi-showcase-02.jpg" alt="Second promotional illustration" width="420">
</p>

A screenshot of the actual settings menu is still missing.

## 🏗️ Architecture

```mermaid
flowchart TD
    L["Game mod loader<br/>FortressCraftMod"] --> M["Mod.cs<br/>Startup, camera events, Mod Enabled"]
    M --> U["Menu<br/>UI Toolkit, NUM *"]
    U <--> S["Settings<br/>Files, Share Settings, Restore"]
    S --> G["Global Illumination"]
    S --> E["Eye Adaptation and Natural Vision"]
    S --> A["Adaptive Light Glare"]
    W["128³ block window and up to 64 lights"] --> G
    F["GI Light Falloff"] --> G
    G --> C["Compute shaders<br/>Direct → Gather → Smooth → Trace"]
    C --> K["Composite adds GI to the game image"]
    E --> X["HDRP exposure and colour curves<br/>for this camera only"]
    A --> P["Nearby plant emission"]
    K --> H["Unity HDRP frame"]
    X --> H
    P --> H
    D["Diagnostics and Live Tuning<br/>Development Edition only"] -. "Permitted settings" .-> S
    T["tools/PhoenixLive<br/>PC tool"] -. "Local files" .-> D
```

- **Lighting is computed in world space.** Turning the camera leaves the lighting unchanged.
- **Shaders** ship in a prebuilt Unity bundle that has remained unchanged since 0.3.13.
- **Both editions share the same source.** Building with `-p:Edition=Public` excludes Live Tuning and diagnostics.

See [the architecture guide](docs/ARCHITECTURE.md) for details.

## 📂 Project structure

| Directory | Contents |
| --- | --- |
| [src/](src/) | Mod source for `gi`, `exposure`, `menu`, `settings`, `diagnostics` and `shaders` |
| [tests/](tests/) | Offline tests, GPU regression tests and shader baselines |
| [tools/](tools/) | Packaging, validation, Live Tuning, Unity shader project and Workshop uploader |
| [docs/](docs/README.md) | Architecture, research, testing and images |
| [releases/](releases/README.md) | Status, changes and checksums for each version. ZIP files are available from GitHub Releases. |

See [AGENTS.md](AGENTS.md) and [CONTRIBUTING.md](CONTRIBUTING.md) for contributor and AI agent rules, and [SECURITY.md](SECURITY.md) for security guidance.

## 🖥️ Test system

| Component | Model |
| --- | --- |
| GPU | NVIDIA GeForce RTX 4090, 24 GB |
| CPU | Intel Core i9-10900K |
| RAM | 64 GB DDR4 |
| Display | ASUS ROG Swift PG42UQ OLED |
| Resolution | 3840 × 2160 (4K) |
| OS | Windows 11 Pro |
| Graphics API | DirectX 12 |
| Engine | Unity 6000.2.7f2 |
| Game | FortressCraft Phoenix 1.00d Early Access |

The mod has only been tested on this GPU.

## 🧪 Test conditions

- Default in-game graphics settings
- Fog disabled
- 4K resolution
- Mod settings varied by test and are listed alongside each result.

Some earlier tests used different game settings, including a different HDR format. The [test report](docs/testing/README.md) documents these separately.

## 📊 Performance and test results

**PASS OFFLINE** means the tests passed without running the game. **PASS LIVE** means the result was verified in game.

| Check | Status |
| --- | --- |
| Automated tests for both editions | ✅ PASS OFFLINE, 0 failures |
| GPU regression (28, 153, 290 and 23 checks) | ✅ PASS OFFLINE, 0 failures |
| Both stable packages in game | ✅ PASS LIVE |
| Settings retained after restarting the game | ✅ PASS LIVE |
| Older Share Settings codes | ✅ PASS OFFLINE, NOT TESTED in game |
| 32-bit HDR | 🟡 PARTIAL — GI Light Falloff and Adaptive Light Glare have PASS OFFLINE results only |
| Sustained 60 FPS at 4K | ❌ FAIL |
| Other GPUs and Workshop subscription | ⚪ NOT TESTED |

**Performance in 0.1.5-d3.** Measurements were taken at one location with the camera locked, at 4K with 128 rays, 75% GI resolution, Stability at 100% and Trace Distance set to 32.

| | GI ON | GI OFF |
| --- | ---: | ---: |
| FPS while stationary | 82 | 106 |
| GPU frame time | 9.7 ms | 4.7 ms |
| CPU main thread time | 11.8 ms | 9.0 ms |

Walking yielded 77 FPS, but 5% of frames took longer than 24–26 ms. At the slowest location tested in 0.1.4-d2, the stationary results were 50 FPS with GI on and 58 FPS with GI off. Walking yielded 39 and 46 FPS respectively. The two locations cannot be compared directly. Performance depends on your hardware, world and settings.

GI used 179–238 MiB at 4K. Overall GPU, CPU and video memory utilisation was not measured.

See the [full results](docs/testing/README.md) and [lessons from failed experiments](docs/LESSONS_LEARNED.md).

## 📥 Download and installation

| Package | Intended use |
| --- | --- |
| [0.1.5 Public Edition](https://github.com/RidasLT/FortressCraft-Phoenix-Global-Illumination/releases/tag/v0.1.5-public) | For players. Includes all graphics features without developer tools. |
| [0.1.5 Development Edition](https://github.com/RidasLT/FortressCraft-Phoenix-Global-Illumination/releases/tag/v0.1.5) | For development and testing. Adds Live Tuning and diagnostics. |

> ⚠️ Both editions share the same mod ID and folder. **Install only one copy at a time**, including any Workshop installation.

1. Close the game.
2. If the old folder `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\InferSSD.PhoenixGlobalIllumination` exists, delete it. Your settings are stored separately and will be retained.
3. Extract the ZIP into `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods`. Check that `Mods\InferSSD.PhoenixGlobalIllumination\1\mod.config` exists.
4. Start the game, enable the mod and accept the plugin warning.
5. In a local single-player world, press **NUM \***.

## 🎮 Controls

| Input | Action |
| --- | --- |
| **NUM \*** | Open or close the menu |
| Right-click in the menu | Switch between using the menu and walking |

**Development Edition only, while Live Tuning is active**

| Input | Action |
| --- | --- |
| **NUM 1, 2, 3** | Answer a question |
| **NUM .** | Dismiss a message. This never counts as consent. |
| **NUM 0** | Immediately unlock movement and the camera |
| **NUM \*** | Open the menu and pause the test |

## 🛠️ Building from source

Install the .NET 10 SDK and the game. Game files are excluded from the repository. Replace `<game folder>` with your installation path.

```powershell
dotnet build src -c Release -p:GamePath="<game folder>"
dotnet build src -c Release -p:GamePath="<game folder>" -p:Edition=Public
```

The module tests and repository check run without the game. GitHub Actions also runs these checks.

```powershell
dotnet build tests/ModuleTests -c Release
dotnet build/bin/ModuleTests/Release/net10.0/ModuleTests.dll
python tools/check-repository.py
```

The [development guide](docs/DEVELOPMENT.md) covers the complete test suite, GPU regression and packaging.

## 📦 Version history

Read the [changelog](CHANGELOG.md) for a brief history, download stable packages from [Releases](https://github.com/RidasLT/FortressCraft-Phoenix-Global-Illumination/releases) and check the [status of all test packages](releases/README.md).

## ⚠️ Known limitations

- **Global Illumination uses compute shaders.** It does not use hardware RTX ray tracing or path tracing.
- Sustained 60 FPS at 4K is not guaranteed.
- Only local single-player worlds are supported.
- GI reaches 52 m and uses up to 64 lights.
- GI only sees blocks. Machines neither block nor bounce light, and there is no bounced light inside the base.
- Light patches roughly 1 m across may appear near lamps.
- The image occasionally dims for 0.1–0.2 s. The cause of the game losing its exposure history remains unknown.
- Adaptive Light Glare does not work in plant growers.

See the [full list of known issues](docs/KNOWN_ISSUES.md).

## 🗺️ Future development

When development paused, work on the next version had yet to begin and there was no schedule. Possible areas of work included performance, a new menu, longer GI range and machine support. See [project resumption notes](PROJECT_RESUME.md) for findings and first steps, and [Issues](https://github.com/RidasLT/FortressCraft-Phoenix-Global-Illumination/issues) for tasks.

## 👤 Project author

**Ridas**

Ridas uses AI coding assistants as development tools. They have no authorship credit. `InferSSD` is a technical identifier used in the mod ID and filenames.

All rights reserved by the author. No open-source licence has been granted. FortressCraft Phoenix, Unity and other names belong to their respective owners.

[lt]: README.lt.md
