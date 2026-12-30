# Handoff

**Project author: Ridas**

**2026-12-30 · English documentation.** Ridas authorised publication of the English documentation, [repository description and release notes][github-text]. Keep [both languages](docs/README.md) linked. The authorisation covers documentation only. Existing release files and tags stay unchanged.

[github-text]: docs/release/GITHUB.md

State on 2026-12-25: **0.1.5 is finished, passed offline and live, and is approved by the owner as stable. Development is suspended: [PROJECT_RESUME.md](PROJECT_RESUME.md). Begin nothing without a new request of the owner.**

**0.1.5 Public Edition:** run in the game and approved by the owner on 2026-12-25, copied to `releases/stable/v0.1.5-public/`. Uploaded on 2026-12-25 on the owner's explicit order as Workshop item 3862933689 (https://steamcommunity.com/sharedfiles/filedetails/?id=3862933689), public since the same day. The installed `mod.config` has the new description and so differs from the ZIP on purpose. Keep `WorkshopFileId.config` in the mod folder (copy in `releases/workshop/v0.1.5/`). An upload needs the owner's order each time. No more code changes now: a new menu design comes later, with Codex, see "Menu design" in [PROJECT_RESUME.md](PROJECT_RESUME.md).

**GitHub:** the repository https://github.com/RidasLT/FortressCraft-Phoenix-Global-Illumination holds the source, tests, documents and the two stable Releases. Commit and push only on the owner's request. Open work is in its Issues; nothing of it is approved. Large raw data stays local, see [DEVELOPMENT](docs/DEVELOPMENT.md).

## What was done

0.1.5, Adaptive Light Glare: `GlareModel.cs` is the law without Unity, `PlantFinder.cs` reads the game's plant lists near the player, `PlantGlare.cs` sets and removes the property blocks, `Glare.cs` holds the rows, the file `glare-v1.cfg` and the frame step, called from `Mod.LateUpdate`. Rows without an own value stay unset, so nothing is written for a player who never touches them. Live keys `glare.enabled`, `glare.reduction`, `glare.distance`; readings `glare=` and `plant=`.

0.1.5, Live Message: `LiveCard.cs` is new, `Layout.cs` places it above the game's hotbar with the game's own size rule. `LiveSession.Phase` gives the status word, the step `test begin|done|cancel` announces a test of several commands. `KeysFree` in `LiveHost.cs` decides when the card and its keys are away.

0.1.5, Share Settings: a shared row has `Since` and `Legacy`, so codes of schemas 1 and 2 are read. `tests/ShareTests/released-codes.txt` was written by the released plugins themselves.

0.1.5-d3: `PlantFinder` survives a segment that is being unloaded, the recording has `main_ms`, `wait_ms`, `render_ms`, the ZIP contains `INSTALL.txt`.

0.1.5-d4: `GlareModel.Behind` turns a brightness as shown into one after exposure, with the game's Brightness and Gamma (`LiftGammaGain`, read by `Glare.Grading` four times a second). `KeepBody` is for `_GlowAmount`, `KeepSpots` for `_EmissiveColor`. The recording has `gain=` and `power=`.

0.1.5: `KeepSpots` is 8 instead of 2, chosen by the owner in the game with d4 (75 % there). Nothing else in `src/` changed. A lower number makes mushrooms darker at 100 %; tests, `Law` in `c15.ps1` and the study name the number too.

Live test: `logs/2026-12-25-v0.1.5/live-scripts/c15.ps1` leads the owner through everything and waits for the session by itself. The usage lines at its top also describe the check after a restart. `rehearse-c.ps1` plays the owner offline.

0.1.4-d2: `src/gi/Falloff.cs` holds the law and the plan of up to four gathers per frame, `Gi.cs` runs them, `Center.cs` has the row and the optional ninth field of `gi-v1.cfg`. Live key `gi.falloff`. The later kernels (`PhxGiSmooth`, `PhxGiTrace`) need the values of the whole frame, so the loop sets `_PhxGiTune`, `_PhxGiCount`, `_PhxGiFrame` and `_PhxGiShift` back. GPU scene 21 compares the steps with the exact law on the CPU. Two equal GPU runs always differ by 0.01 to 0.03 % after the first frame, and the amount itself varies, so scene 21 compares 7 runs with 7 (permutation test), never one pair.

0.1.4-d1: `LiveSession` has two lock reasons (`Held`, `Still`), a paused state while the menu is open and the verbs `say`, `ask`, `got`, `clear`, `still`. `LiveNotes.cs` holds the message and the question, `LiveCard.cs` draws them, `LiveHost.cs` has the keys and `Veil` (card out of pictures). `LiveStatus` writes `live/mod.txt`. `src/gi` and the shaders are identical to 0.1.3. The played owner for rehearsals is `EyeTests serve … sim`.

0.1.3: walking with the menu open (`MenuLife`, `Mod.Walk`), movement lock for Live Tuning (`hold`), Diagnostics rows (`GiReadouts.cs`), window centring and a 52 m reach (`VoxelWindow.Centred`), unchanged segments skipped with ores compared separately (`SameLooks`). Shaders, Eye Adaptation and Natural Vision unchanged. Live scripts used: `build/tests/d4walk.ps1` (walk, GI by turns), `d2cost.ps1` (standing cost), `d2shaft.ps1`, `d1spot.ps1`. FPS of two walks can only be compared through the GI ON/OFF difference within one walk: the scene changes between sessions.

0.1.2-d1 accepts both HDRP camera colour formats. The game default is 32-bit HDR colour (R11G11B10), the mod accepted only 64 bit (RGBA16F). GPU scenes 18 (32-bit colour) and 19 (light colours). Shaders unchanged.

0.1.2-d2: `GiChangeTracker` no longer treats a flickering lamp as a change (`FlickerTurns`, `FlickerSeconds`), the `gi frame=` log line names anti-aliasing, upscaler and projection jitter, scene 20 proves that the kernels make no edges on a flat wall. Live data of d1: `logs/2026-12-24-v0.1.2/live-d1/`.

0.1.2-d3: live in d2 GI Stability lowers the ray noise (6.9 / 4.2 / 3.5 % at 0 / 50 / 100 %). The first figures (58 / 58 / 63 %) mixed noise with the real pulse of the lamps: use `live-d2/noise.py`, not a plain deviation between pictures. ARTHER's status lamps blink every 2.1 to 2.2 s, so `FlickerSeconds` is now 3. Only a jump within `JumpSeconds` opens a change sphere (`GiChangeTracker.Jumps`). The Live Tuning readings show `stability … active=`, which should stay near 0 while nothing is switched. Data: `logs/2026-12-24-v0.1.2/live-d2/`.

Cells inside the main base (`LocalPlayerScript.IsLocationInBase`) are unknown to GI, so the restored sun no longer lands on the base floor. `VoxelWindow.Changed` skips the upload of an unchanged window. Live readings show the main-thread cost.

0.1.2-d4: the hall in front of the base door has a roof and walls without blocks. `VoxelWindow.Covered` adds one layer of unknown cells around the space that the game shelters there (x -7..7, y -1..6, z 17..132 from the centre), so lamps in it still give GI. d4 left it open above the door (y 3..6 at z 17); d5 closes that.

0.1.1 corrected the terrain atlas size check, makes the GI light set independent of the look direction, adds Mod Enabled, automatic start and the compact persistent menu. All changes are C#; the shader bundle is unchanged. Causes and evidence: [RENDERING_DIAGNOSTIC](docs/release/RENDERING_DIAGNOSTIC.md).

0.1.0: the GI, Eye Adaptation, Natural Vision and diagnostics of the combined build 0.3.17 were moved into this project. It is an extraction: no new graphics function, same shader bundle. See the [manifest](docs/EXTRACTION_MANIFEST.md) for every file.

## Read before you change something

- [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md): parts, settings, HDRP ownership, what must not be renamed.
- [docs/KNOWN_ISSUES.md](docs/KNOWN_ISSUES.md): limits, open questions, constraints that earlier work paid for.
- [docs/research/README.md](docs/research/README.md): which report explains which part of the code.

## Next steps

None for an agent. Everything that was put aside is listed in [PROJECT_RESUME.md](PROJECT_RESUME.md), "Deferred work". Nothing of it is approved.

## Practical notes

- `tests/Run-Tests.ps1` builds the DLL that `tools/Package.py` packages. Do not build again between the two.
- The GPU scenes 11 and 13 in `RunGi.ps1` report milliseconds. Do not use the GPU for other work while they run.
- `src/menu/Layout.cs` is the only place for menu dimensions. The layout tests read it.
- `build/tests` caches the compiled exposure kernels. Delete the folder to compile them again.
- Player settings of the old combined build are in another folder and are not imported.
