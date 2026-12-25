# Adaptive Light Glare: švytintys augalai iš arti

2026-12-25. Žaidimo medžiagų reikšmės perskaitytos vietoje, vaizdas atkurtas mūsų simuliatoriumi (HDRP ekspozicija, žaidimo Brightness ir Gamma, ACES, žaidimo ribos −5…0 EV), tada patikrinta žaidime. Žaidimo rezultatai – skyriuje „Žaidime“. Žaidimo failai į projektą nekopijuoti.

## Išvada

Baltą dėmę vietoje augalo sukuria **paties augalo medžiagos švytėjimas**, ne šalia esanti lempa. Pakanka sumažinti tik jį, kai žaidėjas yra arti. Spalva, dėmės ir gyslos sugrįžta, o kambario apšvietimas nesikeičia. Nauja šešėliuoklė nereikalinga.

## Priežastis

| Augalas | Kas švyti | Reikšmė |
| --- | --- | --- |
| Oranžinis, mėlynas, violetinis švytintis augalas | `_GlowAmount` | 55 |
| Žalias švytintis augalas | `_GlowAmount` | 15 |
| Švytintis grybas (Glow Shroom) | `_EmissiveColor` | 512 |
| Šaltojo urvo augalai | `_EmissiveColor` | 0 arba 1 |
| Toksiški augalai | nešvyti | – |

Tamsoje žaidimo ekspozicija atsidaro iki −5 EV, tai yra 26,7 karto. Tada ekrane burbulas yra apie 90 kartų, o grybas apie 560 kartų ryškesnis už baltą spalvą, todėl vietoje jų matyti balta dėmė su švytėjimo aureole.

Šaltojo urvo augalai su reikšme 1 tamsoje pasiekia daugiausia 3,8 baltos ir neišdega (0 % taškų, skaičiuota iš jų švytėjimo tekstūrų). Todėl jų mažinti nereikia: su numatytaisiais Brightness ir Gamma funkcija juos pradėtų liesti tik ekspozicijai viršijus 67 kartus, o pats žaidimas daugiau nei 26,7 neatveria.

## Dėsnis

Mažinama tik tai, kas akina: dalis virš **Keep**. Skaičiuojama fotografiniais laipteliais (EV):

`mažinimas = Glare Reduction × artumas × log2(švytėjimas × ekspozicija / Keep)`

- **Artumas** yra 0 nuo Activation Distance ir toliau, 1 nuo penktadalio šio atstumo. Tarp jų – lygus perėjimas be ribos.
- **100 %** ryškiausią augalo vietą nuleidžia iki Keep: augalas vis dar šviečia.
- **0 %** palieka originalą, bloko nėra.
- Tamsesnėje vietoje mažinama daugiau, šviesesnėje – mažiau, nes tiek ir akina.
- Laiko pastovioji 0,2 s. Lygis kinta 1 % žingsniais, todėl drebantis ekspozicijos rodmuo nieko nekeičia.

**Keep** nustatytas pagal tai, kas matyti ekrane, baltos spalvos dalimis:

| Kas švyti | Keep | Kodėl |
| --- | --- | --- |
| Burbulas (`_GlowAmount`) | 0,5 baltos | Šviečia visas paviršius, be to, jį apšviečia jo paties lempa |
| Grybas (`_EmissiveColor`) | 8 baltos | Šviečia tik mažos dėmės tamsiame kūne. Jos turi būti ryškesnės už sieną, kurią apšviečia paties grybo lempa, kitaip atrodo išjungtos. Ryškumą žaidime pasirinko projekto savininkas |

Skiriama pagal medžiagos savybę, ne pagal spalvą ar augalo vardą.

**Tarp ekspozicijos ir ekrano stovi žaidimo pauzės meniu nustatymai Brightness ir Gamma.** Žaidimas juos įrašo į HDRP `LiftGammaGain`:

`rodoma = (ryškumas × gain) ^ power`, čia `gain = Brightness + 0,05`, `power = 1 / (Gamma − 0,25)`

Numatytieji 0,15 ir 1,5 duoda gain 0,2 ir power 0,8, todėl balta ekrane yra 5 kartus aukščiau, nei rodo vien ekspozicija. Modas abu tik skaito, 4 kartus per sekundę, todėl 100 % atrodo vienodai prie bet kurių šių nustatymų.

### Pataisa po d3

0.1.5-d3 Keep buvo „2 baltos po ekspozicijos“ visiems augalams, nes simuliatorius Brightness ir Gamma neįskaitė. Ekrane tai buvo tik 0,48 baltos. Burbului to pakako – tai geriausiu išrinktas vaizdas, – o grybo dėmės tapo matinės, tris kartus įvertinta „Per tamsus“. Priežastis patvirtinta skaičiais: grybo dėmei su šiais nustatymais apskaičiuota R 0,57 ir G 0,17, nuotraukoje išmatuota R 0,60 ir G 0,18.

0.1.5-d4 burbulas atrodo kaip d3 (skirtumas 0,07 EV), o grybo Keep tapo 2 baltos ekrane, 2,6 EV ryškiau.

### Pataisa po d4

Dėsnis žaidime galiojo 0,03 EV tikslumu, bet 2 baltos grybui dar buvo per mažai: dėmės susilygino su apšviesta siena, o kepurėlė liko tamsi. Lygindamas 100, 88 ir 75 % be užrašytų reikšmių, savininkas išrinko **75 %**, vėliau tą patį vaizdą patvirtino ir šalia dar šviesesnių variantų.

| Keep | Kepurėlės ryškumas (0–255) | Kontrastas | Išdegę taškai |
| --- | --- | --- | --- |
| 2 (d4) | 82 | 64 | 0 % |
| 4 | 107 | 74 | 0 % |
| **8 (0.1.5)** | 133 | 83 | 11,9 %, tik pačios dėmės |
| 12 | 147 | 86 | 12,8 % |
| 16 | 156 | 88 | 14,4 % |
| 24 | 167 | 89 | 26,1 %, dega ir kepurėlė |

Skaičiuota iš žaidimo nuotraukų: iš 75, 88 ir 100 % vaizdų atkurtas dėmių švytėjimas ir parodytas su kitu Keep. Keep 8 ties 100 % atitinka išrinktą vaizdą: iš tos pačios vietos 7,12 ir 7,09 EV. Slankikliu grybą galima dar pašviesinti, burbulai nepasikeitė.

## Rezultatai be žaidimo

Burbulas simuliatoriuje su numatytaisiais Brightness ir Gamma: kiek jo taškų išdegę (bent viena spalva pasiekusi ribą). Skliausteliuose – kiek dėl to atsidaro žaidimo automatinė ekspozicija.

| Vieta | Atstumas | Originalas | 70 % | 100 % |
| --- | --- | --- | --- | --- |
| Siauras tunelis | 1,5 m | 43 % | 23 % (0 EV) | 6 % (0 EV) |
| Siauras tunelis | 4 m | 35 % | 8 % (0 EV) | 8 % (0 EV) |
| Platus urvas | 1,5 m | 50 % | 15 % (0,64 EV) | 16 % (0,84 EV) |
| Platus urvas | 2,5 m | 54 % | 25 % (0,24 EV) | 25 % (0,31 EV) |
| Platus urvas | 4 m | 64 % | 47 % (0,10 EV) | 28 % (0,13 EV) |
| Labai tamsus urvas | 1,5 m | 72 % | 50 % (1,10 EV) | 29 % (1,45 EV) |
| Labai tamsus urvas | 2,5 m | 83 % | 58 % (0,41 EV) | 40 % (0,53 EV) |
| Labai tamsus urvas | 4 m | 91 % | 63 % (0 EV) | 41 % (0 EV) |

Kas lieka išdegę ties 100 %, apšviečia paties augalo lempa. Išdegusių kambario taškų dalis nepakito (0–1 %).

## Atmesti variantai

| Variantas | Kodėl ne |
| --- | --- |
| Mažinti augalo lempą | Baltą dėmę sukuria ne ji. Pritemtų aplinka ir GI |
| Bloom, ekspozicija, viso vaizdo tamsinimas | Uždrausta užduotyje; pakeistų ir saulę, lempas, mašinas |
| Mažinimas be ekspozicijos rodmens | Tamsiausiame urve ir ties 100 % liktų išdegę 60–70 % taškų |
| Pastovus Keep be Brightness ir Gamma | Pakėlus Brightness, augalas vėl išdegtų |
| Bendros medžiagos keitimas | Pasikeistų visi tos rūšies augalai iš karto, ir tolimi |
| Atskira šešėliuoklė | Reikėtų naujo Unity rinkinio. Nebūtina |

## Kaip tai veikia

`PlantFinder` kas 0,25 s peržiūri pakrautus pasaulio segmentus aplink žaidėją (daugiausia 64) ir paima augalų modelius. Viso žaidimo objektų paieškos nėra. `PlantGlare` uždeda **savybių bloką** (`MaterialPropertyBlock`) tik tam augalo piešiniui, kuris švyti. `GlareModel` yra dėsnis be Unity.

- Keičiama tik `_GlowAmount` arba `_EmissiveColor`. Bendra medžiaga, lempa, Bloom ir ekspozicija nerašomos. Iš HDRP skaitoma ekspozicija ir `LiftGammaGain`.
- Blokas nuimamas nutolus, išjungus funkciją ar modą, per Restore Game Defaults, išėjus iš pasaulio ir įvykus klaidai.
- Jei blokas jau yra arba jį pakeičia kas nors kitas, jis nebeliečiamas. Kitų pridėtos reikšmės lieka.
- Augalas su bloku piešiamas įprastu būdu, ne per „GPU Resident Drawer“. HDRP šaltinyje matyti, kad perėjimas įvyksta tame pačiame kadre. Pats žaidimas tokiais blokais keičia savo švytinčius objektus (glowstick, fakelus, baterijas), taip pat kai šis režimas įjungtas.
- Eye Adaptation ir Natural Vision skaičiavimai nepakeisti. Funkcija veikia ir jiems esant išjungtiems.

## Activation Distance ribos

Meniu siūlo **3–20 m**, numatyta 10 m. Arčiau nei 3 m visas pokytis įvyktų per maždaug pusę sekundės einant, todėl atrodytų kaip staigus. Toliau nei 20 m augalas ekrane mažas, o segmentų peržiūra brangtų.

## Kaina be žaidimo

2000 kadrų einant tarp augalų – 0 baitų atminties šiukšlių. Stovint vietoje blokai neperrašomi.

## Ribos

- Augalai augintuvuose (Grower) piešiami ne kaip objektai, todėl funkcija jų neliečia.
- Augalo lempa nekeičiama. Šaknys ir siena prie pat jos gali likti išdegintos. Kai Eye Adaptation atveria ekspoziciją dvigubai (26,7 → 52), tos lempos apšviestas burbulas ir ties 100 % atrodo per ryškus. Padeda mažesnė Maximum Dark Boost reikšmė.
- Žaidimo ekspozicija į pritemdytą augalą atsako pati, todėl labai tamsioje vietoje aplinka gali pašviesėti maždaug iki 1,5 EV.

## Žaidime

**0.1.5-d3**, 2026-12-25, 3840×2160, 64 bitų HDR, kamera užrakinta. Vaizdai ir žurnalas: `logs/2026-12-25-v0.1.5/live-d3/`.

| Kas | Rezultatas |
| --- | --- |
| OFF ir 0 % | nieko nekeičia |
| 25, 50, 75, 100 % prie violetinio burbulo, 3,1 m | 2,27, 4,53, 6,80, 9,06 EV |
| Activation Distance 3, 5, 10, 20 m iš tos pačios vietos | sutampa su dėsniu, didžiausias skirtumas 0,09 EV |
| Ekspozicija | −5 EV prieš, po ir praėjus 30 s: pagerėjimas ne iš ekspozicijos |
| Su GI, Eye Adaptation, Natural Vision įvairiais deriniais | veikia |
| Lempos, mašinos, glowstick | nuotraukose nepakito |
| Einant 1–5 m nuo augalo | kinta tolygiai |
| Kaina | 16 µs per kadrą stovint, 20 µs einant, išjungus 2 µs |

| Nuotrauka OFF → 100 % | Violetinis burbulas | Grybas (d3) |
| --- | --- | --- |
| Augalo ryškumas | 0,337 → 0,254 | 0,354 → 0,209 |
| Spalvos sodrumas | 0,613 → 0,693 | 0,730 → 0,819 |
| Rašto kontrastas | 5,84 → 6,29 | 5,80 → 7,12 |
| Aplinkos ryškumas | 0,0844 → 0,0831 | – |

Įvertinimai žaidime: geriausia 100 % ir 10 m; pokytis tolygus; burbulas ties 100 % gerai; grybas per tamsus (pataisyta d4); burbulas su Eye Adaptation ir Natural Vision per ryškus (žr. „Ribos“).

**0.1.5-d4**, 2026-12-25, ta pati aplinka. Vaizdai ir žurnalas: `logs/2026-12-25-v0.1.5/live-d4/`.

| Kas | Rezultatas |
| --- | --- |
| Grybas, 3,3 m: 75, 88, 100 % | 7,11, 8,34, 9,48 EV, pagal dėsnį 7,09, 8,31, 9,45 |
| Violetinis burbulas, 1,7 m, 100 % | 9,44 EV, pagal dėsnį 9,45; vėl išjungus – originalas |
| Brightness ir Gamma | perskaityta gain 0,2 ir power 0,8, kaip numatyta |
| Einant nuo augalo 16 m ir atgal | kinta tolygiai; už 10 m ribos maždaug per 0,7 s grįžta tiksliai originalas (toliau visi 68 rodmenys lygūs 0) |
| Ekspozicija su Eye Adaptation | 43,3 su Maximum Dark Boost 4 EV, 26,7 su 0: mažesnė reikšmė grąžina įprastą burbulo vaizdą |

| Nuotrauka | Burbulas OFF → 100 % | Grybas OFF → 75 % (= 0.1.5 ties 100 %) |
| --- | --- | --- |
| Augalo ryškumas | 0,368 → 0,256 | 0,381 → 0,269 |
| Spalvos sodrumas | 0,591 → 0,707 | 0,718 → 0,810 |
| Rašto kontrastas | 5,41 → 6,24 | 8,04 → 10,38 |
| Aplinkos ryškumas | 0,0710 → 0,0699 | 0,0721 → 0,0690 |

Įvertinimai žaidime: burbulas gerai; pokytis tolygus; grybas ties 100 % per tamsus, geriausia 75 % (nuo 0.1.5 tai yra 100 %).

**0.1.5**, galutinis paketas, 2026-12-25, ta pati aplinka. Nuo d4 skiriasi tik grybo Keep. Vaizdai ir žurnalas: `logs/2026-12-25-v0.1.5/live-final/`.

| Kas | Rezultatas |
| --- | --- |
| Grybas, 1,9 m, 50 ir 100 %, tris kartus esant kitai ekspozicijai | sutampa su dėsniu, didžiausias skirtumas 0,01 EV |
| Grybas ties 100 % | visus tris kartus „Taip, gerai“ |
| Grybas su Eye Adaptation ir Natural Vision, ekspozicija 30 | „Taip, gerai“ |
| Violetinis burbulas, 1,9 m, 100 % | 9,44 EV, pagal dėsnį 9,45; „Taip, gerai“; išjungus – originalas |

| Nuotrauka, −5 EV | Burbulas OFF → 100 % | Grybas OFF → 50 % → 100 % |
| --- | --- | --- |
| Augalo ryškumas | 0,376 → 0,261 | 0,374 → 0,258 → 0,238 |
| Spalvos sodrumas | 0,565 → 0,686 | 0,704 → 0,793 → 0,799 |
| Rašto kontrastas | 3,44 → 4,10 | 5,09 → 6,79 → 7,29 |

Prie grybo mirksi raudona žaidimo lempa, todėl aplinkos ryškumas ten nelyginamas. Prie burbulo jis nepakito: 0,0710 → 0,0687.

Žaidime nepatikrinta: kitų spalvų burbulai, šaltojo urvo augalai, švytintis augalas šviesioje vietoje, 32 bitų HDR.
