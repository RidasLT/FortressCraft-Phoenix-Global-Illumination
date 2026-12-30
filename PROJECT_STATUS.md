# Project status

**Project author: Ridas**

## English documentation · 2026-12-30

Ridas approved English as the default language and authorised the English repository description and release notes for both 0.1.5 editions. The [documentation index](docs/README.md) links the Lithuanian originals and English translations. This documentation update leaves the mod, release packages and tags unchanged. The repository was public at the time of review.

## Build status recorded on 2026-12-25

| Item | State |
| --- | --- |
| Current version | **0.1.5**, stable, the last one before the suspension: `releases/stable/v0.1.5/`, the same ZIP in `releases/testing/v0.1.5/`, SHA-256 `D53C07AFED6DD78F237013111C32BF6392DC2FB40D5744F2322A8105D902733D`, plugin `7FA37B15F0B6102DDC32CFF251CDBF14DC2016DB10071A5223DBC668C92CA54A`. Passed offline and, as this exact package, live on 2026-12-25 with no failure (`live-final/`). Recovery points: 0.1.5-d4, d3, d2, d1 and 0.1.4 |
| Public Edition | **0.1.5 Public Edition** for the Steam Workshop, stable: `releases/stable/v0.1.5-public/`, the same ZIP in `releases/testing/v0.1.5-public/`, SHA-256 `903AC277E3387A844486569F6FBCF67F0B2772A6DEA4B82BBD6B0D74B25E8C26`, plugin `0992B2CA12DB6B1540280745605FB0EEC9DE4C55413B62DC74CCA2E9DF2ACF2A`. Passed offline and, as this exact package, live on 2026-12-25. Workshop item **3862933689**, public since 2026-12-25 ([facts](docs/workshop/README.md)). Page material, report and publishing steps: `releases/workshop/v0.1.5/` |
| Before it | **0.1.4**, `releases/testing/v0.1.4/`, ZIP SHA-256 `DC57629D93BFABEDA0CFC1388FF71914B63CFB504FC5D00F2CE940BD80BEC228`. The same code as 0.1.4-d2, which passed live on 2026-12-25. This exact package has not run in the game |
| Earlier | **0.1.3**, `releases/testing/v0.1.3/`. The same code as 0.1.3-d2 (only the version text differs), which the owner ran on 2026-12-24. The final package was found installed (DLL SHA-256 equal) and running on 2026-12-24 at 23:15. Never approved as stable, replaced by 0.1.5 |
| Previous versions | 0.1.2: GI works live with 32-bit HDR colour, never approved as stable. 0.1.1: GI stopped after 30 frames (32-bit HDR colour). 0.1.0: stopped with `blocker atlas` |
| Stable version | **0.1.5**, approved by the owner on 2026-12-25, in the game and again in the chat. Its Public Edition was approved on the same day |
| Baseline | combined 0.3.17 of `FortressCraft-Phoenix-Ultra-GI`. The owner ran it on 2026-12-24 with GI active, 4K, 128 rays, 100 % resolution, whole GPU frame about 10 ms, no mod exceptions in the log |
| Shader contract | `0.3.13-gi`, bundle SHA-256 `CBA7B912E6B96BFF7F063EAF2141A61E3CA87529589E27A66E3D1C08474999A1` |
| Evidence | `logs/2026-12-25-v0.1.5/` (`d1/` to `d4/` and `final/` checks of the packages, `live-d3/`, `live-d4/`, `live-final/` live data, `live-scripts/`) |

## Open

- A subscription from the Workshop has not been tried. The Workshop page still says "Author: InferSSD"; the project author is Ridas. To be corrected with the next upload.
- A new menu design is planned by the owner, later and with Codex. Not started, nothing of it is specified. Until then no code changes.
- A stable 60 FPS at 4K is not reached, see [KNOWN_ISSUES](docs/KNOWN_ISSUES.md).
- Everything that was put aside, with the first step for each topic: [PROJECT_RESUME.md](PROJECT_RESUME.md), "Deferred work". Among them GI beyond 52 m, the 1 m light patches, the short dark flash and the order of Exposure comp. with Control Center.

## Private GitHub repository, 2026-12-25

https://github.com/RidasLT/FortressCraft-Phoenix-Global-Illumination, private, branch `main`. Backup of the documents before it: `backups/2026-12-25-github/`. Logs: `logs/2026-12-25-github/`.

- No code, package, installed mod or setting changed. Both test runs of `tests/Run-Tests.ps1`: 0 failures. The GPU regression was not repeated: shaders and GI are unchanged.
- The tags `v0.1.5` and `v0.1.5-public` point to the same commit. A clean clone of it builds both released DLLs byte for byte, with one switch: "Reproduce the released DLLs" in [DEVELOPMENT](docs/DEVELOPMENT.md). Older versions have no tags, because their source was never in Git.
- Two Releases with the unchanged ZIPs. GitHub reports the same SHA-256 as the local files.
- Not in the repository: `backups/`, `logs/`, testing ZIPs, picture originals, `docs/reference/` and the private Gift preview. So GitHub is not a complete backup.
- Decision: pictures are optimised copies in `docs/images/`. There is still no picture of the real menu.
- Decision: no project board. The stored GitHub login has no right for it, and Issues with milestones are enough.
- The predecessor repository `FortressCraft-Phoenix-Ultra-GI` is another one and was not touched.

## 0.1.5 Public Edition, prepared on 2026-12-25 at the owner's request

Backup of the starting point: `backups/2026-12-25-v0.1.5-public`. Logs: `logs/2026-12-25-v0.1.5-public/`. How the two editions differ: "Editions" in [ARCHITECTURE](docs/ARCHITECTURE.md).

- One source, `-p:Edition=Public`. The Development build is byte for byte the approved 0.1.5. No graphics algorithm, default, settings file or share code changed.
- PASS OFFLINE: Development 0 failures (`tests/`, `tests-final/`), Public 0 failures (`tests-public/`), GPU regression 290/0, 153/0, 28/0, 23/0 (`gi/`), audit of the ZIP itself (`package-audit.txt`; the same audit fails for the Development package, as it should).
- Decision: the composite self-check of the picture (two copies and two dispatches every 15th frame) is not in the Public Edition. It only fed the Diagnostics rows and the log.
- Decision: no guard in the code against a second copy. The game refuses a second mod with the same ID, and a local copy goes before a Workshop copy.
- Decision: the first upload is `Private`. The game sets the visibility again at every upload, so an update of a public page needs `Public` in `src/mod.public.config`.
- Live, 2026-12-25 (`live-final/`): the owner ran this exact package, found menu and functions good and approved it. The log and the installed files agree: the three files of the package are identical, GI drew 11820 frames, menu opened 3 times, Mod Enabled OFF and ON 3 times, settings of the Development Edition kept, no exception. Not seen there: a changed value or a pasted share code, so these two are PASS OFFLINE only.
- Found before publishing: `INSTALL.txt` of the Development Edition was still in the installed folder `1`, because the ZIP had been unpacked over it. The game uploads that whole folder. Removed on 2026-12-25 with the owner's permission, `SteamPreview.png` and `MyAuthorIds.txt` (new, one line) put in place. The folder then equalled the stable ZIP and passed the audit (`upload-ready.txt`); the 21 other files in `Mods` are unchanged. Nothing uploaded.
- Found before publishing: the owner's Lithuanian mod translates the upload dialogs, so the steps name the Lithuanian texts and not only the English ones.
- Final Workshop presentation, 2026-12-25: the owner's description and a second artwork, gallery in upload order. The approved Workshop text (icons, 2026-12-25) is only in `releases/workshop/v0.1.5/mod.config` and in the installed copy; `src/mod.public.config` and the ZIP have the older one. Before the next Public package move it to `src/` and adapt the text check in `tests/ShareTests/Public.cs`, which refuses its words "60 FPS" and "guaranteed" and expects "InferSSD" at the end. DLL and bundle stay those of the stable ZIP. Backup: `backups/2026-12-25-v0.1.5-workshop-final/`. Nothing uploaded.
- Uploaded on 2026-12-25 on the owner's explicit order with `tools/WorkshopUpload` (new; it only creates or continues this private item and refuses the owner's other mods). Steam returned the same text, sizes, tags and gallery order; the other two items are unchanged (`workshop-upload.txt`).
- Backup of the approved source: `backups/2026-12-25-v0.1.5-public-final/`.
- Gift: BLOCKED for any public package (Steam's rule against advertising, Anthropic's Guest Pass terms). Private preview only: `docs/design/Gift-Preview/`. The artwork is at `docs/design/design/Gif/Phoenix-Gift.webp`, not at the path of the request.
- Screenshots: PARTIAL. Six real ones; none of the public menu and none of Natural Vision alone.
- Corrected in `tests/Run-Tests.ps1`: a suite that did not compile ran its old build and reported no failure. All logs of the project were searched: no earlier run has such an error.
- Not read: the Steam Subscriber Agreement and the Workshop agreement. The upload path was read in the game's code and never tried.

## 0.1.5, approved by the owner on 2026-12-25, the last version before the suspension

Backup of the starting point: `backups/2026-12-25-v0.1.4`, of the packages: `backups/2026-12-25-v0.1.5-d2`, `-d3`, `-d4`. Logs: `logs/2026-12-25-v0.1.5/`.

- Stage A, baseline: 0.1.4 source, package and installed files identical, all checks repeated. PASS.
- Stage B, Adaptive Light Glare: PASS OFFLINE. PASS LIVE with d3 and d4 for pods, the best setting for the owner is 100 % and 10 m. Mushrooms were too dark in d3 and still in d4; the look that the owner then chose is 100 % in 0.1.5. [Study](docs/research/GI_0_1_5_ADAPTIVE_LIGHT_GLARE.md). C# only, same shader bundle, Eye Adaptation and Natural Vision files unchanged.
- Stage C, Live Message card above the hotbar, key names, status strip, `test` step: PASS OFFLINE, PASS LIVE with d3 (`live-d3/`). [Technical page](docs/technical/LIVE_TUNING_ARCHITECTURE.md).
- Stage D, Share Settings: codes of 0.1.0 to 0.1.4 are read again, schema 3. PASS OFFLINE. HDR: 64-bit in use live, 32-bit offline only for Adaptive Light Glare and GI Light Falloff. Performance measured with d3: [KNOWN_ISSUES](docs/KNOWN_ISSUES.md). Restart test PASS LIVE with d4: all 21 settings as the owner left them, Live Tuning OFF, no lock, message or question.
- Stage E: [PROJECT_RESUME.md](PROJECT_RESUME.md) and the [underground lighting record](docs/research/NATIVE_UNDERGROUND_LIGHTING.md) are written. Final archive with its restore test: `backups/v0.1.5-final/`.
- Final package, live (`live-final/`): 0 failures. Mushroom at 100 % good three times, also with Eye Adaptation and Natural Vision; pod good; all 21 settings kept over the restart. The menu was opened twice in the middle of a test, because a message of the live script could be read as an order; the session went on as designed and the wording is corrected.
- After the tests the settings from before them were put back, as the owner asked. Those of the tests are kept privately in `backups/`. The owner then started the game with 0.1.5 at 06:30 and switched GI, Eye Adaptation and Adaptive Light Glare on in the menu (read from the settings files, Live Tuning OFF).
- Decision: the plant's glow is lowered with a property block on its renderer. Its lamp, bloom and the exposure stay as they are.
- Decision: a glare row without a value of the owner means the default, so old share codes set it back to "no value".
- d3, a defect found by the last code review: a part of the world that the game unloads at the same moment empties its list, and one such moment would have stopped the feature until the next start of the game. `PlantFinder` now goes on with the next part. The world test plays this case: the code of d2 fails there, that of d3 passes.
- d3, only for measuring: the recording also has the times of the main and the render thread.
- The GPU regression of d3 ran on the same kernels and GI files before its version text was set. Only `ShareCode.cs` (`Release.Build`) and `mod.config` changed after it. d4 changed no GI file either.
- d4, a defect found by the owner in the game: mushrooms at 100 % looked switched off. The game's Brightness and Gamma settings (HDRP `LiftGammaGain`) act after the exposure, and neither the simulation nor the law knew them. What the law called twice white was 0.48 of white in the picture. The law now counts them in and keeps glowing spots at twice white; pods look as in d3.
- d4, live (`live-d4/`): the law holds within 0.03 stops, also with the game's Brightness and Gamma. The owner found mushrooms at 100 % too dark and chose 75 % of 100, 88 and 75 %, seen without their values, and later the same picture among brighter ones. In 0.1.5 this look is 100 %: `KeepSpots` 8 instead of 2. Weakly glowing plants of the cold caverns now stay as they are; their glow does not burn out.
- d4, live: running away from a plant, the reduction is exactly 0 from 0.7 s after the activation distance on (time constant 0.2 s). The live script had judged the first moment after the distance; its criterion is corrected.
- Decision: 0.1.5 follows d4 directly, without a d5. The changed number gives a picture that the owner has already seen and chosen in the game, and the final package has to be run anyway.
- Decision: the glow is told apart by the shader property, not by colour or name of a plant.
- `Live.ps1 finish`: an owner who leaves the world during the last message has ended the session properly. Before, this was reported as an error.
- Found and left as it is: `tools/verify-releases.py` prints "is the same package in testing and stable" also for a version that is only in testing. The line means something only when a version is in both.

## 0.1.4, approved by the owner on 2026-12-24

Two stages, one after the other. Backup of the starting point: `backups/2026-12-24-v0.1.4`. Logs: `logs/2026-12-24-v0.1.4/`.

- Stage A, PASS OFFLINE, PASS LIVE (`live-d1/`, `live-d1b/`): Stay Still, Live Message, Live Response, menu during a session, pictures without the card, `Live.ps1 ready`. Design: [ARCHITECTURE](docs/ARCHITECTURE.md). Live script: `logs/2026-12-24-v0.1.4/live-scripts/a14.ps1`, rehearsed offline with `rehearse.ps1`. The card costs nothing measurable: 60.3 FPS and 8.9 ms with it, 60.4 and 9.0 without.
- Decision: NumPad \* no longer ends a session. It opens the menu and pauses the session, because Stay Still is a menu row that needs a running session.
- Decision: the card stands left of the mission list. In the upper right corner it would cover ARTHER and the missions.
- Decision: answers with number pad keys. Neither cursor nor keyboard is taken from the game.
- Stage B, PASS OFFLINE, PASS LIVE (`live-d2/`): GI Light Falloff, 0 to 100 %, default 0 % = 0.1.3. Law, rejected variants, accuracy and cost: [falloff study](docs/research/GI_0_1_4_LIGHT_FALLOFF.md). C# only, same shader bundle. Data: `logs/2026-12-24-v0.1.4/stage-b/`, checks of the package: `logs/2026-12-24-v0.1.4/d2/`.
- Decision: the share list has a new row, so `ShareCode.Schema` is 2. `EYE` codes of 0.1.3 stay valid, `ALL` and `GI` codes are refused.
- Live results of 0.1.4-d2: bounce light in the centre at 100 % is 35 to 89 % of that at 0 %, the owner preferred 100 % in four of five places and 0 % in the corridor. Standing 50, 49 and 48 FPS at 0, 50 and 100 %, 58 with GI OFF; walking 39 and 46. Script `live-scripts/b14.ps1`, rehearsal `rehearse-b.ps1`, evaluation `cost.py`.
- Decision: the default stays 0 %, because the assignment demands the 0.1.3 picture by default.
- Open: the owner sets GI Light Falloff to 50 %, closes the menu and the game and starts it again; the value must still be there (`gi-v1.cfg` ends with `|50`). Offline this passed. On 2026-12-25 the game was closed without opening the menu, so it says nothing about it.
- An exact falloff without steps needs one shader line and a Unity build. Proposal only.

## 0.1.3, approved by the owner on 2026-12-24

Completed and packaged on 2026-12-24. Results:

- Stage A: [third-party comparison](docs/research/GI_0_1_3_MINDAUGAS_REFERENCE.md). The owner's game also has the Workshop version 3.1.2 of that mod. It must be off during our tests.
- Rays: 192 to 1024 measured with several gather passes per frame. 256 rays cost twice as much as 128 (32.6 against 16.3 ms in the synthetic worst case) and lower the noise from 7.7 to 5.7 %. Not added to the menu: [ray study](docs/research/GI_0_1_3_RAYS.md).
- Coverage: the block window is centred better (C# only), so GI reaches 52 m instead of 44 m at no cost.
- Falloff and bounces: no new controls. Uniform shaft walls are native direct light, black block sides beside a glowstick are correct, bounces are already unlimited: [lighting study](docs/research/GI_0_1_3_LIGHTING_QUALITY.md).
- Menu: walking with the menu open (right mouse button). Diagnostics has new rows, and the garbled dash in `Sun / exposure` is corrected.
- Movement lock, only while Live Tuning measures.
- Main-thread work: d1 gave nothing, because nearly every segment holds ores whose look depends on their value, so 435 of 512 segments were still resolved in every pass. d2 compares only those ores: block copy 1.46 to 0.78 ms while walking. **No proven FPS gain:** GI adds 1.6 ± 0.4 ms per frame while walking with d2, 1.1 ± 0.4 with d1, 1.2 ± 0.2 with 0.1.2-d5.
- Glare on bright plants: native light, the same with everything of this mod OFF. No control in this mod. A reduction would need a new screen pass or native bloom (Control Center): proposal only.
- GI cost live, standing in the shaft (4K, 75 %): 128 rays 57.4 FPS and 11.0 ms GPU, 64 rays 57.9 and 9.1, OFF 59.5 and 5.5.
- Reach live: factor 0.76 at 43 m. 43 to 52 m offline only.
- Next candidates, each needs the owner's decision: main-thread cost of the light list (about 2 ms per frame, first candidate for FPS), single GI frames of 16 to 19 ms while walking, a second coarse level for 96 m, a glare pass.
- Owner pictures: `image(20261224-184701)`, `-185205` and `-185315` are not in `docs/design/GI-v0.1.3` under these names. The three `ChatGPT Image` files show plants, the glowstick and the shaft and are taken as those pictures.

## 0.1.2, live results of 2026-12-24

- Live gate of 0.1.2 passed with d1 (2026-12-24): GI at 32-bit HDR, measured / predicted 0.993, four light colours, shaft up and down, independent of the look direction. d3 passed flicker and base floor. d5 passed the hall floor by day with the door open (centre 4.38 with GI, 4.37 without, of 255).
- Frame rate, d3 with a focused window and the owner's settings (4K, 128 rays, 75 %): 59.1 FPS standing against 60.6 with GI OFF; walking 58 to 59, through the cave and the base 41 to 42. GI takes 2.4 to 3.6 ms of the main thread. d4, walking near the base by turns: 58.7 with GI, 60.1 without. d5, base to cave and back by turns: 54.8 with GI, 58.4 without; cave 53.8 and 58.1, lows 42 and 48. d1, window not focused: 55 FPS without GI and 49 with GI at 6 to 8 ms GPU time, window not focused. The limit is not the GPU, and no frame limit in the NVIDIA App; the game itself sets targetFrameRate 65. d3 shows the main-thread time of GI in the Live Tuning readings (`cpu voxels= lights= peak=`).
- The five owner pictures of 0.1.1 (2026-12-24, 16:22 to 16:30) show native light only: GI had already stopped.
- Also live: shaft up and down, moving patches, Mod Enabled, Alt+Tab, menu layout, frame rate, clipboard, STOP.

## Recorded, not fixed (taken over from 0.3.17)

- The combined 0.3.17 has the same terrain atlas and HDR colour limits (other project, not changed). It worked because the game was set to High and 64 bit.
- GI light is not fogged. Visible only in dense fog at long range.
- With 128 rays above about 400 fps, faint coloured light can settle too bright.

## Log

| Date | Task | Result |
| --- | --- | --- |
| 2026-12-24 | Extraction from 0.3.17 into this project | 0.1.0 packaged for testing |
| 2026-12-24 | GI recovery, stable light set, Mod Enabled, automatic start, menu | 0.1.1 packaged for testing |
| 2026-12-24 | 0.1.2, stages A and B: cause found in the live log, fixed; Live.ps1 no longer reports a false "Session ended" | 0.1.2-d1 packaged; live gate passed the same day |
| 2026-12-24 | 0.1.2, stages E, F (part): live Trace Distance, GPU cost and flicker measured; flickering lamps no longer suspend GI Stability | 0.1.2-d2 packaged; live: ray noise 6.9 / 4.2 / 3.5 % at GI Stability 0 / 50 / 100 % |
| 2026-12-24 | 0.1.2, stages C, D, G, J (part): 29 live places recorded with d1; sun on the base floor corrected; no upload of unchanged blocks; only sudden light changes suspend GI Stability | 0.1.2-d3 packaged; live: noise 6.4 / 2.0 / 2.0 %, base floor correct, hall floor behind the door wrong |
| 2026-12-24 | 0.1.2: a shell of unknown cells around the hall, whose roof and walls have no blocks (`Covered` in `src/gi/World.cs`) | 0.1.2-d4 packaged; live by day `sunAdd=0` from the base, but 16 % of the hall floor pixels still counted as sunlit |
| 2026-12-24 | 0.1.2: shell closed above the base door; the world test now sends sun rays at every hall floor cell | 0.1.2-d5 packaged and passed live; 0.1.2 packaged |
| 2026-12-24 | 0.1.3, stages C, D, E, G, H: ray, coverage and lighting studies, menu walking, movement lock, diagnostics rows, GI reach 52 m | 0.1.3-d1 packaged; live: menu walking and movement lock work, no FPS gain |
| 2026-12-24 | 0.1.3: glare traced to native light; segments with ores no longer resolved again, cheaper window move and light list | 0.1.3-d2 packaged; live: block copy halved, FPS not measurably better, reach confirmed to 43 m |
| 2026-12-24 | 0.1.3 final: full checks repeated, reports | 0.1.3 packaged for testing |
| 2026-12-24 | 0.1.4 stage A: Live Message, Live Response, Stay Still, automatic state query | 0.1.4-d1 packaged; passed live |
| 2026-12-25 | 0.1.4 stage B: GI Light Falloff; Live Tuning also records the slowest frame and garbage collections | 0.1.4-d2 packaged; passed live |
| 2026-12-25 | 0.1.4 final: full checks repeated (CPU 0 failures, GPU 290/0, 153/0, 28/0, 23/0), reports | 0.1.4 packaged for testing |
| 2026-12-25 | 0.1.5 stage B: Adaptive Light Glare; share codes of older versions readable again | 0.1.5-d1 packaged, passed offline |
| 2026-12-25 | 0.1.5 stage C: Live Message card above the hotbar, key names, status strip, announced tests | 0.1.5-d2 packaged, passed offline |
| 2026-12-25 | 0.1.5: last code review, search for plants corrected, CPU times in the recording, `INSTALL.txt` in the ZIP | 0.1.5-d3 packaged; live: everything passed except mushrooms, too dark |
| 2026-12-25 | 0.1.5: Adaptive Light Glare counts in the game's Brightness and Gamma | 0.1.5-d4 packaged; live: pods good, settings survive a restart, mushrooms at 100 % still too dark |
| 2026-12-25 | 0.1.5 final: mushrooms as the owner chose them, full checks repeated (CPU 0 failures, GPU 290/0, 153/0, 28/0, 23/0), reports | 0.1.5 packaged; passed live; approved as stable. **Development suspended** |
| 2026-12-25 | 0.1.5 Public Edition: second build of the same source without Live Tuning and Diagnostics, Workshop material, private Gift preview | 0.1.5-public packaged, passed offline |
| 2026-12-25 | 0.1.5 Public Edition approved by the owner after the check in the game: copied to stable, documents and publishing steps finished. No code changed | **0.1.5-public stable**, not published |
| 2026-12-25 | Private GitHub repository: documentation in order, Lithuanian README, pictures, two Releases, 13 Issues, checks | Repository complete. No code changed |
