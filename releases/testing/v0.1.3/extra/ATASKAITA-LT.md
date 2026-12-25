# Phoenix Global Illumination 0.1.3 · ataskaita

2026-12-24. **Meniu, judėjimo užraktas ir diagnostika veikia žaidime. Stabilūs 60 kadrų/s 4K su 128 spinduliais nepasiekti.**

## Kas įgyvendinta

| | Žaidime |
| --- | --- |
| Vaikščiojimas su atidarytu meniu (dešinysis pelės mygtukas) | veikia. Statyti ir kasti tuo metu negalima |
| Judėjimo užraktas, tik matavimo metu | veikė visuose trijuose matavimuose ir pats nusiėmė |
| Naujos diagnostikos eilutės: kadrai, GI laikas, spinduliai, šviesos, aprėptis | veikia. Visos vaizdo plokštės atminties žaidimas nepateikia, todėl rodoma N/A |
| GI siekia 52 m vietoj 44 m, be papildomos atminties | patikrinta iki 43 m: GI ten 76 % stiprumo, 0.1.2 būtų 10 % |
| Mažiau procesoriaus darbo blokams | 1,5 → 0,8 ms einant. Kadrų padaugėjimas neįrodytas |

Šešėliuokliai, Eye Adaptation, Natural Vision, jūsų nustatymai ir `PGI1-…` kodai nepakeisti.

Užraktas nusiima pasibaigus matavimui, po 120 s, paspaudus NUM \*, išjungus Live Tuning ar modą ir išėjus iš pasaulio. Žaidime matytas pirmas atvejis, kiti patikrinti testais. Į nustatymus ir kodus jis nepatenka.

## Sparta, 4K, 128 spinduliai, 75 %

| | Su GI | Be GI |
| --- | --- | --- |
| Stovint šachtoje | 57 kadrai/s, GPU 11,0 ms | 60 kadrų/s, GPU 5,5 ms |
| Ten pat su 64 spinduliais | 58 kadrai/s, GPU 9,1 ms | |
| Einant per urvą | 52 | 56 |

- **GI kaina vaizdo plokštei:** 5,6 ms su 128 spinduliais, 3,6 ms su 64.
- **GI atmintis:** 204 MiB su 75 %, 238 MiB su 100 % raiška (apskaičiuota).
- **Einant** GI kadrui prideda 1,6 ± 0,4 ms. Su 0.1.2 buvo 1,2 ± 0,2 ms, skirtumas neviršija paklaidos.
- Pavieniai GI kadrai einant dar užtrunka iki 16–19 ms. Dalis to laiko tenka blokams, kai GI langas pasislenka, kitos dalies priežastis nenustatyta.
- Einant stabilių 60 nėra ir be GI.

## Tyrimų išvados

- **Spinduliai.** Žaidime patikrinta iki 128, testinėje scenoje iki 1024. 256 spinduliai kainuoja dvigubai daugiau nei 128, o triukšmas mažėja tik nuo 7,7 iki 5,7 %. Į meniu jie nepridėti. Jūsų RTX 4090 tinka 128 spinduliai, 75 %, Stability 100 %.
- **Light Falloff.** Šachtos sienas vienodai apšviečia pats žaidimas: su GI ir be jo skirtumas 0,02 EV. Valdiklis nieko nepakeistų, todėl nepridėtas.
- **Multi-Bounce.** Šviesa jau atsispindi neribotą kartų skaičių. Valdiklis nereikalingas.
- **Akinimas.** Ryškus augalas balta dėme virsta ir išjungus visą modą. Aplink augalą šviesumas 0,78 su modu ir 0,75 be jo (1 = visiškai balta). GI nieko neprideda.
- **Mindaugas GI 2.8.0.** Tai ne spindulių sekimas, o papildomos žaidimo lempos ryškiausiose vietose. Kodas nenaudotas, DLL nepaleistas.

## Siūlymai, kuriems reikia jūsų sprendimo

1. **96 m aprėptis:** antras, grubesnis GI lygis. Apie +148 MiB atminties, iki dvigubo spindulių laiko, naujas Unity rinkinys.
2. **Akinimo mažinimas:** atskiras vaizdo apdorojimo žingsnis šiame mode arba žaidimo švytėjimo (bloom) valdymas Control Center.
3. **Lempų darbas procesoriuje:** apie 2 ms kadrui, didžiausia likusi GI dalis pagrindinėje gijoje.

## Kas lieka

- Trumpas užtemimas: dingus ekspozicijos istorijai, vaizdas maždaug 0,1–0,2 s beveik juodas. Matytas ir su d1, ir su d2. Priežastis nežinoma, Eye Adaptation nekeista.
- Atspindėta šviesa turi 1 m blokų raišką, todėl prie lempų matosi kvadratinės dėmės.
- Aprėptis nuo 43 iki 52 m žaidime nepatikrinta. Šachtoje, kur matuota, atspindžių beveik nebuvo, todėl vaizdo skirtumo ten nesimato.
- Bazės vidus GI negauna, nes jis nėra sudarytas iš blokų.

Kliūčių nėra. Paketas nepažymėtas kaip stabilus: tam reikia jūsų patvirtinimo.

## Kiti dokumentai šiame aplanke

`GI_0_1_3_RAYS.md` · `GI_0_1_3_COVERAGE.md` · `GI_0_1_3_LIGHTING_QUALITY.md` · `GI_0_1_3_MINDAUGAS_REFERENCE.md` · `REGRESSION.md` · `live-augalas.jpg`
