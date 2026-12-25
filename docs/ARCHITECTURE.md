# Architecture

**Project author: Ridas**. `InferSSD` below is a technical identifier.

## Identity

| Item | Value |
| --- | --- |
| Mod ID, folder | `InferSSD.PhoenixGlobalIllumination/1` |
| Plugin | `plugin_InferSSD.PhoenixGlobalIllumination.dll`, one `FortressCraftMod`: `PhoenixGlobalIlluminationMod` |
| Settings folder | `persistentDataPath/PhoenixGlobalIllumination` |
| Settings files | `gi-v1.cfg`, `eye-v1.cfg`, `vision-v1.cfg`, `glare-v1.cfg` (0.1.5), `share-undo.cfg`, `live/`; `mod-v1.cfg` holds only the Mod Enabled switch |
| Share code | `PGI3-ALL-…`, `PGI3-GI-…`, `PGI3-EYE-…`; schema 3, list fingerprints in `tests/ShareTests/schema-3.txt`. Codes of schemas 1 and 2 (0.1.0 to 0.1.4) are read too, see below |
| Menu key | NumPad * |
| Log prefixes | `[PhoenixGI]` (menu, exposure, settings), `[PhoenixGI.Engine]` (GI) |

The names `PhoenixUltraGI` and `InferSSD.PhoenixUltraGI.Shaders` remain inside the GI engine, the Unity asset paths and the bundle file name. The bundle contains them, so renaming them would need a new bundle.

## Editions

One source, chosen with the MSBuild property `Edition`.

| | Development (default) | Public, for the Steam Workshop |
| --- | --- | --- |
| Build | `dotnet build src -c Release` | the same with `-p:Edition=Public`, which defines `PUBLIC_EDITION` |
| Output | `build/bin/PhoenixGlobalIllumination/` | `build/bin/PhoenixGlobalIllumination-Public/` |
| Manifest | `src/mod.config` | `src/mod.public.config`, whose description is the text of the Workshop page |
| Menu | three sections | Global Illumination (eight settings) and Eye Adaptation; the version stands in the place of the third tab |
| Live Tuning, Live Message, Stay Still, locks, pictures, recording | yes | not compiled: `src/diagnostics/` and `src/menu/LiveCard.cs` are left out |
| Diagnostics, GI View, information rows, composite self-check, GPU recorder, detailed log lines | yes | left out with `#if !PUBLIC_EDITION` |

ID, folder, settings files, defaults, share codes, shader bundle and GI claim are the same. So only one of the two can be installed in `Mods`, and the game refuses a second mod with the same ID; a local copy goes before a Workshop copy. `src/exposure/` has no edition switch. New code for agents, tests or measuring belongs in `src/diagnostics/` or behind the switch. `tests/ShareTests/Public.cs` checks the built Public DLL: names, texts, files, keys, outside calls, frame steps, and that every graphics method equals the approved 0.1.5.

## Parts

| Folder in `src/` | Role |
| --- | --- |
| `Mod.cs` | Loader entry, camera hooks, Mod Enabled, menu lifecycle, focus and STOP |
| `menu/` | `Contract.cs` (rows and sections), `Pages.cs` (the three categories), `Surface.cs` (UI Toolkit window), `Layout.cs` (all dimensions, shared with the layout tests), `MenuState.cs` (lifetime rules, last page and scroll) |
| `gi/` | GI engine: world window, lights, kernels, composite, measurements. `Center.cs` is its settings and menu adapter. `Pool.cs`: light set that does not depend on the look direction. `Rules.cs`: start gate and restart after a stop |
| `exposure/` | `ExposurePanel` binds rows to HDRP for one camera. `EyeAdaptation`, `EyeModel`, `EyeGuard`, `ExposureHistory`: exposure and its reset protection. `NaturalVision`, `VisionModel`, `SceneMeter`: vision. `Glare`, `GlareModel`, `PlantGlare`, `PlantFinder`: Adaptive Light Glare. `ExposureReader`: read-only exposure value |
| `settings/` | `SettingsState` (files, one-frame values), `MasterSwitch`, `Share`, `ShareCode` |
| `diagnostics/` | Live Tuning session and its allowlist, movement lock, messages and answers (`LiveNotes.cs`), rows of the Diagnostics section, GI memory value |
| `shaders/` | Unity asset tree, bundle loader, prebuilt bundle with its build manifest |

**GI in one paragraph.** The world around the player is a 128³ block window. `PhxGiDirect` lights block faces, `PhxGiGather` traces 8 to 128 rays per face and accumulates bounce light, `PhxGiSmooth` applies Softness and Stability for display only, `PhxGiTrace` brings the result to the screen, and the composite pass adds it to the native image. The trace target follows the camera's dynamic resolution. The memory budget is 256 MiB.

**GI Light Falloff (0.1.4).** `Falloff.cs` is the law and the plan, without Unity. Bounce light keeps its full strength over the first 3 m from the surface that reflects it, then fades by exp(−(d − 3) / L) with L = 600 / percent metres. `PhxGiGather` counts hits only up to its ray length, so up to four gathers per frame with different ray lengths, blended to equal shares, follow the law. The rays of GI Quality are divided 1/8, 1/8, 1/4, 1/2. Steps that reach Trace Distance are merged, and 0 % is exactly the one gather of 0.1.3. `PhxGiSmooth`, `PhxGiTrace` and the composite do not know about it. Native direct light is never changed. The range is 0 to 100 %, default 0. `gi-v1.cfg` holds it as an optional ninth field, written only above 0 %, so 0.1.3 still reads the file of a player who does not use it. Numbers: [study](research/GI_0_1_4_LIGHT_FALLOFF.md).

**GI start and stop.** GI needs the terrain atlas `TB_diffuse`. Its size and format follow the game's Terrain Texture Detail, so only the proportions are checked. A stop for a passing reason is repeated after 1 to 30 s (`GiRetry`); a shader bundle error or an unexpected fault is final. A new camera size rebuilds the binding.

**GI light set.** The game's `PointLightPool` offers a light only near the look direction. GI reads torches from their own state and keeps the last state of other pooled lights while they are out of view. In view the pool decides. Changing the room or airlock clears this memory.

**Mod Enabled.** OFF ends Live Tuning, which restores its values, then parks exposure and vision and stops GI dispatch and composite. GI memory is released after 30 s. Settings, files and Share codes keep the owner's values, and the rows are locked. The switch is not a shared setting and Restore Game Defaults does not change it.

**Menu lifetime.** Losing the window leaves the menu open without input. The game's pause screen, another text field or a missing camera sets it aside until the input is free again. Only the owner, leaving the world, unloading, a changed module or a repeated loss of input closes it. Leaving the window no longer starts an armed Live Tuning session.

**Walking with the menu open.** The right mouse button switches between the menu and walking. While walking, the game's own rule list (`UIManager.AddUIRules`, id `PhoenixGlobalIllumination.Walk`) blocks building, digging and machines. The rule is removed when the menu closes.

**Movement lock.** One rule in the game's own list, id `PhoenixGlobalIllumination.Hold`, with two reasons. `Held`: the step `hold N` (0 to 120 s) of a running command; it ends with that command, when a step is refused or after its time. `Still`: Stay Still, set by the owner's row or by the agent (`still 1`). The rule is removed when both are off. NUM 0 clears both and marks a running command as interrupted; for 10 s after that the agent cannot lock again. A lock set by the agent opens after 120 s without a command. Every session stop clears everything first. Nothing is saved or shared.

**Menu during a session.** `LiveSession.MenuOpened` interrupts a running command, restores the starting values and releases the settings files, so the menu behaves as without a session. `set`, `hold`, `shot` and `restore` are refused until it closes. Closing takes a new snapshot of the values, so the owner's changes become the starting values. Messages, answers and Stay Still go on.

**Live Message card.** `LiveNotes` (engine-free) holds one current message and the last question with its number. `LiveCard` is a separate UI Toolkit panel, made with the session and removed with it, redrawn only when something on it changes. Since 0.1.5 it stands at the bottom centre, directly above the game's hotbar, and grows upwards; `Layout.CardBottom` repeats the game's own rule for the size of that bar, so the place is right at every resolution. It takes neither cursor nor keyboard: the owner answers with physical number pad keys, which the game leaves unbound, or with the menu's own pointer. A key is named on the card only while it works. While the inventory, another window, the pause screen, the console or a text field is open, the card is out of the way and the keys do nothing, except NUM 0. Before a `shot` step the card is hidden for 3 frames (`Veil`), because `ScreenCapture` takes the finished frame with every panel. Exposure and GI values are read from HDRP buffers and never contain it.

**Live Tuning status (0.1.5).** The whole system, its protocol and its reuse elsewhere: [LIVE_TUNING_ARCHITECTURE](technical/LIVE_TUNING_ARCHITECTURE.md). The strip below the card shows one word of `LiveSession.Phase`: LIVE ACTIVE, LIVE PAUSED (menu open), WAITING FOR OWNER, TEST RUNNING, STAY STILL, TEST COMPLETED. Each one is a fact of the session. A test of several commands is announced with `test begin` and ended with `test done`; a test that the owner, the menu or 120 s of silence has ended cannot be completed afterwards. There is no progress value.

**Commands.** A command file has `id=`, `session=`, `from=` and `lang=` lines, then steps. `say`, `ask`, `got`, `clear`, `still` and `test` need the name of the running session. `lang=lt` or `lang=en` is the language of the agent's texts, for the few fixed words beside them. Texts are checked for length and characters and shown without rich text. `live/mod.txt` holds version, module id, process id, world and session state, written on a change only. The PC tool trusts it only while that process lives, and compares the module id with the installed DLL.

**Exposure in one paragraph.** At `beginCameraRendering` the bindings write their values into the camera's HDRP volume stack. At `endCameraRendering`, and again as a safety at `endContextRendering`, they restore what was there. If another mod changed the value in between, its value stays and the binding is suspended.

**Adaptive Light Glare (0.1.5).** A glowing plant is burnt white by the glow of its own material, in the dark 90 times (pods) to 560 times (mushrooms) above white. `PlantFinder` looks every 0.25 s into the loaded segments around the player for plants with a model. `PlantGlare` then puts a property block on the one glowing renderer, which lowers `_GlowAmount` or `_EmissiveColor`. `GlareModel` is the law, without Unity: a share, in stops, of what lies above Keep, growing smoothly from the activation distance to a fifth of it. Keep is a brightness as the picture shows it before the tone curve: half of white for pods (`_GlowAmount`, they glow all over and their own lamp lights them), eight times white for HDRP's Lit plants (`_EmissiveColor`, small glowing spots on a dark body, which have to outshine the wall beside them; the owner chose this look in the game). Between exposure and picture stand the game's Brightness and Gamma settings, which the game writes into HDRP's `LiftGammaGain`; `Glare.cs` reads them with each search. The block is written in `LateUpdate`, because the GPU Resident Drawer reads changed renderers once per frame after it. The shared material, the plant's light, bloom and exposure are never written. A renderer that already has a block, or whose block something else changes, is left alone. The feature is OFF by default, works without Eye Adaptation and Natural Vision, and only reads the exposure and `LiftGammaGain`. Numbers: [study](research/GI_0_1_5_ADAPTIVE_LIGHT_GLARE.md).

## HDRP ownership

| Property | This mod | Control Center |
| --- | --- | --- |
| `Exposure`: mode, adaptationMode, histogramUseCurveRemapping, curveMap, limitMinCurveMap, limitMaxCurveMap, both adaptation speeds, histogramPercentages | writes per camera | – |
| `Exposure`: compensation, limitMin, limitMax | reads | writes compensation |
| `ColorCurves`: lumVsSat, master | writes per camera | – |
| `ShadowsMidtonesHighlights`: shadows, shadowsStart, shadowsEnd | writes per camera | – |
| `LiftGammaGain`: gamma, gain (the game's Brightness and Gamma settings) | reads | – |
| Fog, sky, sun, lights, GBuffer, depth | reads | writes fog, sun, light and reflection settings |
| ColorAdjustments, WhiteBalance, Bloom, AO, Tonemapping, SSR and others | – | writes |

Not HDRP, but also owned: the property block of a glowing plant's renderer (`_GlowAmount`, `_EmissiveColor`), only while Adaptive Light Glare is ON and the player is near. The owner approved this narrow exception on 2026-12-25. Sources and documents of Control Center use neither property blocks nor these two properties. If it ever sets a block on a plant, this mod sees it and leaves that plant alone; it must then not remove blocks that it did not set.

The written sets do not overlap. This was checked against the sources of Control Center 0.3.3 and the combined 0.3.17. The table must be checked again when the new Control Center exists.

Interactions that are not write conflicts:

- **Order of Exposure comp.** Eye Adaptation reads `compensation` when its hook runs. If Control Center's hook runs later, Eye Adaptation uses the game's own value and the image differs by the slider's amount in the adapted range. The loader's mod order decides this. A future Control Center should apply compensation before other mods, for example in `beginContextRendering`.
- **Two copies of the same functions.** GI uses the process-wide claim `INFERSSD_PHOENIX_GI065_CLAIMED`, shared with the older combined builds, so only one GI runs. The other shows "GI already active in another module". Eye Adaptation and Natural Vision are not offered while another mod already overrides the same HDRP values. Keep the claim name.
- **Shortcut.** The game has no default binding on NumPad * (checked in `PhoenixInput`). If the player has bound it, the menu does not open and the log says so. NumPad / stays free for Control Center. Only one menu can be open, because both take the game's text input.
- **Volume state.** GI adds light before tone mapping, so Control Center's colour, bloom and exposure settings also act on it. This is intended.

## Settings and Restore Game Defaults

"Restore Game Defaults" resets this mod's 20 settings and switches Live Tuning off. It touches nothing of another mod. Settings of the older combined builds are not imported, and their `PUG1-…` codes are refused.

A shared list may change only together with `ShareCode.Schema`. A new row gets `Since` (its first schema) and `Legacy` (its value for older codes), so older codes stay readable.

| Schema | Written by | Missing today | Value given on import |
| --- | --- | --- | --- |
| 1 | 0.1.0 to 0.1.3 and their diagnostic packages, 0.1.4-d1 | GI Light Falloff | 0 % |
| 1, 2 | the above, 0.1.4-d2, 0.1.4 | Adaptive Light Glare, Glare Reduction, Activation Distance | OFF, 70 %, 10 m (the defaults) |
| 3 | 0.1.5 | – | – |

- The preview marks such values with "(default)". Only the settings of the code's own part change: a GI code never touches the Eye settings and the other way round.
- `tests/ShareTests/released-codes.txt` holds 60 codes written by the released plugins 0.1.0 to 0.1.4 themselves. The lists of all 14 packages in `releases/testing` up to 0.1.4 have one of the two recorded fingerprints.
- Refused as before: other schemas, a list that does not fit its schema, wrong length, values out of range, a wrong checksum, and `PUG1-…` codes of the combined mod.
- An undo copy that an older mod left on disk still works. It leaves the settings alone that the older mod did not have.
