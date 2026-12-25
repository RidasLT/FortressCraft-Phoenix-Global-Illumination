# 0.1.2 vaizdo diagnostika

Žymos: **GYVAI** (žaidimo žurnalas ar nustatymų failas), **KODAS** (perskaityta žaidimo arba modo kode), **BANDYMAS** (tikri šešėliuokliai RTX 4090, be žaidimo). 0.1.1 diagnostika: `releases/testing/v0.1.1/extra/RENDERING_DIAGNOSTIC.md`.

## Kodėl 0.1.1 nerodė GI

**GI sustodavo po 30 matomų kadrų, nes priėmė tik 64 bitų HDR vaizdo buferį, o žaidimo numatytasis yra 32 bitų.**

| Grandis | 0.1.1 sesija, 2026-12-24 16:17 | |
| --- | --- | --- |
| Modas, šešėliuokliai, HDRP praėjimas | įkelta, praėjimas vykdomas | GYVAI |
| Terrain atlasas (Medium, 2048×4096) | priimtas, 0.1.1 pataisa veikia | GYVAI |
| Vokseliai | 512 segmentų, trūksta 0 | GYVAI |
| Šviesos | 13 naudojamų iš 183 rastų, tarp jų raudona WorkLight | GYVAI |
| Kompozitas | `fault=expected mono one-slice RGBA16F array with one sample`, `draws=0` | GYVAI |

Po šios klaidos GI neveikė iki sesijos pabaigos. Tas pats įvyko ir ankstesnėje 0.1.1 sesijoje.

- `settings.ini`: `hdrcolorbits=32`, `terraintexturedetail=1`, `custom=false` (GYVAI).
- `GraphicsQualityOptions.ResolveHdrColorBits` grąžina 32, jei žaidėjas nepasirinko 64. `PersistentSettings.ApplyHdrColorFormat` tada HDRP nustato R11G11B10 (KODAS).

## Ar kas nors prarasta išskiriant projektą

Ne. Supakuotuose 0.3.17, 0.1.0 ir 0.1.1 DLL ši patikra vienoda, šešėliuoklių paketas taip pat tas pats (SHA-256 `CBA7B912…99A1`). Skyrėsi žaidimo nustatymai:

| | Bendro projekto sesijos, kuriose GI veikė | Dabar |
| --- | --- | --- |
| HDR spalva | 64 bitai (visi 18 išsaugotų 2026-12-22 `settings.ini`; GI kadrai 12-23 žurnaluose su kitu formatu nebūtų įmanomi) | 32 bitai |
| Terrain Texture Detail | High, atlasas 2044×4088 | Medium, atlasas 2048×4096 |

Atkūrus numatytuosius žaidimo nustatymus, suveikė abu apribojimai. Pirmą pašalino 0.1.1, antrą – 0.1.2. 0.3.17 su dabartiniais nustatymais sustotų taip pat (KODAS, žaidime nebandyta).

## Pataisa

- Priimami abu HDRP formatai: R11G11B10 ir RGBA16F. Matavimo tekstūra kuriama tuo pačiu formatu, nes kopija tarp skirtingų formatų neveikia.
- Nustatymą pakeitus žaidimo metu, GI persikuria. Nežinomas formatas rodomas kaip „BLOCKED“ ir bandomas iš naujo.
- Šešėliuokliai nepakeisti. Eye Adaptation ir Natural Vision nepaliesti.

BANDYMAS, 18 scena: prie 32 bitų buferio pridedama 99,4 % tos pačios GI šviesos kaip prie 64 bitų, mėlynos – 98,6 %. Skirtumas atsiranda dėl grubesnio formato apvalinimo. Visi taškai telpa į du saugojimo žingsnius.

## Savininko nuotraukos

Penkios 2026-12-24 nuotraukos padarytos 16:22–16:30, kai GI jau buvo sustojęs. Jose matoma tik žaidimo šviesa ir ekspozicija, todėl GI elgsenos šachtoje jos neparodo. Raudona šviesa sienų nenudažo dėl tos pačios priežasties.

## Gyvi matavimai su 0.1.2-d1

Sąlygos: 4K, 32 bitų HDR, Terrain Medium, Eye Adaptation ir Natural Vision išjungti, GI 1.0x, stovint prie raudonos WorkLight (GYVAI).

| Klausimas | Rezultatas |
| --- | --- |
| Ar GI veikia | taip: `colour=B10G11R11_UFloatPack32`, raudona šviesa ant sienos, lubų ir uolos, išjungus GI dingsta |
| Ar kompozitas prideda tai, ką apskaičiuoja | išmatuota / apskaičiuota 0,993 |
| Ar veikia Trace Distance | taip: apšviestų paviršių 4 langeliai 8 110, 8 – 10 970, 16 – 20 450, 32 – 31 400; ryškumas prie lempos nustoja augti nuo 16 |

GPU kadro laikas stovint, dviejų matavimo ratų vidurkis:

| GI | Kadras | Skirtumas nuo OFF |
| --- | --- | --- |
| OFF | 6,62 ms | |
| 8 spinduliai, 50 % | 8,54 ms | 1,9 ms |
| 8 spinduliai, 100 % | 8,90 ms | 2,3 ms |
| 32 spinduliai, 50 % | 9,27 ms | 2,7 ms |
| 128 spindulių, 50 % | 14,17 ms | 7,6 ms |
| 128 spindulių, 100 % | 14,91 ms | 8,3 ms |

Antras matavimas prie oranžinio augalo, žaidimo langas neaktyvus:

| Nustatymas | Kadrų/s | GPU kadras |
| --- | --- | --- |
| GI OFF | 55,5 | 6,19 ms |
| 8 spinduliai, 50 % | 48,8 | 8,22 ms |
| 32 spinduliai, 50 % | 49,0 | 8,83 ms |
| 128 spindulių, 100 % | 46,3 | 13,49 ms |
| 8 spinduliai + Eye Adaptation | 50,4 | 8,33 ms |
| 8 spinduliai + Eye Adaptation + Natural Vision | 50,0 | 8,39 ms |

60 kadrų/s nepasiekta, bet ir be GI jų buvo 55, nors GPU kadras truko tik 6 ms, taigi riboja ne vaizdo plokštė. Kadras su GI pailgėja panašiai su 8 ir 32 spinduliais. Dalį to gali sudaryti procesoriaus darbas: nepasikeitę blokeliai maždaug kas 13 kadrų būdavo siunčiami iš naujo (KODAS). Ši versija to nebedaro ir rodo procesoriaus laiką. Nauda žaidime dar neišmatuota.

Su 0.1.2-d3, žaidimo langas aktyvus, savininko nustatymai (128 spinduliai, 75 %, Eye Adaptation ir Natural Vision įjungti):

| Situacija | Kadrų/s | GPU kadras |
| --- | --- | --- |
| Stovint prie raudonos lempos | 59,1 | 7,55 ms |
| Ten pat, GI OFF | 60,6 | neišmatuota |
| Ten pat, 8 spinduliai, 50 % | 59,4 | 6,13 ms |
| Einant, 21 s ir 8 s | 58,6 ir 58,0 | 9,4 ir 10,2 ms |
| Einant per urvą ir bazę, 36 s ir 4 s | 42,2 ir 41,0 | 10,6 ir 12,8 ms |

Stovint GI atima apie 1,5 kadro/s. **Stabilūs 60 kadrų/s einant nepasiekti.** GPU laikas ir ten neviršija 13 ms, todėl riboja ne vaizdo plokštė. GI procesoriaus darbas yra 2,4–3,6 ms kadrui. Su 0.1.2-d4 GI einant prie bazės buvo pakaitomis įjungiamas ir išjungiamas: **su GI 58,7 kadro/s (14 s), be GI 60,1 (11 s)**. 

Su 0.1.2-d5 tas pats daryta einant nuo bazės į urvą ir atgal (po 31 s, savininko nustatymai):

| Einant | Su GI | Be GI |
| --- | --- | --- |
| Visas kelias | 54,8 kadro/s | 58,4 |
| Urve, vidurkis | 53,8 | 58,1 |
| Urve, lėčiausia pusė sekundės | 41,7 | 47,9 |
| Urve, pusės sekundės atkarpos, kuriose mažiau nei 50 kadrų/s | 20 % | 3 % |

Taigi urve GI atima apie 4 kadrus/s ir trumpus lėtėjimus daro dažnesnius, tačiau dalis jų yra ir be GI. GPU kadras urve buvo 9–11 ms. Prie salės durų su GI jis trumpai pailgėjo iki 15–18 ms, tada buvo 42–49 kadrai/s. Priežastis neištirta.

## Spalvos, šachta ir žvilgsnio kryptis (0.1.2-d1, GYVAI)

- 29 vietos, kiekvienoje trys vaizdai: su GI, be GI ir „Indirect“. Raudona (WorkLight), violetinė ir oranžinė (augalai) bei žalia (fakelai) netiesioginė šviesa yra savo spalvos.
- Šachta (viršus y 251, dugnas y 176): GI veikia žiūrint ir žemyn, ir aukštyn. Žiūrint aukštyn iš y 227 GI pridėjo apie 31 % šviesos vaizdo viduryje.
- Šachtoje toje pačioje vietoje sukantis (kryptys nuo 2° iki 321°) tiesiogiai apšviestų paviršių skaičius kito mažiau nei 2 %, spindulių pataikymų – mažiau nei 0,2 %. GI nepriklauso nuo žvilgsnio krypties.
- Toliau nei 32 m nuo kameros GI silpsta, o nuo 44 m jos nebėra. Žiūrint iš y 238 žemyn vaizdo viduryje jau galiojo tik 77 % GI.
- Su 0.1.2-d1 šachtoje ir urve daugiausia naudotos 42 šviesos iš 64. Su 0.1.2-d5 prie bazės pasiektos visos 64, vieną kartą dėl ribos netilpo 24.

## Saulė ant bazės grindų

**Priežastis:** pagrindinė bazė yra vientisas modelis be blokelių. GI jos vietoje matė atvirą lauką (žurnale `enclosed=0.00 skyClearance=10`). Žaidimas viduje saulę išjungia, o GI išjungtą saulę grąžina ten, kur mato dangų, todėl ją piešė ant bazės grindų: `sunFactor=0.78`, `sunAdd=0.22` (GYVAI).

- Pataisa: bazės vidų GI atpažįsta pagal paties žaidimo ribas (`IsLocationInBase`) ir ten nieko nepiešia. Su 0.1.2-d3 bazės grindys su GI ir be GI vienodos (GYVAI).
- **Salė už durų:** su 0.1.2-d3 žiūrint iš bazės pro atviras duris jos grindys vis dar nušvisdavo baltai: `sunFactor=0.85`, `sunAdd=1.78` (GYVAI). Salės stogas ir sienos taip pat yra modelis be blokelių. 0.1.2-d4 aplink žaidimo nustatytą salės erdvę (15 × 8 m, z 19–133) prideda vieną neperšviečiamą langelių sluoksnį. Oras ir grindys salėje nepakeisti, todėl lempų šviesa ten atsispindi kaip anksčiau.
- **Tarpas virš durų:** su 0.1.2-d4 žiūrint iš bazės dieną (14 932 saulės apšviesti paviršiai) `sunAdd=0`, matoma salės grindų dalis tamsi su GI ir be GI. Tačiau stovint salėje GI 16 % matomų grindų taškų dar laikė apšviestais (`sunPx=21112`, GYVAI). Virš durų, tarp bazės ribos (y 2) ir stogo (y 7), buvo likęs tarpas. 0.1.2-d5 jį uždaro. Anksčiau pro jį salės grindis pasiekdavo 2161 bandomasis saulės spindulys, dabar nė vienas (BANDYMAS).
- **0.1.2-d5 žaidime (GYVAI):** diena, 17 797 saulės apšviesti paviršiai, durys atidarytos, matomos visos salės grindys. Vaizdo vidurio šviesumas su GI 4,38, be GI 4,37 iš 255, `sunAdd=0`. Nuotrauka: `live-4-saule-saleje.jpg`.
- Stovint pačioje salėje grindys su GI ir be GI buvo vienodos (GYVAI).
- Bazės sienos ir baldai GI negavo ir anksčiau, nes jie nėra blokeliai.

## Mirgantys blokeliai

Vaizde sumuojasi du dalykai: tikras lempų pulsavimas ir spindulių triukšmas. Pulsuoja pačios žaidimo lempos: visos „Indirect“ nuotraukos šviesumas tarp kadrų skyrėsi iki 3,7 karto. GI tą kitimą atkartoja, ir tai yra teisinga. Žemiau pateiktas tik triukšmas: plotelis lyginamas su jo artima aplinka.

**Triukšmo priežastis:** po kiekvieno šviesos pokyčio GI Stability 0,6 s išsijungia aplink ją. 0.1.1 pokyčiu laikė 2 % galios skirtumą ar 10 cm poslinkį, todėl prie mirgančių ir pulsuojančių lempų stabilizavimas beveik neveikdavo.

| Bandymas | Triukšmas (mediana) | |
| --- | --- | --- |
| 0.1.2-d1, 8 / 32 / 128 spinduliai, GI Stability 50 % | 14,3 / 9,9 / 7,7 % | GYVAI |
| 0.1.2-d1, 8 spinduliai, GI Stability 100 % | 16,7 %, stabilizavimas nepadeda | GYVAI |
| 0.1.2-d2, 8 spinduliai, GI Stability 0 / 50 / 100 % | 6,9 / 4,2 / 3,5 %, stabilizavimas veikia | GYVAI |
| 0.1.2-d3, 8 spinduliai, GI Stability 0 / 50 / 100 % | 6,4 / 2,0 / 2,0 % | GYVAI |
| Pastovi šviesa, 8 spinduliai, GI Stability 0 / 50 / 100 % | 7,6 / 3,2 / 1,9 % | BANDYMAS, 14 scena |

d1, d2 ir d3 nufotografuoti skirtingose vietose, todėl lyginti galima tik eilutės viduje arba 50 % su 100 % toje pačioje versijoje. Matas apytikslis: po 5–6 nuotraukas kiekvienam nustatymui.

**0.1.2-d3** pašalina likusias priežastis:

- ARTHER raudona ir žalia lempos mirksi kas 2,1–2,2 s (GYVAI), o d2 riba buvo 2 s. Stabilizavimas 5,5 m aplink ARTHER buvo išjungtas 57 % laiko, dabar 0 % (BANDYMAS).
- Lėtai švytintys augalai, tolygiai pulsuojanti ir siūbuojanti lempa stabilizavimo nebestabdo: 0 % laiko (BANDYMAS).

**Žaidime (0.1.2-d3, GYVAI):** prie raudonos lempos stabilizavimas nebuvo išjungtas nė viename iš 18 kadrų. Atspindėtos šviesos svyravimas dėl lempos pulsavimo buvo 34 % su GI Stability 0 %, 12,5 % su 50 % ir 5,4 % su 100 %.

Kaina: prie pulsuojančios lempos atspindėta šviesa pulsuoja silpniau nei pati lempa. Su GI Stability 0 % ji seka lempą tiksliai.

## Lenktos dėmės ant sienų

„Indirect“ vaizde ant lygios sienos dalyje kadrų matomi aštrūs lenkti ruožai ir žiedai, kiekvieną kartą kitokie. Tamsesnė ir šviesesnė dalis atrodo kaip dviejų laiko momentų mišinys, kai lempa pulsuoja. **Priežastis nenustatyta.** Su 0.1.2-d3 jos matomos tik kai GI Stability 0 %, o su 50 ir 100 % nė viename iš 11 kadrų (GYVAI).

Atmesta:

- GI šešėliuokliai: jie nesaugo ankstesnių kadrų taškų, tik blokų paviršių vertes, todėl lenkto krašto sudaryti neturi iš ko. Ta pati situacija be žaidimo duoda lygų vaizdą, didžiausias šuolis per 4 taškus apie 2 % (BANDYMAS, 20 scena).
- Kelis kadrus maišantis glodinimas: `antialiasing=SubpixelMorphologicalAntiAliasing`, `jitter=0` (GYVAI).
- NVIDIA Smooth Motion: savininko NVIDIA App nustatymuose išjungta (2026-12-24). Kadrų generavimo modulį `nvngx_dlssg.dll` procesas įkelia iš tvarkyklės, bet tai nerodo, kad jis naudojamas.

