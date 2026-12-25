# Kaip publikuoti Steam Workshop

**Įkelta 2026-12-25 savininko prašymu, puslapis privatus:** https://steamcommunity.com/sharedfiles/filedetails/?id=3862933689

1–2 skyriai ir galerija (02–07) atlikti. Įkėlė agentas programa `tools\WorkshopUpload`, Steam patvirtino turinį, aprašymą, viršelį ir galerijos tvarką. Liko peržiūrėti puslapį ir 4 skyrius: matomumas **Public**. `WorkshopFileId.config` kopija yra šiame aplanke. Nuo šiol žaidimo lange šiam modui teisingas žodis yra ATNAUJINTI.

Paketas išbandytas žaidime ir patvirtintas kaip stabilus 2026-12-25. Publikuojate tik jūs ir tik tada, kai nuspręsite. Eiga ir langų tekstai perskaityti iš žaidimo kodo ir jūsų lietuviško modo. Pats įkėlimas per žaidimą nebandytas.

Trumpiniai: `Mods` yra `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods`, o **modo aplankas** yra `Mods\InferSSD.PhoenixGlobalIllumination`.

## 1. Paruoškite aplanką (žaidimas uždarytas)

**Atlikta 2026-12-25:** agentas savininko prašymu atliko visus penkis veiksmus, įrašė naują patvirtintą aprašymą su ikonomis ir patikrino aplanką. Pradėkite nuo 2 skyriaus. Kartokite tik tuo atveju, jei po to diegėte kitą versiją.

1. **Ištrinkite `INSTALL.txt` iš modo aplanko `1`.** Jis liko iš asmeninės versijos. Žaidimas į Steam kelia visą aplanką `1`, todėl jis būtų įkeltas kartu.
2. Patikrinkite, kad aplanke `1` yra tik tai: aplankas `GI`, `mod.config` ir `plugin_InferSSD.PhoenixGlobalIllumination.dll`.
3. Nukopijuokite `SteamPreview.png` iš `releases\workshop\v0.1.5\` į modo aplanką. Jis turi būti **šalia** aplanko `1`, ne jame.
4. Aplanke `Mods` sukurkite tekstinį failą `MyAuthorIds.txt` su viena eilute, be tarpų: `InferSSD`
5. Patikrinkite, kad modo aplanke **nėra** failo `WorkshopFileId.config`.

Jei po 2026-12-25 patikros vėl buvote įdiegę asmeninę versiją, vietoj 1 žingsnio ištrinkite visą aplanką `1` ir į `Mods` išskleiskite `releases\stable\v0.1.5-public\Phoenix-Global-Illumination-0.1.5-Public.zip`. Tada nukopijuokite `releases\workshop\v0.1.5\mod.config` į aplanką `1`: ZIP viduje yra senasis aprašymas.

**Niekada nekopijuokite `WorkshopFileId.config` iš kito modo.** Jame yra Workshop puslapio numeris. Su svetimu numeriu būtų perrašytas kitas jūsų modas, pvz., Quest Assistant.

## 2. Įkelkite kaip privatų

1. Paleiskite Steam ir žaidimą. Per pasaulio pasirinkimo langą, ne per serverių sąrašą, atidarykite modų valdymą.
2. „Phoenix Global Illumination“ eilutėje paspauskite Workshop mygtuką.
3. Perskaitykite langą. Mygtukas dabar veikia visiems jūsų `InferSSD` modams, todėl patikrinkite ir vardą: turi būti **InferSSD.PhoenixGlobalIllumination**.

| Ką matote | Ką daryti |
| --- | --- |
| „…pateikti į „Workshop“ **NAUJĄ MODĄ** InferSSD.PhoenixGlobalIllumination, versija 1“ (angliškai NEW MOD) | Spauskite **Pateikti** |
| Kito modo vardas | Spauskite **Atšaukti** |
| „…**ATNAUJINTI** „Workshop“ modą…“ (angliškai UPDATE) | Spauskite **Atšaukti**. Išimtis yra lentelėje „Jei nepavyko“ |
| „Tai nėra „Workshop“ modas…“ | `MyAuthorIds.txt` nerastas arba jame klaida |

4. Pirmą kartą žaidimas paklaus dėl modų kūrėjų elgesio kodekso: **Taip** arba **Ne**.
5. Palaukite pranešimo „„Workshop“ elementas sėkmingai sukurtas ir įkeltas į „Steam““.
6. Jei atsidaro Steam puslapis su Workshop sutartimi, perskaitykite ją ir nuspręskite, ar sutinkate. Be to kiti modo nematys.

Puslapis sukuriamas **privatus**: jį matote tik jūs. Pavadinimą, aprašymą, žymas Graphics ir Lighting bei viršelį žaidimas įkelia pats. Pirmasis įkėlimas dar atrakina žaidimo pasiekimą.

## 3. Patikrinkite, kol puslapis privatus

1. Steam puslapyje peržiūrėkite pavadinimą, viršelį, aprašymą ir žymas.
2. Įkelkite galeriją. Žaidimas siunčia tik viršelį, todėl kitus paveikslėlius pridėti galima tik Steam puslapyje: jame atidarykite paveikslėlių ir vaizdo įrašų tvarkymą („Add/edit images & videos“) ir iš `releases\workshop\v0.1.5\gallery\` įkelkite failus numerių tvarka, 02–07. 08 nebūtinas. Viršelio antrą kartą nekelkite. Jei Steam eilę sumaišytų, ten pat ją pakeiskite ir išsaugokite.
3. Nusikopijuokite modo aplanko failą `WorkshopFileId.config` į saugią vietą. Jo reikės kiekvienam atnaujinimui.
4. Išbandykite tai, ką gaus žaidėjai: uždarykite žaidimą, iškelkite visą modo aplanką iš `Mods`, užsiprenumeruokite savo puslapį, paleiskite žaidimą ir įjunkite modą. Po bandymo prenumeratą atšaukite ir aplanką grąžinkite. Kol jis yra `Mods`, žaidimas naudoja jį, o ne Workshop kopiją.

## 4. Publikuokite

Steam puslapyje pakeiskite matomumą iš Private į **Public**. Tik nuo šio veiksmo modą mato visi. Nuorodą atsiųskite agentui, kad puslapio numeris būtų įrašytas į projekto dokumentus.

Kad vėl naudotumėte asmeninę versiją, ištrinkite tik aplanką `1` ir išskleiskite `releases\stable\v0.1.5\Phoenix-Global-Illumination-0.1.5.zip`. `WorkshopFileId.config` palikite. **Kol įdiegta asmeninė versija, Workshop mygtuko nespauskite:** ji būtų įkelta vietoj viešosios.

## Jei nepavyko

| Kas nutiko | Ką daryti |
| --- | --- |
| Puslapis sukurtas, bet failų įkelti nepavyko | `WorkshopFileId.config` jau yra, todėl kartojant langas rašys ATNAUJINTI. Tai gerai tik tuo atveju, jei failą ką tik sukūrė šis įkėlimas: jo numeris turi sutapti su naujo puslapio adreso numeriu |
| „…nesate prisijungę prie „Steam““ arba baigėsi laukimo laikas | Patikrinkite Steam ir bandykite vėliau |
| Puslapyje nėra viršelio | `SteamPreview.png` ne toje vietoje. Pataisykite ir įkelkite dar kartą |

## Vėlesni atnaujinimai, pvz., su nauju meniu dizainu

- Reikia naujos versijos: naujas numeris, visi testai, jūsų patikra žaidime. 0.1.5 paketas nekeičiamas.
- Kiekvienas įkėlimas iš žaidimo iš naujo nustato matomumą, aprašymą ir žymas pagal `mod.config`. Kad viešas puslapis nebūtų paslėptas, naujame pakete `<Visability>` turi būti `Public` (`src\mod.public.config`).
- Steam puslapyje ranka pakeistas aprašymas bus perrašytas. Patvirtintas tekstas yra `releases\workshop\v0.1.5\mod.config`. Faile `src\mod.public.config` tebėra senasis, todėl prieš kitą versiją jį reikia perkelti ten ir pritaikyti aprašymo testą.

## Ko nedaryti

- Nekelkite asmeninės versijos su Live Tuning. Viešojoje meniu viršuje rašoma „Version 0.1.5 Public Edition“.
- Nedėkite Gift skilties, QR kodo ar nuorodos į aprašymą, nuotraukas ar komentarus.
