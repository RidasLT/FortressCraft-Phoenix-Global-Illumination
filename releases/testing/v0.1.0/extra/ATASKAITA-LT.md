# Phoenix Global Illumination 0.1.0 · ataskaita

2026-12-24. GI funkcijos iš bendros versijos 0.3.17 iškeltos į savarankišką projektą. Paketas paruoštas bandymui, bet **žaidime dar nepaleistas** ir nelaikomas stabiliu.

## Kas liko

| Kategorija | Turinys |
| --- | --- |
| Global Illumination | GI Enabled, Intensity, Trace Distance, Quality (8–128 spinduliai), Resolution (50 / 75 / 100 %), Softness, Stability |
| Eye Adaptation | Įjungimas, Strength, Maximum Dark Boost, Light to Dark, Dark to Light, apsaugos nuo ekspozicijos šuolių |
| Natural Vision (Eye Adaptation skiltyje) | Įjungimas, Dark Desaturation, Dark Color Shift, Light Recovery Glare |
| Diagnostics | Live Tuning su STOP, GI View su visais režimais, GI būsena, GPU kadro laikas, GI atmintis, ekspozicijos ir Natural Vision reikšmės |
| Bendra | Nustatymų išsaugojimas, atskiri atstatymo mygtukai, Share Settings, Restore Game Defaults (tik šio modo 16 nustatymų) |

## Kas pašalinta

Reflections, Spot Lights, Point Lights, Surface Lighting, Colors, Lighting, Atmosphere, Post Processing ir jų testai. GI toliau skaito žaidimo lempas ir saulę, nes be jų neveiktų.

## Dydis

| | 0.3.17 | 0.1.0 |
| --- | ---: | ---: |
| Modo C# failai | 45 | 34 |
| Modo C# eilutės | 6943 | 5265 |
| Modo C# dydis | 395 KB | 301 KB |
| DLL | 286 720 B | 226 304 B |
| Visas projektas be `build`, `logs` ir `releases` | – | 210 failai, 5,5 MB |
| Visas senas projektas be Unity talpyklų | 8712 failų, 207,2 MiB | – |

Iš 210 failų 140 identiški originalui, 9 pakeisti tik vardai, 39 pritaikyti, 22 nauji. Kiekvieno failo kilmė ir SHA-256 yra `EXTRACTION_MANIFEST.csv`.

## Savarankiškumas

- Savas mod ID `InferSSD.PhoenixGlobalIllumination`, DLL, `mod.config`, nustatymų aplankas `PhoenixGlobalIllumination`, kodo žymė `PGI1-`.
- Surinkimas ir testai nenaudoja nė vieno seno projekto failo. Tai tikrina testas.
- Meniu klavišas **NUM \***. Žaidimas jo pagal nutylėjimą nenaudoja. NUM / lieka Control Center.
- Šio modo ir Control Center rašomos HDRP savybės nesutampa (tikrinta pagal 0.3.3 ir 0.3.17 kodą). Naujas Control Center projektas dar tuščias, todėl su juo reikės patikrinti iš naujo.
- Senas projektas nepakeistas: 8712 failų sąrašas, dydžiai ir datos sutampa, `Cave0317` 118 failų sutampa ir SHA-256.

## Patikros

Visi rinkiniai praėjo be klaidų. GI branduoliai baitas į baitą tokie patys kaip 0.3.13–0.3.17. Išsamiai: `REGRESSION.md`.

## Ką svarbu žinoti

1. **Prieš bandymą išjunkite seną bendrą modą** (`InferSSD.PhoenixReflections` 0.3.17). Jei liks abu, GI veiks tik viename, kitas parodys, kad GI jau veikia kitame modulyje.
2. Kartu su senu modu laikinai dings Reflections, Spot, Surface, Colors ir kitos ne GI funkcijos. Stabilus Control Center 0.3.3 dalį jų turi.
3. Seni nustatymai ir `PUG1-…` kodai neperkeliami. Nustatymus reikia įvesti iš naujo arba įklijuoti `PGI1-…` kodą.
4. Exposure comp. priklauso Lighting kategorijai, todėl šiame mode jo nėra.
5. Išsaugoti Eye Adaptation ir Natural Vision nustatymai pradeda veikti tik pirmą kartą atidarius meniu. Taip buvo ir 0.3.17.
6. Užduotyje minėtos trys ekrano nuotraukos manęs nepasiekė. Kategorijos ir valdikliai perkelti pagal tekstą ir 0.3.17 kodą.
7. Antrašte „GLOBAL PROJECT MAINTENANCE“ pavadinto dokumento neradau. Taisyklės `AGENTS.md` surinktos iš esamų projektų `AGENTS.md` failų ir bendrų agento taisyklių. Peržiūrėkite, ar nieko netrūksta.

Diegimas, bandymo žingsniai ir žinomos ribos yra `STATUS.md`.
