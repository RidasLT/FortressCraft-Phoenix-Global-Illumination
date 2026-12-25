# GI Light Falloff: atspindėtos šviesos silpimas pagal atstumą

2026-12-25. Viskas šiame puslapyje išmatuota **be žaidimo**: mūsų šešėliuokliai testinėse scenose su žaidimo fakelu (1,15 / 5,64 / 3,11 cd, siekia 16 m). Skaičiai – `logs/2026-12-24-v0.1.4/stage-b/`. Scena kartojama testuose: `tests/shaders`, 21 scena.

## Išvada

Valdiklis pagrįstas ir pridėtas: **GI Light Falloff**, 0–100 %, numatyta 0 % (kaip 0.1.3). Šešėliuoklių rinkinys nepakeistas.

- Žaidimo tiesioginė šviesa silpsta greitai ir baigiasi ties 16 m. Atspindėta šviesa silpsta lėčiau, todėl toli nuo lempos vaizdą sudaro beveik vien ji: 8 × 16 × 8 m patalpoje prie lempos 12 % (tamsi uoliena) arba 34 % (šviesi), po lubomis 82 % arba 96 %. Dėl to tolimos sienos atrodo per vienodai apšviestos.
- 0.1.3 tyrimo išvada lieka: **šachtoje, kurią matavome žaidime, sienas vienodai apšvietė pats žaidimas.** Ten šis valdiklis beveik nieko nepakeis. Jis veikia tik GI dalį.

## Dėsnis

Atspindėta šviesa pirmus 3 m nuo ją atspindėjusio paviršiaus lieka visa, toliau silpsta kaip exp(−(d − 3) / L).

| Nustatymas | L | Per pusę kas |
| --- | --- | --- |
| 0 % | nesilpsta, 0.1.3 rezultatas | – |
| 25 % | 24 m | 16,6 m |
| 50 % | 12 m | 8,3 m |
| 100 % | 6 m | 4,2 m |

Silpimas taikomas kiekvienam šviesos keliui nuo paviršiaus iki paviršiaus. Todėl jis galioja ir už kampo, ir po kelių atspindžių, priklauso nuo šviesos šaltinio ir nepriklauso nuo kameros atstumo.

## Kodėl būtent taip

| Variantas | Rezultatas |
| --- | --- |
| Trumpesnis lempų siekis, skaičiuojamas tik GI | Pritemdo viską beveik vienodai: tarp artimo ir tolimo galo skirtumas iki 0,26 EV. Tai tas pats kaip mažesnis GI Intensity. Atmesta |
| Trumpesnis Trace Distance | Staigi riba, ne silpimas. 40 × 12 × 40 m salėje su 8 m riba atspindžių nelieka visai. Atmesta |
| Silpimas nuo pat paviršiaus, be 3 m | Pritemdo ir prie lempos (šviesios patalpos pirmuose 4 m lieka 47 %). Atmesta |
| Silpimas nuo kameros, gylio gradientas, ekspozicija | Uždrausta užduotyje ir fiziškai neteisinga |
| **Silpimas pagal šviesos kelią, pirmi 3 m be pokyčio** | **Įgyvendinta** |

## Kaip tai veikia be naujo šešėliuoklio

Esamas `PhxGiGather` skaičiuoja atspindį tik iki nurodyto spindulio ilgio. Kiekviename kadre jis paleidžiamas keturis kartus su skirtingais ilgiais, o rezultatai sudedami po ketvirtį. Suma laipteliais atkartoja dėsnį. GI Quality spinduliai padalijami 1/8, 1/8, 1/4 ir 1/2, todėl bendras jų skaičius nepasikeičia.

Bandyti 2, 3 ir 4 laipteliai: su dviem ir trimis didelėje salėje matomi šuoliai, keturi dėsnį seka. Laipteliai, siekiantys Trace Distance, sujungiami, tad 0 % yra tiksliai vienas 0.1.3 paleidimas.

## Rezultatai

Kiek GI lieka, palyginti su 0 %, kas 4 m nuo lempos. Skliausteliuose – viso matomo vaizdo pokytis (EV).

| Vieta | 0–4 m | 4–8 m | 8–12 m | 12–16 m | 16–20 m |
| --- | --- | --- | --- | --- | --- |
| Patalpa, tamsi uoliena, 50 % | 85 % (−0,03) | 67 % (−0,14) | 54 % (−0,32) | 37 % (−1,04) | |
| Patalpa, tamsi uoliena, 100 % | 75 % (−0,05) | 48 % (−0,23) | 32 % (−0,51) | 16 % (−1,70) | |
| Tunelis 4 × 4 m, šviesus, 50 % | 96 % (−0,02) | 79 % (−0,25) | 62 % (−0,56) | 49 % (−0,96) | 30 % (−1,75) |
| Tunelis 4 × 4 m, šviesus, 100 % | 88 % (−0,07) | 62 % (−0,49) | 40 % (−1,02) | 26 % (−1,74) | 8 % (−3,59) |

- **Tikslumas:** palyginta su atskirai procesoriuje suskaičiuotu tiksliu dėsniu. Didžiausias skirtumas patalpoje apie 2, tunelyje 6,4, salėje 6,5 procentinio punkto.
- **Prie lempos** vaizdas pritemsta ne daugiau kaip 0,18 EV.
- **Šuolių nėra:** nė viename atstume didesnis nustatymas šviesos neprideda.
- **Spinduliai:** su 8–64 spinduliais šviesos kiekis toks pat (skirtumas iki 1,4 %).

## Kaina

Tamsus tankus urvas, 298 575 paviršiai, 64 lempos, 128 spinduliai, RTX 4090. Tai blogiausias atvejis, ne žaidimas.

| Trace Distance | 0 % | 25 % | 50 % | 100 % |
| --- | --- | --- | --- | --- |
| 32 m | 16,4 ms | 14,9 ms | 15,7 ms | 10,8 ms |
| 8 m | 9,1 ms | 9,0 ms | 8,8 ms | 8,7 ms |

Mažose scenose papildomi paleidimai kainuoja 0,3–0,5 ms. Procesoriui ir atminčiai papildomo darbo beveik nėra.

## Ribos

- Didesnėse nei maždaug 15 m salėse laipteliai dėsnį atkartoja apytiksliai.
- Labai silpna spalvota šviesa (mažiau nei tūkstantoji ryškiausio paviršiaus dalis) gali pakeisti atspalvį. Labiau tai liečia sodrių spalvų lempas ir labai daug kadrų per sekundę (apie 200 ir daugiau). Matomose vietose nuokrypis iki 5 %.
- Beveik juodose tolimose vietose santykinis mirgėjimas didesnis: patalpoje 0,6–1,8 %, tunelio gale iki 10,5 %.
- Su trumpu Trace Distance (pvz., 4 m) poveikio beveik nesimato, nes spinduliai ir taip toliau nesiekia.

## Galimas patikslinimas, neįgyvendinta

Tikslų dėsnį be laiptelių ir be papildomo spalvų nuokrypio duotų viena eilutė šešėliuoklyje. Tam reikia perkurti Unity rinkinį, todėl reikia savininko leidimo.
