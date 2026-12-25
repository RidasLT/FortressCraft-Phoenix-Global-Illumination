# 0.1.0 palyginimas su 0.3.17

Abi pusės tikrintos be žaidimo, tuo pačiu kompiuteriu (RTX 4090). 0.3.17 žurnalai yra 2026-12-23, 0.1.0 žurnalai yra 2026-12-24.

| Rinkinys | 0.3.17 | 0.1.0 | Pastaba |
| --- | ---: | ---: | --- |
| GI šešėliuokliai | 28 | 28 | 10 iš 10 sukompiliuotų branduolių sutampa baitas į baitą |
| GI skaitinis etalonas | 153 | 153 | |
| GI scenos (17) | 130 | 130 | tos pačios patikros, tie patys rezultatai |
| GI diagnostika | 23 | 23 | |
| GI modulio meniu | 175 | 175 | |
| Pasaulio skaitymas | 73 | 73 | |
| Eye Adaptation ir Natural Vision | 248 | 263 | +15 naujų: sugadinti failai, dvi kameros, du modai, svetimi HDRP pakeitimai |
| Share Settings ir įkroviklis | 62 | 74 | dalis senų patikrų nebeaktualios, pridėtos įkroviklio, meniu ir DLL patikros |
| Live Tuning kompiuterio įrankis | 15 | 15 | |
| Meniu tekstų pločiai | 277 | 170 | mažiau kategorijų, mažiau tekstų |

Klaidų nėra nė viename rinkinyje. Reflections, Spot, Surface ir kitų pašalintų kategorijų testai neperkelti.

## Skaičiai, ne tik „praėjo“

- **GI scenos:** palyginta 3587 skaičių, 418 skiriasi. Regimos šviesos matavimai skiriasi iki maždaug 0,5 %. Didesni skirtumai yra tik triukšmo ir paklaidos rodikliuose ir beveik juodame gale toliau kaip 24 m nuo lempos (reikšmės mažesnės už 0,0001, skirtumas iki 7 %). Priežastis žinoma nuo 0.3.10: spindulių rinkimas GPU nėra bitais pakartojamas, net kai branduolys tas pats.
- **Ekspozicija su tikrais Unity branduoliais:** 5 iš 5 žurnalų identiški. Spalvų lentelės žurnaluose skiriasi tik GPU laiko eilutė.

## GPU laikas

`PhxGiTrace`, 3840 × 2160, 100 % raiška:

| Paleidimas | Mediana | Trys matavimai |
| --- | ---: | --- |
| 0.3.17, 2026-12-23 | 0,763 ms | 0,763 / 0,762 / 0,766 |
| 0.1.0, pilna regresija | 1,798 ms | 5,523 / 0,764 / 1,798 |
| 0.1.0, pakartota | 2,541 ms | 2,541 / 0,764 / 5,055 |
| 0.3.17, pakaitomis | 0,764 ms | 0,764 / 0,764 / 0,718 |
| 0.1.0, pakaitomis | 0,763 ms | 0,763 / 0,763 / 0,763 |
| 0.3.17, pakaitomis | 0,763 ms | 0,764 / 0,763 / 0,763 |

Du pirmi 0.1.0 matavimai buvo netolygūs, todėl originalios 0.3.17 programos paleistos pakaitomis su naujomis. Laikas sutapo. Toks pat šuolis pasitaikė ir originalui (2,85 ms esant 75 % raiškai). Tuo metu kitos programos buvo užėmusios apie 23,5 GB vaizdo atminties iš 24 GB. Tai tikėtina, bet neįrodyta šuolių priežastis.

GI atmintis 4K 100 %: 238,3 MiB abiejose versijose. 128 spindulių rinkimas mažame bandymo kambaryje: 1,102 ms abiejose.

## Ko tai neįrodo

Tai sintetinės scenos. Vaizdas ir sparta pačiame žaidime su šiuo paketu nepatikrinti.
