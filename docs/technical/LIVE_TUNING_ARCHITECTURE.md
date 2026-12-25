# Live Tuning: architecture

**Project author: Ridas**

Version 0.1.5, 2026-12-25. For whoever develops this mod further, or builds the same for another game. The table at the end says what has been seen in the game and what only passed offline.

Live Tuning lets a coding agent on the owner's PC change allowlisted menu values, take pictures of the game's own frame, read measurements, and talk with the owner inside the game. The owner starts it by hand each time. It has no network access, loads no code, sends no keys or mouse input and cannot see the desktop.

## Overview

```
 PC side                                   one local folder            game side (LateUpdate, main thread)
 tools/PhoenixLive/Live.ps1  --writes-->   live/command.txt  --read-->  LiveSession  --> Parameter.Set of menu rows
 (or a script that calls it) <--reads---   live/state.txt    <--------  (engine-free) --> hold / veil / shoot / log
                             <--reads---   live/mod.txt      <--------  LiveStatus
                             --writes-->   live/STOP         --read-->  ends the session
                             <--reads---   live/session-*/   <--------  start.txt, trace.csv, NNN-name.png + .txt
                                                             LiveNotes --> LiveCard (UI Toolkit)  <-- the owner's keys
```

| File | Role | Unity |
| --- | --- | --- |
| `src/diagnostics/LiveSession.cs` | Session, command check, steps, locks, pause, snapshot and restoration, state file, status word | no |
| `src/diagnostics/LiveNotes.cs` | One message, the last question and its answer; `LiveStatus` (mod.txt) | no |
| `src/diagnostics/LiveHost.cs` | Allowlist, movement lock, keys, card lifetime, hiding for pictures, readings, trace row | yes |
| `src/diagnostics/StepCost.cs` | Main-thread time per frame of two steps, for the trace | no |
| `src/menu/LiveCard.cs`, `Layout.cs` | The card and the status strip, their place and size | yes, no |
| `src/Mod.cs` | Order in a frame, menu and STOP key, session end on world exit, unload and errors | yes |
| `src/settings/SettingsState.cs` (`SaveHold`) | No settings file is written while a session runs | no |
| `tools/PhoenixLive/Live.ps1` | PC tool: one verb per call, picture measurement, trace summary | – |
| `tests/EyeTests/Live.cs`, `tests/diagnostics/LiveTool.ps1`, `tests/ShareTests/Loader.cs` | Offline tests of the session, the PC tool, the card's place and source rules | – |

The engine-free classes get everything through delegates (`resolve`, `shoot`, `readings`, `trace`, `hold`, `veil`, `log`). So the tests run the production classes, not copies.

## Transport

Text files in one fixed folder, `%USERPROFILE%\AppData\LocalLow\ProjectorGames\FortressCraftPhoenix\PhoenixGlobalIllumination\live\`. No socket, no pipe, no web server.

- **Command:** the tool writes `command.txt.tmp` and renames it, so the game never reads half a file. The game looks every 0.2 s, reads it once and deletes it. Limit 2048 bytes and 24 steps.
- **State:** the game replaces `state.txt` every 0.5 s and right after each command. The last line is `end=1`; a reader without it reads again. The tool treats a state older than 3 s as no session.
- **Why files:** nothing to open in a firewall, nothing that another machine can reach, and the owner can read and delete everything.

## Authorization

1. The switch **Diagnostics > Live Tuning** is OFF at every start of the game and is never stored.
2. The owner sets it ON and closes the menu. Only then does a session begin (`Arm`, then `MenuClosed`). A menu that closes for another reason cancels the switch.
3. It exists only in local single-player with Mod Enabled ON.
4. A command that shows text, asks, locks or announces a test must name the running session (`session=`). A command of an older session is refused.
5. The agent can set only the menu rows in the allowlist (`LiveTargets`), within the row's own limits. It cannot switch Live Tuning on, change Mod Enabled, save, or touch another mod.

## Command file

Header lines, then one step per line. The whole file is checked before the first step runs; one bad line refuses all of it.

```
id=142233123            any name, comes back in state.txt
session=session-20261225-012053
from=CLAUDE             shown on the card, at most 16 letters
lang=lt                 lt or en, language of the few fixed words beside a message
say info|Vykdomas testas
hold 20
set gi.enabled=0
wait 4
shot gi-off
```

| Step | Argument | Session name | Menu open |
| --- | --- | --- | --- |
| `set` | `key=value`, the row's whole steps | no | refused |
| `wait` | 0 to 30 s | no | yes |
| `hold` | 0 to 120 s, lock for this command | no | refused |
| `shot` | name, letters, digits, `-`, `_`, at most 40 | no | refused |
| `mark` | name, a line in the trace | no | yes |
| `restore` | – starting values, the session goes on | no | refused |
| `say` | `info`, `action`, `success` or `critical`, then `\|text` | yes | yes |
| `ask` | `seconds\|text\|option\|option\|option`, 10 to 600 s, 1 to 3 options | yes | yes |
| `got` | number of the answered question | yes | yes |
| `clear` | – removes the message | yes | yes |
| `still` | 0 or 1 | yes | yes |
| `test` | `begin`, `done`, `cancel` | yes | refused |
| `ping` | – sign of life | no | yes |
| `stop` | – ends the session; alone in a file also while another command runs | no | yes |

One command runs at a time; a second one gets `rejected: busy`. Results: `done`, `running`, `rejected: why` (nothing ran), `refused: why` (stopped at a step), `interrupted: why, starting values restored`, `stopped: why`.

Keys: `gi.enabled intensity distance quality resolution softness stability falloff view`, `eye.enabled strength boost dark light`, `vision.enabled desaturation shift glare`, `glare.enabled reduction distance`. Natural Vision has no row while Eye Adaptation is OFF.

## What the game reports

`state.txt`: `active`, `id`, `result`, `session`, `shots`, `held`, `still` (`0`, `1|owner`, `1|agent`), `lock`, `paused`, `opened`, `phase`, `message`, `request` (`number|pending`, `answered`, `expired`, `dismissed`, `replaced`, `cancelled`), `answer` (`number|option number|text` or `none`), every allowlisted value, then the readings: `version`, `card`, `trace`, `screen`, `gi`, `glare`, `plant`.

`mod.txt`, also without a session, written only when something in it changes: `version`, `build` (module version id of the loaded DLL), `pid`, `world`, `enabled`, `live`.

**What is running (`Live.ps1 ready`).** The tool believes `mod.txt` only while the process with that number lives and is older than the file. It reads the module version id of the installed DLL and compares it with `build`. The last line is `ready=yes` or `ready=no:` with the reason. Nothing is assumed: an unknown value is called unknown. So the owner never has to type which version is installed or whether the session is on.

## Status strip

`LiveSession.Phase` is computed, not set, in this order:

| Word | Fact |
| --- | --- |
| WAITING FOR OWNER | a question is pending, or a message that asks for an action is on the card |
| TEST RUNNING | a command with `set`, `hold`, `shot` or `restore` still runs, or the agent has announced a test |
| STAY STILL | the lock is on |
| LIVE PAUSED | the menu is open |
| TEST COMPLETED | for 10 s after `test done` |
| LIVE ACTIVE | otherwise |

A test that the owner's NUM 0, the menu or 120 s without a command has ended cannot be reported as completed: `test done` is then refused. There is no percentage, because nobody knows it.

## Movement lock

One rule list entry of the game (`UIManager.AddUIRules`, restricts movement, looking, building and interacting) and two reasons for it:

- `Held`: the `hold` step of a running command. Ends with that command or after its time.
- `Still`: **Stay Still**, set by the owner's menu row or by the agent.

The rule is set when the first reason appears and removed with the last. The game goes on: the lock neither pauses it nor touches the HUD, the menu key or Windows shortcuts.

**Emergency release.** NUM 0 ends both reasons at once, at any time, also with a window open. A running measurement is then marked `interrupted` and the starting values return. For 10 s the agent cannot lock again, unless the owner switches Stay Still on. The lock also ends with Live Tuning OFF, Mod Enabled OFF, STOP, world exit, unload, a time limit, 120 s without the agent (only the agent's lock) and any error. `Stop` releases the player before it does anything else.

## Messages and answers

- One message at a time. A new one replaces it. Information goes after 12 s, success after 30 s, but not while their own command runs. Action and critical messages stay.
- Every message has a number (`Id`). A question has the same number as its message (`Request`).
- **Only a choice while the question is on the screen is an answer.** Closing, timeout, replacement, cancellation and the end of the session have their own words and are errors in the PC tool, never a yes.
- Refused: an answer to another number, a second answer, an answer within 0.5 s of the question's appearance (that key was meant for something else), and one after its time.
- `got` tells the owner that the answer has arrived.
- Wording: a message that tells what the agent has done must not read like an order. In the final check of 0.1.5 "Dabar įjungti ir Eye Adaptation…" (now switched on, or: now switch on) made the owner open the menu twice, which interrupted the test. Say who did it, and that nothing has to be done.
- Texts: at most 160 characters, options 20. Letters, digits and simple punctuation only. The labels have rich text and escape sequences switched off, so a message is text and nothing else.

**Keys.** NUM 1 to 3 answer, NUM . closes, NUM 0 unlocks, NUM \* opens the menu. They are read as physical keys (`PhoenixInput.PhysicalKey`), so neither the cursor nor the keyboard is taken from the game. The game leaves the number pad unbound. If the owner has bound one of them, it does not answer or close, and the card asks for a click in the menu. While the inventory, a machine window, the pause screen, the console or a text field is open, the card is away and only NUM 0 works. The card names a key only while it works.

**The card.** A UI Toolkit document of its own, made with the session, removed with it. Its lower edge is fixed above the hotbar and it grows upwards. The game's rule for the size of the hotbar is repeated in `Layout.CardBottom`. It is drawn again only when something on it changes.

## Pictures and measurements

1. `hold` locks the player, `set` changes a value, `wait` lets light and exposure settle, `shot` takes the picture.
2. Before a `shot` step the card and the strip are hidden for 3 frames, because `ScreenCapture.CaptureScreenshot` takes the finished frame with every panel. They come back after it.
3. Beside each picture a text file holds all values and readings of that moment.
4. `trace.csv` has a row every 0.1 s: time, frame, exposure value and multiplier, GPU frame time, position and view angles, scene values, distance and reduction of the nearest plant, card (0 none, 1 strip, 2 message), slowest frame, garbage collections, main-thread time of the glare step and of Live Tuning, and Unity's times of one recent frame for the main thread, its wait for the display and the render thread (`main_ms`, `wait_ms`, `render_ms`). Marks and events are lines with `#`.
5. The `gi` reading holds linear HDR values of the centre of the picture before and after GI, read back from the GPU, and the main-thread cost of GI. They never contain the card.

`Live.ps1 measure` gives brightness, percentiles, clipped and black shares and a contrast value of a picture region, or a profile along a line. `compare` does lock, picture, change, wait, picture and measurement in one call. A **GI ON/OFF comparison** is `compare gi.enabled=0 -Undo`.

**Performance** is compared inside one session, by turns (A, B, A, B …), with marks, leaving out the first 2 s after each change. Two sessions cannot be compared: the scene differs. See `logs/2026-12-25-v0.1.5/live-scripts/cost15.py`.

## Values: snapshot and restoration

- At the start the session keeps a snapshot of every allowlisted value in memory. Settings files are not written until the end (`SaveHold`), so a crash leaves the owner's files as they were.
- Every end restores the snapshot: Live Tuning OFF, Mod Enabled OFF, STOP file, `stop`, 600 s without a command or answer, world exit, camera change, unload, an error.
- **The menu during a session** (NUM \*): the running command is interrupted, the starting values and the files are the owner's again, and nothing is measured until the menu closes. Closing takes a new snapshot, so what the owner has changed becomes the new starting value.
- Nothing of a session is stored. After a crash the next start finds old files and believes none of them: `command.txt` is deleted at the start of a session, and `state.txt` is never read by the game.

## Ending and failures

| Event | What happens |
| --- | --- |
| Live Tuning OFF, Mod OFF, Restore Game Defaults | session ends, player free, values back |
| `STOP` file | the same, checked every 0.2 s, also with the menu open |
| NUM \* where the menu cannot open | the same |
| World exit, camera change, unload | the same. During the last message of `finish` this is an ordinary end: the tool reports `stopped: game/camera gate` |
| No command for 600 s | session ends |
| No command for 120 s | the agent's lock opens, its announced test is dropped |
| File in use | tried again, up to 20 frames in a row |
| Any other error in a session step | session ends as `fault`, the player is free |
| No display panel for the card | the game's own message line names the lock and NUM 0; tried again every second |
| Picture limit (200) | `refused` |
| Tool: no answer in time, wrong session, dead process | an error text, never a success |

## Taking this to another game

Reusable as it is, with other delegates: `LiveSession`, `LiveNotes`, `LiveStatus`, `StepCost`, the file protocol, the PC tool without the picture folder path, and the tests of these parts.

Principles that matter more than the code:

- The owner starts it by hand, each time, and it is never stored.
- An allowlist of menu rows instead of a scripting interface.
- Everything is checked before anything runs.
- Snapshot in memory, no writing of settings files, restoration on every way out.
- The player is freed first, and one key always frees them.
- Silence, closing and timeouts are never consent.
- The agent reads what is loaded and running instead of asking.
- Status words are computed from facts.
- Pictures without overlays, measurements by turns inside one session.

Specific to FortressCraft Phoenix, to be replaced:

| Part | Here |
| --- | --- |
| Movement lock | `UIManager.AddUIRules` with `UIRules.Restrict…` |
| Keys and who owns the input | `PhoenixInput.PhysicalKey`, `TextInputOwner`, `CreateBindingSnapshot`, `UIManager.CursorShown`, `GamePaused` |
| Place of the card | the game's hotbar rule in `Layout.cs` |
| User interface | UI Toolkit with the theme of one of the game's own panels (`Surface.Host`) |
| World state | `GameState`, `WorldScript`, local single-player only |
| Readings | HDRP exposure and the GI buffers of this mod |
| Folder | `ModLog` folder of this mod |

An adaptation belongs into the other project, as its own copy. This project and Stationeers Ultra GI share no files.

## Limits

- Commands reach a game in the background only while the game keeps running there.
- One agent at a time; there is no queue.
- The answer keys need a keyboard with a number pad.
- `ScreenCapture` takes the picture after tone mapping, 8 bits per channel. Linear values come only from the `gi` reading, for the centre of the picture, while GI is ON.
- Total VRAM is not available in the released game. From outside, `nvidia-smi` gives the use of the whole card only.
- GPU frame time and the times of the two threads come from Unity's `FrameTimingManager`. They stand for whole frames of the game, not for this mod, and are read twice a second.
- `state.txt` is written on the main thread, twice a second. The whole session took 0.25 ms per frame on average in 0.1.5-d3 (`live_us` in the trace).

## Verified

OFFLINE: production classes in `EyeTests cpu` (Live), the PC tool against a running session class in `LiveTool.ps1`, card geometry and source rules in `ShareTests`. LIVE: seen in the game, with the version.

| Function | Offline | Live |
| --- | --- | --- |
| Loaded version and session recognised without asking | yes | 0.1.4-d1, d2, 0.1.5-d3, d4, 0.1.5 |
| Message, four categories, question, answer, receipt | yes | 0.1.4-d1, d2, 0.1.5-d3, d4, 0.1.5 |
| Stale, duplicate, early and late answers refused; timeout, closing and replacement are no answer | yes | closing: 0.1.4-d2; timeout: 0.1.5 |
| Completion message, then a safe end | yes | 0.1.4-d1, d2; the owner left the world first: 0.1.5-d3, d4, 0.1.5 |
| Stay Still by the owner and by the agent, together with a measurement | yes | 0.1.4-d1, 0.1.5-d3 |
| Closing the menu with Stay Still ON does not turn the camera | yes | 0.1.4-d1, 0.1.5-d3 |
| NUM 0 during a measurement: free, interrupted, values back; that test cannot be reported as completed | yes | 0.1.4-d1, 0.1.5-d3 |
| Menu during a session, values changed there are kept | yes | 0.1.4-d1, 0.1.5-d3 |
| Menu in the middle of a test: commands refused, starting values back, the interrupted part repeated after it | yes | 0.1.5, twice |
| Pictures without the card | yes | 0.1.4-d1, d2, 0.1.5-d3, d4, 0.1.5 |
| After a restart of the game: Live Tuning OFF, no lock, no message, no question, and all 21 settings as the owner left them | yes | 0.1.5-d4, 0.1.5 |
| Every other way out (STOP, idle, errors, crash) | yes | no |
| Card above the hotbar, key names, status strip, `test` | yes | 0.1.5-d3, 4K |
| Card and keys away while a window is open | source rules only | 0.1.5-d3, inventory |
