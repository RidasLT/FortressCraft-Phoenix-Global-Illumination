# GI aprėptis: 52 m dabar ir ko reikėtų 64, 96 ir 128 m

2026-12-24. Atmintis apskaičiuota pagal `GiOwnedBytes` formulę 4K vaizdui, GPU laikas – pagal langelių skaičių. Didesni langai nebuvo sukurti nei išmatuoti.

## Kas padaryta 0.1.3

GI mato 128 × 128 × 128 m blokų langą aplink kamerą. Langas juda 16 m žingsniais. Iki 0.1.2 jis buvo pastumtas į vieną pusę, todėl blogiausiu atveju iki krašto likdavo tik 48 m. Dabar jis centruojamas ir visada lieka bent 56 m.

| | 0.1.2 | 0.1.3 |
| --- | --- | --- |
| Mažiausias atstumas iki lango krašto | 48 m | 56 m |
| GI pradeda silpti | 32 m | 40 m |
| GI baigiasi | 44 m | **52 m** |
| Papildoma atmintis ir GPU darbas | | nėra |

Patikrinta testais (`tests/world`). Žaidime (0.1.3-d2) žiūrint į šachtos dugną už 43 m GI stiprumas buvo 76 %, 0.1.2 formulė ten duotų 10 %. Visas matuotas plotas buvo lango viduje. Atspindėtos šviesos toje vietoje beveik nebuvo, todėl vaizdo skirtumo nesimatė. 43–52 m žaidime nepatikrinta.

## Kodėl ne toliau

Kiekvienas lango blokas turi po 6 paviršius ir tris šviesos reikšmes kiekviename, iš viso 74 baitus. Dvigubai didesniam atstumui reikia aštuonis kartus daugiau atminties.

| Aprėptis | Lango dydis | Lango atmintis | Spindulių darbas, blogiausiu atveju |
| --- | --- | --- | --- |
| 52 m (dabar) | 128³ | 148 MiB | 1× |
| 64 m | 160³ | 289 MiB | iki 2× |
| 96 m | 224³ | 793 MiB | iki 5,4× |
| 128 m | 288³ | 1686 MiB | iki 11,4× |

Dabartinė saugos riba visai GI atminčiai yra 256 MiB. Lango dydis įrašytas į šešėliuoklius, todėl kiekvienam variantui reikia naujo Unity rinkinio. Procesorius taip pat turėtų perskaityti atitinkamai daugiau blokų.

## Siūlymas, jei reikia toliau nei 52 m

Vietoj vieno didelio lango – **antras, grubesnis lygis** su 2 m langeliais. Arti kameros niekas nesikeičia, toli šviesa skaičiuojama grubiau.

- **Meniu:** „GI Coverage“ su reikšmėmis 52 m (numatytoji) ir 96 m.
- **Atmintis:** apie +148 MiB, iš viso iki maždaug 390 MiB 4K 100 % raiškoje. Reikėtų padidinti saugos ribą.
- **GPU:** iki maždaug dvigubo spindulių laiko, nebent tolimas lygis skaičiuojamas kas antrą kadrą.
- **128 m** reikėtų 4 m langelių arba didesnio antro lango.
- **Rizika:** matoma riba tarp lygių, šviesos prasisunkimas pro 1 m sienas 2 m langeliuose, daugiau procesoriaus darbo, kuris urvuose jau dabar tikėtinai riboja kadrus.

Tai didelis architektūros pakeitimas, todėl be savininko sprendimo nepradėtas.
