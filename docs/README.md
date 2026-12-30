# Documentation

**Project author: Ridas**

Find your topic in the first column and follow the links in the second. The original reports retain the detailed findings.

| Topic | Page |
| --- | --- |
| Overview, features, pictures and measurements | [README](../README.md) |
| GI architecture, start and stop, light set, memory | [ARCHITECTURE](ARCHITECTURE.md), "GI in one paragraph" to "GI light set" |
| Shaders and their contract | [0.3.13](research/GI_0_3_13_NATURAL_FALLOFF.md), `src/shaders/PhoenixUltraGI/Editor/PhoenixShaderContract.cs`, [shader builder](../tools/ShaderBuilder/Prepare.ps1) |
| Unity rendering integration | [HDRP rendering](research/HDRP_RENDERING.md), "HDRP ownership" in [ARCHITECTURE](ARCHITECTURE.md) |
| Coverage and reach | [coverage study](research/GI_0_1_3_COVERAGE.md) |
| Lighting propagation | [root cause 0.3.7](research/GI_0_3_7_ROOT_CAUSE.md), [remediation](research/GI_0_3_7_REMEDIATION.md), [lighting quality](research/GI_0_1_3_LIGHTING_QUALITY.md) |
| Performance | [testing](testing/README.md), [ray counts](research/GI_0_1_3_RAYS.md), "Performance" in [PROJECT_RESUME](../PROJECT_RESUME.md) |
| Eye Adaptation | [0.3.14](research/GI_0_3_14_EYE_ADAPTATION.md), [exposure reset 0.3.16](research/GI_0_3_16_EXPOSURE_RESET.md) |
| Natural Vision | [0.3.17](research/GI_0_3_17_NATURAL_VISION_SHARE.md) |
| Adaptive Light Glare | [0.1.5](research/GI_0_1_5_ADAPTIVE_LIGHT_GLARE.md) |
| GI Light Falloff | [0.1.4](research/GI_0_1_4_LIGHT_FALLOFF.md) |
| Settings, share codes | "Settings and Restore Game Defaults" in [ARCHITECTURE](ARCHITECTURE.md) |
| Native mod loader | [native mod API](research/NATIVE_MOD_API.md) |
| Development and Public Edition | "Editions" in [ARCHITECTURE](ARCHITECTURE.md), [Public build](../releases/workshop/v0.1.5/PUBLIC_BUILD.md) |
| Live Tuning, visual diagnostics, session safety | [LIVE_TUNING_ARCHITECTURE](technical/LIVE_TUNING_ARCHITECTURE.md) |
| Tests, conditions, results | [testing](testing/README.md) |
| Failed experiments and lessons | [LESSONS_LEARNED](LESSONS_LEARNED.md) |
| Known issues and limits | [KNOWN_ISSUES](KNOWN_ISSUES.md) |
| Build, test, package, Git workflow | [DEVELOPMENT](DEVELOPMENT.md) |
| Steam Workshop | [workshop](workshop/README.md) |
| Pictures and their origin | [images](images/README.md) |
| All completed investigations | [research](research/README.md) |
| Where the first version came from | [EXTRACTION_MANIFEST](EXTRACTION_MANIFEST.md) |

## Languages and release documents

English is the default. The Lithuanian originals sit beside their English versions. The two historical reports retain their original filenames and have separate English translations. Archived packages and research reports keep their original language. The [research index](research/README.md) summarises the findings in English.

| English | Lietuvių |
| --- | --- |
| [Overview](../README.md) | [Apžvalga][intro] |
| [Changelog](../CHANGELOG.md) | [Pakeitimai][changes] |
| [Images](images/README.md) | [Nuotraukos][images] |
| [Testing](testing/README.md) | [Testavimas][testing] |
| [0.1.5 regression][regression] | [Palyginimas](release/REGRESSION.md) |
| [0.1.2 rendering diagnostics][rendering] | [Vaizdo diagnostika](release/RENDERING_DIAGNOSTIC.md) |

See also the [Public Edition changelog in Lithuanian](release/public/CHANGELOG.md), [bilingual installation instructions](release/INSTALL.txt) and [repository description and GitHub release notes][github-text]. The [owner report](release/ATASKAITA-LT.md) remains in Lithuanian.

[intro]: ../README.lt.md
[changes]: ../CHANGELOG.lt.md
[images]: images/README.lt.md
[testing]: testing/README.lt.md
[regression]: release/REGRESSION.en.md
[rendering]: release/RENDERING_DIAGNOSTIC.en.md
[github-text]: release/GITHUB.md
