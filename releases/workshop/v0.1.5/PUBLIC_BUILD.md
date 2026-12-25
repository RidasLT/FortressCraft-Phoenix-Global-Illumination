# Public Edition: how it is built

The Public Edition and the Development Edition come from the same source. The MSBuild property `Edition` selects one. Development is the default.

| | Development | Public |
| --- | --- | --- |
| Build | `dotnet build src -c Release` | `dotnet build src -c Release -p:Edition=Public` |
| DLL SHA-256 | `7FA37B15F0B6102DDC32CFF251CDBF14DC2016DB10071A5223DBC668C92CA54A`, the approved 0.1.5 | `0992B2CA12DB6B1540280745605FB0EEC9DE4C55413B62DC74CCA2E9DF2ACF2A` |
| Description and tags | `src/mod.config` | `src/mod.public.config` |
| Output | `build/bin/PhoenixGlobalIllumination/` | `build/bin/PhoenixGlobalIllumination-Public/` |

Both builds are reproducible: the same source and .NET 10 SDK give the same bytes.

## What the Public build leaves out

- The files `src/diagnostics/*.cs` and `src/menu/LiveCard.cs` are not compiled: Live Tuning, Live Message, Live Response, Stay Still, movement locks, command files, screenshots and recordings.
- `#if !PUBLIC_EDITION` removes what the other files say about them, the Diagnostics section, the information rows of the GI page, GI View, the composite self-check of the picture, GPU recording and detailed log lines.

No setting, file or key switches them on again, because the code is not in the DLL.

## Steps

1. `pwsh -NoProfile -File tests/Run-Tests.ps1 -Out logs/<task>/tests`
2. `pwsh -NoProfile -File tests/Run-Tests.ps1 -Out logs/<task>/tests-public -Edition Public`
3. `pwsh -NoProfile -File tests/shaders/RunGi.ps1 -Out logs/<task>/gi` with the game closed
4. `python -I tools/Package.py --public logs/<task>`
5. `python -I tools/verify-releases.py`

Step 2 checks the built Public DLL itself: names, texts, files, keys, outside calls and frame steps. It also compares every method with the approved DLL from `releases/stable/v0.1.5`.
