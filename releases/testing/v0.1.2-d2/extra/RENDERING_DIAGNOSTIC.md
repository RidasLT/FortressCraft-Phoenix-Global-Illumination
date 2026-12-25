# 0.1.2 vaizdo diagnostika

Žymos: **GYVAI** (žaidimo žurnalas ar nustatymų failas), **KODAS** (perskaityta žaidimo arba modo kode), **BANDYMAS** (tikri šešėliuokliai RTX 4090, be žaidimo). 0.1.1 diagnostika: `releases/testing/v0.1.1/extra/RENDERING_DIAGNOSTIC.md`.

## Kodėl 0.1.1 nerodė GI

**GI sustodavo po 30 matomų kadrų, nes priėmė tik 64 bitų HDR vaizdo buferį, o žaidimo numatytasis yra 32 bitų.**

| Grandis | 0.1.1 sesija, 2026-12-24 16:17 | |
| --- | --- | --- |
| Modas, šešėliuokliai, HDRP praėjimas | įkelta, praėjimas vykdomas | GYVAI |
| Terrain atlasas (Medium, 2048×4096) | priimtas, 0.1.1 pataisa veikia | GYVAI |
| Vokseliai | 512 segmentų, trūksta 0 | GYVAI |
| Šviesos | 13 naudojamų iš 183 rastų, tarp jų raudona WorkLight | GYVAI |
| Kompozitas | `fault=expected mono one-slice RGBA16F array with one sample`, `draws=0` | GYVAI |

Po šios klaidos GI neveikė iki sesijos pabaigos. Tas pats įvyko ir ankstesnėje 0.1.1 sesijoje.

- `settings.ini`: `hdrcolorbits=32`, `terraintexturedetail=1`, `custom=false` (GYVAI).
- `GraphicsQualityOptions.ResolveHdrColorBits` grąžina 32, jei žaidėjas nepasirinko 64. `PersistentSettings.ApplyHdrColorFormat` tada HDRP nustato R11G11B10 (KODAS).

## Ar kas nors prarasta išskiriant projektą

Ne. Supakuotuose 0.3.17, 0.1.0 ir 0.1.1 DLL ši patikra vienoda, šešėliuoklių paketas taip pat tas pats (SHA-256 `CBA7B912…99A1`). Skyrėsi žaidimo nustatymai:

| | Bendro projekto sesijos, kuriose GI veikė | Dabar |
| --- | --- | --- |
| HDR spalva | 64 bitai (visi 18 išsaugotų 2026-12-22 `settings.ini`; GI kadrai 12-23 žurnaluose su kitu formatu nebūtų įmanomi) | 32 bitai |
| Terrain Texture Detail | High, atlasas 2044×4088 | Medium, atlasas 2048×4096 |

Atkūrus numatytuosius žaidimo nustatymus, suveikė abu apribojimai. Pirmą pašalino 0.1.1, antrą – 0.1.2. 0.3.17 su dabartiniais nustatymais sustotų taip pat (KODAS, žaidime nebandyta).

## Pataisa

- Priimami abu HDRP formatai: R11G11B10 ir RGBA16F. Matavimo tekstūra kuriama tuo pačiu formatu, nes kopija tarp skirtingų formatų neveikia.
- Nustatymą pakeitus žaidimo metu, GI persikuria. Nežinomas formatas rodomas kaip „BLOCKED“ ir bandomas iš naujo.
- Šešėliuokliai nepakeisti. Eye Adaptation ir Natural Vision nepaliesti.

BANDYMAS, 18 scena: prie 32 bitų buferio pridedama 99,4 % tos pačios GI šviesos kaip prie 64 bitų, mėlynos – 98,6 %. Skirtumas atsiranda dėl grubesnio formato apvalinimo. Visi taškai telpa į du saugojimo žingsnius.

## Savininko nuotraukos

Penkios 2026-12-24 nuotraukos padarytos 16:22–16:30, kai GI jau buvo sustojęs. Jose matoma tik žaidimo šviesa ir ekspozicija, todėl GI elgsenos šachtoje jos neparodo. Raudona šviesa sienų nenudažo dėl tos pačios priežasties.

## Gyvi matavimai su 0.1.2-d1

Sąlygos: 4K, 32 bitų HDR, Terrain Medium, Eye Adaptation ir Natural Vision išjungti, GI 1.0x, stovint prie raudonos WorkLight (GYVAI).

| Klausimas | Rezultatas |
| --- | --- |
| Ar GI veikia | taip: `colour=B10G11R11_UFloatPack32`, raudona šviesa ant sienos, lubų ir uolos, išjungus GI dingsta |
| Ar kompozitas prideda tai, ką apskaičiuoja | išmatuota / apskaičiuota 0,993 |
| Ar veikia Trace Distance | taip: apšviestų paviršių 4 langeliai 8 110, 8 – 10 970, 16 – 20 450, 32 – 31 400; ryškumas prie lempos nustoja augti nuo 16 |

GPU kadro laikas stovint, dviejų matavimo ratų vidurkis:

| GI | Kadras | Skirtumas nuo OFF |
| --- | --- | --- |
| OFF | 6,62 ms | |
| 8 spinduliai, 50 % | 8,54 ms | 1,9 ms |
| 8 spinduliai, 100 % | 8,90 ms | 2,3 ms |
| 32 spinduliai, 50 % | 9,27 ms | 2,7 ms |
| 128 spindulių, 50 % | 14,17 ms | 7,6 ms |
| 128 spindulių, 100 % | 14,91 ms | 8,3 ms |

Kadrų dažnis tuo metu buvo 48–57, tačiau langas greičiausiai buvo neaktyvus. 60 kadrų/s nepatvirtinta.

## Mirgantys blokeliai prie mirgančios lempos

**Priežastis:** po kiekvieno šviesos pokyčio GI Stability 0,6 s išjungiama aplink ją, kad pokytis matytųsi iškart. Šios lempos galia nuolat šokinėja (žurnale 303, 430, 482, 620), todėl 19 m aplink ją stabilizavimas neveikdavo niekada, ir matėsi spindulių triukšmas.

- „Indirect“ vaizde blokelių šviesumo nuokrypis tarp kadrų: 8 spinduliai 75 %, 32 – 55 %, 128 – 34 %. Su GI Stability 100 % jis nesumažėjo (90 %). Matuota iš penkių nuotraukų kiekvienam nustatymui, kartu su pačios lempos mirgėjimu, todėl skaičiai apytiksliai (GYVAI).
- Pataisa: nuolat mirganti lempa stabilizavimo nebestabdo. Vienkartinis pokytis matomas iškart, kaip anksčiau (BANDYMAS).
- Laukiama nauda su 8 spinduliais: triukšmas 7,6 % → 3,2 % su 50 % ir 1,9 % su 100 % (BANDYMAS, 14 scena, pastovi šviesa). Žaidime dar nepatikrinta.

## Lenktos dėmės ant sienų

„Indirect“ vaizde ant lygios sienos kartais matomos aštrios lenktos ribos, mažesnės nei vienas blokelis. Kiekviename kadre jos kitokios.

- GI šešėliuokliai jų nekuria: ta pati situacija be žaidimo duoda lygų vaizdą, didžiausias šuolis per 4 taškus apie 2 % (BANDYMAS, 20 scena).
- Jas sukuria vaizdo apdorojimas po GI. Labiausiai tikėtinas filtras, maišantis kelis kadrus, bet žaidimo nustatymuose pasirinktas SMAA to nedaro (KODAS). **Priežastis neįrodyta.** Ši versija į žurnalą įrašo tikrą režimą (`antialiasing`, `upscaler`, `jitter`).
