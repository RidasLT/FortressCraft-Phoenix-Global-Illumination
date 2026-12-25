# 0.1.2 · TESTUOJAMA

**Aplinka:** FortressCraft Phoenix 1.00d, Unity 6000.2.7f2, HDRP 17.2, D3D12. Tikslas: RTX 4090, 4K, 60 kadrų/s.

## Būsena

| | |
| --- | --- |
| Kodėl GI nebuvo matomas | nustatyta iš gyvo 0.1.1 žurnalo, žr. `CHANGELOG.md` |
| Patikros be žaidimo | žr. `extra/tests-SUMMARY.txt` ir `extra/gi-SUMMARY.txt` |
| Žaidime su 0.1.2-d1 | GI matomas ir išmatuotas, veikia Trace Distance |
| Žaidime su šia versija | dar nepaleista. Naujas tik mirgančių lempų stabilizavimas |
| Dar netikrinta | šachta, kitos spalvos, judanti kamera, 60 kadrų/s, veikimas kartu su Eye Adaptation |

## Diegimas

1. Uždarykite žaidimą.
2. Ištrinkite aplanką `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\InferSSD.PhoenixGlobalIllumination`. Nustatymai yra kitur ir išliks.
3. Išskleiskite ZIP į `Mods`. Turi atsirasti `Mods\InferSSD.PhoenixGlobalIllumination\1\mod.config`.
4. Paleiskite žaidimą ir patvirtinkite įspėjimą dėl įskiepio. Control Center ir senas `InferSSD.PhoenixReflections` turi būti išjungti.

**Grįžimas:** tuo pačiu būdu įdiekite 0.1.2-d1 iš `releases\testing\v0.1.2-d1`.

## Bandymas žaidime

Žaidimo grafikos nustatymų nekeiskite.

1. Įeikite į pasaulį. NUM \* > Diagnostics > įjunkite **Live Tuning** ir uždarykite meniu su NUM \*. Žaidimo langas turi likti aktyvus.
2. Kiekvienoje vietoje sustokite ir apie 10 s nejudinkite pelės. Vaizdas pats trumpam persijungs ir grįš.
   - raudona lempa: žiūrint į ją ir nusisukus nuo jos;
   - šachta: žiūrint žemyn, o jei saugu nusileisti – nuo dugno aukštyn;
   - lempa kitos spalvos, jei yra.
3. Eikite palei apšviestą sieną apie 10 s nesustodami.
