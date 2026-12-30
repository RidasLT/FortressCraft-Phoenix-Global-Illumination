# Rendering diagnostics for 0.1.2

**Project author: Ridas** · [Lietuvių](RENDERING_DIAGNOSTIC.md)

**LIVE** refers to a game log or settings file, **SOURCE** to game or mod code inspection and **TEST** to real shaders running on an RTX 4090 outside the game. For 0.1.1 see `releases/testing/v0.1.1/extra/RENDERING_DIAGNOSTIC.md`.

## Why GI was missing in 0.1.1

**GI stopped after 30 visible frames because it accepted only a 64-bit HDR colour buffer. The game defaults to 32-bit HDR.**

| Stage | 0.1.1 session on 2026-12-24 at 16:17 | Evidence |
| --- | --- | --- |
| Mod, shaders and HDRP pass | Loaded, pass running | LIVE |
| Terrain atlas (Medium, 2048×4096) | Accepted, confirming the 0.1.1 fix | LIVE |
| Voxels | 512 segments, 0 missing | LIVE |
| Lights | 13 of 183 detected lights in use, including the red WorkLight | LIVE |
| Composite | `fault=expected mono one-slice RGBA16F array with one sample`, `draws=0` | LIVE |

GI remained inactive for the rest of the session. An earlier 0.1.1 session showed the same behaviour.

- `settings.ini` contained `hdrcolorbits=32`, `terraintexturedetail=1` and `custom=false` (LIVE).
- `GraphicsQualityOptions.ResolveHdrColorBits` returns 32 unless the player chooses 64. `PersistentSettings.ApplyHdrColorFormat` then sets HDRP to R11G11B10 (SOURCE).

## Did the project split lose anything?

No. The packaged 0.3.17, 0.1.0 and 0.1.1 DLLs have the same check and shader bundle (SHA-256 `CBA7B912…99A1`). Game settings differed.

| Setting | Combined project sessions with working GI | At diagnosis |
| --- | --- | --- |
| HDR colour | 64 bits in all 18 archived `settings.ini` files from 2026-12-22. The GI frames in the 12-23 logs required this format. | 32 bits |
| Terrain Texture Detail | High, 2044×4088 atlas | Medium, 2048×4096 atlas |

Restoring game defaults exposed both limitations. Version 0.1.1 removed the first and 0.1.2 the second. With these settings 0.3.17 would also stop (SOURCE, untested in game).

## Fix

- Accept both HDRP formats, R11G11B10 and RGBA16F. Create the measurement texture in the matching format because cross-format copies fail.
- Rebuild GI if the setting changes during play. Display “BLOCKED” for an unknown format and retry.
- Leave shaders, Eye Adaptation and Natural Vision unchanged.

In TEST scene 18, the 32-bit buffer received 99.4% of the GI light added to the 64-bit buffer and 98.6% in the blue channel. Coarser rounding accounts for the difference. All pixels were within two quantisation steps.

## Owner screenshots

The five screenshots taken on 2026-12-24 between 16:22 and 16:30 came after GI stopped. They show only game lighting and exposure, so they cannot establish GI behaviour in the shaft. This also explains why red light did not tint the walls.

## Live measurements starting with 0.1.2-d1

The player stood near a red WorkLight at 4K with 32-bit HDR, Terrain Medium, Eye Adaptation and Natural Vision off and GI at 1.0x (LIVE).

| Question | Result |
| --- | --- |
| Does GI work? | Yes. With `colour=B10G11R11_UFloatPack32`, red light appeared on the wall, ceiling and rock and disappeared with GI off. |
| Does the composite add the computed amount? | Measured / calculated ratio of 0.993 |
| Does Trace Distance work? | Yes. Lit surface counts at 4, 8, 16 and 32 cells were 8,110, 10,970, 20,450 and 31,400 respectively. Brightness near the lamp stopped increasing at 16. |

Stationary GPU frame time averaged over two rounds

| GI | Frame time | Increase over OFF |
| --- | --- | --- |
| OFF | 6.62 ms | |
| 8 rays, 50% | 8.54 ms | 1.9 ms |
| 8 rays, 100% | 8.90 ms | 2.3 ms |
| 32 rays, 50% | 9.27 ms | 2.7 ms |
| 128 rays, 50% | 14.17 ms | 7.6 ms |
| 128 rays, 100% | 14.91 ms | 8.3 ms |

Second measurement near an orange plant with the game window inactive

| Setting | FPS | GPU frame time |
| --- | --- | --- |
| GI OFF | 55.5 | 6.19 ms |
| 8 rays, 50% | 48.8 | 8.22 ms |
| 32 rays, 50% | 49.0 | 8.83 ms |
| 128 rays, 100% | 46.3 | 13.49 ms |
| 8 rays + Eye Adaptation | 50.4 | 8.33 ms |
| 8 rays + Eye Adaptation + Natural Vision | 50.0 | 8.39 ms |

The result fell short of 60 FPS. Even with GI off the game reached only 55 FPS despite a 6 ms GPU frame time, ruling out a GPU bottleneck here. GI added similar frame time at 8 and 32 rays. CPU work may explain part of it because unchanged blocks were resent approximately every 13 frames (SOURCE). This version stops resending them and displays CPU time. The in-game benefit had yet to be measured.

With 0.1.2-d3 the game window was active and the owner used 128 rays, 75%, Eye Adaptation and Natural Vision on.

| Situation | FPS | GPU frame time |
| --- | --- | --- |
| Standing by the red lamp | 59.1 | 7.55 ms |
| Same place, GI OFF | 60.6 | Unmeasured |
| Same place, 8 rays, 50% | 59.4 | 6.13 ms |
| Walking for 21 s and 8 s | 58.6 and 58.0 | 9.4 and 10.2 ms |
| Walking through cave and base for 36 s and 4 s | 42.2 and 41.0 | 10.6 and 12.8 ms |

GI cost about 1.5 FPS while stationary. **Walking did not sustain 60 FPS.** GPU time stayed below 13 ms even there, ruling out the GPU as the limiting factor. GI took 2.4–3.6 ms of CPU time per frame. Alternating GI on and off while walking near the base in 0.1.2-d4 yielded **58.7 FPS with GI (14 s) and 60.1 without (11 s)**.

The 0.1.2-d5 test repeated this on a round trip from the base into the cave with the owner’s settings, 31 s each.

| Walking | GI on | GI off |
| --- | --- | --- |
| Entire route | 54.8 FPS | 58.4 |
| Cave average | 53.8 | 58.1 |
| Slowest half-second in the cave | 41.7 | 47.9 |
| Half-second intervals below 50 FPS in the cave | 20% | 3% |

GI cost about 4 FPS in the cave and made brief slowdowns more frequent. Some occurred even with GI off. GPU frames took 9–11 ms in the cave. Near the hall doors they briefly took 15–18 ms with GI on, at 42–49 FPS. The cause was not investigated.

## Colour, shaft and viewing direction (0.1.2-d1, LIVE)

- Three views at each of 29 locations showed GI on, GI off and “Indirect”. Indirect light retained the red of the WorkLight, violet and orange of plants and green of torches.
- GI worked looking both down and up the shaft (top y 251, bottom y 176). Looking up from y 227, GI added about 31% more light at the centre of the image.
- Rotating in place in the shaft from 2° to 321° changed directly lit surface counts by less than 2% and ray hits by less than 0.2%. GI was independent of viewing direction.
- GI faded beyond 32 m from the camera and disappeared at 44 m. Looking down from y 238, only 77% of GI applied at the image centre.
- In 0.1.2-d1, at most 42 of 64 lights were used in the shaft and cave. Near the base in 0.1.2-d5, all 64 were used and on one occasion the limit excluded 24.

## Sunlight on the base floor

The main base is a single model without blocks. GI saw open space there (`enclosed=0.00 skyClearance=10`). The game disables sunlight indoors. GI restores it where it sees sky, so sunlight appeared on the base floor with `sunFactor=0.78` and `sunAdd=0.22` (LIVE).

- GI now uses the game’s own boundaries (`IsLocationInBase`) to detect the base interior and draws nothing there. In 0.1.2-d3 the base floor looked identical with GI on and off (LIVE).
- **Hall beyond the doors.** In 0.1.2-d3 the floor still lit up white when viewed through open doors from inside the base, with `sunFactor=0.85` and `sunAdd=1.78` (LIVE). The hall roof and walls are also a model without blocks. Version 0.1.2-d4 adds one opaque cell layer around the game-defined hall volume (15 × 8 m, z 19–133). The hall air and floor are unchanged, preserving lamp light bounce.
- **Gap above the doors.** Looking out from the base by day in 0.1.2-d4 (14,932 sunlit surfaces), `sunAdd=0` and the visible hall floor stayed dark with GI on and off. From inside the hall, GI still treated 16% of visible floor pixels as sunlit (`sunPx=21112`, LIVE). A gap remained above the doors between the base boundary (y 2) and roof (y 7). Version 0.1.2-d5 closes it. Of the 2161 test sunlight rays that previously reached the floor through it, none now get through (TEST).
- **0.1.2-d5 in game (LIVE).** Daylight, 17,797 sunlit surfaces, doors open and the entire hall floor visible. Centre brightness was 4.38 with GI and 4.37 without on a scale of 255, with `sunAdd=0`. Screenshot file `live-4-saule-saleje.jpg`.
- From inside the hall the floor also looked identical with GI on and off (LIVE).
- Base walls and furniture already received no GI because they are not blocks.

## Flickering blocks

The image combines real lamp pulses with ray noise. The game’s lamps pulse enough for the brightness of the entire “Indirect” image to vary by a factor of 3.7 between frames. GI correctly follows that variation. The measurements below isolate noise by comparing a patch with its immediate surroundings.

After each light change GI Stability switches off locally for 0.6 s. Version 0.1.1 treated a 2% power change or 10 cm displacement as a change, so stabilisation rarely operated near flickering or pulsing lamps.

| Test | Median noise | Evidence |
| --- | --- | --- |
| 0.1.2-d1, 8 / 32 / 128 rays, GI Stability 50% | 14.3 / 9.9 / 7.7% | LIVE |
| 0.1.2-d1, 8 rays, GI Stability 100% | 16.7%, stabilisation ineffective | LIVE |
| 0.1.2-d2, 8 rays, GI Stability 0 / 50 / 100% | 6.9 / 4.2 / 3.5%, stabilisation effective | LIVE |
| 0.1.2-d3, 8 rays, GI Stability 0 / 50 / 100% | 6.4 / 2.0 / 2.0% | LIVE |
| Constant light, 8 rays, GI Stability 0 / 50 / 100% | 7.6 / 3.2 / 1.9% | TEST, scene 14 |

Captures for d1, d2 and d3 used different locations. Compare only within a row or between 50% and 100% in the same version. Estimates use 5–6 screenshots per setting.

**0.1.2-d3** addressed the remaining triggers.

- ARTHER’s red and green lamps flash every 2.1–2.2 s (LIVE), exceeding the d2 threshold of 2 s. Within 5.5 m of ARTHER, stabilisation went from disabled 57% of the time to 0% (TEST).
- Slowly glowing plants, a steadily pulsing lamp and a swinging lamp now disable stabilisation 0% of the time (TEST).

Near the red lamp in 0.1.2-d3, stabilisation stayed active for all 18 frames (LIVE). Lamp pulses caused bounced light to vary by 34% at GI Stability 0%, 12.5% at 50% and 5.4% at 100%.

The trade-off is that bounced light pulses less strongly than the lamp. At GI Stability 0% it tracks the lamp exactly.

## Curved patches on walls

Some “Indirect” frames show sharp curved bands and rings on a flat wall, changing each time. Darker and lighter areas resemble two moments blended together as the lamp pulses. **The cause remains unknown.** In 0.1.2-d3 the patches appeared only at GI Stability 0%. None of the 11 frames at 50% and 100% showed them (LIVE).

The investigation ruled out the following explanations.

- GI shaders retain block surface values but no previous frame pixels from which to form a curved edge. The same situation outside the game produced a smooth image with a maximum change of about 2% over 4 pixels (TEST, scene 20).
- Temporal anti-aliasing was absent, with `antialiasing=SubpixelMorphologicalAntiAliasing` and `jitter=0` (LIVE).
- NVIDIA Smooth Motion was disabled in the owner’s NVIDIA App settings on 2026-12-24. The process loads the driver’s frame generation module `nvngx_dlssg.dll`, which alone does not establish use.
