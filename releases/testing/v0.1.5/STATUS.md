# 0.1.5 · TESTUOJAMA

**Aplinka:** FortressCraft Phoenix 1.00d, Unity 6000.2.7f2, HDRP 17.2, D3D12. Tikslas: RTX 4090, 4K, 60 kadrų/s.

Paskutinė versija prieš laikinai sustabdant projektą. Stabilia ji taps tik tada, kai savininkas išbandys būtent šį paketą ir jį patvirtins.

**Nuo žaidime išbandytos 0.1.5-d4 skiriasi vienu skaičiumi:** švytintys grybai ties 100 % Glare Reduction dabar yra tokio ryškumo, kokį savininkas išrinko žaidime (d4 tai buvo 75 %).

## Būsena

| | |
| --- | --- |
| Patikros be žaidimo | PASS OFFLINE, žr. `extra/tests-SUMMARY.txt` ir `extra/gi-SUMMARY.txt` |
| Adaptive Light Glare, švytintys burbulai | PASS LIVE su d3 ir d4 |
| Adaptive Light Glare, švytintys grybai | PARTIAL: vaizdas išrinktas žaidime su d4, su šiuo paketu NOT TESTED |
| Live Message, Live Response, Stay Still, būsenos juostelė | PASS LIVE su d3 ir d4 |
| Nustatymai po žaidimo paleidimo iš naujo | PASS LIVE su d4 |
| Seni Share Settings kodai (0.1.0–0.1.4) | PASS OFFLINE, žaidime NOT TESTED |
| HDR 64 bitų | PASS LIVE |
| HDR 32 bitų | GI, Eye Adaptation ir Natural Vision PASS LIVE su 0.1.2–0.1.3; Adaptive Light Glare ir GI Light Falloff tik PASS OFFLINE |
| Stabilūs 60 kadrų/s 4K | FAIL: vidurkis 77–84, bet 5 % kadrų ilgesni nei 24 ms (d3) |
| Būtent šis paketas žaidime | NOT TESTED |

## Diegimas

1. Uždarykite žaidimą.
2. Ištrinkite aplanką `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\InferSSD.PhoenixGlobalIllumination`. Nustatymai yra kitur ir išliks.
3. Išskleiskite ZIP į `Mods`. Turi atsirasti `Mods\InferSSD.PhoenixGlobalIllumination\1\mod.config`.
4. Paleiskite žaidimą ir patvirtinkite įspėjimą dėl įskiepio.

**Grįžimas:** tuo pačiu būdu įdiekite 0.1.4 iš `releases\testing\v0.1.4`. Naujų nustatymų failo `glare-v1.cfg` senesnė versija nenaudoja, jis gali likti.
