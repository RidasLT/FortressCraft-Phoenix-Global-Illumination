# Phoenix Global Illumination · agent instructions

**Project author: Ridas**

Mandatory and permanent for every agent and contributor. Development is suspended after 0.1.5: start with [PROJECT_RESUME.md](PROJECT_RESUME.md) and begin nothing without the owner's request. Read [PROJECT_STATUS.md](PROJECT_STATUS.md), [AGENT_HANDOFF.md](AGENT_HANDOFF.md), [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) and [docs/KNOWN_ISSUES.md](docs/KNOWN_ISSUES.md) before you change anything. Do not repeat an investigation that is recorded in [docs/research/](docs/research/README.md).

## Scope

One native FortressCraft Phoenix mod: Global Illumination, Eye Adaptation with Natural Vision, Adaptive Light Glare, and their diagnostics.

- Reflections, spot and point lights, surface lighting, colors, lighting, atmosphere and post processing belong to the separate Control Center project. Do not add them here and do not change that project. One exception, approved by the owner on 2026-12-25: Adaptive Light Glare lowers the glow of a plant's own material near the player, and nothing else.
- Write only the HDRP properties listed under "HDRP ownership" in [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md). Adding one needs a check against Control Center.
- Use only Phoenix's own `FortressCraftMod` loader. No BepInEx, Harmony, injection or extra loader.
- Do not add features, frameworks, package managers, CI or solutions without the owner's request. Do not fix unrelated defects in passing. Record them in PROJECT_STATUS.md.
- This project must build, test and run without any file of another project.

## Author

- The project author is always **Ridas**: in the README, documents, release notes, changelogs, credits and every future assignment. "Owner" in the documents means Ridas.
- `InferSSD` (mod ID, namespaces, file and package names) is a technical identifier, not the author. Do not rename it, and do not change released files because of it.
- No AI agent is an author. AI help may be mentioned as help.

## Documentation languages

- English is the primary language for the public GitHub repository. Keep the root README.md in English. Write public documentation, the repository description and future GitHub release notes in English first.
- Lithuanian is an optional additional language. Keep the two README language links visible near the top and pointing to each other. Document translated pages in docs/README.md. Keep headings, links, captions, technical terms, commands, measurements and evidence labels accurate across languages.
- Keep owner-facing agent reports in Lithuanian. Preserve historical evidence and released files. Language policy grants no permission to publish or change repository visibility.

## GLOBAL PROJECT MAINTENANCE · directory structure

| Path | Use |
| --- | --- |
| `src/` | Mod source and `mod.config`. `src/diagnostics/` holds Live Tuning and diagnostic values. `src/shaders/` holds the Unity shader sources, the loader and the prebuilt bundle. |
| `tests/` | Offline tests. `tests/diagnostics/` holds the GI root-cause runner and the test of the Live Tuning PC tool. |
| `tools/` | Packaging, release check, Live Tuning PC tool, Unity shader builder project. |
| `docs/`, `docs/design/` | Current documentation and approved visual references. Update pages, do not add reports. |
| `docs/technical/` | Pages about a part that another project could take over, such as Live Tuning. |
| `docs/reference/` | Third-party files kept only for comparison. Never run, copied into the source or shared. |
| `docs/testing/`, `docs/workshop/`, `docs/images/` | Results and conditions, Steam Workshop facts, optimised pictures with their origin. |
| `docs/research/` | Reports of completed investigations. Read-only. Paths inside them refer to the project where the work was done. |
| `docs/release/` | Sources of `STATUS.md`, `CHANGELOG.md`, `INSTALL.txt` and the extra documents of the next package. |
| `build/` | Generated output only. Never a release. Safe to delete. |
| `logs/<date>-<task>/` | Test and diagnostic logs. Keep `Player.log` private and out of the project. |
| `backups/<date>-<task>/` | Versioned backups with checksums. Create a new folder each time, never overwrite. |
| `archive/` | Retired plans and experiments. Never delete. |
| `releases/stable/`, `releases/testing/` | Ready-to-install packages, and nothing else. |
| `releases/workshop/v<version>/` | Material of the Steam Workshop page: cover, pictures, texts, instructions. No package. |

No new files in the root except the existing documents. Create a directory only when it is needed. Never leave a package in `build/`, a task folder or temp.

## Releases and versioning

- Every package goes to `releases/testing/v<version>/`: the ZIP (`InferSSD.PhoenixGlobalIllumination/1/{mod.config, plugin_InferSSD.PhoenixGlobalIllumination.dll, GI/phoenix_ultra_gi_shaders.bundle, INSTALL.txt}`; the last one since 0.1.5), `SHA256SUMS.txt`, `CHANGELOG.md` and `STATUS.md`. Further documents go to `extra/` in that folder.
- Each package has a unique version. Never overwrite, rebuild or edit an existing package. `tools/Package.py` refuses an existing version.
- To raise the version, change `<Version>` in the csproj, `Release.Version` in `src/settings/ShareCode.cs` and the description in `src/mod.config`. The manifest `<Version>` stays `1`, because it is the directory name.
- A diagnostic package before a release sets `Release.Build` to `-d1`, `-d2` … and names it in the description. A release has an empty `Release.Build`.
- The Public Edition for the Steam Workshop is the same source built with `-p:Edition=Public`, packaged with `tools/Package.py --public` as version `v<version>-public`. Live Tuning, diagnostics and the Gift must never get into it. See "Editions" in [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md). Only the owner publishes.
- `releases/stable/` receives a version only after the owner has tested that exact package in the game and approved it. Copy it and verify the SHA-256. Never rebuild it.
- A stable version also gets a GitHub Release with the unchanged ZIP, and a tag on the exact source it was built from. ZIP files are never committed.
- Run `python -I tools/verify-releases.py`, update [releases/README.md](releases/README.md) and give the owner the exact absolute path.

## Backups

Before changing a released version, copy its source and tests to `backups/<date>-<task>/` with checksums. Git holds the state since 2026-12-25; `backups/` stays the only copy of older states and raw data. Before moving or deleting, make a verified copy and a list of old and new paths. Look at what a file contains before you delete it. Never delete unidentified files.

## Testing and verification

- Record a baseline before a change and run the same checks after it. Commands and reference results are in [docs/DEVELOPMENT.md](docs/DEVELOPMENT.md). Before a commit also run `python tools/check-repository.py`. Report exact numbers, failures and everything not verified.
- Never lower a test to make it pass. A changed list of shared settings needs a new schema number (`ShareCode.Schema`).
- While the shader bundle is unchanged, the compiled kernels must stay byte-identical to `tests/shaders/baseline/0.3.13`.
- Keep simulated, offline, community and live results apart. Do not call a version working or stable without live evidence and the owner's confirmation.
- All sources are valid UTF-8, and `Run-Tests.ps1` checks it. Most use CRLF. Edit them as bytes. Git Bash `sed` strips CRLF.

## Owner rules

- Never launch the game or Steam, start Unity, use AI Computer Use or create virtual machines without explicit authorization.
- Never modify native game files, other mods, other projects, player saves or existing Steam Workshop items.
- Do not install into the game's `Mods` folder without authorization. By default the owner installs the ZIP.
- Do not commit, push, tag, publish a Release or upload without the owner's request. Never change the visibility of https://github.com/RidasLT/FortressCraft-Phoenix-Global-Illumination. The original instructions described it as private. It was public when checked on 2026-12-30. Never force-push, never rewrite history, never change the global Git settings. Do not copy game code, Unity package sources or other proprietary files into the project.
- Final reports are in Lithuanian, short, with exact paths.

## Agent coordination

- Before writing, check for another active agent: recently changed files outside `build/`, and running build or test processes. If one is active, do not change its files. Report and wait.
- Do not overwrite another agent's work.
- At the end of every task, update PROJECT_STATUS.md and AGENT_HANDOFF.md.
