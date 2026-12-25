# 0.1.0 · TESTUOJAMA · žaidime nepatikrinta

**Aplinka:** FortressCraft Phoenix 1.00d, Unity 6000.2.7f2, HDRP 17.2, D3D12. Tikslas: RTX 4090, 4K, 60 kadrų/s.

**Bazinė versija:** bendra 0.3.17. GI šešėliuoklių rinkinys tas pats, SHA-256 `CBA7B912E6B96BFF7F063EAF2141A61E3CA87529589E27A66E3D1C08474999A1`.

## Patikrinta be žaidimo

| Patikra | Rezultatas |
| --- | --- |
| DLL surinkimas | 0 įspėjimų, 0 klaidų |
| GI: šešėliuokliai, skaitinis etalonas, 17 scenų, diagnostika | 28, 153, 130, 23, be klaidų. Sukompiliuoti branduoliai identiški 0.3.13 |
| Eye Adaptation ir Natural Vision (taip pat su tikrais Unity branduoliais) | 263, be klaidų |
| GI modulio meniu, pasaulio skaitymas | 175 ir 73, be klaidų |
| Share Settings, modų įkroviklio konfigūracija, meniu, nuorodos į seną projektą | 74, be klaidų |
| Live Tuning kompiuterio įrankis | 15, be klaidų |
| Meniu tekstų pločiai | 170, be klaidų (Arial ir Segoe UI, žaidimo šriftas gali skirtis) |

Palyginimas su 0.3.17 yra faile `extra/REGRESSION.md`.

## Gyvai

Šis paketas žaidime nepaleistas. Vaizdo sutapimas su 0.3.17, sparta, meniu išvaizda ir iškarpinė žaidime nepatvirtinti.

## Diegimas

1. Uždarykite žaidimą.
2. Pašalinkite arba išjunkite seną bendrą modą `InferSSD.PhoenixReflections` (0.3.4–0.3.17). Jame tos pačios funkcijos. Stabilus Control Center 0.3.3 jų neturi ir gali likti.
3. Išskleiskite ZIP į `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\`. Turi atsirasti `Mods\InferSSD.PhoenixGlobalIllumination\1\mod.config`.
4. Paleiskite žaidimą, įjunkite modą ir patvirtinkite žaidimo įspėjimą dėl įskiepio.
5. Vietiniame vieno žaidėjo pasaulyje spauskite **NUM \***. Pradžioje viskas išjungta.

**Grįžimas:** uždarykite žaidimą, ištrinkite `InferSSD.PhoenixGlobalIllumination` aplanką ir vėl įjunkite seną modą. Jo nustatymai lieka nepaliesti.

## Bandymas žaidime

1. Žurnale turi būti eilutė `[PhoenixGI] Phoenix Global Illumination 0.1.0 registered`, ir neturi būti klaidų su `PhoenixGI`.
2. NUM * atidaro ir uždaro meniu. Visi tekstai telpa.
3. Įjunkite GI. Diagnostics skiltyje „GI status“ turi rodyti, kad GI veikia. Palyginkite vaizdą ir GPU laiką su 0.3.17 toje pačioje vietoje su tais pačiais nustatymais.
4. Įjunkite Eye Adaptation ir Natural Vision. Įeikite į tamsą, palaukite 10 s, išeikite į šviesą, kelis kartus pereikite patalpų ribas.
5. Paleiskite žaidimą iš naujo: nustatymai turi išlikti. Eye Adaptation ir Natural Vision pradeda veikti tik pirmą kartą atidarius meniu.
6. Live Tuning: pakeiskite reikšmę kompiuterio įrankiu, tada spauskite NUM *. Turi grįžti pradinės reikšmės.
7. Restore Game Defaults turi atstatyti tik šio modo nustatymus.

## Žinomos ribos

- Seni nustatymai ir `PUG1-…` kodai neperkeliami.
- Exposure comp. šiame mode nėra. Jei jį vėliau valdys Control Center po šio modo, Eye Adaptation jo nematys.
- GI veikia tik vietiniame vieno žaidėjo žaidime.
- Šviesos raiška yra vieno bloko siena, todėl prie lempų gali matytis apvalios dėmės. Daugiau spindulių jų nepašalina.
- Softness 100 % prie pat lempos šviesą padidina apie 9–12 %.
- Trumpo tamsaus blyksnio pirminė priežastis nenustatyta. Apsauga jį tik sušvelnina.
- Fone veikiančio žaidimo Live Tuning priklauso nuo kito modo, kuris leidžia žaidimui veikti fone.
