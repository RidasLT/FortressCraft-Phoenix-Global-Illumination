# 64–1024 spinduliai: kaina ir nauda

2026-12-24, RTX 4090. Mūsų šešėliuokliai testinėje scenoje, ne žaidime.

**Išvada: daugiau nei 128 spindulių į meniu nededame.** Dvigubai daugiau spindulių kainuoja dvigubai, o triukšmą sumažina maždaug ketvirtadaliu. GI Stability padaro daugiau, o papildomų spindulių jai nereikia.

## Matavimas

Tankus urvas: 64 lempos, saulė, apie 299 tūkst. blokų paviršių. Tai sunkiausias atvejis, žaidime paviršių paprastai mažiau. Triukšmas – kiek dviejų skirtingų kadrų GI šviesa skiriasi toje pačioje vietoje. Laikas – tik spindulių žingsnis, 60 kadrų/s visam kadrui palieka 16,7 ms.

| Spinduliai | GPU laikas | Triukšmas, Stability 50 % | Triukšmas, Stability 100 % | Bendra šviesa, palyginti su etalonu |
| --- | --- | --- | --- | --- |
| 64 | 8,2 ms | 18,7 % | 11,2 % | 0,999 |
| **128 (didžiausia meniu reikšmė)** | 16,3 ms | 12,5 % | **7,7 %** | 1,000 |
| 192 | 27,8 ms | 10,3 % | 6,4 % | 1,000 |
| 256 | 32,6 ms | 8,8 % | 5,7 % | 1,000 |
| 512 | 65,3 ms | 6,3 % | 3,9 % | 1,000 |
| 1024 | 171,3 ms | 5,0 % | 3,3 % | 1,001 |

- **Spinduliai ar kaupimas laike:** 128 spinduliai su Stability 100 % (7,7 %) yra švaresni nei 256 su Stability 50 % (8,8 %) ir kainuoja perpus mažiau.
- **Šviesos kiekis nesikeičia.** Daugiau spindulių vaizdo nepašviesina ir 1 m dėmių prie lempų nepanaikina, tik sumažina triukšmą.
- Etalonas yra 12 kadrų su 128 spinduliais vidurkis.

## Raiška

Spindulių žingsnis nuo GI raiškos nepriklauso, todėl kainos sudedamos. Raiška prideda:

| GI raiška, 4K | GPU laikas | Visa GI atmintis |
| --- | --- | --- |
| 50 % | 0,20 ms | 179 MiB |
| 75 % | 0,43 ms | 204 MiB |
| 100 % | 0,76 ms | 238 MiB |

Todėl, pavyzdžiui, 256 spinduliai šioje scenoje trunka 32,8 / 33,0 / 33,3 ms. Tai suma, ne atskiras kiekvieno derinio matavimas. Visų trijų raiškų vidutinis skirtumas nuo tikslaus skaičiavimo yra iki 0,1 %.

## Rekomendacija RTX 4090, 4K

- **128 spinduliai, 75 %, Stability 100 %**, kol pakanka GPU laiko.
- **64 spinduliai**, jei GPU laiko trūksta: spindulių žingsnis perpus pigesnis, triukšmas 11,2 % vietoj 7,7 %.

## Kaip tai išmatuota ir kas nepatikrinta

Dabartinis šešėliuoklių rinkinys leidžia iki 128 spindulių per vieną žingsnį. Didesni skaičiai gauti keliais žingsniais per kadrą, jų svorius padalijus taip, kad kaupimas laike liktų toks pats. Tą patį būtų galima daryti žaidime be naujo Unity rinkinio.

- Daugiau nei 128 spindulių žaidime neišbandyta.
- Su 1024 spinduliais labai silpna spalvota šviesa gali pakisti dėl spalvos saugojimo tikslumo. Čia tikrintas tik ryškumas, ne spalva.

Žurnalas: `logs/2026-12-24-v0.1.3/rays/passes.txt`. Pakartoti: `GiReference.dll --passes`.
