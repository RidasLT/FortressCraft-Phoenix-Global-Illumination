# Phoenix Global Illumination · pakeitimai

## 0.1.5 (2026-12-25, stabili)

**Adaptive Light Glare: švytintys augalai iš arti neakina**

- Nauja atskira dalis Eye Adaptation skiltyje. Numatyta **OFF**. Kol išjungta, vaizdas toks pat kaip 0.1.4.
- Prie švytinčio augalo priėjus, jo akinantis švytėjimas palaipsniui mažėja, todėl vėl matyti augalo spalva ir raštas. Nutolus švytėjimas grįžta.
- **Glare Reduction** (0–100 %, numatyta 70 %): kiek akinančios dalies nuimama prie pat augalo. 0 % – originalas.
- **Activation Distance** (3–20 m, numatyta 10 m): nuo kokio atstumo švytėjimas pradeda mažėti.
- Mažinama pagal tai, kas matyti ekrane, įskaitant žaidimo Brightness ir Gamma nustatymus. Todėl ir ties 100 % augalas lieka švytintis, ne užgesęs.
- Švytinčio grybo (Glow Shroom) dėmės ties 100 % tokio ryškumo, kokį pasirinkote žaidime.
- Silpnai švytintys augalai, kurie neakina, nekeičiami.
- Veikia visų spalvų augalus, kiekvieną atskirai. Nekeičia augalo lempos, saulės, lempų, mašinų, glowstick, Bloom ir ekspozicijos.
- Nepriklauso nuo Eye Adaptation ir Natural Vision: veikia ir jiems esant išjungtiems.
- Augalų augintuvuose (Grower) neliečia.

**Live Message: nauja vieta ir būsenos juostelė**

- Pranešimas dabar yra ekrano apačios centre, iškart virš įrankių juostos. Ilgesnis pranešimas plečiasi aukštyn. Tekstas didesnis.
- Prie kiekvieno atsakymo parašytas jo mygtukas, pvz., `NUM 1 — Pasiruošęs`, o kai kamera užrakinta, matosi `NUM 0 — Atrakinti kamerą`. Rodomi tik tuo metu veikiantys mygtukai.
- Live Tuning metu po pranešimu matosi maža būsenos juostelė: LIVE ACTIVE, LIVE PAUSED, WAITING FOR OWNER, TEST RUNNING, STAY STILL arba TEST COMPLETED. Išjungus Live Tuning, ji dingsta.
- Kai atidarytas inventorius, mašinos langas ar žaidimo pauzė, pranešimas ir juostelė pasislepia, o skaičių mygtukai neatsako. NUM 0 veikia visada.
- Matavimų nuotraukose nėra nei pranešimo, nei juostelės.

**Share Settings: seni kodai vėl tinka**

- Priimami visi 0.1.0–0.1.4 kodai (`PGI1-…`, `PGI2-…`): ALL, GI ir EYE.
- Ko sename kode nebuvo, tas gauna numatytąją reikšmę: GI Light Falloff 0 %, Adaptive Light Glare OFF, Glare Reduction 70 %, Activation Distance 10 m. Peržiūroje tokios eilutės pažymėtos „(default)“.
- Nauji kodai prasideda `PGI3-…`. Senesnės versijos jų neperskaitys.
- Senesnio sujungto modo `PUG1-…` kodai ir toliau nepriimami.

**Kita**

- Pakete yra diegimo instrukcija `INSTALL.txt` lietuvių ir anglų kalbomis.
- Live Tuning įraše matyti ir procesoriaus laikas: pagrindinės gijos, jos laukimo ir piešimo gijos.

**Nepakeista:** šešėliuoklių rinkinys, GI, Eye Adaptation, Natural Vision ir jūsų esami nustatymai.

## 0.1.4 (testuojama)

**GI Light Falloff: atspindėta šviesa silpsta tolstant**

- Nauja Global Illumination eilutė, 0–100 %, numatyta 0 %. Su 0 % vaizdas toks pat kaip 0.1.3.
- Pirmus 3 m nuo atspindėjusio paviršiaus šviesa lieka visa, toliau palaipsniui silpsta: su 50 % per pusę kas 8 m, su 100 % kas 4 m. Prie lempos vaizdas beveik nesikeičia, tolimos sienos ir lubos tamsėja.
- Veikia tik atspindžius. Pačios žaidimo šviesos, ekspozicijos ir kameros atstumo nenaudoja.
- Kad poveikis matytųsi, Trace Distance turi būti ilgesnis, pvz., 16–32.
- Vaizdo plokštei darbo mažiau: 4K, 128 spinduliai, Trace Distance 32 – GI 6,6 ms su 0 %, 5,6 ms su 50 %, 4,7 ms su 100 %. Kadrų per sekundę nepadaugėjo.
- Išsaugoma su kitais nustatymais, veikia su Share Settings ir Restore Game Defaults.
- **Dalijimosi kodai:** seni `PGI1-ALL` ir `PGI1-GI` kodai nebetinka, nes nustatymų sąrašas pasikeitė. Nusikopijuokite juos iš naujo. `PGI1-EYE` kodai tinka.

**Live Tuning: pranešimai ir atsakymai žaidime**

- Live Message: Claude pranešimas rodomas žaidimo ekrane, kairiau misijų sąrašo. Spalvos: mėlyna – informacija, geltona – reikia jūsų veiksmo, žalia – pavyko, raudona – svarbu.
- Live Response: į klausimą atsakoma klavišais **NUM 1**, **NUM 2** ar **NUM 3**. Kamera nepajuda ir niekas nepastatoma, nes pelė lieka žaidimui. Kai meniu atidarytas, atsakymą galima ir spustelėti.
- **NUM .** uždaro pranešimą. Uždarytas ar per ilgai neatsakytas klausimas niekada nelaikomas sutikimu.
- Matavimų nuotraukose pranešimo nėra: prieš kiekvieną jis paslepiamas.

**Stay Still**

- Nauja Diagnostics eilutė: Live Tuning metu užrakina ėjimą ir kamerą. Žaidimas nesustoja.
- **NUM 0** atrakina bet kada. Jei tuo metu vyko matavimas, jis nutraukiamas ir pažymimas kaip nutrauktas.
- Matavimo užraktas ir Stay Still veikia kartu: pasibaigus matavimui, jūsų įjungtas Stay Still lieka.
- Užraktas nusiima išjungus Live Tuning ar modą, sustabdžius (STOP), pasibaigus laikui, nutrūkus ryšiui, išėjus iš pasaulio ar įvykus klaidai.

**NUM \* Live Tuning metu**

- Dabar atidaro meniu ir sustabdo seansą, kol meniu atidarytas: grąžinamos pradinės reikšmės, o matavimas nutraukiamas. Uždarius meniu seansas tęsiasi. Anksčiau NUM \* seansą baigdavo.
- Seansas baigiamas eilute Live Tuning OFF.

**Būsena be klausinėjimo**

- Modas įrašo savo versiją ir pasaulio būseną į mažą vietinį failą, tik jai pasikeitus. Todėl nebereikia rašyti „įdiegta, įjungta“.

**Nepakeista:** šešėliuoklių rinkinys, Eye Adaptation, Natural Vision ir jūsų esami nustatymai.

## 0.1.3 (2026-12-24, testuojama)

**Vaikščiojimas su atidarytu meniu**

- Dešinysis pelės mygtukas perjungia tarp meniu ir žaidimo. Vaikštant meniu lieka matomas, galima eiti, šokinėti ir dairytis, o statyti, kasti ir naudoti mašinų negalima. Dar kartą paspaudus pelė grįžta į meniu.
- Tempiant slankiklį dešinysis mygtukas neveikia, todėl kamera netyčia nepajuda.

**Judėjimo užraktas matavimams**

- Live Tuning gali užrakinti judėjimą, bet tik vieno matavimo laikui ir ne ilgiau kaip 120 s. Ekrane rodomas užrašas. Užraktas nuimamas pasibaigus matavimui, paspaudus NUM \*, išjungus Live Tuning ar modą ir išėjus iš pasaulio.

**Global Illumination siekia toliau**

- Netiesioginė šviesa silpsta nuo 40 m ir baigiasi ties 52 m. Anksčiau silpo nuo 32 m ir baigdavosi ties 44 m. Vaizdo plokštės darbas ir atmintis nepadidėjo.

**Mažiau darbo procesoriui**

- Nepasikeitusios blokelių atkarpos nebeskaičiuojamos iš naujo. Nuo d2 tai galioja ir atkarpoms su rūdomis, kurių yra beveik visur.
- Pasislinkus GI langui, blokeliai perkeliami greičiau, o lempų komponentų nebeieškoma kiekviename kadre (d2).
- Diagnostikos tekstai kuriami tik tada, kai rašomi į žurnalą, o ne kiekviename kadre.

**Diagnostika**

- Naujos eilutės: kadrai per sekundę, GI laikas vaizdo plokštėje ir procesoriuje, naudojami spinduliai ir raiška, šviesų skaičius, aprėptis, HDR buferio tipas. Ko išmatuoti neįmanoma, rodoma N/A.
- „Sun / exposure“ eilutėje nebėra iškraipytų simbolių.

**Nepakeista:** šešėliuoklių rinkinys, Eye Adaptation ir Natural Vision, išsaugoti nustatymai, numatytosios reikšmės ir `PGI1-…` kodai.

## 0.1.2 (2026-12-24, testuojama)

**Numatytoji žaidimo HDR spalva nebestabdo Global Illumination**

- 0.1.1 GI sustodavo po 30 kadrų, kai žaidimo HDR spalva buvo 32 bitų, o tai yra žaidimo numatytoji reikšmė. GI priėmė tik 64 bitų vaizdo buferį. Dabar tinka abu.
- Tas pats apribojimas buvo ir bendrame 0.3.17. Ten GI veikė, nes tuo metu žaidime buvo pasirinkti 64 bitai.
- HDR spalvą pakeitus žaidimo metu, GI persikuria, užuot sustojęs iki žaidimo paleidimo iš naujo.
- Klaidos tekstas nurodo tikrą buferio tipą, o diagnostikos patikra pritaikyta ir 32 bitų tikslumui.

**GI Stability veikia ir prie mirgančių, pulsuojančių bei siūbuojančių šviesų**

- Iki šiol GI Stability kiekvieną 2 % šviesos pokytį ar 10 cm poslinkį laikė nauja šviesa ir 0,6 s aplink ją išsijungdavo. Tarp švytinčių augalų, prie grąžto be energijos ar šalia ARTHER ji beveik neveikdavo, todėl spindulių triukšmas buvo matomas net su 100 %.
- Dabar ją trumpam sustabdo tik staigus šuolis: įjungimas, išjungimas, ryškus pritemdymas, nešama ar greitai pasukta lempa. Lėtą kitimą ir nuolatinį mirgėjimą netiesioginė šviesa seka suvidurkintą. Pačios žaidimo lempos pulsuoja kaip anksčiau.

**Bazėje ir jos salėje GI nebešviečia grindų saule**

- Pagrindinė bazė žaidime nėra sudaryta iš blokelių, todėl GI jos vietoje matė atvirą lauką ir ant grindų piešė saulę, kurią pats žaidimas viduje išjungia. Dabar bazės vidus atpažįstamas pagal paties žaidimo ribas.
- Ta pati klaida buvo žiūrint iš bazės pro atviras duris: salės už durų grindys nušvisdavo baltai. Salės stogas ir sienos taip pat nėra blokeliai. Dabar GI žino, kad salė uždengta, o lempų šviesa joje ir toliau atsispindi. Žemė aplink salę lieka apšviesta.

**Mažiau darbo procesoriui**

- Nepasikeitę blokeliai nebesiunčiami į vaizdo plokštę iš naujo. Anksčiau 4 MB buvo siunčiami maždaug kas 13 kadrų, net stovint vietoje.

**Diagnostika**

- Žurnalas nurodo tikrą vaizdo glodinimo ir skalavimo režimą po GI, Live Tuning – GI procesoriaus laiką.

## 0.1.1 (2026-12-24, testuojama)

**Terrain Texture Detail nebestabdo Global Illumination** (žaidime GI vis tiek nesimatė, žr. 0.1.2)

- 0.1.0 GI sustodavo visam laikui, kai žaidimo „Terrain Texture Detail“ nebuvo High. Dabar tinka visi šio nustatymo lygiai.
- Laikinai sustojęs GI pats bando iš naujo (po 1, 2, 4 … 30 s). GI OFF ir ON bando iš karto.
- Pakeitus ekrano raišką GI persikuria, užuot sustojęs.
- Kai GI blokuojamas, meniu parodo priežastį.

**Stabilesnė netiesioginė šviesa**

- Netiesioginė šviesa nebepriklauso nuo to, kur žiūrite. Žaidimas už vaizdo ribų esančias lempas išjungia, o grįžus degloms jas ryškina 5 s. GI dabar jas prisimena.
- Mažos mirksinčios lemputės nebeišjungia GI Stability visoje aplinkoje.

**Valdymas**

- **Mod Enabled** ON/OFF meniu viršuje. OFF sustabdo GI skaičiavimus, Eye Adaptation, Natural Vision ir Live Tuning. Nustatymai lieka, būsena išsaugoma.
- Išsaugoti Eye Adaptation ir Natural Vision nustatymai įsijungia įėjus į pasaulį. Meniu atidaryti nebereikia.

**Meniu**

- Mažesnis ir pritaikytas 1080p, 1440p ir 4K.
- Išlieka atidarytas po Alt+Tab ir sumažinimo. Prisimena skiltį ir kiekvienos skilties slinktį.
- Pakeitus kamerą ar žaidimui atkūrus sąsają meniu nebeužsidaro.

**Nepakeista:** šešėliuoklių rinkinys, Eye Adaptation ir Natural Vision skaičiavimai, slankikliai, ribos, numatytosios reikšmės, `PGI1-…` kodai.

## 0.1.0 (2026-12-24, testuojama)

Pirmoji savarankiška versija, perkelta iš bendros 0.3.17.
