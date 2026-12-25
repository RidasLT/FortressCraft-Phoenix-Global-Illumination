# Completed investigations

**Project author: Ridas**

Copies of the reports behind the current code, mostly in Lithuanian. The findings are unchanged; only the author line of the reports 0.3.12 to 0.3.14 was corrected on 2026-12-25. Paths and version numbers in them refer to the combined project where the work was done. The current state is in [../ARCHITECTURE.md](../ARCHITECTURE.md) and [../KNOWN_ISSUES.md](../KNOWN_ISSUES.md).

| Report | Result that is in the code today |
| --- | --- |
| [0.3.7 root cause](GI_0_3_7_ROOT_CAUSE.md), [remediation](GI_0_3_7_REMEDIATION.md) | Light transport moved from the camera image into the voxel world |
| [0.3.8 albedo and lighting](GI_0_3_8_ALBEDO_LIGHTING.md) | Surface colour from HDRP's GBuffer, block textures mapped correctly |
| [0.3.9 quality and stability](GI_0_3_9_QUALITY_STABILITY.md) | Exact mean light on faces near a lamp; red circular patches removed; intensity linear |
| [0.3.10 ultra quality](GI_0_3_10_ULTRA_QUALITY.md) | 8–128 rays, 50 / 75 / 100 % resolution; cost per ray; why patches are voxel sized |
| [0.3.11 viewport](GI_0_3_11_LT.md) | Dynamic resolution guard |
| [0.3.12 normal quality](GI_0_3_12_NORMAL_QUALITY.md) | Softness and Stability, light change tracking |
| [0.3.13 natural falloff](GI_0_3_13_NATURAL_FALLOFF.md) | Natural light falloff restored. **Current shader contract** |
| [0.3.14 eye adaptation](GI_0_3_14_EYE_ADAPTATION.md) | Eye Adaptation on HDRP's own exposure; Live Tuning |
| [0.3.16 exposure reset](GI_0_3_16_EXPOSURE_RESET.md) | Exposure kept through room borders and lost history |
| [0.3.17 natural vision and share](GI_0_3_17_NATURAL_VISION_SHARE.md) | Natural Vision, Share Settings. **Baseline of this project** |
| [Mindaugas GI 2.8.0](GI_0_1_3_MINDAUGAS_REFERENCE.md) | Third-party comparison for 0.1.3. No code taken |
| [0.1.3 ray counts](GI_0_1_3_RAYS.md) | 64 to 1024 rays measured offline; 128 stays the highest menu value |
| [0.1.3 coverage](GI_0_1_3_COVERAGE.md) | GI reaches 52 m; cost of 64, 96 and 128 m. Proposal only |
| [0.1.3 lighting quality](GI_0_1_3_LIGHTING_QUALITY.md) | Why shaft walls look uniform and block sides black; no falloff or bounce control added |
| [0.1.4 light falloff](GI_0_1_4_LIGHT_FALLOFF.md) | GI Light Falloff: the law, rejected variants, accuracy, cost. No new shader |
| [0.1.5 adaptive light glare](GI_0_1_5_ADAPTIVE_LIGHT_GLARE.md) | Why glowing plants burn out white, and the one property that brings them back. No new shader |
| [Native underground lighting](NATIVE_UNDERGROUND_LIGHTING.md) | Nothing changed. Why daylight in a shaft goes out when the player is 32 m down: the game dims the sun by the depth of the player. For Control Center |
| [Native mod API](NATIVE_MOD_API.md), [HDRP rendering](HDRP_RENDERING.md) | Loader, lifecycle and HDRP facts |

Version numbers in source comments (0.3.x) refer to the same history.
