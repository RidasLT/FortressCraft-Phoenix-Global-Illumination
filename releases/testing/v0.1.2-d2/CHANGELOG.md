# Phoenix Global Illumination · pakeitimai

## 0.1.2 (2026-12-24, testuojama)

**Numatytoji žaidimo HDR spalva nebestabdo Global Illumination**

- 0.1.1 GI sustodavo po 30 kadrų, kai žaidimo HDR spalva buvo 32 bitų, o tai yra žaidimo numatytoji reikšmė. GI priėmė tik 64 bitų vaizdo buferį. Dabar tinka abu.
- Tas pats apribojimas buvo ir bendrame 0.3.17. Ten GI veikė, nes tuo metu žaidime buvo pasirinkti 64 bitai.
- HDR spalvą pakeitus žaidimo metu, GI persikuria, užuot sustojęs iki žaidimo paleidimo iš naujo.
- Klaidos tekstas nurodo tikrą buferio tipą, o diagnostikos patikra pritaikyta ir 32 bitų tikslumui.

**GI Stability veikia ir prie mirgančių lempų**

- Iki šiol GI Stability kiekvieną lempos galios pokytį laikė nauja šviesa ir 0,6 s aplink ją išsijungdavo. Prie mirgančios lempos (pvz., grąžto, kuriam trūksta energijos) ji neveikdavo niekada, todėl blokeliai mirgėjo net su 100 %.
- Dabar nuolat mirganti lempa stabilizavimo nebestabdo: netiesioginė šviesa seka jos vidutinę galią. Vienkartinis įjungimas, išjungimas ar pritemdymas matomas iškart, kaip anksčiau.

**Diagnostika**

- Žurnalas nurodo tikrą vaizdo glodinimo ir skalavimo režimą po GI.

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
