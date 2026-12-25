# 0.1.3 · TESTUOJAMA

**Aplinka:** FortressCraft Phoenix 1.00d, Unity 6000.2.7f2, HDRP 17.2, D3D12. Tikslas: RTX 4090, 4K, 60 kadrų/s.

## Būsena

Paskutinė žaidime tikrinta versija yra 0.1.3-d2. Nuo jos 0.1.3 skiriasi tik versijos užrašu.

| | |
| --- | --- |
| Vaikščiojimas su atidarytu meniu, naujos diagnostikos eilutės | veikia žaidime (0.1.3-d1) |
| Judėjimo užraktas matuojant | veikia žaidime, pats nusiima (0.1.3-d1) |
| GI aprėptis iki 52 m | žaidime patikrinta iki 43 m, toliau tik be žaidimo |
| **Stabilūs 60 kadrų/s, 4K, 128 spinduliai, 75 %** | **nepasiekti:** stovint 57, be GI 60; einant 52, be GI 56 |
| Patikros be žaidimo | žr. `extra/tests-SUMMARY.txt` ir `extra/gi-SUMMARY.txt` |
| Žaidime netikrinta | Mod Enabled, Alt+Tab, Share Settings iškarpinė |

Trumpa ataskaita: `extra/ATASKAITA-LT.md`.

## Diegimas

1. Uždarykite žaidimą.
2. Ištrinkite aplanką `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\InferSSD.PhoenixGlobalIllumination`. Nustatymai yra kitur ir išliks.
3. Išskleiskite ZIP į `Mods`. Turi atsirasti `Mods\InferSSD.PhoenixGlobalIllumination\1\mod.config`.
4. Paleiskite žaidimą ir patvirtinkite įspėjimą dėl įskiepio. Control Center ir senas `InferSSD.PhoenixReflections` turi būti išjungti.

**Grįžimas:** tuo pačiu būdu įdiekite 0.1.2 iš `releases\testing\v0.1.2`.

## Kaip vaikščioti su atidarytu meniu

NUM \* atidaro meniu. Paspaudus dešinįjį pelės mygtuką galima eiti ir dairytis, o meniu lieka ekrane. Dar kartą paspaudus pelė grįžta į meniu. Statyti, kasti ir naudoti mašinų tuo metu negalima.

## Jei trūksta kadrų

NUM \* > Global Illumination: pasirinkite 64 spindulius vietoj 128. Žaidime tai sutrumpino GPU kadrą nuo 11,0 iki 9,1 ms. Triukšmo bus daugiau.
