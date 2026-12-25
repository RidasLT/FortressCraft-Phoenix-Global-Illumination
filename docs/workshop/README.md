# Steam Workshop

**Project author: Ridas**

| Item | Value |
| --- | --- |
| Page | https://steamcommunity.com/sharedfiles/filedetails/?id=3862933689 |
| State | public. Read without an account on 2026-12-25: title "Phoenix Global Illumination", visibility public |
| Version | 0.1.5 Public Edition, the DLL and the shader bundle of the [GitHub Release v0.1.5-public](https://github.com/RidasLT/FortressCraft-Phoenix-Global-Illumination/releases/tag/v0.1.5-public) |
| Material, texts, gallery | [releases/workshop/v0.1.5](../../releases/workshop/v0.1.5/MANIFEST.md) |
| Upload tool | [tools/WorkshopUpload](../../tools/WorkshopUpload/Program.cs) |
| Not tested | a subscription from the Workshop |

## Author and technical identity

The author of the project is **Ridas**. `InferSSD` in the mod ID, the DLL name, the namespaces and the Workshop package is a technical identifier. It cannot change without breaking settings, updates and the released files.

The text of the released package (`src/mod.public.config`) and of the current Workshop page has the line "Author: InferSSD". Both are kept here as the exact record of what was released. The line should become "Author: Ridas" with the next upload, which only Ridas can order.

## Before the next upload

- `Visability` in the uploaded `mod.config` must be `Public`. The game sets it again at every upload, and `Private` would hide the page.
- The approved text with icons is in `releases/workshop/v0.1.5/mod.config`, not in `src/mod.public.config`. See "Menu design" in [PROJECT_RESUME](../../PROJECT_RESUME.md).
- Live Tuning, diagnostics and personal material never get into the Public Edition.
