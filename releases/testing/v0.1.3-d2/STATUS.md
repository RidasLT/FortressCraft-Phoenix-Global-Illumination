# 0.1.3-d2 · DIAGNOSTINĖ VERSIJA

**Aplinka:** FortressCraft Phoenix 1.00d, Unity 6000.2.7f2, HDRP 17.2, D3D12. Tikslas: RTX 4090, 4K, 60 kadrų/s.

## Būsena

| | |
| --- | --- |
| Patikros be žaidimo | praėjo, žr. `extra/tests-SUMMARY.txt` ir `extra/gi-SUMMARY.txt`. GI regresija atlikta su d1, jos failai d2 nepakeisti |
| Vaikščiojimas su atidarytu meniu, judėjimo užraktas | veikia žaidime (0.1.3-d1) |
| GI aprėptis iki 52 m | žaidime dar netikrinta |
| Mažesnis procesoriaus darbas | d1 žaidime nepadėjo: 55,1 kadro/s su GI, 58,1 be GI. d2 priežastis ištaisyta, žaidime dar neišmatuota |
| Šešėliuoklių rinkinys, Eye Adaptation, Natural Vision, išsaugoti nustatymai | nepakeista |

## Diegimas

1. Uždarykite žaidimą.
2. Ištrinkite aplanką `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\InferSSD.PhoenixGlobalIllumination`. Nustatymai yra kitur ir išliks.
3. Išskleiskite ZIP į `Mods`. Turi atsirasti `Mods\InferSSD.PhoenixGlobalIllumination\1\mod.config`.
4. Paleiskite žaidimą ir patvirtinkite įspėjimą dėl įskiepio. Control Center ir senas `InferSSD.PhoenixReflections` turi būti išjungti.

**Grįžimas:** tuo pačiu būdu įdiekite 0.1.2 iš `releases\testing\v0.1.2`.

## Kaip vaikščioti su atidarytu meniu

NUM \* atidaro meniu. Paspaudus dešinįjį pelės mygtuką galima eiti ir dairytis, o meniu lieka ekrane. Dar kartą paspaudus pelė grįžta į meniu. Statyti, kasti ir naudoti mašinų tuo metu negalima.
