# 0.1.5-d4 · DIAGNOSTINĖ VERSIJA

**Aplinka:** FortressCraft Phoenix 1.00d, Unity 6000.2.7f2, HDRP 17.2, D3D12. Tikslas: RTX 4090, 4K, 60 kadrų/s.

Paketas trumpai patikrai žaidime. **Nuo 0.1.5-d3 skiriasi vienu dalyku:** Adaptive Light Glare įskaito žaidimo Brightness ir Gamma nustatymus, todėl švytintys grybai ties 100 % nebetampa per tamsūs. Burbulai atrodo taip pat kaip d3.

## Būsena

| | |
| --- | --- |
| Patikros be žaidimo | PASS OFFLINE, žr. `extra/tests-SUMMARY.txt` ir `extra/gi-SUMMARY.txt` |
| Adaptive Light Glare | burbulai PASS LIVE su d3; pataisyti grybai PASS OFFLINE, žaidime NOT TESTED |
| Live Message vieta, mygtukų užrašai, būsenos juostelė | PASS LIVE su d3 |
| Seni Share Settings kodai (0.1.0–0.1.4) | PASS OFFLINE, žaidime NOT TESTED |
| Nustatymai po žaidimo paleidimo iš naujo | PASS OFFLINE, žaidime NOT TESTED |
| Stabilūs 60 kadrų/s 4K | FAIL: vidurkis 77–84, bet 5 % kadrų ilgesni nei 24 ms (d3) |

## Diegimas

1. Uždarykite žaidimą.
2. Ištrinkite aplanką `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\InferSSD.PhoenixGlobalIllumination`. Nustatymai yra kitur ir išliks.
3. Išskleiskite ZIP į `Mods`. Turi atsirasti `Mods\InferSSD.PhoenixGlobalIllumination\1\mod.config`.
4. Paleiskite žaidimą ir patvirtinkite įspėjimą dėl įskiepio.

**Grįžimas:** tuo pačiu būdu įdiekite 0.1.4 iš `releases\testing\v0.1.4`. Naujų nustatymų failo `glare-v1.cfg` senesnė versija nenaudoja, jis gali likti.
