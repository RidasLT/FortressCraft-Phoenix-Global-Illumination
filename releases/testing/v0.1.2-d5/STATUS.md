# 0.1.2 · TESTUOJAMA

**Aplinka:** FortressCraft Phoenix 1.00d, Unity 6000.2.7f2, HDRP 17.2, D3D12. Tikslas: RTX 4090, 4K, 60 kadrų/s.

## Būsena

| | |
| --- | --- |
| Kodėl GI nebuvo matomas | nustatyta iš gyvo 0.1.1 žurnalo, žr. `CHANGELOG.md` |
| Patikros be žaidimo | žr. `extra/tests-SUMMARY.txt` ir `extra/gi-SUMMARY.txt` |
| Žaidime su 0.1.2-d1 | GI matomas ir išmatuotas, veikia Trace Distance |
| Žaidime su 0.1.2-d1 taip pat | raudona, violetinė, oranžinė ir žalia šviesa; šachta aukštyn ir žemyn; veikimas kartu su Eye Adaptation ir Natural Vision |
| Žaidime su 0.1.2-d3 | GI Stability 0 / 50 / 100 % → triukšmas 6,4 / 2,0 / 2,0 %. Bazės grindys teisingos. Lenktos dėmės matomos tik su GI Stability 0 % |
| Žaidime su 0.1.2-d4 | iš bazės žiūrint į salę dieną GI saulės nebeprideda, bet dalis grindų arčiau durų vaizde nesimatė. Rodmenys parodė likusį tarpą virš durų |
| Žaidime su šia versija | dar nepaleista. Nauja: uždarytas tarpas virš durų, pro kurį aukšta saulė dar pasiektų salės grindis |
| Kadrai per sekundę einant prie bazės su 0.1.2-d4 | su GI 58,7, be GI 60,1 |
| Kadrai per sekundę su 0.1.2-d3, 4K, savininko nustatymai (128 spinduliai, 75 %) | stovint 59, einant 58–59, einant per urvą ir bazę 41–42. **Stabilūs 60 nepasiekti** |

## Diegimas

1. Uždarykite žaidimą.
2. Ištrinkite aplanką `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\InferSSD.PhoenixGlobalIllumination`. Nustatymai yra kitur ir išliks.
3. Išskleiskite ZIP į `Mods`. Turi atsirasti `Mods\InferSSD.PhoenixGlobalIllumination\1\mod.config`.
4. Paleiskite žaidimą ir patvirtinkite įspėjimą dėl įskiepio. Control Center ir senas `InferSSD.PhoenixReflections` turi būti išjungti.

**Grįžimas:** tuo pačiu būdu įdiekite 0.1.2-d4 iš `releases\testing\v0.1.2-d4`.

## Bandymas žaidime

Žaidimo grafikos nustatymų nekeiskite.

1. Įeikite į pasaulį ir nueikite į bazę. **Žaidime turi būti diena.** NUM \* > Diagnostics > įjunkite **Live Tuning** ir uždarykite meniu su NUM \*. Žaidimo langas turi likti aktyvus.
2. Atsistokite bazės viduje prie atvirų durų į salę ir žiūrėkite pro jas žemyn, į salės grindis.
3. Parašykite „prie durų“ ir apie 30 s nejudinkite pelės. Vaizdas pats trumpam persijungs ir grįš.
