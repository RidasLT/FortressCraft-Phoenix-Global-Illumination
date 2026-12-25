# Phoenix Global Illumination 0.1.4 · ataskaita

2026-12-25. **Atspindėta šviesa dabar gali silpti tolstant nuo šaltinio, o Claude nurodymai ir jūsų atsakymai veikia pačiame žaidime. Stabilūs 60 kadrų/s 4K nepasiekti.**

## Kas įgyvendinta

| | Būsena |
| --- | --- |
| **A etapas.** Pranešimai žaidime (Live Message) ir atsakymai NUM 1–3 (Live Response) | PASS LIVE |
| Stay Still: judėjimo ir kameros užraktas, NUM 0 atrakina | PASS LIVE |
| Nuotraukos be pranešimo, meniu seanso metu, būsenos užklausa be klausinėjimo | PASS LIVE |
| **B etapas.** GI Light Falloff, 0–100 %, numatyta 0 % (kaip 0.1.3) | PASS LIVE |
| Share Settings su nauju nustatymu | PASS OFFLINE |
| Restore Game Defaults su nauju nustatymu | PASS OFFLINE |
| GI Light Falloff reikšmė išlieka uždarius ir vėl paleidus žaidimą | PASS OFFLINE, žaidime NOT TESTED |
| Būtent galutinis 0.1.4 paketas žaidime | NOT TESTED: nuo išbandytos 0.1.4-d2 skiriasi tik versijos užrašas |

Šešėliuoklių rinkinys, Eye Adaptation ir Natural Vision nepakeisti.

## GI Light Falloff

Pirmus 3 m nuo atspindėjusio paviršiaus šviesa lieka visa, toliau silpsta: su 50 % per pusę kas 8 m, su 100 % kas 4 m. Žaidimo tiesioginės šviesos ir ekspozicijos nustatymas nekeičia.

Kiek atspindėtos šviesos lieka kadro centre, palyginti su 0 %:

| Vieta | 50 % | 100 % | Jūsų pasirinkimas |
| --- | --- | --- | --- |
| Patalpa su lempa, žiūrint aukštyn | 80 % | 65 % | 100 % |
| Šachta iš apačios | 56 % | 35 % | 100 % |
| Šachta iš viršaus | 85 % | 81 % | 100 % |
| Koridorius | 92 % | 89 % | 0 % |
| Urvas su violetine ir oranžine šviesa | 63 % | 42 % | 100 % |

- Koridoriuje šviesa tolyn pritemsta tolygiai: 0,66 EV su 0 %, 0,90 EV su 50 %, 1,16 EV su 100 %.
- Einant su 50 % mirgėjimo ar šuolių nepastebėjote.
- Numatyta reikšmė lieka 0 %, nes to reikalauja užduotis. Jums labiau tiko 100 %, todėl nusistatykite ją patys.
- Kad poveikis matytųsi, Trace Distance turi būti 16–32. Jūsų dabartinis nustatymas yra 4, su juo skirtumo beveik nėra.

## Sparta, 4K, 128 spinduliai, 75 %, Trace Distance 32

Lėčiausia jūsų pasirinkta vieta:

| | Silpimas 0 % | 50 % | 100 % | GI išjungtas |
| --- | --- | --- | --- | --- |
| Stovint, kadrai/s | 50 (46–59) | 49 (46–55) | 48 (45–52) | 58 (57–60) |
| Stovint, GPU kadras | 13,7 ms | 12,7 ms | 11,8 ms | 7,1 ms |
| Einant, kadrai/s | 39 (38–40) | 39 (35–40) | nematuota | 46 (46–48) |
| Einant, GPU kadras | 14,6 ms | 13,6 ms | nematuota | 7,9 ms |

- Silpimas sumažina GI darbą vaizdo plokštei: 6,6 → 5,6 → 4,7 ms. Kadrų dėl to nepadaugėja, nes juos riboja ne vaizdo plokštė.
- Su 0.1.3 skaičiais (57 kadrai/s) tiesiogiai lyginti negalima: ten buvo kita vieta.
- Einant stabilių 60 nėra ir be GI.

## Patikros be žaidimo

GI scenos 290, etalonas 153, šešėliuokliai 28, diagnostika 23, kiti rinkiniai – visur 0 klaidų. Pirmame paleidime viena nauja patikra nepraėjo: ji lygino dvi atsitiktinai svyruojančias vertes. Dabar ji griežtesnė, o visas rinkinys pakartotas. Palyginimas su 0.1.3 – `REGRESSION.md`.

## Žinomos ribos

- Prie pat lempos ir ten, kur vyrauja pačios žaidimo lempos, silpimo beveik nesimato.
- Didesnėse nei maždaug 15 m salėse dėsnis atkartojamas apytiksliai.
- Labai silpna spalvota šviesa gali šiek tiek pakeisti atspalvį. Žaidime to nepastebėta.
- **Nauja, neištirta:** prie bazės, taške XYZ 6, −19, 22, blokai visai negavo atspindžių, nors žalia šviesa juos apšvietė. Su 0 % taip pat, tad silpimas čia nekaltas.
- Seni `PGI1-ALL` ir `PGI1-GI` kodai nebetinka, nusikopijuokite juos iš naujo. `PGI1-EYE` tinka.

## Kas lieka jums

- Įdiegti galutinę 0.1.4, nustatyti GI Light Falloff 50 %, uždaryti meniu ir žaidimą, tada vėl paleisti ir pažiūrėti, ar liko 50 %.
- Pasakyti, ar ją tvirtinate kaip stabilią. Be jūsų patvirtinimo ji lieka tarp testuojamų.
- Atsarginis A etapo paketas: `releases\testing\v0.1.4-d1`, SHA-256 `938E82888009E8A2F543F9CBA7E52E1A32435C155C3B4422F1D77F7A86AB6CF0`.
- Tikslus silpimas be laiptelių galimas viena šešėliuoklio eilute, bet tam reikia perkurti Unity rinkinį. Tai tik pasiūlymas.

## Kiti dokumentai šiame aplanke

`GI_0_1_4_LIGHT_FALLOFF.md` · `REGRESSION.md` · `falloff-0.jpg` ir `falloff-100.jpg` (urvas, tik atspindėta šviesa, 0 % ir 100 %)
