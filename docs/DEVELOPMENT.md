# Development guide

**Project author: Ridas**

How to install, build, test, package and tune the mod. The overview is in the [README](../README.md) ([Lietuvių][lt]), the design in [ARCHITECTURE](ARCHITECTURE.md), the rules in [AGENTS](../AGENTS.md).

## What a clone contains, and what it does not

| Needed for | In the repository | Must be installed separately |
| --- | --- | --- |
| Reading the code, the engine-free module tests, `tools/check-repository.py` | yes | .NET 10 SDK, Python 3 |
| Building the plugin, share and loader tests, world test | sources only | the game: its assemblies are referenced in place and are never stored here |
| Exposure and vision tests, GI kernels on the GPU | sources and reference kernels | the game, Visual Studio 2019 Build Tools, Windows SDK 10.0.19041, HDRP sources of Unity 6000.2.7f2, a D3D12 graphics card |
| Installing the mod | – | the ZIP from the GitHub Releases |

`python -I tools/verify-releases.py` checks the ZIP files in `releases/`. A clone does not have them, so there it reports failures until the ZIPs of the Releases are put in place.

Folders that exist only on the author's PC: `build/`, `logs/`, `backups/`, `docs/reference/`, the picture originals in `docs/design/`. Reports in `docs/research/` name paths in them. That is where the raw data is, not a broken link.

## GitHub Actions

[checks.yml](../.github/workflows/checks.yml) runs the repository check and the module tests of both editions on GitHub's own machines, with read-only rights and no secrets. The module tests run on Windows, because one of them checks a locked settings file, which Linux does not lock. It does **not** build the plugin and does not test shaders: both need the installed game and a graphics card.

## Git workflow

- One branch, `main`. Small commits with a plain description of the real change. No force-push, no rewritten history.
- Before a commit: the tests that the change touches, then `python tools/check-repository.py`.
- Files are stored byte for byte (`* -text`). Do not switch line-ending conversion on.
- A stable version gets a tag on the exact source it was built from, and a GitHub Release with the unchanged ZIP from `releases/stable/`. ZIP files are not committed.
- Commit, push, tag and Release need the author's request each time.

## Install

1. Close the game.
2. **Remove or disable an older combined test build** (`InferSSD.PhoenixReflections` 0.3.4–0.3.17). It contains the same functions. The stable Control Center 0.3.3 has none of them and can stay.
3. Unpack the ZIP from the [GitHub Releases](https://github.com/RidasLT/FortressCraft-Phoenix-Global-Illumination/releases) or [releases/stable/v0.1.5/](../releases/README.md) into `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\`, so that `Mods\InferSSD.PhoenixGlobalIllumination\1\mod.config` exists.
4. Start the game, enable the mod and accept the game's plugin confirmation. Load a local single-player world. The same steps are in `INSTALL.txt` inside the ZIP.
5. Press **NumPad \*** to open or close the menu.

Settings are in `%USERPROFILE%\AppData\LocalLow\ProjectorGames\FortressCraftPhoenix\PhoenixGlobalIllumination`. To uninstall, delete the mod folder. Nothing else in the game is changed.

## Live Tuning

Diagnostics > Live Tuning ON, then close the menu. While a session runs, no settings file is written. The PC tool is `tools/PhoenixLive/Live.ps1`; `Live.ps1 ready` says what is installed, loaded and running.

| Key during a session | Effect |
| --- | --- |
| NumPad \* | opens the menu: a running measurement is interrupted, the starting values return, and the session waits until the menu closes. Live Tuning OFF ends it. Where the menu cannot open, the key ends the session. |
| NumPad 0 | releases walking and camera (Stay Still and the measurement lock) |
| NumPad 1, 2, 3 | answer the question on the Live Message card. The card names every key that works at that moment |
| NumPad . | closes the card, which is never an answer |

## Reproduce the released DLLs

The .NET SDK writes the Git commit number into a DLL that is built inside a repository, so its hash differs from the released one. Without that number the result is byte-identical. Checked on 2026-12-25 from a clean clone of the tagged commit:

| Command | SHA-256 of the DLL |
| --- | --- |
| `dotnet build src -c Release -p:IncludeSourceRevisionInInformationalVersion=false` | `7FA37B15F0B6102DDC32CFF251CDBF14DC2016DB10071A5223DBC668C92CA54A` = 0.1.5 |
| the same with `-p:Edition=Public` | `0992B2CA12DB6B1540280745605FB0EEC9DE4C55413B62DC74CCA2E9DF2ACF2A` = 0.1.5 Public Edition |

## Build and test

Needs the .NET 10 SDK, PowerShell 7, Python 3, the installed game (default path in the csproj, or `-p:GamePath=…`), Visual Studio 2019 Build Tools and Windows SDK 10.0.19041. The exposure tests compile Unity's own HDRP kernels from a local Unity 6000.2.7f2 folder, which can be set with `-Packages`. Run from the project root:

| Command | Checks | Time |
| --- | --- | --- |
| `pwsh -NoProfile -File tests/Run-Tests.ps1 -Out logs/<date>-<task>/tests` | plugin build, menu adapter, world, share and loader, text widths, exposure and vision, Live Tuning | 1–2 min |
| `pwsh -NoProfile -File tests/shaders/RunGi.ps1 -Out logs/<date>-<task>/gi` | GI kernels, numerical reference, 21 light scenes, diagnostics on the local GPU | about 17 min |
| `pwsh -NoProfile -File tests/Run-Tests.ps1 -Out logs/<date>-<task>/tests-public -Edition Public` | the Steam Workshop build: the same checks without Live Tuning and exposure, and the Public DLL itself | under 1 min |
| `python -I tools/Package.py logs/<date>-<task>` | packages the tested DLL, refuses an existing version. `--public` packages the Workshop build | seconds |
| `python -I tools/verify-releases.py` | all packages | seconds |

Reference results of 0.1.5: module 48964, world 413, share and loader 169, text widths 366, exposure, vision, glare and live 547, Live Tuning tool 33, encoding 0 faults, kernels 28, reference 153, scenes 290, diagnostics 23. No failures. Public Edition: module 48943, world 413, share, loader and DLL 128, text widths 278.

The shader bundle is prebuilt (`src/shaders/prebuilt`). It needs a rebuild only when a file in `src/shaders/PhoenixUltraGI` changes: see `tools/ShaderBuilder/Prepare.ps1`.

[lt]: ../README.lt.md
