# Comparing 0.1.5 with 0.1.4

**Project author: Ridas** · [Lietuvių](REGRESSION.md)

Both versions ran offline on the same RTX 4090 system. The final runs recorded no failures.

| Suite | 0.1.4 | 0.1.5 | Changes |
| --- | ---: | ---: | --- |
| GI shaders | 28 | 28 | 10 out of 10 kernels identical byte for byte |
| GI numerical reference | 153 | 153 | |
| GI scenes | 290 | 290 | |
| GI diagnostics | 23 | 23 | |
| GI module, menu rules, Mod Enabled | 48964 | 48964 | |
| World reading | 401 | 413 | Plant detection in a synthetic world, including segment unload |
| Eye Adaptation, Natural Vision, Adaptive Light Glare and Live Tuning | 435 | 547 | Plant emission, its restoration and the status bar |
| Share Settings, loader, message position | 87 | 169 | 60 codes from releases 0.1.0–0.1.4 and positioning at 17 screen sizes |
| Menu and message text widths | 276 | 366 | New labels |
| Live Tuning PC tool | 28 | 33 | Test start and end, language |
| File encoding | 0 errors | 0 errors | |

**Files identical byte for byte to 0.1.4**

- All shaders and their bundle
- GI computation, world reading, light list and GI Light Falloff (`src/gi` except `Center.cs`, where only a share code field was added)
- Eye Adaptation and Natural Vision calculations (`EyeAdaptation`, `EyeModel`, `EyeGuard`, `ExposureHistory`, `NaturalVision`, `VisionModel`, `SceneMeter`)

When disabled, Adaptive Light Glare performs no plant searches or writes and requests no extra exposure readback.
