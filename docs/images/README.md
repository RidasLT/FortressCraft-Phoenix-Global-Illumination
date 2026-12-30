# Image catalogue

**English** | [Lietuvių][lt]

**Project author: Ridas**

These optimised copies have their metadata removed. The author keeps the unchanged originals locally. Gameplay screenshots were captured in FortressCraft Phoenix 1.00d at 3840 × 2160 on an RTX 4090. They were cropped, resized and labelled without altering the colours.

## Promotional artwork and concept sketches

| File | Description |
| --- | --- |
| `artwork/phoenix-gi-workshop-cover.jpg` | Main cover |
| `artwork/phoenix-gi-showcase-02.jpg` | Second promotional illustration. The bottom pair shows Global Illumination despite the Adaptive Light Glare label. |
| `artwork/concept-menu.jpg`, `artwork/concept-eye-adaptation.jpg` | Menu concepts with illustrative values. These are sketches, and the figures are placeholders. |

## Gameplay screenshots

| File | Subject | Version | Conditions |
| --- | --- | --- | --- |
| `gameplay/01-gi-off-on.jpg` | Red lamp in a cave, GI OFF and ON | 0.1.2-d3 | GI Intensity 1.0x, Trace Distance 32 |
| `gameplay/02-gi-on-cave.jpg` | Cave with glowing plants, GI ON | 0.1.2-d3 | Same as above |
| `gameplay/03-gi-red-lamp.jpg` | Red light on walls, GI OFF and ON | 0.1.2-d3 | GI 1.0x, Eye Adaptation and Natural Vision OFF |
| `gameplay/04-gi-violet-plant.jpg` | Violet plant, GI OFF and ON | 0.1.2-d3 | Same as above |
| `gameplay/05-gi-green-torch.jpg` | Green light, GI OFF and ON | 0.1.2-d3 | Same as above |
| `gameplay/06-glare-violet-plant.jpg` | Adaptive Light Glare OFF and 100% | 0.1.5 | GI ON |
| `gameplay/07-glare-mushroom.jpg` | Glowing mushroom, OFF, 50% and 100% | 0.1.5 | GI ON |
| `gameplay/08-eye-adaptation-natural-vision.jpg` | Eye Adaptation and Natural Vision together, OFF and ON | 0.1.5-d4 | GI ON, Adaptive Light Glare 100% |
| `gameplay/09-gi-light-falloff.jpg` | GI Light Falloff at 0% and 100% | 0.1.4-d2 | GI Intensity 1.0x, Trace Distance 32 |

## Technical test images

| File | Test and purpose | Version | Finding |
| --- | --- | --- | --- |
| `testing/01-gi-stability-0-50-100.jpg` | GI Stability at 0%, 50% and 100%, 6 frames each, testing noise reduction near a pulsing lamp | 0.1.2-d3, LIVE | Noise measured 6.4 / 2.0 / 2.0%. One capture is missing (black tile). |
| `testing/02-indirect-view-edges.jpg` | Diagnostic frames from one location to check for curved edges on a flat wall | 0.1.2-d1, LIVE | Edges visible, cause unknown. Later seen only at GI Stability 0%. |
| `testing/03-sun-in-hall-before-after.jpg` | Sunlight on the hall floor before and after the fix | 0.1.2-d3 and d5, LIVE | Fixed in d5 |
| `testing/04-falloff-live-0-100.jpg` | GI Light Falloff at 0% and 100%, camera locked | 0.1.4-d2, LIVE | Distant surfaces darkened without abrupt changes. |
| `testing/05-glare-mushroom-too-dark-d3.jpg` | Adaptive Light Glare on a mushroom, OFF and 100% | 0.1.5-d3, LIVE | **Failed test.** Mushroom too dark. Fixed in 0.1.5. |
| `testing/06-glare-steps-d3.jpg` | Glare Reduction from 0–100% on a violet plant | 0.1.5-d3, LIVE | Brightness decreased gradually and the plant kept glowing. |
| `testing/07-gpu-falloff-tunnel-0-50-100.jpg` | GPU regression scene 21, tunnel at 0%, 50% and 100% | 0.1.5, OFFLINE | Falloff matched the exact calculation. |
| `testing/08-gpu-regression-scenes.jpg` | GPU regression scenes 4, 5 and 3, showing a cave, doorway, sand and snow | 0.1.5, OFFLINE | Across all scenes, 290 checks and 0 failures |

Each GPU regression image shows four stages of lighting in a synthetic scene rendered by the mod’s shaders — direct light, incoming bounced light, outgoing reflected light and final lighting. These images were generated outside the game.

**Missing images** include the actual settings menu and Natural Vision in isolation. No images were fabricated and the game was never launched to fill these gaps.

[lt]: README.lt.md
