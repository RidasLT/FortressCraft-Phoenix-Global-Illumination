# Mindaugas Global Illumination 2.8.0: kaip veikia ir ko verta pasimokyti

2026-12-24. Kodas tik perskaitytas (dekompiliuotas už projekto ribų), DLL nepaleistas. Teiginiai apie veikimą yra iš kodo. Vaizdas abiejuose moduose toje pačioje vietoje nepalygintas.

| | |
| --- | --- |
| Failai | `docs/reference/Mindaugas-GI-2.8.0/`: `mod.config`, `plugin_Mindaugas.GlobalIllumination.dll` (34 816 B, SHA-256 `83DCD4F8…B34ED1`) |
| Metaduomenys | `Mindaugas.GlobalIllumination`, DLL versija 2.8.0.0, žaidimui 1.00d, savų šešėliuoklių nėra |
| Licencija | nenurodyta nei `mod.config`, nei DLL. Todėl kodo nekopijuojame ir DLL neplatiname |
| Žaidime | savininko 2026-12-24 žurnaluose veikia naujesnė **3.1.2**. Ji netirta, todėl pastebėjimai žaidime gali būti apie ją |

## Kaip jis veikia

Tai ne spindulių sekimas vaizdo plokštėje. Procesorius randa, kur lempų šviesa nukrinta, ir tose vietose pastato papildomas žaidimo lempas.

1. **Šviesos.** Kas sekundę peržiūrimos visos `Light` lempos 38 m spinduliu. Lieka 48 stipriausios ir iki 16 mašinų lempų.
2. **Spinduliai.** 18 spindulių iš taškinės lempos, 9 iš prožektoriaus, per blokus ir per žaidimo modelius (`Physics.Raycast`). Iki maždaug 90 per kadrą, nejudanti lempa pakartojama kas 4 s.
3. **Atspindys.** Pataikymai sugrupuojami 3 m gardele. 24 ryškiausiose vietose pastatomi 150° prožektoriai su šešėliais (iki 34 kartu su gęstančiais), 14–24 m spindulio. Atspindžio spalva yra lempos spalva × 0,36, bloko spalva nenaudojama.
4. **Mašinų lempos.** Šalia 6 stipriausių mažų lempų įjungiama papildoma taškinė lempa, iki 18 m.
5. **Dangus.** Po stogu ir po žeme žaidimo aplinkos šviesa išjungiama, lauke dieną palieka iki 50 %. Saulės dėmės ieškomos 35 × 35 m plote kas 5 m.
6. **Kiti pakeitimai.** ARTHER lempos pritemdomos perpus, iki 5 deglų gauna šešėlius, išjungiamas rūkas aplink žaidėją.

## Kodėl mirksinti raudona lempa ten stabili

Patvirtinta kode, tai **didžiausios galios laikymas**, ne filtravimas laike:

- Mažos lempos (veikimo spindulys iki 10 m) galia pakyla iškart, o nukritusi dar **1,3 s laikoma didžiausia**. Tik tada ji gęsta: per maždaug 1,2 s, jei lempa priešais žaidėją, ir per maždaug 15 s, jei už nugaros.
- Papildomos lempos prie naujos galios artėja tolygiai, per maždaug 0,14 s.

Todėl lempa, mirksinti greičiau nei kas 1,3 s, atspindžiuose šviečia pastoviai ir didžiausia galia. Kaina: išjungta lempa dar šviečia 1,3 s ir ilgiau, o vidutinė atspindžio šviesa per stipri. Mūsų užduotis reikalauja, kad išjungus lempą šviesa neužsilaikytų, tad šis būdas netinka.

## Palyginimas

| | Mindaugas 2.8.0 | Phoenix GI 0.1.2 |
| --- | --- | --- |
| Skaičiavimas | procesorius ir papildomos žaidimo lempos | vaizdo plokštės šešėliuokliai per 128³ blokų langą. **Ne RTX aparatinis spindulių sekimas** |
| Tikslumas | 24 vietos po 3 m | kiekvienas 1 m bloko paviršius |
| Atspindžiai | vienas | daug, kaupiasi per kadrus |
| Bloko spalva | nenaudojama | iš bloko tekstūros |
| Mašinos ir modeliai | **stabdo ir atspindi šviesą**, nes naudojami jų fiziniai modeliai | nematomi, GI mato tik blokus |
| Aprėptis | lempos iki 38 m | iki 44 m, silpsta nuo 32 m |
| Žaidimo lempos | keičiamos: ARTHER, deglai | nekeičiamos |
| Ryškumas | iki 800 %, su ribomis ir suspaudimu | 1,0x fizikinis |
| Kaina | jo paties žurnale (3.1.2) didžiausias procesoriaus kadras 2,7–3,5 ms, pasaulio pradžioje 21,6 ms. Papildomų lempų ir šešėlių kaina neišmatuota | vaizdo plokštė, žr. `RENDERING_DIAGNOSTIC.md` |

## Ką verta įgyvendinti savarankiškai

| Principas | Kam | Sprendimas |
| --- | --- | --- |
| Mirksėjimas atskiriamas nuo išjungimo | F etapas | Jau yra d3: rodomas **vidurkis**, o ne didžiausia galia, ir tikras išjungimas matomas iškart |
| Modeliai kaip kliūtys | E etapas, bazės | Tirti vėliau. Tai didelis pakeitimas, reikės atskiro siūlymo |
| Nejudančios lempos perskaičiuojamos rečiau | našumas | Tirti, jei matavimas parodys, kad tiesioginės šviesos žingsnis brangus |
| Skaidrus kelias tarp dviejų būsenų | aprėpties riba | Tinka: mūsų riba jau tolygi, tą patį taikyti naujoms riboms |

## Ko neperimti

- Papildomų žaidimo lempų: jos ryškina visus paviršius, užima lempų ir šešėlių biudžetą ir kertasi su Control Center valdomomis lempomis.
- Didžiausios galios laikymo ir dirbtinai ilgesnio mašinų lempų spindulio.
- Dangaus šviesos, rūko, ARTHER ar deglų keitimo: tai ne šio modo savybės.

**Abu GI modai vienu metu neturi veikti.** Jų šviesa susideda, o Phoenix GI dar atspindėtų ir Mindaugo papildomas lempas.
