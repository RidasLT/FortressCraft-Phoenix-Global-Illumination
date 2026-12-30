# Resuming this project

**Project author: Ridas**

Development is suspended after 0.1.5 by the owner's decision of 2026-12-25. This page is the entry point for whoever continues. It says where things stand, what has already been found out and must not be investigated again, and what was put aside.

## State

| Item | State |
| --- | --- |
| Stable version | **0.1.5**, `releases/stable/v0.1.5/`, approved by the owner on 2026-12-25 |
| Latest testing version | the same package, `releases/testing/v0.1.5/`. All versions: [releases/README.md](releases/README.md) |
| Steam Workshop | **0.1.5 Public Edition**, the same source without Live Tuning, `releases/stable/v0.1.5-public/`, approved by the owner on 2026-12-25 after a check in the game. Workshop item 3862933689, uploaded with `tools/WorkshopUpload` and public since 2026-12-25: [docs/workshop/README.md](docs/workshop/README.md). Source of this state: `backups/2026-12-25-v0.1.5-public-final/` |
| Results, what passed where | [PROJECT_STATUS.md](PROJECT_STATUS.md), [docs/release/ATASKAITA-LT.md](docs/release/ATASKAITA-LT.md) (Lithuanian, for the owner) |
| Source | this folder, `src/`. GitHub repository (public when checked on 2026-12-30): https://github.com/RidasLT/FortressCraft-Phoenix-Global-Illumination. Its history starts with 0.1.5; older released states are folders in `backups/` with checksums, only on the owner's PC |
| Final backup | `backups/v0.1.5-final/`: one archive, its manifest, checksums and the result of the restore test |
| Game it was made for | FortressCraft Phoenix 1.00d, Unity 6000.2.7f2, HDRP 17.2, D3D12 |

## First hour

1. Read [AGENTS.md](AGENTS.md) (rules), this page, [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) and [docs/KNOWN_ISSUES.md](docs/KNOWN_ISSUES.md). [docs/research/README.md](docs/research/README.md) says which report explains which part.
2. Compare the game's version with the table above. If it changed, go to "Game and Unity updates" below before anything else.
3. Copy `src/`, `tests/` and `tools/` to a new folder in `backups/`, with checksums.
4. Run both test commands of [docs/DEVELOPMENT.md](docs/DEVELOPMENT.md) without changing anything, and compare with the reference numbers there. They need the installed game, .NET 10 SDK, PowerShell 7, Python 3, Visual Studio 2019 Build Tools, Windows SDK 10.0.19041 and a local Unity 6000.2.7f2 folder (only its HDRP sources are read, Unity is never started).
5. Ask the owner which topic below is wanted. None of them is approved.

## Where things are

| What | Where |
| --- | --- |
| Packages, newest first | `releases/testing/`, list in [releases/README.md](releases/README.md) |
| Prebuilt shader bundle with its build manifest | `src/shaders/prebuilt/`. The bundle has not changed since 0.3.13 of the combined project |
| Shader sources and the Unity builder project | `src/shaders/PhoenixUltraGI/`, `tools/ShaderBuilder/` |
| Live Tuning: PC tool, design, reuse in other games | `tools/PhoenixLive/Live.ps1`, [docs/technical/LIVE_TUNING_ARCHITECTURE.md](docs/technical/LIVE_TUNING_ARCHITECTURE.md) |
| Live scripts that led the owner through the tests | `logs/<version>/live-scripts/`; the newest, `logs/2026-12-25-v0.1.5/live-scripts/c15.ps1`, covers everything, and `rehearse-c.ps1` plays the owner offline |
| Live data and pictures | `logs/<version>/live-*/` |
| Owner's pictures and design references | `docs/design/` |
| Third-party mod used for comparison | `docs/reference/Mindaugas-GI-2.8.0/`. Never run, copied or shared |

Build, test and package: [docs/DEVELOPMENT.md](docs/DEVELOPMENT.md). Two rules that are easy to miss: `tools/Package.py` packages the DLL that `tests/Run-Tests.ps1` built, so nothing may be built in between, and an existing version is never packaged again.

## Decisions that shaped the code

| Decision | Reason |
| --- | --- |
| Light is transported in the block world around the player, not in the screen image | Screen-space light changes with the view and leaks: [0.3.7](docs/research/GI_0_3_7_ROOT_CAUSE.md) |
| No new shader bundle since 0.3.13. GI Light Falloff and Adaptive Light Glare are C# only | A bundle needs a Unity build, which the owner has to approve each time |
| 128 rays is the highest menu value | 256 rays cost twice as much for a quarter less noise; GI Stability does more for nothing: [rays](docs/research/GI_0_1_3_RAYS.md) |
| No Multi-Bounce control | Bounces are already unlimited, and the closed-room test meets the theoretical sum. A slider would only falsify a correct result. Not without new technical evidence |
| No artificial light on black block sides | They face away from the lamp into a dark cave. Black is right there: [lighting quality](docs/research/GI_0_1_3_LIGHTING_QUALITY.md) |
| GI Light Falloff is 0 % by default | 0 % is exactly the picture before 0.1.4 |
| Adaptive Light Glare lowers only the glow of the plant's own material, near the player, down to half of white for pods and eight times white for mushrooms | The glow, not its lamp, bloom or the exposure, burns the plant white, and both numbers are the owner's choice in the game: [glare](docs/research/GI_0_1_5_ADAPTIVE_LIGHT_GLARE.md). The owner approved this one exception to the rule that lights belong to Control Center |
| Live Tuning is started by the owner by hand and is never stored | [Technical page](docs/technical/LIVE_TUNING_ARCHITECTURE.md) |
| Eye Adaptation works on top of HDRP's own exposure and bridges its resets | [0.3.14](docs/research/GI_0_3_14_EYE_ADAPTATION.md), [0.3.16](docs/research/GI_0_3_16_EXPOSURE_RESET.md) |

## Owner's preferences

- RTX 4090, 3840×2160, a steady 60 FPS as the goal. Measured with 128 rays, 75 % resolution, GI Stability 100 %.
- Natural falloff of bounced light (50 % set in the game on 2026-12-25), visible texture and colour on glowing plants that still shine (100 %, 10 m), gradual changes without jumps. These values were chosen in the tests. The settings in the game are the owner's own: after the tests those from before them were put back on request, and the owner has changed them since. Read them, never assume them.
- Little manual work. Instructions and answers inside the game (Live Message, NUM 1 to 3), one clear step at a time, places described so that they can be found, and the choice to change the place or skip a part. A message about something the agent has done must not sound like an order.
- Messages and reports in Lithuanian, short, with exact paths. Say plainly what was not tested.
- Files where [AGENTS.md](AGENTS.md) says. A package is announced only when it exists.

## Test procedures that work

| Procedure | How |
| --- | --- |
| Offline | `tests/Run-Tests.ps1`: production code against Unity stubs, world, menu widths, exposure kernels of HDRP itself, Live Tuning, the PC tool |
| GPU regression | `tests/shaders/RunGi.ps1`: the kernels of the bundle on the local GPU. Game closed, nothing else on the GPU |
| Random results | The gather is not bit-deterministic. Compare several runs with several runs (permutation test, scene 21), never one with one |
| Live, first step | `tools/PhoenixLive/Live.ps1 ready`: installed, loaded and running version, without asking the owner |
| Live comparison | One place, camera locked, values by turns inside one session, exposure noted beside every picture. Sessions cannot be compared with each other, because the scene changes |
| Live cost | Three rounds by turns, `cost15.py` on the recording. FPS without the game's window in front is worthless |
| Glare | `glare.ps1`: white share, saturation and fine structure of the plant, brightness of the rest of the picture. The numbers do not replace the owner's eye: in 0.1.5-d3 they were good for a mushroom that looked switched off |

## Restrictions that stay in force

- Never without the owner's explicit permission: starting the game, Steam or Unity, installing into `Mods`, commit, push, publishing.
- Never: changing game files, saves, other mods or other projects; virtual machines, desktop automation; running third-party DLLs; storing game code, Unity package sources or extracted game data here.
- `releases/stable/` receives a version only after the owner has run that exact package and approved it.
- `STOP` and NUM 0 must always work. A closed or unanswered question is never consent.
- Reflections, lamps, sun, fog, bloom and colours belong to Control Center.

## Deferred work

Nothing here has been started or approved. "First step" is where the earlier work would continue.

### Menu design

The owner plans a new look of the menu, later and with Codex (said on 2026-12-25). Not started, no design chosen.

| Known | |
| --- | --- |
| Where | `src/menu/`. `Layout.cs` is the only place for dimensions, and the layout tests read it. Both editions share the menu |
| Release | A new version number in both editions, with all tests and the owner's check in the game. The 0.1.5 packages stay as they are |
| Public Edition | Live Tuning, diagnostics and the Gift stay out. The Workshop page is public now, so `src/mod.public.config` needs `Public` as visibility, otherwise the update hides the page. Its author line should name Ridas |
| Workshop text | The approved Workshop text (icons, 2026-12-25) is only in `releases/workshop/v0.1.5/mod.config` and in the installed copy; `src/mod.public.config` and the ZIP have the older one. Before the next Public package move it to `src/` and adapt the text check in `tests/ShareTests/Public.cs`, which refuses its words "60 FPS" and "guaranteed" and expects "InferSSD" at the end |
| Afterwards | A picture of the new menu for the Workshop page, which has none now |

### Performance

A steady 60 FPS at 4K is **not reached**. In the owner's slowest place (0.1.4-d2, 128 rays, 75 %): standing 50 FPS with GI and 58 without, walking 39 and 46. In another place with 0.1.5-d3: 82 and 106 standing, 77 walking, but 5 % of the frames take longer than 24 to 26 ms.

| Topic | Known | First step |
| --- | --- | --- |
| Light search on the CPU | About 2 ms of the main thread per frame in the owner's base with more than 140 lights beyond the 64 used. The first candidate for FPS | Keep the list between frames and look only at lights that changed or moved in or out of range |
| Slow single GI frames while walking | Up to 16 to 19 ms. The moving block window explains a part, the rest is unexplained | Record the phases of the slowest frame, not only its length |
| CPU or GPU | The CPU. 0.1.4-d2: with GI the frame takes 20 ms but the GPU only 13.7; without GI 17 and 7.1. 0.1.5-d3: main thread 11.8 ms with GI and 9.0 without, GPU 9.7 and 4.7. So fewer rays add no FPS there | Cut the 2.8 ms that GI adds to the main thread: the light search (1.6 ms) and the block copy (0.5 ms) are the largest known parts |
| Other savings | 64 rays take half the ray time at 11.2 instead of 7.7 % noise, useful only where the GPU limits. Already done: unchanged segments are skipped, ores compared separately, cheaper light list and window move (0.1.3-d2) | Spreading the window move over several frames. Not evaluated |
| Outside this mod | In that place, walking stays below 60 FPS with GI OFF too | None here |

### GI quality

| Topic | Known | First step |
| --- | --- | --- |
| 192, 256, 512, 1024 rays | Measured offline: 27.8, 32.6, 65.3, 171.3 ms against 16.3 for 128 in the worst case; noise 6.4, 5.7, 3.9, 3.3 against 7.7 %. Possible without a new bundle, by several passes per frame | Only if GPU time is left over: [rays](docs/research/GI_0_1_3_RAYS.md) |
| Reach of 64, 96, 128 m | Now 52 m. One bigger window would need 289, 793, 1686 MiB | A second level of 2 m cells for 96 m, about 148 MiB more; new shaders: [coverage](docs/research/GI_0_1_3_COVERAGE.md) |
| Machines and other objects | GI knows blocks only. Machines neither block nor reflect light, and the inside of the base gets none | Find out which machine shapes can be read cheaply, then mark their cells as solid. No study exists |
| Brighter block sides | Black sides beside a lamp are physically right. Only an artificial light would lift them | The owner's decision, not a defect |
| Light patches of about 1 m near lamps | Light has one value per block face. More rays or resolution do not change that | A screen-level cache or world probes; new shaders |
| No bounce light near XYZ 6, −19, 22 | All blocks there got exactly zero at every setting (`modelDirect=0`), although a green lamp of the game lit them. Older than 0.1.4 | Stand there and compare the lamp with the 64 lights in use |
| Light and stability | Curved edges in the Indirect view at GI Stability 0 %, cause unknown. A lamp is known only after the game has drawn it once. GI is not fogged. Exact falloff without steps needs one shader line | [KNOWN_ISSUES](docs/KNOWN_ISSUES.md) |

### Rendering compatibility

| Topic | Known | First step |
| --- | --- | --- |
| Rare dark flash of 0.1 to 0.2 s | The game's exposure history is lost. Seen while standing beside a bright plant, once four times in five minutes. The protection of 0.3.16 ends it after a few frames; the log says `lost exposure history … instead of 0 EV` | Log camera size, volume stack and frame reset in the frame before it |
| Why the history is lost | Unknown. Room borders are explained (the game changes `clearColorMode`), these cases are not | The same recording |
| NVIDIA DLSS, if the game gets it | GI follows the camera's dynamic resolution, and the log line `gi frame=` names upscaler, anti-aliasing and jitter. Never run with an upscaler | Check that line first, then where GI is added relative to the upscaler |
| Game and Unity updates | Depends on names inside the game: the terrain atlas `TB_diffuse`, `PointLightPool`, `UIManager.AddUIRules`, `SurvivalAtmospherics`, the shader properties `_GlowAmount` and `_EmissiveColor`. GI refuses to start with a reason in the log instead of failing | Run the tests against the new game folder; a new Unity version needs a new bundle |

### Control Center, another project

| Topic | Known |
| --- | --- |
| Daylight in a shaft goes out at about −32 m | The game dims the sun by the depth of the **player**. Observations, source and numbers: [underground lighting](docs/research/NATIVE_UNDERGROUND_LIGHTING.md) |
| Ambient light by depth | The same number drives sky brightness, reflections and fog |
| Bloom and the game's lamps | The halo around lamps and plants is the game's bloom. Adaptive Light Glare does not touch it |
| Order of Exposure comp. | Must be applied before this mod reads it: [ARCHITECTURE](docs/ARCHITECTURE.md), "HDRP ownership" |

## Screenshots and references

- `docs/design/Phoenix-Ultra-GI-Menu-Concept.png`, `docs/design/Eye-Adaptation-Natural-Vision.png`: approved look of the menu.
- `docs/design/GI-v0.1.2/`, `docs/design/GI-v0.1.3/`: the owner's pictures of shafts, coloured lamps and burnt plants, and the falloff concept.
- `docs/design/Steam-Workshop/`: the owner's cover for a Steam Workshop page, added on 2026-12-25. No agent has published anything.
- `releases/workshop/v0.1.5/gallery/`: the promotional showcase (02) and six captioned comparisons made from the mod's own 4K captures. The originals are in the player's `live/` folder and in `logs/`.
- `docs/design/Gift-Preview/`: private preview of a Gift section. Never part of a public package.
- `releases/stable/v0.1.5/extra/glare-burbulas.jpg`, `glare-grybas.jpg`: Adaptive Light Glare in the final package, OFF and ON.
- `logs/2026-12-24-v0.1.2/evidence/`: four live pictures of GI with red, purple and green light and of the sun in the hall.
- `logs/2026-12-24-v0.1.4/live-d2/falloff-0.jpg`, `falloff-100.jpg`: bounce light at 0 and 100 % falloff.
