# Testing and results

**English** | [Lietuvių][lt]

**Project author: Ridas**

| Label | Meaning |
| --- | --- |
| PASS OFFLINE | Automated tests passed without running the game |
| PASS LIVE | Verified in game |
| PARTIAL | Only some aspects were verified |
| FAIL | Target missed |
| NOT TESTED | No test performed |

## Test system and conditions

RTX 4090 24 GB, Intel Core i9-10900K, 64 GB DDR4, ASUS ROG Swift PG42UQ OLED, 3840 × 2160, Windows 11 Pro, DirectX 12, FortressCraft Phoenix 1.00d, Unity 6000.2.7f2.

Tests generally used the default game graphics settings with fog disabled at 4K. Each result lists the mod settings used.

**Exceptions.** Earlier tests used different game settings. Testing the combined 0.3.17 mod with Terrain Texture Detail set to High and 64-bit HDR meant that two bugs affecting the defaults went undetected until 0.1.0 and 0.1.1. Tests used 32-bit HDR from 0.1.2-d1 through 0.1.3-d2 and 64-bit HDR from 0.1.4-d1 onwards.

## Offline checks for 0.1.5

| Suite | Development | Public | Failures |
| --- | ---: | ---: | ---: |
| GI module and menu | 48964 | 48943 | 0 |
| World reading | 413 | 413 | 0 |
| Share Settings, loader, Public DLL | 169 | 128 | 0 |
| Text widths | 366 | 278 | 0 |
| Eye Adaptation, Natural Vision, Glare, Live Tuning | 547 | Same code, suite skipped | 0 |
| Live Tuning PC tool | 33 | Excluded from this edition | 0 |
| GPU kernels / reference / scenes / diagnostics | 28 / 153 / 290 / 23 | Same shader bundle | 0 |

See the test summaries for [Development](../../releases/stable/v0.1.5/extra/tests-SUMMARY.txt), [Public](../../releases/stable/v0.1.5-public/extra/tests-SUMMARY.txt), [GPU](../../releases/stable/v0.1.5/extra/gi-SUMMARY.txt).

## In-game verification

| Check | Status |
| --- | --- |
| Stable 0.1.5 package | PASS LIVE |
| Public Edition package | PASS LIVE for the menu, features and Mod Enabled. Changing a value and pasting a code received PASS OFFLINE only. |
| Adaptive Light Glare on violet plants and mushrooms | PASS LIVE |
| Plants of other colours, cold cave plants and a plant in a bright area | PASS OFFLINE |
| Settings retained after restarting the game | PASS LIVE |
| Older Share Settings codes | PASS OFFLINE |
| 64-bit HDR | PASS LIVE |
| 32-bit HDR | PARTIAL — GI, Eye Adaptation and Natural Vision passed (PASS LIVE). GI Light Falloff and Adaptive Light Glare received PASS OFFLINE only. |
| Sustained 60 FPS at 4K | **FAIL** |
| Other GPUs, multiplayer worlds and Workshop subscription | NOT TESTED |

## Performance

Compare values only within a row. Locations, frame rate caps and versions vary between tables.

**0.1.5-d3** at 4K, 128 rays, 75%, Stability 100%, Falloff 0%, Trace Distance 32, camera locked

| | GI ON | GI ON and Adaptive Light Glare | GI OFF |
| --- | ---: | ---: | ---: |
| Stationary FPS | 82 | 84 | 106 |
| GPU frame time | 9.7 ms | 9.3 ms | 4.7 ms |
| Main thread | 11.8 ms | – | 9.0 ms |
| Walking FPS over 281 m | 77 | 78 | unmeasured |

5% of frames took longer than 24–26 ms, so the game did not sustain 60 FPS.

**0.1.4-d2** at the slowest location selected at the time, with the same GI settings except for the Falloff values shown

| | Falloff 0 % | 50 % | 100 % | GI OFF |
| --- | ---: | ---: | ---: | ---: |
| Stationary FPS | 50 | 49 | 48 | 58 |
| GPU frame time | 13.7 ms | 12.7 ms | 11.8 ms | 7.1 ms |
| Walking FPS | 39 | 39 | unmeasured | 46 |

**0.1.3-d2** in a shaft at 4K, 75%

| | 128 rays | 64 rays | GI OFF |
| --- | ---: | ---: | ---: |
| FPS | 57.4 | 57.9 | 59.5 |
| GPU frame time | 11.0 ms | 9.1 ms | 5.5 ms |

**Ray cost in an offline test scene** under the heaviest load with 64 lights

| Rays | 64 | 128 | 192 | 256 | 512 | 1024 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| GPU time, ms | 8.2 | 16.3 | 27.8 | 32.6 | 65.3 | 171.3 |
| Noise at Stability 100% | 11.2 % | 7.7 % | 6.4 % | 5.7 % | 3.9 % | 3.3 % |

The menu allows up to 128 rays. See the [ray count study](../research/GI_0_1_3_RAYS.md).

| Metric | Result |
| --- | --- |
| GI memory at 4K | 179 / 204 / 238 MiB at 50 / 75 / 100% GI resolution respectively. Limit of 256 MiB. |
| Total video memory, GPU and CPU utilisation (%) | Unmeasured |
| Frame rate bottleneck | Main CPU thread at the measured locations |

## Raw data

The author keeps game session recordings, 4K screenshots and test logs (about 400 MB) locally in `logs/` for size and privacy reasons. See the [development guide](../DEVELOPMENT.md) to reproduce the tests.

[lt]: README.lt.md
