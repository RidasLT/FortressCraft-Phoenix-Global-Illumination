# 0.1.2 palyginimas su 0.1.1

## Patikros be žaidimo

Tas pats kompiuteris, RTX 4090.

| Rinkinys | 0.1.1 | 0.1.2 | Kas nauja |
| --- | ---: | ---: | --- |
| GI šešėliuokliai | 28 | 28 | 10 iš 10 branduolių sutampa baitas į baitą |
| GI skaitinis etalonas | 153 | 153 | |
| GI scenos | 130 (17 scenų) | 161 (20 scenų) | 32 bitų HDR spalva, spalvotos lempos, mirgančios lempos siena |
| GI diagnostika | 23 | 23 | |
| GI modulis, meniu taisyklės, Mod Enabled | 2114 | 2134 | HDR formatai, stabilizavimas prie mirgančių šviesų |
| Pasaulio skaitymas | 75 | 148 | bazės vidus, salė už jos durų, nepasikeitusių blokelių nesiuntimas |
| Eye Adaptation ir Natural Vision | 278 | 278 | |
| Share Settings ir įkroviklis | 74 | 74 | |
| Meniu tekstų pločiai | 224 | 224 | |
| Live Tuning kompiuterio įrankis | 15 | 15 | |

Galutiniuose paleidimuose klaidų nėra.

## Eye Adaptation ir Natural Vision

Visi aštuoni jų skaičiavimo failai (`EyeModel`, `EyeGuard`, `VisionModel`, `SceneMeter`, `ExposureHistory`, `ExposureReader`, `EyeAdaptation`, `NaturalVision`) identiški 0.1.1.

## Žaidime

0.1.1 su numatytąja 32 bitų HDR spalva GI nerodė, todėl jo vaizdo ir spartos su 0.1.2 palyginti negalima. Gyvi 0.1.2 matavimai yra `RENDERING_DIAGNOSTIC.md`.
