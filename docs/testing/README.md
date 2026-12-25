# Testavimas ir rezultatai

**Projekto autorius: Ridas**

| Žyma | Reikšmė |
| --- | --- |
| PASS OFFLINE | Praėjo automatiniai testai, žaidimas nepaleistas |
| PASS LIVE | Patikrinta žaidime |
| PARTIAL | Patikrinta dalis |
| FAIL | Tikslas nepasiektas |
| NOT TESTED | Netikrinta |

## Kompiuteris ir sąlygos

RTX 4090 24 GB, Intel Core i9-10900K, 64 GB DDR4, ASUS ROG Swift PG42UQ OLED, 3840 × 2160, Windows 11 Pro, DirectX 12, FortressCraft Phoenix 1.00d, Unity 6000.2.7f2.

Bendros sąlygos: numatytieji žaidimo grafikos nustatymai, rūkas išjungtas, 4K. Modo nustatymai kiekviename teste kitokie ir nurodyti prie rezultato.

**Išimtis:** dalis ankstesnių bandymų vyko su kitais žaidimo nustatymais. Sujungtas modas 0.3.17 buvo tikrintas su Terrain Texture Detail High ir 64 bitų HDR, todėl dvi klaidos su numatytaisiais nustatymais rastos tik 0.1.0 ir 0.1.1 versijose. HDR formatas: nuo 0.1.2-d1 iki 0.1.3-d2 – 32 bitų, nuo 0.1.4-d1 – 64 bitų.

## Patikros be žaidimo, 0.1.5

| Rinkinys | Development | Public | Klaidų |
| --- | ---: | ---: | ---: |
| GI modulis ir meniu | 48964 | 48943 | 0 |
| Pasaulio skaitymas | 413 | 413 | 0 |
| Share Settings, įkroviklis, Public DLL | 169 | 128 | 0 |
| Tekstų pločiai | 366 | 278 | 0 |
| Eye Adaptation, Natural Vision, Glare, Live Tuning | 547 | nevykdoma: tas pats kodas | 0 |
| Live Tuning kompiuterio įrankis | 33 | nėra šioje versijoje | 0 |
| GPU: branduoliai / etalonas / scenos / diagnostika | 28 / 153 / 290 / 23 | tas pats šešėliuoklių rinkinys | 0 |

Santraukos: [Development](../../releases/stable/v0.1.5/extra/tests-SUMMARY.txt), [Public](../../releases/stable/v0.1.5-public/extra/tests-SUMMARY.txt), [GPU](../../releases/stable/v0.1.5/extra/gi-SUMMARY.txt).

## Žaidime

| Kas | Būsena |
| --- | --- |
| Stabilus 0.1.5 paketas | PASS LIVE |
| Public Edition paketas | PASS LIVE: meniu, funkcijos, Mod Enabled. Pakeista reikšmė ir įklijuotas kodas – tik PASS OFFLINE |
| Adaptive Light Glare, violetiniai augalai ir grybai | PASS LIVE |
| Kitų spalvų augalai, šaltojo urvo augalai, augalas šviesioje vietoje | PASS OFFLINE |
| Nustatymai po žaidimo paleidimo iš naujo | PASS LIVE |
| Seni Share Settings kodai | PASS OFFLINE |
| 64 bitų HDR | PASS LIVE |
| 32 bitų HDR | PARTIAL: GI, Eye Adaptation ir Natural Vision PASS LIVE, GI Light Falloff ir Adaptive Light Glare tik PASS OFFLINE |
| Stabilūs 60 kadrų/s 4K | **FAIL** |
| Kitos vaizdo plokštės, kelių žaidėjų pasauliai, prenumerata iš Workshop | NOT TESTED |

## Našumas

Lyginti galima tik eilutės viduje. Skirtingose lentelėse skiriasi vieta, kadrų riba ir versija.

**0.1.5-d3**, 4K, 128 spinduliai, 75 %, Stability 100 %, Falloff 0 %, Trace Distance 32, kamera užrakinta:

| | GI ON | GI ON ir Adaptive Light Glare | GI OFF |
| --- | ---: | ---: | ---: |
| Stovint, kadrai/s | 82 | 84 | 106 |
| GPU kadras | 9,7 ms | 9,3 ms | 4,7 ms |
| Pagrindinė gija | 11,8 ms | – | 9,0 ms |
| Einant 281 m, kadrai/s | 77 | 78 | nematuota |

5 % kadrų ilgesni nei 24–26 ms, todėl stabilių 60 kadrų/s nėra.

**0.1.4-d2**, lėčiausia tuo metu pasirinkta vieta, tie patys GI nustatymai:

| | Falloff 0 % | 50 % | 100 % | GI OFF |
| --- | ---: | ---: | ---: | ---: |
| Stovint, kadrai/s | 50 | 49 | 48 | 58 |
| GPU kadras | 13,7 ms | 12,7 ms | 11,8 ms | 7,1 ms |
| Einant, kadrai/s | 39 | 39 | nematuota | 46 |

**0.1.3-d2**, šachta, 4K, 75 %:

| | 128 spinduliai | 64 spinduliai | GI OFF |
| --- | ---: | ---: | ---: |
| Kadrai/s | 57,4 | 57,9 | 59,5 |
| GPU kadras | 11,0 ms | 9,1 ms | 5,5 ms |

**Spindulių kaina testinėje scenoje**, sunkiausias atvejis su 64 lempomis, ne žaidime:

| Spinduliai | 64 | 128 | 192 | 256 | 512 | 1024 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| GPU laikas, ms | 8,2 | 16,3 | 27,8 | 32,6 | 65,3 | 171,3 |
| Triukšmas, Stability 100 % | 11,2 % | 7,7 % | 6,4 % | 5,7 % | 3,9 % | 3,3 % |

Meniu leidžia iki 128. Daugiau: [spindulių tyrimas](../research/GI_0_1_3_RAYS.md).

| Rodiklis | Reikšmė |
| --- | --- |
| GI atmintis, 4K | 179 / 204 / 238 MiB, kai GI raiška 50 / 75 / 100 %. Riba 256 MiB |
| Visa vaizdo atmintis, GPU ir CPU apkrova procentais | nematuota |
| Kas riboja kadrus | Išmatuotose vietose – procesoriaus pagrindinė gija |

## Neapdoroti duomenys

Žaidimo sesijų įrašai, 4K nuotraukos ir testų žurnalai (apie 400 MB) lieka autoriaus kompiuteryje, aplanke `logs/`. Čia jie nekeliami dėl dydžio ir privatumo. Kaip pakartoti testus: [DEVELOPMENT](../DEVELOPMENT.md).
