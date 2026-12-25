# Nuotraukos

**Projekto autorius: Ridas**

Optimizuotos kopijos be metaduomenų. Originalai nepakeisti ir lieka autoriaus kompiuteryje. Žaidimo vaizdai yra iš FortressCraft Phoenix 1.00d, 3840 × 2160, RTX 4090. Jie apkarpyti, sumažinti ir su užrašais, spalvos nekeistos.

## Reklaminiai paveikslai ir eskizai (ne žaidimo nuotraukos)

| Failas | Kas tai |
| --- | --- |
| `artwork/phoenix-gi-workshop-cover.jpg` | Pagrindinis viršelis |
| `artwork/phoenix-gi-showcase-02.jpg` | Antras reklaminis paveikslas. Apatinėje poroje matyti Global Illumination poveikis, nors juostoje parašyta Adaptive Light Glare |
| `artwork/concept-menu.jpg`, `artwork/concept-eye-adaptation.jpg` | Meniu eskizai. Skaičiai juose sugalvoti, tai ne matavimai ir ne tikro meniu nuotraukos |

## Žaidimo nuotraukos

| Failas | Rodo | Versija | Sąlygos |
| --- | --- | --- | --- |
| `gameplay/01-gi-off-on.jpg` | Raudona lempa urve, GI OFF ir ON | 0.1.2-d3 | GI Intensity 1,0x, Trace Distance 32 |
| `gameplay/02-gi-on-cave.jpg` | Urvas su švytinčiais augalais, GI ON | 0.1.2-d3 | tos pačios |
| `gameplay/03-gi-red-lamp.jpg` | Raudona šviesa ant sienų, GI OFF ir ON | 0.1.2-d3 | GI 1,0x, Eye Adaptation ir Natural Vision OFF |
| `gameplay/04-gi-violet-plant.jpg` | Violetinis augalas, GI OFF ir ON | 0.1.2-d3 | tos pačios |
| `gameplay/05-gi-green-torch.jpg` | Žalia šviesa, GI OFF ir ON | 0.1.2-d3 | tos pačios |
| `gameplay/06-glare-violet-plant.jpg` | Adaptive Light Glare OFF ir 100 % | 0.1.5 | GI ON |
| `gameplay/07-glare-mushroom.jpg` | Švytintis grybas: OFF, 50 % ir 100 % | 0.1.5 | GI ON |
| `gameplay/08-eye-adaptation-natural-vision.jpg` | Eye Adaptation ir Natural Vision kartu, OFF ir ON | 0.1.5-d4 | GI ON, Adaptive Light Glare 100 % |
| `gameplay/09-gi-light-falloff.jpg` | GI Light Falloff 0 % ir 100 % | 0.1.4-d2 | GI Intensity 1,0x, Trace Distance 32 |

## Techninių testų nuotraukos

| Failas | Testas ir tikslas | Versija | Radinys |
| --- | --- | --- | --- |
| `testing/01-gi-stability-0-50-100.jpg` | GI Stability 0, 50 ir 100 %, po 6 kadrus. Ar triukšmas mažėja prie pulsuojančios lempos | 0.1.2-d3, LIVE | Triukšmas 6,4 / 2,0 / 2,0 %. Vieno kadro nuotraukos nėra (juodas langelis) |
| `testing/02-indirect-view-edges.jpg` | Tos pačios vietos kadrai diagnostikai. Ieškota lenktų kraštų ant lygios sienos | 0.1.2-d1, LIVE | Kraštai matyti, priežastis nenustatyta. Vėliau rasti tik su GI Stability 0 % |
| `testing/03-sun-in-hall-before-after.jpg` | Saulė ant salės grindų prieš pataisymą ir po jo | 0.1.2-d3 ir d5, LIVE | Klaida ištaisyta d5 |
| `testing/04-falloff-live-0-100.jpg` | GI Light Falloff 0 ir 100 %, kamera užrakinta | 0.1.4-d2, LIVE | Tolimi paviršiai tamsesni, šuolių nėra |
| `testing/05-glare-mushroom-too-dark-d3.jpg` | Adaptive Light Glare grybui, OFF ir 100 % | 0.1.5-d3, LIVE | **Nepavykęs žingsnis:** grybas per tamsus. Ištaisyta 0.1.5 |
| `testing/06-glare-steps-d3.jpg` | Glare Reduction 0–100 % violetiniam augalui | 0.1.5-d3, LIVE | Ryškumas mažėja palaipsniui, augalas lieka švytintis |
| `testing/07-gpu-falloff-tunnel-0-50-100.jpg` | GPU regresijos 21 scena, tunelis, 0, 50 ir 100 % | 0.1.5, OFFLINE | Dėsnis atitinka tikslų skaičiavimą |
| `testing/08-gpu-regression-scenes.jpg` | GPU regresijos 4, 5 ir 3 scenos: urvas, durys, smėlis ir sniegas | 0.1.5, OFFLINE | Visos scenos: 290 patikrinimų, 0 klaidų |

GPU regresijos vaizdas turi keturias dalis: tiesioginė, krintanti atspindėta, atsispindėjusi ir galutinė šviesa. Tai mūsų šešėliuoklių rezultatas testinėje scenoje, ne žaidimo vaizdas.

**Ko nėra:** tikro nustatymų meniu nuotraukos ir Natural Vision atskirai. Jų nesugalvojome ir žaidimo dėl jų neleidome.
