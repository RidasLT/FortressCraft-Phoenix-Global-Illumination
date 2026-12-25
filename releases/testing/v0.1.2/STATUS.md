# 0.1.2 · TESTUOJAMA

**Aplinka:** FortressCraft Phoenix 1.00d, Unity 6000.2.7f2, HDRP 17.2, D3D12. Tikslas: RTX 4090, 4K, 60 kadrų/s.

## Būsena

Paskutinė žaidime tikrinta versija yra 0.1.2-d5. Nuo jos 0.1.2 skiriasi tik versijos užrašu.

| | |
| --- | --- |
| GI matomas su numatytaisiais žaidimo nustatymais | taip |
| Raudona, violetinė, oranžinė ir žalia šviesa, šachta aukštyn ir žemyn, visos žvilgsnio kryptys | taip, su 0.1.2-d1 |
| GI Stability mažina mirgėjimą | taip, triukšmas su 0 / 50 / 100 % buvo 6,4 / 2,0 / 2,0 % |
| Bazės ir salės grindys be GI saulės | taip, su 0.1.2-d5 |
| **Stabilūs 60 kadrų/s, 4K, 128 spinduliai, 75 %** | **nepasiekti:** einant su GI vidutiniškai 55, be GI 58 |
| Patikros be žaidimo | žr. `extra/tests-SUMMARY.txt` ir `extra/gi-SUMMARY.txt` |
| Žaidime netikrinta | Mod Enabled, Alt+Tab, Share Settings iškarpinė |

Matavimai ir ribotumai: `extra/RENDERING_DIAGNOSTIC.md`. Trumpa ataskaita: `extra/ATASKAITA-LT.md`.

## Diegimas

1. Uždarykite žaidimą.
2. Ištrinkite aplanką `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\InferSSD.PhoenixGlobalIllumination`. Nustatymai yra kitur ir išliks.
3. Išskleiskite ZIP į `Mods`. Turi atsirasti `Mods\InferSSD.PhoenixGlobalIllumination\1\mod.config`.
4. Paleiskite žaidimą ir patvirtinkite įspėjimą dėl įskiepio. Control Center ir senas `InferSSD.PhoenixReflections` turi būti išjungti.

**Grįžimas:** tuo pačiu būdu įdiekite 0.1.2-d5 iš `releases\testing\v0.1.2-d5`.

## Jei trūksta kadrų

NUM \* > Global Illumination: sumažinkite spindulių skaičių iki 8 ir raišką iki 50 %. Stovint prie lempos tai sutrumpino GPU kadrą nuo 7,6 iki 6,1 ms. Kiek kadrų tai duoda einant, neišmatuota.
