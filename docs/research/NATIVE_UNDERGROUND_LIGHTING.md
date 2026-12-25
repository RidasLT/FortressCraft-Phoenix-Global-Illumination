# Žaidimo dienos šviesa po žeme priklauso nuo žaidėjo gylio

Užrašyta 2026-12-25, 0.1.5 darbų metu. **Nieko nekeista ir netaisyta.** Tai pačio žaidimo šviesa, ne šio modo. Tolesnis darbas priklausytų Control Center projektui.

Žymos: **LIVE** – matyta arba įrašyta žaidime, **SOURCE** – perskaityta žaidimo kode, **NEPATIKRINTA** – dar tik paaiškinimas.

## Ką pastebėjo savininkas (LIVE)

Sąlygos: Phoenix Global Illumination visai išjungtas. Šviesos šaltinis šachtos dugne pašalintas. Bazės grindys – apie 0 m, šachtos dugnas – apie −70 m. Netoli paviršiaus yra angos, pro kurias patenka dienos šviesa.

| Kur žaidėjas | Kas matoma |
| --- | --- |
| −19 m, diena | tolimos šachtos sienos ir dugnas aiškiai apšviesti |
| −25 m, diena | šviesa silpnesnė, bet dar matoma |
| leidžiantis, −30…−32 m | šviesa palaipsniui dingsta |
| kylant, −31 ir −30 m | gali likti tamsu |
| kylant, apie −29 m | šviesa vėl matoma |
| naktis | šviesa dingsta sekliau |
| −70 m, naktis | tamsu |

Savininko spėjimas: žaidimo aplinkos šviesa priklauso nuo žaidėjo gylio, galbūt su biomo perėjimu, histereze ar uždelsimu laike.

## Ką daro žaidimas (SOURCE, 1.00d)

Kiekviename kadre `SurvivalAtmospherics` apskaičiuoja vieną skaičių, `mrLerpedDepth`: 1 – paviršius, 0 – požemis. Jis skaičiuojamas iš **žaidėjo**, ne iš apšviestos sienos, gylio ir per 32 m tolygiai krinta nuo 1 iki 0. Iš jo žaidimas gauna:

- saulės stiprį (`SunControl`: tikslas dauginamas iš šio skaičiaus, tikroji šviesa jį pasiveja maždaug per 1–2 s);
- mėnulio kampą (`SurvivalDayNightControl`), dangaus ryškį, atspindžių stiprį, rūko tankį ir spalvą.

Nulis yra ir bazės plote (iki 17 blokų nuo pasaulio centro), kambariuose ir šliuzuose. Dar jį keičia `EnclosedFactor` – kiek žaidėjas uždarytas iš visų pusių.

## Ką rodo ankstesni įrašai (LIVE)

Live Tuning įrašuose šis skaičius ir saulės stipris jau buvo (`trace.csv`, stulpeliai `y`, `depth_lerp`, `sun`; 15 seansų, 2026-12-24 ir 25). Vietose, kur žaidėjas bent 3 s stovėjo ne bazėje:

| Gylis nuo bazės grindų | `mrLerpedDepth` | Saulė |
| --- | --- | --- |
| 0 m | 1,000 | visa |
| −6 m | 0,812 | |
| −16 m | 0,500 | |
| −19 m | 0,406 | |
| −30 m | 0,062 | |
| −32 m ir giliau | 0,000 | 0 |

Tai tiksliai atitinka `1 + gylis / 32`. Kai skaičius keičiasi, saulės stipris keičiasi kartu: tą patį vakarą prie 1,00 buvo 668, prie 0,81 – apie 540, prie 0,41 – apie 250 (tuo metu dar ir temo).

## Kaip tai paaiškina stebėjimus

- Nuo −19 iki −25 m saulė dar turi 41–22 % stiprio, o prie −30 m – 6 %. Todėl visa matoma šachta, ir jos viršus, užgęsta tada, kai **pats žaidėjas** nusileidžia iki maždaug −32 m.
- Saulė savo tikslą pasiveja su uždelsimu. Leidžiantis šviesa užgęsta kiek giliau, kylant grįžta kiek aukščiau. Todėl leidimosi ir kilimo ribos nesutampa. Tikros histerezės kode nėra.
- Naktį pradinė šviesa silpnesnė, todėl per tamsi tampa sekliau.

**NEPATIKRINTA:** kiek prie leidimosi ir kilimo skirtumo prisideda akių adaptacija (žaidimo ekspozicija prisitaiko per dešimtis sekundžių) ir kiek `EnclosedFactor`. Nėra nuotraukų serijos tomis pačiomis sąlygomis kaip savininko stebėjimas.

## Jei prie to bus grįžta

1. Vieta: Control Center, ne šis modas. Saulę, dangų ir rūką valdo pats žaidimas, o šis modas jų nerašo ([ARCHITECTURE](../ARCHITECTURE.md), „HDRP ownership“).
2. Pirmas bandymas: Live Tuning įrašas leidžiantis ir kylant sustojant kas 2 m, fiksuota kamera ir Eye Adaptation išjungta. `trace.csv` jau turi visus reikiamus stulpelius.
3. Klausimas savininkui: ar angos viršuje turi likti šviesios žiūrint iš gylio. Tam saulės stipris turėtų priklausyti nuo apšviestos vietos, ne nuo žaidėjo, o tai didesnis žaidimo apšvietimo pakeitimas.

## Nuotraukos ir duomenys

- Ta pati šachta, tik su šviesos šaltiniu dugne arba viršuje, matoma vien žaidimo šviesa: `docs/design/GI-v0.1.2/image(20261224-162243).webp`, `-162406`, `-162607`, `-162709` ir `docs/design/GI-v0.1.3/ChatGPT Image 24 Dec 2026, 19_06_46.webp`.
- Įrašai: `logs/2026-12-24-v0.1.2/live-d1/trace.csv`, `live-d3/`, `live-d5/`, `logs/2026-12-24-v0.1.4/live-d2/session/trace.csv`.
