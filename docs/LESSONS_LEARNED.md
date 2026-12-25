# Failed experiments and lessons learned

**Project author: Ridas**

What did not work, and what it taught. The evidence is in the linked reports, which stay the authority.

## Approaches that were given up

| Tried | What went wrong | What replaced it | Report |
| --- | --- | --- | --- |
| Light transport from the camera image | It changed with the view and leaked | Transport in the block world around the player | [0.3.7](research/GI_0_3_7_ROOT_CAUSE.md) |
| Gaussian mean for Softness | Flattened corners | Local linear fit, for display only | [0.3.12](research/GI_0_3_12_NORMAL_QUALITY.md), [0.3.13](research/GI_0_3_13_NATURAL_FALLOFF.md) |
| 192 to 1024 rays | 256 rays cost twice as much for about a quarter less noise | 128 rays at most, GI Stability | [rays](research/GI_0_1_3_RAYS.md) |
| One bigger block window | 64, 96, 128 m need 289, 793, 1686 MiB | Better centring: 52 m at no cost | [coverage](research/GI_0_1_3_COVERAGE.md) |
| Not resolving unchanged segments again (0.1.3-d1) | No gain: nearly every segment holds ores | Ores compared separately in d2. Block copy halved, still no proven FPS gain | [status](../PROJECT_STATUS.md) |
| Multi-Bounce control, artificial light on dark block sides | Both would falsify a correct result | Nothing: bounces are already unlimited, dark sides face away from the lamp | [lighting quality](research/GI_0_1_3_LIGHTING_QUALITY.md) |
| Glare law without the game's Brightness and Gamma (0.1.5-d3) | Mushrooms looked switched off, although the numbers were good | Both settings counted in (d4), then the look that Ridas chose in the game (0.1.5) | [glare](research/GI_0_1_5_ADAPTIVE_LIGHT_GLARE.md) |

## Defects that taught something

| Version | Defect | Lesson |
| --- | --- | --- |
| 0.1.0 | GI never started below Terrain Texture Detail High | Check proportions, not one size. Test with the game's default settings |
| 0.1.1 | GI stopped after 30 frames with 32-bit HDR colour, the game default | The development PC had other settings than a new player |
| 0.1.2-d1 to d4 | Sun on floors inside the base and the hall | The base is a mesh without blocks: "no block" does not mean "open air" |
| 0.1.2-d2 | Flickering lamps suspended GI Stability | Only sudden changes count as a change. Do not mix ray noise with a real pulse of the lamp |
| 0.1.5-d2 | A segment being unloaded could have stopped the glare feature | Found by review, and now played by the world test |
| 0.1.5 tests | A message was read as an order and interrupted a test twice | Say who did it, and that nothing has to be done |
| Test script | A suite that did not compile ran its old build and reported no failure | A test run must fail when its build fails |

## Method

- Numbers do not replace the eye. The picture is judged in the game.
- Compare inside one session, by turns, with the camera locked. Two sessions or two places cannot be compared.
- The gather is not bit-deterministic. Compare several runs with several runs.
- More frames per second do not follow from less GPU work: in the measured places the main thread sets the limit.
- FPS measured without the game's window in front is worthless.
- PASS OFFLINE is not PASS LIVE. The labels are never mixed.
