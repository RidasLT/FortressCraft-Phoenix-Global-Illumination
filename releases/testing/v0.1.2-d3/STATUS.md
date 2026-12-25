# 0.1.2 · TESTUOJAMA

**Aplinka:** FortressCraft Phoenix 1.00d, Unity 6000.2.7f2, HDRP 17.2, D3D12. Tikslas: RTX 4090, 4K, 60 kadrų/s.

## Būsena

| | |
| --- | --- |
| Kodėl GI nebuvo matomas | nustatyta iš gyvo 0.1.1 žurnalo, žr. `CHANGELOG.md` |
| Patikros be žaidimo | žr. `extra/tests-SUMMARY.txt` ir `extra/gi-SUMMARY.txt` |
| Žaidime su 0.1.2-d1 | GI matomas ir išmatuotas, veikia Trace Distance |
| Žaidime su 0.1.2-d2 | GI Stability jau mažina spindulių triukšmą: 0 / 50 / 100 % → 6,9 / 4,2 / 3,5 %. Pačios lempos pulsuoja toliau |
| Žaidime su šia versija | dar nepaleista. Nauja: stabilizavimas veikia prie mirgančių, pulsuojančių ir siūbuojančių šviesų, nebėra saulės ant bazės grindų, mažiau darbo procesoriui |
| Žaidime su 0.1.2-d1 taip pat | raudona, violetinė, oranžinė ir žalia šviesa; šachta aukštyn ir žemyn; veikimas kartu su Eye Adaptation ir Natural Vision |
| Dar netikrinta | 60 kadrų/s su aktyviu žaidimo langu, vaizdas einant |

## Diegimas

1. Uždarykite žaidimą.
2. Ištrinkite aplanką `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\InferSSD.PhoenixGlobalIllumination`. Nustatymai yra kitur ir išliks.
3. Išskleiskite ZIP į `Mods`. Turi atsirasti `Mods\InferSSD.PhoenixGlobalIllumination\1\mod.config`.
4. Paleiskite žaidimą ir patvirtinkite įspėjimą dėl įskiepio. Control Center ir senas `InferSSD.PhoenixReflections` turi būti išjungti.

**Grįžimas:** tuo pačiu būdu įdiekite 0.1.2-d2 iš `releases\testing\v0.1.2-d2`.

## Bandymas žaidime

Žaidimo grafikos nustatymų nekeiskite.

1. Įeikite į pasaulį. NUM \* > Diagnostics > įjunkite **Live Tuning** ir uždarykite meniu su NUM \*. Žaidimo langas turi likti aktyvus.
2. Kiekvienoje vietoje sustokite ir apie 15 s nejudinkite pelės. Vaizdas pats trumpam persijungs ir grįš.
   - prie raudonos lempos: ar blokeliai mirga mažiau (pačios lempos pulsuoja ir toliau);
   - bazės viduje: ar grindys nebešviesėja įjungus GI;
   - prie atvirų bazės durų, žiūrint į lauką.
3. Eikite palei apšviestą sieną apie 10 s nesustodami.
