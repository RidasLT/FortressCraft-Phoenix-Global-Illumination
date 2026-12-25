# Known issues and limits

**Project author: Ridas**

Evidence labels: **LIVE** (seen in the game), **OFFLINE** (production code or kernels run by the tests), **SOURCE** (read in code).

## This version

- **LIVE** · 0.1.2-d1 shows GI with the game's default graphics settings: red, purple, orange and green light, up and down a shaft, with Eye Adaptation and Natural Vision. 0.1.2-d5 ran the same day; 0.1.2 differs from it only in the version text. Walking from the base to the cave and back, GI ON and OFF by turns: 54.8 and 58.4 FPS, in the cave 53.8 and 58.1 with lows of 42 and 48. d3 with the owner's settings (4K, 128 rays, 75 %): 59 FPS standing, 58 to 59 walking, 41 to 42 walking through the cave and the base. A stable 60 FPS is not reached. 0.1.3-d2 (4K, 128 rays, 75 %): standing in the shaft 57.4 FPS at 11.0 ms GPU, 64 rays 57.9 at 9.1 ms, GI OFF 59.5 at 5.5 ms; cave walk 51.7 against 56.2. Single main-thread frames of GI still take up to 16 to 19 ms while walking, partly the moving block window, the rest unexplained. The light list costs about 2 ms per frame. Unverified live: Mod Enabled, Alt+Tab, clipboard.
- **LIVE** · 0.1.2-d1 and earlier draw the sun on the floor inside the main base, because the base is a mesh without blocks. Corrected in 0.1.2-d3, seen live. d3 still drew it on the floor of the hall behind the open door. 0.1.2-d4 adds one layer of unknown cells around the hall; live by day no sun seen from the base, but a gap above the door was left. 0.1.2-d5 closes it, seen live by day with the door open (GI ON = OFF). So the ground directly beside its walls (x ±8) gets no GI. The far end of the hall (z 133) stays open. The inside of the base gets no GI: its walls and machines never did.
- GI fades out 40 to 52 m from the camera since 0.1.3 (32 to 44 m before, **LIVE** visible in a long shaft). **LIVE** · factor 0.76 at 43 m with 0.1.3-d2; 43 to 52 m **OFFLINE** only. More needs new shaders and much more memory: [coverage study](research/GI_0_1_3_COVERAGE.md).
- **LIVE** · Bright plants burn out white with GI, Eye Adaptation and Natural Vision all OFF too (mean of the plant area 0.75 of 1, with everything ON 0.78). It is the glow of the plant's own material at the exposure of a dark cave. GI adds nothing there. Adaptive Light Glare (0.1.5, OFF by default) lowers it near the player.
- **OFFLINE** · Black block sides beside a glowstick are correct: they face away from it into an open cave. Uniform shaft walls are native direct light, the same with GI OFF (**LIVE**). See the [lighting study](research/GI_0_1_3_LIGHTING_QUALITY.md).
- **LIVE** · 0.1.0 to 0.1.1, and by source 0.3.17, show no GI with 32-bit HDR colour, the game default. Corrected in 0.1.2.
- **LIVE** · Both HDR colour formats of the game have been in use, found automatically (`hdrBits=` in the `gi` reading). GI, Eye Adaptation and Natural Vision: 32 bit in every session from 0.1.2-d1 to 0.1.3-d2, 64 bit in every session from 0.1.4-d1 on. GI Light Falloff and Adaptive Light Glare only with 64 bit.
- **LIVE** · In the Indirect view, flat walls sometimes show sharp curved edges that change every frame, like a mix of two moments of a pulsing lamp. Cause unknown. In d3 only at GI Stability 0 %, in none of 11 pictures at 50 or 100 %. Ruled out: the GI kernels (no per-pixel history; scene 20), temporal anti-aliasing (SMAA, jitter 0), NVIDIA Smooth Motion (off in the owner's NVIDIA App). Next step: read the camera colour back right after the GI composite and again at the end of the frame.
- **OFFLINE** · Lights that flicker, pulse, glow slowly or sway no longer suspend GI Stability (0.1.2-d3). The shown bounce light then follows their mean, not each flash. **LIVE** · in d2 the ray noise fell from 6.9 to 3.5 % between GI Stability 0 and 100 %; in d3 from 6.4 to 2.0 %, and the swing from the pulsing lamp from 34 to 5.4 %. The lamps themselves pulse, and GI follows them: that is not noise.
- **LIVE** · 0.1.0 (and by source the combined 0.3.17) shows no GI unless Terrain Texture Detail is High: `blocker atlas`, `draws=0`. Corrected in 0.1.1, offline only.
- **SOURCE** · After Alt+Tab the game shows its own pause screen. The menu comes back when that screen is closed.
- **SOURCE** · If Control Center applies Exposure comp. after this mod reads it, Eye Adaptation does not see the slider. See [ARCHITECTURE.md](ARCHITECTURE.md).
- Exposure comp. is not in this mod and not in its Live Tuning list.

## Global Illumination

- **SOURCE** · Native direct light depends on the look direction: the game switches pooled lights off outside a cone and lets them fade or grow when they return. This mod does not change it. A patch that also moves with Mod Enabled OFF is native.
- **SOURCE** · GI knows a machine, room or plant light only after the game has drawn it once. A light that is switched off while out of view stays in GI until about 1 s after it is looked at.
- **LIVE** · GI uses at most 64 lights. The owner's base had 140 more. Keeping lights that are out of view can reach the limit sooner.
- GI and its settings work only in local single-player.
- **OFFLINE** · Light has the resolution of 1 m block faces. Round patches near lights come from this, not from rays or screen resolution. More rays or a higher resolution do not remove them.
- **OFFLINE** · Judge falloff at GI Intensity 1–2x. Above 1.0x the slider is a diagnostic gain, and high values look flat in any version.
- **OFFLINE** · Softness 100 % lifts the falloff next to a light by about 9–12 %, 50 % by at most 3.3 %. Stability 100 % can delay the shown image by up to about 0.84 s where no light change was detected.
- **OFFLINE** · Ray cost is linear. 128 rays took 16.25 ms in the synthetic worst case with 64 lights. **LIVE**, combined 0.3.17 on 2026-12-24: 3840×2160, 128 rays, 100 %, trace distance 8 cells, whole GPU frame 9.7–10.6 ms in one place.
- **OFFLINE** · The gather is not bit-deterministic. Compare direct light, trace or the Direct and Albedo views when bit identity matters.
- **OFFLINE** · With 128 rays above roughly 400 fps, faint coloured light can settle too bright (RGB9E5 history).
- **LIVE** · GI Light Falloff, 0.1.4-d2 on 2026-12-25: bounce light in the centre of the picture falls to 56 to 92 % at 50 % and 35 to 89 % at 100 %, more with distance, without steps; no flicker seen while walking. In the owner's slowest place, 4K, 128 rays, trace distance 32: 46 to 59 FPS at 0 %, 46 to 55 at 50 %, 57 to 60 with GI OFF; walking 39, 39 and 46. No stable 60 FPS.
- **LIVE** · Performance of 0.1.5-d3 on 2026-12-25, 4K, 128 rays, 75 %, Stability 100 %, falloff 0 %, trace distance 32, in the slowest place the owner chose, camera locked: 82 FPS at 9.7 ms GPU, with Adaptive Light Glare 84 at 9.3, with a message on the screen 84 at 9.5, GI OFF 106 at 4.7. Walking 281 m between plants and lamps: 77 FPS without and 78 with Adaptive Light Glare. The main thread sets the limit (11.8 ms, 9.0 with GI OFF). 5 % of the frames take longer than 24 to 26 ms, so a stable 60 FPS is not reached. Another place and another frame limit (120) than the numbers of 0.1.4, so the two cannot be compared.
- **LIVE** · 29 m from the base, at XYZ 6, -19, 22, all visible blocks got exactly zero bounce light at every falloff setting, although a green native light lit them. The GI model had no light there either (`modelDirect=0`). Cause not established; the limit of 64 lights is the first suspect. Not new in 0.1.4: 0 % is the 0.1.3 path.
- **OFFLINE** · GI Light Falloff (0.1.4) changes only bounce light. It does nothing where the game's own light is uniform, as on the shaft walls of 0.1.3, and little with a short Trace Distance. Its four steps are approximate in halls higher than about 15 m (worst 6.5 points). Very faint coloured light, below 1/1000 of the brightest surface, can change hue, more so with very saturated lamps and above about 200 fps. In almost black distant places its relative flicker is higher (tunnel end up to 10.5 %). See the [falloff study](research/GI_0_1_4_LIGHT_FALLOFF.md).
- **SOURCE** · GI is added after opaque fog, so it is not fogged. Negligible in clear air, too strong in dense fog at long range.
- Highlights on wet or smooth surfaces are HDRP specular light, not GI.

## Eye Adaptation and Natural Vision

- **LIVE**, 0.3.15 · The exposure once jumped to 0 EV for about 5 s. The trigger is unknown. In 0.1.3-d1 and d2 it happened again, in d1 four times in about five minutes, all while the player stood still by a bright plant. The protection added in 0.3.16 ended it after a few frames (`lost exposure history … instead of 0 EV`), so a short dark flash remains.
- **SOURCE + LIVE** · Exposure steps at room borders come from the game's `clearColorMode` change, which HDRP treats as a reset. Eye Adaptation bridges them. The native exposure (Eye Adaptation OFF) keeps the step.
- Natural Vision needs Eye Adaptation. It is not offered where a game zone uses the same colour curves or shadow colours, or when the histogram is missing.
- **OFFLINE** · Lights are recognised by screen brightness only. A very faint coloured glow in the dark loses some colour, blue most.
- **OFFLINE** · With ACES, glare lowers local contrast in shadows to 66 % at 20 % and to 34 % at 100 %, at its short peak. At least 3 % colour always stays, because fully grey input gives black cells in ACES at 16 bit.
- The precision model of the game's `LutBuilder3D` is unknown. Both variants were tested.

## Adaptive Light Glare

- **SOURCE** · Plants in growers are drawn without an object of their own, so the feature does not reach them.
- **LIVE** · The plant's own light is not changed. Roots and walls right beside it can stay burnt out. With Eye Adaptation and Natural Vision the exposure opened to 52 instead of 26.7, and a pod lit by its own light was still too bright for the owner at 100 % (0.1.5-d3). A lower Maximum Dark Boost helps.
- **LIVE** · 0.1.5-d3 made mushrooms too dark: their spots ended at 0.48 of white, because the law did not know the game's Brightness and Gamma settings. 0.1.5-d4 counts them in, but its twice white was still too dark for the owner, who chose 75 % there. Since 0.1.5 that look is 100 % (eight times white). Seen live with the final package: good, also with Eye Adaptation and Natural Vision.
- **LIVE** only with 64-bit HDR, purple pods and the Glow Shroom, up to 16 m away while walking. Other colours, the plants of the cold caverns, a glowing plant in a bright place and 32-bit HDR are **OFFLINE**.
- **LIVE** · Every change runs in over 0.2 s. Whoever runs away from a plant has its own glow back about 0.7 s after the activation distance, not at the distance itself.
- **OFFLINE** · The game's automatic exposure answers to the darker plant. In a very dark cave, 1.5 m from the plant, the surroundings can get up to about 1.5 EV brighter; from 4 m on nothing changes.
- **SOURCE** · A plant near the player is drawn outside the GPU Resident Drawer while its glow is lowered. The game treats its own glow sticks and torches the same way.

## Live Tuning

- Commands reach a game in the background only while the game keeps running there. That depends on another mod (PhoenixQoL.WindowAndBackground).
- **OFFLINE** · STOP by the menu key with another game window open is unverified in the game.
- **LIVE** · 0.1.4-d1: the Live Message card, its keys, Stay Still and pictures without the card work in the game (2026-12-24), at 4K.
- **LIVE** at 4K, 0.1.5-d3 on 2026-12-25: the card stands above the hotbar and has a status strip, and both leave while the inventory is open. 17 screen sizes from 1024×768 to 7680×4320 only **OFFLINE**. Below 900 lines it can touch the menu where that opens. On a 4:3 screen of 1440 lines a long message reaches over the middle of the screen.
- If the player has bound NumPad 1, 2, 3 or the decimal point to a game action, those keys do not answer or close. The card then asks for a click in the menu.
- While the inventory or a machine window is open, the card and its keys are away. A question goes on and can run out in that time.
- A message disappears for about half a second while a picture is taken.

## Constraints for later work

- `PhxGiGather` must stay identical to the 0.3.11 transport. Stability and Softness are display filters. Softness is a local linear fit, because a Gaussian mean flattened corners. The dither must not flush small values to 0.
- HDRP rebuilds its colour table only when a parameter hash changes, so changed curve contents need `overrideState=true` for one frame.
- FXC reserves `pass`. Early returns in light functions cause Vulkan "potentially uninitialized" warnings. Unity must build with `-force-d3d11`, never `-nographics`, and the log must be searched for "Shader error in", because the Editor can still exit with 0.
- Other GPU programs, for example a local AI server, distort GPU timings.
