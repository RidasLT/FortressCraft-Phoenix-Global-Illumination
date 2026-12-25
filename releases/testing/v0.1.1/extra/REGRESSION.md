# 0.1.1 palyginimas su 0.1.0

Viskas tikrinta be žaidimo tuo pačiu kompiuteriu (RTX 4090).

| Rinkinys | 0.1.0 | 0.1.1 | Pastaba |
| --- | ---: | ---: | --- |
| GI šešėliuokliai | 28 | 28 | 10 iš 10 branduolių sutampa baitas į baitą |
| GI skaitinis etalonas | 153 | 153 | |
| GI scenos (17) | 130 | 130 | |
| GI diagnostika | 23 | 23 | |
| GI modulis, meniu taisyklės, Mod Enabled | 175 | 2114 | didžioji dalis naujų yra pasikartojantys Alt+Tab ir ribų žingsniai |
| Pasaulio skaitymas | 73 | 75 | tekstūros dydžiai |
| Eye Adaptation ir Natural Vision | 263 | 278 | paleidimas be meniu, Mod Enabled, Live Tuning pabaiga |
| Share Settings ir įkroviklis | 74 | 74 | |
| Meniu tekstų pločiai | 170 | 224 | nauji matmenys, visos eilutės ir paaiškinimai |
| Live Tuning kompiuterio įrankis | 15 | 15 | |

Galutiniuose paleidimuose klaidų nėra. Pirmas pilnas 0.1.1 paleidimas turėjo vieną: testas „0.1.1“ naudojo kaip svetimos versijos pavyzdį. Pavyzdys pakeistas į 0.1.0, ir visas rinkinys paleistas iš naujo.

## Eye Adaptation ir Natural Vision

`EyeModel`, `EyeGuard`, `VisionModel`, `SceneMeter`, `ExposureHistory` ir `ExposureReader` failai identiški 0.1.0. `EyeAdaptation` ir `NaturalVision` gavo po vieną eilutę: numatytosios reikšmės meniu rodomos ir tada, kai modas išjungtas. Pakeistas tik paleidimas ir sustabdymas.

## Sparta

Kadrų dažnis ir viso kadro GPU laikas žaidime **neišmatuoti**. Bandymų metu veikė kitos GPU programos (užimta apie 23 iš 24,5 GB), todėl laikų palyginti negalima.

| | 0.1.1 |
| --- | --- |
| GI skaičiavimo kodas GPU | tas pats kaip 0.1.0 |
| GI atmintis, 4K 100 % | 238,3 MiB, kaip 0.1.0 |
| `PhxGiTrace`, 4K 100 %, su kitų programų apkrova | 1,33 ms (matavimai 0,89–1,34). Neapkrauta reikšmė buvo 0,76 ms |
| Mod Enabled OFF | pagal kodą GI skaičiavimai nepaleidžiami, po 30 s atlaisvinama GI atmintis. Žaidime nematuota |
| Galimas papildomas darbas | GI gali naudoti daugiau lempų nei anksčiau, riba ta pati, 64 |

Meniu Diagnostics skiltyje ir apatinėje eilutėje GPU kadro laikas rodomas ir su OFF, todėl skirtumą galite palyginti patys.
