# 0.1.5-d3 · DIAGNOSTINĖ VERSIJA

**Aplinka:** FortressCraft Phoenix 1.00d, Unity 6000.2.7f2, HDRP 17.2, D3D12. Tikslas: RTX 4090, 4K, 60 kadrų/s.

Paketas gyvam testui. Jame yra viskas, kas bus galutinėje 0.1.5: Adaptive Light Glare, nauja Live Message vieta, būsenos juostelė ir seni Share Settings kodai.

**Nuo 0.1.5-d2 skiriasi trimis dalykais:**

- augalų paieška nebesustoja, jei tuo pat metu žaidimas iškrauna pasaulio dalį;
- Live Tuning įraše matyti ir procesoriaus laikas;
- pakete yra `INSTALL.txt`.

## Būsena

| | |
| --- | --- |
| Patikros be žaidimo | PASS OFFLINE, žr. `extra/tests-SUMMARY.txt` ir `extra/gi-SUMMARY.txt` |
| Adaptive Light Glare | PASS OFFLINE, žaidime NOT TESTED |
| Live Message vieta, mygtukų užrašai, būsenos juostelė | PASS OFFLINE, žaidime NOT TESTED |
| Seni Share Settings kodai (0.1.0–0.1.4) | PASS OFFLINE, žaidime NOT TESTED |
| Stabilūs 60 kadrų/s 4K | FAIL: 0.1.4-d2 lėčiausioje vietoje 45–59 stovint, 35–40 einant |

## Diegimas

1. Uždarykite žaidimą.
2. Ištrinkite aplanką `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\InferSSD.PhoenixGlobalIllumination`. Nustatymai yra kitur ir išliks.
3. Išskleiskite ZIP į `Mods`. Turi atsirasti `Mods\InferSSD.PhoenixGlobalIllumination\1\mod.config`.
4. Paleiskite žaidimą ir patvirtinkite įspėjimą dėl įskiepio.

**Grįžimas:** tuo pačiu būdu įdiekite 0.1.4 iš `releases\testing\v0.1.4`. Naujų nustatymų failo `glare-v1.cfg` senesnė versija nenaudoja, jis gali likti.
