# 0.1.5 palyginimas su 0.1.4

Tas pats kompiuteris, RTX 4090. Galutiniuose paleidimuose klaidų nėra. Patikros be žaidimo.

| Rinkinys | 0.1.4 | 0.1.5 | Kas nauja |
| --- | ---: | ---: | --- |
| GI šešėliuokliai | 28 | 28 | 10 iš 10 branduolių sutampa baitas į baitą |
| GI skaitinis etalonas | 153 | 153 | |
| GI scenos | 290 | 290 | |
| GI diagnostika | 23 | 23 | |
| GI modulis, meniu taisyklės, Mod Enabled | 48964 | 48964 | |
| Pasaulio skaitymas | 401 | 413 | augalų paieška dirbtiniame pasaulyje, ir kai segmentas iškraunamas |
| Eye Adaptation, Natural Vision, Adaptive Light Glare ir Live Tuning | 435 | 547 | augalų švytėjimas, jo grąžinimas, būsenos juostelė |
| Share Settings, įkroviklis, pranešimo vieta | 87 | 169 | 60 kodų iš išleistų 0.1.0–0.1.4, vieta 17 ekrano dydžių |
| Meniu ir pranešimų tekstų pločiai | 276 | 366 | nauji užrašai |
| Live Tuning kompiuterio įrankis | 28 | 33 | testo pradžia ir pabaiga, kalba |
| Failų koduotė | 0 klaidų | 0 klaidų | |

**Nepakeisti failai, baitas į baitą kaip 0.1.4:**

- visi šešėliuokliai ir jų rinkinys;
- GI skaičiavimas, pasaulio skaitymas, šviesų sąrašas ir GI Light Falloff (`src/gi`, išskyrus `Center.cs`, kur pridėtas tik dalijimosi kodų laukas);
- Eye Adaptation ir Natural Vision skaičiavimai (`EyeAdaptation`, `EyeModel`, `EyeGuard`, `ExposureHistory`, `NaturalVision`, `VisionModel`, `SceneMeter`).

Kai Adaptive Light Glare išjungta, funkcija augalų neieško, nieko nerašo ir papildomo ekspozicijos skaitymo neprašo.
