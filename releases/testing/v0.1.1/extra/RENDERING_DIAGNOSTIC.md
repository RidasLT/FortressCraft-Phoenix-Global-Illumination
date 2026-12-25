# 0.1.1 vaizdo diagnostika

Žymos: **GYVAI** (žaidimo žurnalas), **KODAS** (perskaityta žaidimo arba modo kode), **BANDYMAS** (skaičiuota be žaidimo). Su 0.1.1 žaidimas dar nepaleistas.

## 1. Kodėl 0.1.0 GI nesimatė

**GI neveikė.** Tai nebuvo per silpna šviesa ar jos pridėjimo prie vaizdo klaida.

| Klausimas | Atsakymas | Įrodymas |
| --- | --- | --- |
| Ar GI buvo įjungtas? | Taip, 1.0x, 8 spinduliai, 50 % | GYVAI, nustatymų failas |
| Ar skaičiavo? | Ne. `blocker atlas`, `draws=0` | GYVAI, dvi sesijos, paskutinė baigta 15:19 |
| Ko trūko? | Blokų tekstūros `TB_diffuse`, iš kurios GI ima blokų spalvas | GYVAI |
| Kodėl? | GI reikalavo tiksliai 2044 × 4088 dydžio. Tokia ji tik su „Terrain Texture Detail“ High. Su Medium žaidimas naudoja suspaustą 2048 × 4096 | KODAS, žaidimo duomenys |
| Kodėl nepadėjo OFF ir ON? | Po pirmos klaidos GI sustodavo visam laikui | GYVAI, KODAS |

Medium yra žaidimo numatytoji reikšmė, todėl klaida pasirodė atstačius grafikos nustatymus. Bendra 0.3.17 turi tą pačią klaidą. Ji nepasireiškė, nes tada buvo High.

Kai 0.1.0 tekstūrą rado, GI veikė: ankstesnėje sesijoje šviesą gavo 857 553 taškai (GYVAI). Toje sesijoje stiprumas buvo tik 0.1x, todėl vaizde galėjo nesimatyti ir tada.

**Pataisyta:** tikrinamos tekstūros proporcijos, ne tikslus dydis. Bloko spalva yra plytelės vidurkis, todėl mažesnė tekstūra tinka. Laikinos klaidos kartojamos.

## 2. Judančios apvalios dėmės

Rastos dvi modo klaidos ir du reiškiniai, kurių šioje versijoje pašalinti negalima.

| Šaltinis | Būsena |
| --- | --- |
| Pasukus kamerą žaidimas išjungia lempas už vaizdo ribų. Grįžus deglas ryškėja 5 s, mašinų lempos auga nuo 0,05 m. GI tai kartojo atspindėtoje šviesoje | **Pataisyta.** BANDYMAS: anksčiau šviesa krisdavo iki 0 %, dabar lieka 100 % |
| ARTHER 0,5 m lemputės mirksi, ir kiekvienas mirktelėjimas išjungdavo GI Stability 33 m spinduliu | **Pataisyta.** BANDYMAS: paveikta 32 m aplinkos dalis sumažėjo nuo 100 % iki 0,5 % |
| Žaidimo tiesioginė mašinų lempų šviesa grįžus pati auga ratu | Lieka. Tai žaidimo šviesa, ji matoma ir su Mod Enabled OFF |
| GI šviesa skaičiuojama 1 m bloko sienai, todėl prie lempos gali matytis nejudanti dėmė | Lieka. Spindulių skaičius to nekeičia (ištirta 0.3.10) |

Taip galima atskirti: jei dėmė juda ir su Mod Enabled OFF, ji yra žaidimo.

## 3. Šachta: žemyn ir aukštyn

Žaidimas deglą, esantį daugiau kaip 24 m aukščiau ar žemiau, palieka tik žiūrint jo link. Todėl GI gavo skirtingas lempas pagal žvilgsnio kryptį.

BANDYMAS: 5 × 5 m šachta, 60 m gylio, 7 deglai. Žaidimas pagal kryptį palieka 5–7 iš 7. Tiesioginė apšvita, kurią GI naudoja sienai, skaičiuota tiesiniais vienetais prieš ekspoziciją:

| | 0.1.0 | 0.1.1 |
| --- | ---: | ---: |
| Didžiausias sienos šviesos trūkumas dėl žvilgsnio krypties | 100 % | 0 % |
| Rezultatas 7 kryptimis nuo −90° iki 90° | skirtingas | identiškas |

Tamsinimo pagal gylį, kamerą ar vietą po žeme nepridėta. Natūralus silpnėjimas su atstumu apskaičiuojamas taip pat, kaip 0.3.13. Dideliu stiprumu (apie 5–8x) sienos atrodo lygios bet kurioje versijoje, todėl vertinkite su 1–2x.

Ribos:

- Žaidimo tiesioginė šviesa ir toliau priklauso nuo krypties. Modas jos nekeičia.
- Mašinų, kambarių ir augalų lempas GI prisimena tik po to, kai žaidimas jas bent kartą nupiešė.
- GI vienu metu naudoja iki 64 lempų. Didelėje bazėje dalis nepatenka.
- Tikros šachtos vaizdas nepatikrintas.

## 4. Metodų apžvalga

| Metodas | Ar jau yra | Nauda čia | Kaina ir rizika | Sprendimas |
| --- | --- | --- | --- | --- |
| Kaupimas laike ir istorijos tikrinimas [1, 2] | Taip, kiekvienai bloko sienai pasaulyje. Atsiradus naujoms sienoms istorija atmetama | Ekrano istorijos perkėlimo nereikia, todėl nėra su juo susijusių šešėlių | – | Palikti |
| Greitesnė reakcija pasikeitus šviesai [2, 3] | Taip, pakitimo sferos | Sferos buvo per didelės | Jokios GPU kainos | **Pataisyta** |
| SVGF, dispersijos valdomas filtras [1] | Ne | Maža: triukšmas yra bloko sienose, ne ekrano taškuose | Autoriai nurodo apie 10 ms 1920 × 1080. Didelis darbas, galimas detalių praradimas | Nedaryti |
| Kraštus saugantis filtras [4] | Taip, Softness: tik toje pačioje plokštumoje, su vietiniu nuolydžiu | – | – | Palikti |
| Stabilūs pasaulio zondai, DDGI [3] | Iš dalies: GI jau laikomas pasaulyje | Galėtų sulyginti 1 m pakopas | Nauji šešėliuokliai, atmintis, šviesos prasiskverbimo rizika | Pasiūlymas |
| Dviejų lygių talpykla, GI-1.0 [5] | Pasaulio lygis yra, ekrano lygio nėra | Smulkesnės detalės prie lempų, tikrasis 1 m dėmių sprendimas | Autoriai nurodo 3,5–4,2 ms 1080p su RX 6900 XT. Didžiausias darbas | Pasiūlymas |
| Unity HDRP ekrano erdvės GI [6] | Žaidime išjungta | Nedidelė: be spindulių sekimo mato tik ekrane esančią geometriją | Rezultatas priklausytų nuo kameros | Nedaryti |
| Lempos už ekrano ribų | Taip, bet sąrašas ėjo iš žaidimo | Didelė | Maža CPU kaina | **Pataisyta** |
| Šviesos prasiskverbimas pro sienas | Tikrinama kiekvienam spinduliui per blokus | – | Objektai, kurie nėra blokai, šviesos nestabdo | Palikti |
| Spalvos pernešimas | Taip, iš blokų ir vaizdo spalvų | Tikslumas priklauso nuo tekstūros vidurkio | – | Palikti |

[1] Schied ir kt., *Spatiotemporal Variance-Guided Filtering*, HPG 2017, [santrauka](https://research.nvidia.com/publication/2017-07_spatiotemporal-variance-guided-filtering-real-time-reconstruction-path-traced). Visas straipsnis neperskaitytas, remtasi santrauka.
[2] Schied, Peters, Dachsbacher, *Gradient Estimation for Real-Time Adaptive Temporal Filtering*, HPG 2018, [autorių puslapis](https://momentsingraphics.de/HPG2018.html).
[3] Majercik ir kt., *Scaling Probe-Based Real-Time Dynamic Global Illumination for Production*, [arXiv 2009.10796](https://ar5iv.arxiv.org/html/2009.10796).
[4] Dammertz ir kt., *Edge-Avoiding À-Trous Wavelet Transform*, HPG 2010, [Eurographics](https://diglib.eg.org/handle/10.2312/EGGH.HPG10.067-075?show=full). Remtasi santrauka.
[5] Boissé ir kt., *GI-1.0*, [arXiv 2310.19855](https://ar5iv.labs.arxiv.org/html/2310.19855).
[6] Unity, [HDRP 17 Screen Space Global Illumination](https://docs.unity3d.com/Packages/com.unity.render-pipelines.high-definition@17.0/manual/Override-Screen-Space-GI.html).

Abu pasiūlymai reikalauja naujų šešėliuoklių ir Unity surinkimo, todėl jiems reikia atskiro leidimo.

## 5. Pataisų rizika

- Lempa, kurią žaidimas išjungė, kol į ją nežiūrėjote, GI vaizde gali likti iki maždaug 1 s po to, kai į ją pažvelgsite.
- Prisimenamų lempų daugėja, todėl 64 lempų riba gali būti pasiekta dažniau, o vienam GI kadrui gali tekti daugiau darbo.
