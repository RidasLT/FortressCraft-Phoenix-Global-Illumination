# Šviesos kokybė: silpimas šachtoje, tamsūs blokų šonai, atspindžiai, akinimas

2026-12-24. Šachta – žaidimo nuotraukos (0.1.2, GI 1,0x). Žalias fakelas – mūsų šešėliuokliai testinėje scenoje, ne žaidime.

## Šachtos sienos atrodo vienodai apšviestos

Tos pačios vietos nuotraukos su GI ir be jo, matuotas šviesos silpimas palei sieną:

| Siena | Be GI | Su GI |
| --- | --- | --- |
| Vienodai atrodanti | 0,32 EV | 0,30 EV |
| Su ryškia dėme | 3,17 EV | 3,16 EV |

**Vienodumą sukuria pačio žaidimo tiesioginė šviesa, ne GI.** GI skirtumas yra iki 0,02 EV, akiai nematomas. Todėl GI „Light Falloff“ valdiklis čia nieko nepakeistų, ir jis nepridėtas. Žaidimo lempų silpimas priklauso Control Center.

GI atspindžiai silpsta natūraliai nuo 0.3.13, žr. [GI_0_3_13_NATURAL_FALLOFF.md](GI_0_3_13_NATURAL_FALLOFF.md).

## Fakelas ant laiptuotų blokų: viršūs ryškūs, šonai juodi

Fakelas 15 cm virš bloko, urvas 24 × 12 × 24 m. Procentai nuo ryškiausio viršaus. Trys skaičiai – uoliena, atspindinti 10, 20 ir 40 % šviesos.

| Paviršius | Tiesioginė šviesa | Atspindėta šviesa |
| --- | --- | --- |
| Kito laiptelio šonas, atsuktas į fakelą | 37 % | 2,1 / 4,3 / 8,7 % |
| Viršus vienu laipteliu žemiau | 0 % | 0,01 / 0,02 / 0,05 % |
| To paties bloko šonas, nusuktas nuo fakelo | 0 % | 0,00 / 0,00 / 0,02 % |

- Nusuktas šonas fakelo nemato, o priešais jį yra tamsus urvas, iš kurio beveik nėra kam atspindėti. **Juoda čia yra fiziškai teisinga.**
- Žalia, raudona ir mėlyna šviesa duoda vienodus rezultatus. Spalvos klaidos nėra.
- GI Intensity 0,3x atspindžius dar sumažina iki trečdalio. Su 1,0x jie būtų tokie, kaip lentelėje.

Pašviesinti šonus galėtų tik dirbtinė aplinkos šviesa, o jos užduotis neleidžia.

## Per ryškus augalas

Žaidime (0.1.3-d1), toje pačioje vietoje, plotas aplink augalą, 1 = visiškai balta:

| | Vidutinis šviesumas |
| --- | --- |
| Savininko nustatymai | 0,78 |
| Be GI | 0,78 |
| Be Eye Adaptation ir Natural Vision | 0,75 |
| Viskas išjungta | 0,75 |

**Augalą išdegina pats žaidimas:** ekspozicija pritaikyta tamsiam urvui. Kadre, kurio ekspozicija buvo maždaug 5 EV tamsesnė, augalo raštas matomas, taigi vaizde jis nedingęs.

GI čia nieko neprideda, todėl „Adaptive Light Glare“ į GI nepridėtas. Akinimą mažintų atskiras vaizdo apdorojimo žingsnis arba žaidimo švytėjimo (bloom) keitimas. Švytėjimas priklauso Control Center. Abiem reikia savininko sprendimo.

## Keli atspindžiai

Jie jau veikia: kiekviename kadre spinduliai paima ir ankstesnių kadrų atspindėtą šviesą, tad atspindžių skaičius neribojamas. Uždaros patalpos testas atitinka teorinę sumą (`tests/shaders`, 153 iš 153). Atskiras „Multi-Bounce“ valdiklis tik iškreiptų teisingą rezultatą, todėl nepridėtas.
