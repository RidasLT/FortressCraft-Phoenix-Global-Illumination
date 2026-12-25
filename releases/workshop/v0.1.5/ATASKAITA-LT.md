# Phoenix Global Illumination 0.1.5 Public Edition · ataskaita

2026-12-25, savininkui ir prižiūrėtojui.

Viešoji versija išbandyta žaidime ir savininko patvirtinta kaip **stabili**. 2026-12-25 savininko prašymu įkelta į naują **privatų** Steam puslapį: https://steamcommunity.com/sharedfiles/filedetails/?id=3862933689. Viešu jį padaro savininkas.

## Paketas

`E:\AI-Projects\FortressCraft-Phoenix-Global-Illumination\releases\stable\v0.1.5-public\Phoenix-Global-Illumination-0.1.5-Public.zip`

SHA-256: `903AC277E3387A844486569F6FBCF67F0B2772A6DEA4B82BBD6B0D74B25E8C26`

Viduje tik trys failai: `mod.config`, modo DLL ir šešėliuoklių rinkinys. Tai tas pats ZIP, kuris buvo išbandytas: jis nukopijuotas iš `releases\testing\v0.1.5-public`, o ne surinktas iš naujo.

## Asmeninė versija nepaliesta

- `releases\stable\v0.1.5` ir galutinė kopija `backups\v0.1.5-final` nepakito: visi failai sutampa su sumomis, užrašytomis prieš darbą.
- Iš dabartinio kodo surinkta asmeninė versija baitas baitan lygi patvirtintai (`7FA37B15…CA54A`). Visas Live Tuning joje liko.
- Žaidime dabar įdiegta viešoji versija, ją įdiegė savininkas. Grįžimas prie asmeninės aprašytas `releases\stable\v0.1.5-public\STATUS.md`.
- Abi versijos daromos iš to paties kodo. Kopija prieš pakeitimus: `backups\2026-12-25-v0.1.5-public`, patvirtinto kodo kopija: `backups\2026-12-25-v0.1.5-public-final`.

## Kas pašalinta iš viešosios versijos

Live Tuning, Live Message, Live Response, Stay Still, judėjimo ir kameros užraktai, komandų failo skaitymas, ekrano nuotraukos, matavimų įrašai, skiltis Diagnostics, GI View, informacinės GI eilutės ir vidinės savikontrolės. Šio kodo nėra pačioje DLL, todėl jo negalima įjungti nei nustatymais, nei mygtukais.

Liko visi 21 nustatymas, Mod Enabled, Share Settings, Restore Game Defaults ir NUM *. Meniu viršuje dešinėje rašoma „Version 0.1.5 Public Edition“.

## Rezultatai

| Patikra | Rezultatas |
| --- | --- |
| Abiejų versijų surinkimas, pakartotas surinkimas duoda tą pačią viešąją DLL | PASS OFFLINE |
| Viešosios versijos testai: 48943 + 413 + 128 + 278, klaidų 0 | PASS OFFLINE |
| Asmeninės versijos testai: 48964 + 413 + 169 + 366 + 547 + 33, klaidų 0 | PASS OFFLINE |
| GI regresija vaizdo plokštėje: 290, 153, 28, 23, klaidų 0; branduoliai kaip 0.3.13 | PASS OFFLINE |
| Vaizdo kodas lygus patvirtintai 0.1.5 | PASS OFFLINE. Eye Adaptation, Natural Vision ir Adaptive Light Glare kodas identiškas. Iš GI piešimo išimta tik vaizdo savikontrolė |
| 32 ir 64 bitų HDR | PASS OFFLINE |
| Nustatymų išsaugojimas, seni ir nauji Share kodai, Restore Game Defaults | PASS OFFLINE |
| Šešėliuoklių radimas Steam Workshop aplanke | PASS OFFLINE |
| Saugumo auditas pačiame ZIP | PASS OFFLINE |
| Šis paketas žaidime: meniu ir funkcijos | PASS LIVE, savininko patvirtinta 2026-12-25; įdiegti failai sutampa su paketu, žurnale modo klaidų 0 |
| Reikšmių keitimas meniu ir Share kodo įklijavimas su šiuo paketu | Žaidime atskirai neužfiksuota, be žaidimo PASS OFFLINE |
| Įkėlimas į Steam | PASS LIVE, `logs\2026-12-25-v0.1.5-public\workshop-upload.txt`. Prenumerata iš Workshop NOT TESTED |
| Kitos vaizdo plokštės, kelių žaidėjų režimas | NOT TESTED |

## Saugumo auditas

- Nėra asmeninių kelių, vardų, raktų, slaptažodžių, interneto adresų, Gift, dirbtinio intelekto įrankių ar jūsų nustatymų.
- DLL nenaudoja tinklo, kitų programų, Steam ar foninių gijų. Rašo tik savo nustatymų failus. Klaviatūroje skaito tik NUM * ir Escape.
- Naudoja tik žaidimo bibliotekas ir jų neplatina. Mindaugas GI kodo ar failų pakete nėra.

## Medžiaga Steam puslapiui

Aplankas `E:\AI-Projects\FortressCraft-Phoenix-Global-Illumination\releases\workshop\v0.1.5\`

| Failas | Kas tai |
| --- | --- |
| `Phoenix-GI-Workshop-Cover.png` | originalus viršelis, 1254×1254, 2,9 MB |
| `SteamPreview.png` | jo kopija įkėlimui, 640×640, 0,8 MB. Žaidimas priima tik šį pavadinimą, Steam riba 1 MB |
| `gallery\` | galerija įkėlimo tvarka: 02 reklaminis piešinys, 03–08 tikros žaidimo nuotraukos |
| `WORKSHOP_DESCRIPTION-EN.md`, `WORKSHOP_DESCRIPTION-STEAM.txt` | savininko patvirtintas aprašymas su ikonomis ir jo BBCode |
| `mod.config` | įkėlimo duomenys su šiuo aprašymu. Įdiegti žaidime. Nuo stabilaus ZIP skiriasi tik aprašymas |
| `INSTALL-EN.md`, `PUBLISHING-LT.md`, `PUBLIC_BUILD.md` | diegimas, publikavimas, surinkimas |
| `MANIFEST.md`, `SHA256SUMS.txt` | failų sąrašas ir kontrolinės sumos |

Aprašymas yra savininko 2026-12-25 pateiktas tekstas. Jo sutikimu prie „HOW TO USE“ pridėtas sakinys, kad po įdiegimo visi efektai išjungti.

Originaliame viršelyje yra įrašas, kad jis sukurtas su ChatGPT. Mažesnėje kopijoje šio įrašo nebeliko. Asmeninių duomenų nė viename nėra. Antrasis piešinys turi tokį patį ChatGPT įrašą.

**Nuotraukų būsena: PARTIAL.** Nėra viešojo meniu ir atskiros Natural Vision nuotraukos. Publikuoti tai netrukdo.

## Steam Workshop puslapis

Viešame šio žaidimo Workshop sąraše tokio modo nėra, ir jūsų kompiuteryje nėra jo puslapio numerio. Todėl bus sukurtas **naujas** puslapis. Advanced Graphics Control Center ir Quest Assistant liks nepaliesti. Paslėptų puslapių iš šalies matyti negaliu, todėl įkeliant lange turi būti parašyta „NAUJĄ MODĄ“ (angliškai NEW MOD).

## Gift

**BLOCKED** viešai versijai: Steam taisyklės draudžia reklamą, o kvietimai skirti dalytis su pažįstamais. Paruošta tik privati peržiūra: `docs\design\Gift-Preview\Gift-Preview.html`. QR adresas teisingas ir perskaitomas keturiuose meniu dydžiuose. Kvietimas nepanaudotas.

## Žinomi apribojimai

- Stabilių 60 kadrų/s 4K raiška nėra, kaip ir asmeninėje 0.1.5.
- GI neveikia kelių žaidėjų pasauliuose, neapšviečia bazės vidaus ir naudoja iki 64 šviesų.
- Išbandyta tik su RTX 4090, DirectX 12 ir žaidimo 1.00d versija.

## Prieš įkeliant

Atlikta 2026-12-25 savininko prašymu: iš įdiegto aplanko `1` ištrintas asmeninės versijos `INSTALL.txt`, šalia įdėtas `SteamPreview.png`, `Mods` aplanke sukurtas `MyAuthorIds.txt`. Aplanke `1` dabar tik trys failai. Modo DLL ir šešėliuoklės baitas baitan kaip patvirtintame ZIP, o `mod.config` turi naują aprašymą. Kiti modai nepaliesti. Rezultatai: `logs\2026-12-25-v0.1.5-public\upload-ready.txt`.

## Kas toliau

| Kada | Veiksmas |
| --- | --- |
| 🟢 Baigta | Patikros be žaidimo, patikra žaidime, perkėlimas į `releases\stable` |
| 🟡 Kai nuspręsite | Steam puslapyje pakeisti matomumą į Public |
| Vėliau | Naujas meniu dizainas su Codex. Tai bus nauja versija, 0.1.5 paketai nesikeis |
