# 0.1.1 · TESTUOJAMA · žaidime nepatikrinta

**Aplinka:** FortressCraft Phoenix 1.00d, Unity 6000.2.7f2, HDRP 17.2, D3D12. Tikslas: RTX 4090, 4K, 60 kadrų/s.

## Būsena

| | |
| --- | --- |
| Patikros be žaidimo | praėjo, žr. `extra/REGRESSION.md` |
| Žaidime | 0.1.1 nepaleista. Matomas GI, sparta, meniu išvaizda ir Alt+Tab nepatvirtinti |
| 0.1.0 žaidime | GI neveikė, priežastis nustatyta, žr. `extra/RENDERING_DIAGNOSTIC.md` |

## Diegimas

1. Uždarykite žaidimą.
2. Ištrinkite aplanką `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\InferSSD.PhoenixGlobalIllumination` (0.1.0). Nustatymai yra kitur ir išliks.
3. Išskleiskite ZIP į `Mods`. Turi atsirasti `Mods\InferSSD.PhoenixGlobalIllumination\1\mod.config`.
4. Paleiskite žaidimą ir patvirtinkite įspėjimą dėl įskiepio. Senas bendras modas `InferSSD.PhoenixReflections` 0.3.4–0.3.17 turi būti išjungtas.

**Grįžimas:** tuo pačiu būdu įdiekite 0.1.0 iš `releases\testing\v0.1.0`.

## Bandymas žaidime

Terrain Texture Detail palikite tokį, koks yra. Rūką lyginimui išjunkite, pabaigoje patikrinkite ir su juo.

1. **GI.** Įeikite į pasaulį ir nueikite prie deglo tarp blokų. Meniu (NUM \*) > Diagnostics > GI status turi rodyti „GI: ACTIVE“. Jei rodo „BLOCKED“, atsiųskite tą tekstą.
2. **Prieš ir po.** Su GI Intensity 1–2x kelis kartus perjunkite Mod Enabled. Su OFF atspindėta šviesa turi dingti, su ON grįžti. Palyginkite „Recent GPU“.
3. **Šachta.** Toje pačioje vietoje žiūrėkite žemyn ir aukštyn. Silpnėjimas su atstumu turi būti panašus.
4. **Dėmės.** Prie lempų pasisukiokite. Jei dėmė juda, išjunkite Mod Enabled: jei juda toliau, ji yra žaidimo.
5. **Paleidimas.** Įjunkite Eye Adaptation ir Natural Vision, iš naujo paleiskite žaidimą ir neatidarykite meniu. Abu turi veikti.
6. **Meniu.** Atidarytą meniu palikite, spauskite Alt+Tab ir grįžkite. Žaidimas rodys savo pauzę, ją uždarius meniu turi grįžti toje pačioje vietoje.
7. **Live Tuning.** Įjunkite ir uždarykite meniu, tada spauskite NUM \*. Turi grįžti pradinės reikšmės.

## Žinomos ribos

- Prie lempų gali matytis nejudančios apie 1 m dėmės. Tai GI šviesos raiška.
- Žaidimo tiesioginė šviesa priklauso nuo žvilgsnio krypties, modas jos nekeičia.
- GI naudoja iki 64 lempų, todėl didelėje bazėje dalis nepatenka.
- Lempa, išjungta jums nežiūrint, GI vaizde gali likti iki 1 s po to, kai į ją pažvelgsite.
- Kai kurios žaidimo lempos GI pasiekia tik pirmą kartą į jas pažvelgus.
- GI veikia tik vietiniame vieno žaidėjo žaidime. GI šviesos neslopina rūkas.
- Įjungtas Live Tuning prasideda uždarius meniu, bet nebe perėjus į kitą langą.
