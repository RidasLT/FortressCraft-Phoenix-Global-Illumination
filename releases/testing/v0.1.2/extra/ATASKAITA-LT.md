# Phoenix Global Illumination 0.1.2 · ataskaita

2026-12-24. **GI žaidime veikia. Stabilūs 60 kadrų/s 4K su 128 spinduliais nepasiekti.**

## Kodėl GI nesimatė

0.1.1 GI priėmė tik 64 bitų HDR spalvą, o žaidimo numatytoji yra 32 bitų. Po 30 kadrų jis sustodavo su klaida `expected mono one-slice RGBA16F array`. Dabar tinka abi. Atskiriant projektą niekas nebuvo prarasta: tas pats apribojimas yra ir 0.3.17.

## Kas ištaisyta

| Klaida | Rezultatas žaidime |
| --- | --- |
| GI sustodavo su 32 bitų HDR spalva | GI veikia, prideda 99 % apskaičiuotos šviesos |
| GI Stability išsijungdavo prie mirgančių lempų | triukšmas 6,4 → 2,0 %, šviesos svyravimas 34 → 5 % (nuo 0 iki 100 % Stability) |
| GI piešė saulę ant bazės ir jos salės grindų | dieną vaizdas su GI ir be GI vienodas |
| Nepasikeitę blokeliai buvo vis siunčiami į vaizdo plokštę | pašalinta, atskira nauda neišmatuota |

Eye Adaptation ir Natural Vision skaičiavimai nepakeisti. Šešėliuokliai tie patys, Unity nereikėjo.

## Atsakymai į užduoties klausimus

- **Spalvos.** Raudonos, violetinės, oranžinės ir žalios šviesos atspindys yra savo spalvos (žaidime). Balta, mėlyna, geltona, žydra, purpurinė ir trijų spalvų mišinys patikrinti be žaidimo.
- **Šachta ir kamera.** GI veikia žiūrint aukštyn ir žemyn. Sukant kamerą apšviestų paviršių skaičius kito mažiau nei 2 %.
- **Trace Distance.** Tai vieno atspindžio spindulio ilgis, o ne šviesos silpimas. Prie lempos ryškumas nustoja augti nuo 16 langelių.
- **Atskiras Light Falloff.** Tikslumui jo nereikia: šviesos silpimas sutampa su skaičiuotu etalonu. Ar toks valdiklis naudingas vaizdui, bus tiriama 0.1.3.
- **Šviesų riba.** Naudojamos iki 64 šviesų. Prie bazės ribą pasiekia: vieną kartą netilpo 24. Urve ir šachtoje daugiausia buvo 42.

## Sparta, 4K, 128 spinduliai, 75 %

| | Su GI | Be GI |
| --- | --- | --- |
| Stovint prie raudonos lempos | 59 | 61 |
| Einant prie bazės | 59 | 60 |
| Einant urve | 54, mažiausiai 42 | 58, mažiausiai 48 |

GPU kadras paprastai trunka 9–11 ms, todėl dažniausiai ne jis riboja. Prie salės durų jis trumpai pailgėjo iki 15–18 ms. GI taip pat naudoja 2,4–3,6 ms pagrindinės procesoriaus gijos laiko. Tikėtina, kad dėl jo urve ir trūksta kadrų, bet tai dar neįrodyta.

## Kas lieka

- Atspindėta šviesa turi 1 m blokelių raišką, todėl prie lempų matosi kvadratinės dėmės.
- 32–44 m nuo kameros GI palaipsniui išnyksta.
- Su GI Stability 0 % ant sienų kartais matomos lenktos dėmės. Priežastis nenustatyta, su 50 ir 100 % jų nebuvo.
- Bazės vidus GI negauna, nes jis nėra sudarytas iš blokelių.

Kliūčių nėra. Paketas nepažymėtas kaip stabilus: tam reikia jūsų patvirtinimo.

## Kitas žingsnis

0.1.3: pirmiausia sumažinti GI procesoriaus darbą, tada tirti daugiau spindulių, didesnį atstumą ir šviesos silpimą.
