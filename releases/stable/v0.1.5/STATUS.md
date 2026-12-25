# 0.1.5 · STABILI

**Aplinka:** FortressCraft Phoenix 1.00d, Unity 6000.2.7f2, HDRP 17.2, D3D12, RTX 4090, 4K.

Savininkas išbandė būtent šį paketą žaidime ir 2026-12-25 patvirtino jį kaip stabilų. Tai paskutinė versija prieš laikinai sustabdant projektą.

## Būsena

| | |
| --- | --- |
| Patikros be žaidimo | PASS OFFLINE, žr. `extra/tests-SUMMARY.txt` ir `extra/gi-SUMMARY.txt` |
| Būtent šis paketas žaidime | PASS LIVE, 0 klaidų |
| Adaptive Light Glare, švytintys burbulai ir grybai | PASS LIVE, grybas ir su Eye Adaptation bei Natural Vision |
| Nustatymai po žaidimo paleidimo iš naujo | PASS LIVE, visi 21 |
| Live Message, Live Response, užraktas matavimams, saugi pabaiga | PASS LIVE |
| Stay Still, būsenos juostelė, inventorius | PASS LIVE su bandomuoju d3 |
| Seni Share Settings kodai (0.1.0–0.1.4) | PASS OFFLINE, žaidime NOT TESTED |
| HDR 64 bitų | PASS LIVE |
| HDR 32 bitų | GI, Eye Adaptation ir Natural Vision PASS LIVE su 0.1.2–0.1.3; Adaptive Light Glare ir GI Light Falloff tik PASS OFFLINE |
| Stabilūs 60 kadrų/s 4K | FAIL: vidurkis 77–84, bet 5 % kadrų ilgesni nei 24 ms (d3) |

## Diegimas

1. Uždarykite žaidimą.
2. Ištrinkite aplanką `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\InferSSD.PhoenixGlobalIllumination`. Nustatymai yra kitur ir išliks.
3. Išskleiskite ZIP į `Mods`. Turi atsirasti `Mods\InferSSD.PhoenixGlobalIllumination\1\mod.config`.
4. Paleiskite žaidimą ir patvirtinkite įspėjimą dėl įskiepio.

**Grįžimas:** tuo pačiu būdu įdiekite 0.1.4 iš `releases\testing\v0.1.4`. Naujų nustatymų failo `glare-v1.cfg` senesnė versija nenaudoja, jis gali likti.
