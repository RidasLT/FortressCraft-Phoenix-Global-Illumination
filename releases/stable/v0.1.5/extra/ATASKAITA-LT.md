# Phoenix Global Illumination 0.1.5 · galutinė ataskaita

2026-12-25, projekto savininkui ir prižiūrėtojui.

**0.1.5 baigta. Savininkas ją išbandė žaidime ir patvirtino kaip stabilią. Švytintys augalai iš arti nebeakina, Live Tuning pranešimai perkelti virš įrankių juostos, seni dalijimosi kodai vėl tinka. Stabilūs 60 kadrų/s 4K nepasiekti. Projekto kūrimas laikinai sustabdytas.**

d3 ir d4 – bandomieji 0.1.5 paketai, išbandyti žaidime tą pačią dieną.

## Kas įgyvendinta

| | Be žaidimo | Žaidime |
| --- | --- | --- |
| Būtent galutinis paketas | PASS OFFLINE | PASS LIVE, 0 klaidų |
| Adaptive Light Glare, švytintys burbulai | PASS OFFLINE | PASS LIVE |
| Adaptive Light Glare, švytintys grybai | PASS OFFLINE | PASS LIVE, ir su Eye Adaptation bei Natural Vision |
| Live Message virš įrankių juostos, atsakymai NUM 1–3 | PASS OFFLINE | PASS LIVE |
| Būsenos juostelė, Stay Still, NUM 0, nutrauktas matavimas pažymimas | PASS OFFLINE | PASS LIVE (d3) |
| Nustatymai po žaidimo paleidimo iš naujo | PASS OFFLINE | PASS LIVE: visi 21 nustatymas, jokio likusio užrakto, pranešimo ar klausimo |
| Share Settings: seni 0.1.0–0.1.4 kodai vėl tinka | PASS OFFLINE | NOT TESTED |
| HDR 64 bitų | PASS OFFLINE | PASS LIVE |
| HDR 32 bitų | PASS OFFLINE | GI, Eye Adaptation, Natural Vision: PASS LIVE (0.1.2–0.1.3). Adaptive Light Glare ir GI Light Falloff: NOT TESTED |
| Stabilūs 60 kadrų/s 4K | – | FAIL |

Šešėliuoklių rinkinys, GI skaičiavimas, Eye Adaptation ir Natural Vision nepakeisti: failai sutampa su 0.1.4 baitas į baitą.

## Adaptive Light Glare

Augalą išdegina jo paties medžiagos švytėjimas: tamsoje burbulai apie 90, grybai apie 560 kartų ryškesni už baltą. Funkcija mažina tik jį ir tik arti žaidėjo. Lempos, saulė, mašinos, glowstick, Bloom ir ekspozicija neliečiama.

Galutinis paketas, ta pati vieta, užrakinta kamera, 4K. Ekspozicija visą laiką −5 EV, todėl pagerėjimas ne iš jos.

| Išmatuota nuotraukose | Violetinis burbulas: OFF → 100 % | Grybas: OFF → 100 % |
| --- | --- | --- |
| Augalo ryškumas | 0,376 → 0,261 | 0,374 → 0,238 |
| Spalvos sodrumas | 0,565 → 0,686 | 0,704 → 0,799 |
| Rašto kontrastas | 3,44 → 4,10 | 5,09 → 7,29 |

Nuotraukos: `glare-burbulas.jpg`, `glare-grybas.jpg`. Techninis aprašymas: `GI_0_1_5_ADAPTIVE_LIGHT_GLARE.md`.

- Savininko pasirinkimas: Glare Reduction 100 %, Activation Distance 10 m. Numatytoji būsena: OFF, 70 %, 10 m.
- Grybas su d3 ir d4 savininkui buvo per tamsus. 0.1.5 ties 100 % duoda vaizdą, kurį jis išrinko žaidime.
- Einant tolyn ir atgal ryškumas kinta tolygiai. Už pasirinkto atstumo maždaug per 0,7 s grįžta tiksliai žaidimo švytėjimas (d4).
- Kaina procesoriui: 16–20 µs per kadrą, išjungus – 2 µs (d3).

## Sparta: 4K, 128 spinduliai, 75 %, GI Stability 100 %

RTX 4090, bandomasis d3, savininko pasirinkta lėčiausia vieta.

| | Kadrai/s | GPU kadras | Pagrindinė gija |
| --- | ---: | ---: | ---: |
| GI, be Adaptive Light Glare | 82 | 9,7 ms | 11,8 ms |
| GI ir Adaptive Light Glare 100 % | 84 | 9,3 ms | 12,0 ms |
| GI ir pranešimas ekrane | 84 | 9,5 ms | 11,3 ms |
| GI išjungtas | 106 | 4,7 ms | 9,0 ms |
| Einant, be Adaptive Light Glare | 77 | 8,6 ms | 13,3 ms |
| Einant, su Adaptive Light Glare | 78 | 8,8 ms | 12,9 ms |

- Adaptive Light Glare ir pranešimai kadrų nesumažina.
- 4–7 % kadrų trunka ilgiau nei 25 ms, todėl stabilių 60 kadrų/s nėra. Greitį riboja procesorius.
- 0.1.4 matuota kitoje vietoje: su GI 50 kadrų/s stovint ir 39 einant. Šie ribojimai lieka galioti, o skaičių tiesiogiai lyginti negalima.

## Patikros be žaidimo

| Rinkinys | Patikrinimų | Klaidų |
| --- | ---: | ---: |
| GI scenos, etalonas, šešėliuokliai, diagnostika | 290, 153, 28, 23 | 0 |
| GI modulis ir meniu | 48964 | 0 |
| Pasaulio skaitymas | 413 | 0 |
| Eye Adaptation, Natural Vision, Adaptive Light Glare, Live Tuning | 547 | 0 |
| Share Settings ir įkroviklis | 169 | 0 |
| Tekstų pločiai | 366 | 0 |
| Live Tuning kompiuterio įrankis | 33 | 0 |

Visi 10 šešėliuoklių branduolių sutampa su 0.3.13 baitas į baitą. Palyginimas su 0.1.4: `REGRESSION.md`.

## Nustatymų perkėlimas

- Senų versijų nustatymai lieka. Naujas failas `glare-v1.cfg` atsiranda tik pakeitus bent vieną naują eilutę.
- Seni dalijimosi kodai tinka. Ko juose nebuvo, tas gauna numatytąją reikšmę: GI Light Falloff 0 %, Adaptive Light Glare OFF, 70 %, 10 m.
- Naujus `PGI3-…` kodus skaito tik 0.1.5.
- Live Tuning seansas, užraktai ir klausimai po žaidimo paleidimo iš naujo neišlieka.
- Savininko prašymu po testų grąžinti nustatymai, buvę prieš juos.

## Žinomos ribos

- Augalų augintuvuose (Grower) funkcija neveikia.
- Augalo lempa nekeičiama, todėl šaknys ir siena prie pat jos gali likti baltos. Su Eye Adaptation ir Natural Vision burbulas savininkui buvo per ryškus (d3). Padeda mažesnė Maximum Dark Boost reikšmė.
- Labai tamsiame urve prie pat augalo aplinka gali pašviesėti iki maždaug 1,5 EV, nes žaidimo ekspozicija atsako pati.
- Žaidime nepatikrinta: kitų spalvų burbulai, šaltojo urvo augalai, švytintis augalas šviesioje vietoje.
- GI siekia 52 m. Prie lempų matyti maždaug 1 m šviesos dėmės. Vietoje XYZ 6, −19, 22 atspindžių nėra, priežastis nenustatyta. Visa tai kaip 0.1.4.
- Kartais 0,1–0,2 s pritemsta vaizdas, nes žaidimas praranda ekspozicijos istoriją. Kodėl praranda, nežinoma.
- Saulės šviesa šachtoje dingsta ties −32 m. Tai pačio žaidimo elgsena.

## Paketas ir atsarginės kopijos

- Stabilus paketas: `releases\stable\v0.1.5\Phoenix-Global-Illumination-0.1.5.zip`, SHA-256 `D53C07AFED6DD78F237013111C32BF6392DC2FB40D5744F2322A8105D902733D`. Tas pats failas yra ir `releases\testing\v0.1.5`.
- Galutinė projekto kopija: `backups\v0.1.5-final\`. Atkūrimo bandymo rezultatas: ten pat, `RESTORE-TEST.txt`.
- Grįžimas: `releases\testing\v0.1.4`.

## Dokumentai projekto aplanke

- `PROJECT_RESUME.md` – kas atidėta ir nuo ko pradėti vėliau.
- `docs\technical\LIVE_TUNING_ARCHITECTURE.md` – kaip veikia Live Tuning ir ką būtų galima perkelti į kitą projektą.
- `docs\research\NATIVE_UNDERGROUND_LIGHTING.md` – kodėl šachtoje dingsta dienos šviesa.

## Projekto būsena

**Kūrimas laikinai sustabdytas.** Live Tuning seansas baigtas, užraktų ir laukiančių klausimų nėra, testų procesai sustabdyti, STOP veikia. Nauja versija nepradėta. Niekas nepaskelbta internete.
