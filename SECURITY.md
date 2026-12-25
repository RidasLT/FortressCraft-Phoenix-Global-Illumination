# Security

**Project author: Ridas**

| Version | Supported |
| --- | --- |
| 0.1.5, both editions | yes |
| older | no |

Report a problem to Ridas in a private Issue of this repository. Do not write passwords, tokens or a full `Player.log` into it: the log can contain personal paths and account data.

## What the mod does

- It is loaded by the game's own mod loader. The game asks for confirmation, because a plugin is code.
- It has no network access. It does not change game files or worlds.
- It writes its settings to `%USERPROFILE%\AppData\LocalLow\ProjectorGames\FortressCraftPhoenix\PhoenixGlobalIllumination`.
- Share Settings reads and writes the clipboard only when the player presses the button. Codes are checked strictly and contain settings only.
- **Development Edition only:** Live Tuning reads commands from one local folder while the player has switched it on. It accepts only listed menu values, is never stored and always ends with STOP. Details: [LIVE_TUNING_ARCHITECTURE](docs/technical/LIVE_TUNING_ARCHITECTURE.md). The Public Edition does not contain this code.

## Check a download

`Get-FileHash <file>.zip -Algorithm SHA256`, then compare with `SHA256SUMS.txt` of the same Release.
