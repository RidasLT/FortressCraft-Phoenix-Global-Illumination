# 🔶 FortressCraft Phoenix — Global Illumination

[English](README.md) | **Lietuvių**

<p align="center">
  <img src="docs/images/artwork/phoenix-gi-workshop-cover.jpg" alt="Phoenix Global Illumination viršelis (reklaminis paveikslas)" width="560">
</p>

FortressCraft Phoenix apšvietimo modas. Jis prideda atspindėtą šviesą, natūralų akių prisitaikymą prie tamsos ir sumažina akinantį švytinčių augalų ryškumą. Šioje saugykloje yra programos kodas, testai, tyrimai, dokumentai ir stabilūs paketai.

**Projekto autorius: Ridas**

| | |
| --- | --- |
| Stabili versija | **0.1.5**: Development ir Public Edition |
| Žaidimas | FortressCraft Phoenix 1.00d Early Access, Unity 6000.2.7f2, HDRP 17.2 |
| Atsisiųsti | [GitHub Releases](https://github.com/RidasLT/FortressCraft-Phoenix-Global-Illumination/releases) |
| Steam Workshop | [Phoenix Global Illumination](https://steamcommunity.com/sharedfiles/filedetails/?id=3862933689) |
| Dokumentai | [docs/README.md](docs/README.md) |

## Turinys

- [📌 Projekto būsena](#-projekto-būsena)
- [✨ Pagrindinės funkcijos](#-pagrindinės-funkcijos)
- [🔬 Kūrimo ir diagnostikos funkcijos](#-kūrimo-ir-diagnostikos-funkcijos)
- [🖼️ Vaizdų galerija](#️-vaizdų-galerija)
- [🏗️ Projekto architektūra](#️-projekto-architektūra)
- [📂 Projekto struktūra](#-projekto-struktūra)
- [🖥️ Testavimo kompiuteris](#️-testavimo-kompiuteris)
- [🧪 Testavimo sąlygos](#-testavimo-sąlygos)
- [📊 Našumas ir testavimo rezultatai](#-našumas-ir-testavimo-rezultatai)
- [📥 Atsisiuntimas ir diegimas](#-atsisiuntimas-ir-diegimas)
- [🎮 Valdymas](#-valdymas)
- [🛠️ Kompiliavimas iš programos kodo](#️-kompiliavimas-iš-programos-kodo)
- [📦 Projekto versijos](#-projekto-versijos)
- [⚠️ Žinomi apribojimai](#️-žinomi-apribojimai)
- [🗺️ Tolesnis vystymas](#️-tolesnis-vystymas)
- [👤 Projekto autorius](#-projekto-autorius)

## 📌 Projekto būsena

| Dalis | Būsena |
| --- | --- |
| 0.1.5 Development Edition | ✅ Stabili, patikrinta žaidime ir patvirtinta 2026-12-25 |
| 0.1.5 Public Edition | ✅ Stabili, patikrinta žaidime ir patvirtinta 2026-12-25 |
| Kūrimas | ⏸️ Laikinai sustabdytas po 0.1.5 |
| Stabilūs 60 kadrų/s 4K raiška | ❌ Nepasiekta |

Išsamiau: [PROJECT_STATUS.md](PROJECT_STATUS.md). Kaip tęsti: [PROJECT_RESUME.md](PROJECT_RESUME.md).

## ✨ Pagrindinės funkcijos

Po pirmo įdiegimo visi efektai išjungti. Įjunkite tuos, kurių norite.

| Funkcija | Ką daro |
| --- | --- |
| 🌐 **Global Illumination** | Šviesa atsispindi nuo blokų ir nudažo aplinką savo spalva. Skaičiuojama blokų pasaulyje iki 52 m aplink žaidėją |
| 💡 **GI Light Falloff** | Atspindėta šviesa silpsta tolstant, 0–100 % |
| 👁️ **Eye Adaptation** | Tamsoje vaizdas palaipsniui pašviesėja, šviesoje grįžta |
| 🌙 **Natural Vision** | Tamsoje mažiau spalvų, išėjus į šviesą trumpai akina. Veikia kartu su Eye Adaptation |
| 🌟 **Adaptive Light Glare** | Priėjus prie švytinčio augalo vėl matyti jo spalva ir raštas |
| 🔆 **Glare Reduction** | Kiek akinančios šviesos nuimama, 0–100 % |
| 📏 **Activation Distance** | Nuo kokio atstumo akinimas pradeda mažėti, 3–20 m |
| 🎛️ **Graphics Settings** | GI stiprumas, 8–128 spinduliai, 50–100 % raiška, atstumas, švelnumas ir stabilumas |
| 🔗 **Share Settings** | Nustatymų kodas, kurį galima nusikopijuoti ir perduoti kitam |
| 🔄 **Restore Game Defaults** | Grąžina šio modo nustatymus į pradinius |
| 🚀 **Automatic initialization** | Išsaugoti nustatymai įsijungia kartu su pasauliu |
| 💾 **Settings persistence** | Nustatymai lieka paleidus žaidimą iš naujo |
| 🧭 **Improved menu and input** | Meniu prisimena vietą, su juo galima vaikščioti. **Mod Enabled** išjungia visą modą neprarandant nustatymų |

## 🔬 Kūrimo ir diagnostikos funkcijos

Jos yra **tik Development Edition**. Public Edition šio kodo neturi pačiame DLL faile.

| Funkcija | Ką daro |
| --- | --- |
| 🧪 **Live Tuning** | Kūrimo įrankis kompiuteryje keičia leistinus nustatymus veikiančiame žaidime. Įjungia tik žaidėjas, kaskart ranka |
| 💬 **Live Message** | Testo pranešimai žaidimo ekrane |
| 🔢 **Live Response** | Atsakymai skaičių klaviatūra, neišeinant iš žaidimo |
| 🔒 **Stay Still** | Užrakina ėjimą ir kamerą, kad vaizdus būtų galima palyginti |
| 🔍 **Automated visual comparisons** | Ta pati vieta su dviem reikšmėmis ir vaizdo matavimas |
| 📸 **Screenshot capture** | Žaidimo kadras be pranešimų ir visos to momento reikšmės |
| ⏱️ **Performance measurements** | Kadrų, GPU ir procesoriaus laiko įrašas |
| 🗂️ **Session management** | Kiekvienas seansas turi vardą, būseną ir laiko ribas |
| ↩️ **Automatic restoration** | Seansui pasibaigus grįžta pradinės reikšmės |
| 🛑 **Emergency STOP** | NUM 0 iškart atrakina žaidėją, STOP baigia seansą |

Kaip tai veikia: [LIVE_TUNING_ARCHITECTURE.md](docs/technical/LIVE_TUNING_ARCHITECTURE.md).

## 🖼️ Vaizdų galerija

Tikros žaidimo nuotraukos, 4K, RTX 4090. Jos apkarpytos ir sumažintos, spalvos nekeistos. Versijos ir sąlygos: [docs/images/README.md](docs/images/README.md).

**Global Illumination, OFF ir ON**

![Raudona lempa urve, Global Illumination išjungta ir įjungta](docs/images/gameplay/01-gi-off-on.jpg)

**Adaptive Light Glare: OFF, 50 % ir 100 %**

![Švytintis grybas, trys Glare Reduction reikšmės](docs/images/gameplay/07-glare-mushroom.jpg)

| Urvas su GI | Violetinis augalas, Glare OFF ir 100 % |
| --- | --- |
| ![Urvas su švytinčiais augalais](docs/images/gameplay/02-gi-on-cave.jpg) | ![Violetinis augalas](docs/images/gameplay/06-glare-violet-plant.jpg) |
| **Eye Adaptation ir Natural Vision, OFF ir ON** | **GI Light Falloff 0 ir 100 %** |
| ![Eye Adaptation ir Natural Vision](docs/images/gameplay/08-eye-adaptation-natural-vision.jpg) | ![GI Light Falloff](docs/images/gameplay/09-gi-light-falloff.jpg) |

<details>
<summary>Daugiau žaidimo nuotraukų</summary>

![Raudona šviesa ant sienų, GI OFF ir ON](docs/images/gameplay/03-gi-red-lamp.jpg)
![Violetinis augalas, GI OFF ir ON](docs/images/gameplay/04-gi-violet-plant.jpg)
![Žalia šviesa, GI OFF ir ON](docs/images/gameplay/05-gi-green-torch.jpg)

</details>

<details>
<summary>Techninių testų nuotraukos</summary>

**GI Stability 0, 50 ir 100 %** (0.1.2-d3, žaidime). Triukšmas sumažėjo nuo 6,4 iki 2,0 %.
![GI Stability palyginimas](docs/images/testing/01-gi-stability-0-50-100.jpg)

**Lenkti kraštai diagnostikos vaizde** (0.1.2-d1, žaidime). Priežastis nenustatyta.
![Diagnostikos kadrai](docs/images/testing/02-indirect-view-edges.jpg)

**Saulė ant salės grindų** (0.1.2-d3 klaida ir 0.1.2-d5 pataisymas, žaidime).
![Prieš pataisymą ir po jo](docs/images/testing/03-sun-in-hall-before-after.jpg)

**GI Light Falloff 0 ir 100 %** (0.1.4-d2, žaidime, kamera užrakinta).
![GI Light Falloff teste](docs/images/testing/04-falloff-live-0-100.jpg)

**Nepavykęs žingsnis** (0.1.5-d3, žaidime): ties 100 % grybas per tamsus. Ištaisyta 0.1.5.
![Per tamsus grybas](docs/images/testing/05-glare-mushroom-too-dark-d3.jpg)

**Glare Reduction žingsniai** (0.1.5-d3, žaidime).
![Glare Reduction žingsniai](docs/images/testing/06-glare-steps-d3.jpg)

**GPU regresija, tunelis su Falloff 0, 50 ir 100 %** (0.1.5, testinė scena, ne žaidimas).
![GPU regresijos tunelis](docs/images/testing/07-gpu-falloff-tunnel-0-50-100.jpg)

**GPU regresija: urvas, durys, smėlis ir sniegas** (0.1.5, testinės scenos, ne žaidimas).
![GPU regresijos scenos](docs/images/testing/08-gpu-regression-scenes.jpg)

</details>

**Reklaminis paveikslas** (ne žaidimo nuotrauka):

<p align="center">
  <img src="docs/images/artwork/phoenix-gi-showcase-02.jpg" alt="Antras reklaminis paveikslas" width="420">
</p>

Tikro nustatymų meniu nuotraukos dar nėra.

## 🏗️ Projekto architektūra

```mermaid
flowchart TD
    L["Žaidimo modų įkroviklis<br/>FortressCraftMod"] --> M["Mod.cs<br/>paleidimas, kameros įvykiai, Mod Enabled"]
    M --> U["Meniu<br/>UI Toolkit, NUM *"]
    U <--> S["Nustatymai<br/>failai, Share Settings, Restore"]
    S --> G["Global Illumination"]
    S --> E["Eye Adaptation ir Natural Vision"]
    S --> A["Adaptive Light Glare"]
    W["Blokų langas 128³ ir iki 64 lempų"] --> G
    F["GI Light Falloff"] --> G
    G --> C["Compute shaders<br/>Direct → Gather → Smooth → Trace"]
    C --> K["Composite: GI pridedama prie žaidimo vaizdo"]
    E --> X["HDRP ekspozicija ir spalvų kreivės,<br/>tik šiai kamerai"]
    A --> P["Artimo augalo švytėjimas"]
    K --> H["Unity HDRP kadras"]
    X --> H
    P --> H
    D["Diagnostika ir Live Tuning<br/>tik Development Edition"] -. "leistini nustatymai" .-> S
    T["tools/PhoenixLive<br/>kompiuterio įrankis"] -. "vietiniai failai" .-> D
```

- **Šviesa skaičiuojama pasaulyje, ne ekrane.** Todėl ji nesikeičia pasukus kamerą.
- **Šešėliuoklės** yra iš anksto parengtame Unity rinkinyje, kuris nesikeitė nuo 0.3.13.
- **Dvi versijos iš to paties kodo.** `-p:Edition=Public` nekompiliuoja Live Tuning ir diagnostikos.

Išsamiai: [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).

## 📂 Projekto struktūra

| Aplankas | Turinys |
| --- | --- |
| [src/](src/) | Modo kodas: `gi`, `exposure`, `menu`, `settings`, `diagnostics`, `shaders` |
| [tests/](tests/) | Testai be žaidimo, GPU regresija ir šešėliuoklių etalonai |
| [tools/](tools/) | Pakavimas, patikros, Live Tuning, Unity šešėliuoklių projektas, Workshop įkėlimas |
| [docs/](docs/README.md) | Architektūra, tyrimai, testavimas, nuotraukos |
| [releases/](releases/README.md) | Kiekvienos versijos būsena, pakeitimai ir kontrolinės sumos. ZIP failai yra Releases |

Taisyklės žmonėms ir DI agentams: [AGENTS.md](AGENTS.md), [CONTRIBUTING.md](CONTRIBUTING.md). Saugumas: [SECURITY.md](SECURITY.md).

## 🖥️ Testavimo kompiuteris

| Dalis | Modelis |
| --- | --- |
| GPU | NVIDIA GeForce RTX 4090, 24 GB |
| CPU | Intel Core i9-10900K |
| RAM | 64 GB DDR4 |
| Ekranas | ASUS ROG Swift PG42UQ OLED |
| Raiška | 3840 × 2160 (4K) |
| OS | Windows 11 Pro |
| Grafikos API | DirectX 12 |
| Variklis | Unity 6000.2.7f2 |
| Žaidimas | FortressCraft Phoenix 1.00d Early Access |

Su kitomis vaizdo plokštėmis modas netikrintas.

## 🧪 Testavimo sąlygos

- Numatytieji žaidimo grafikos nustatymai.
- Rūkas išjungtas.
- 4K raiška.
- Modo nustatymai kiekviename teste skirtingi ir nurodyti prie rezultato.

Dalis ankstesnių bandymų vyko su kitais žaidimo nustatymais, pavyzdžiui, kitu HDR formatu. Jie aprašyti atskirai: [docs/testing/README.md](docs/testing/README.md).

## 📊 Našumas ir testavimo rezultatai

**PASS OFFLINE** – praėjo testai be žaidimo. **PASS LIVE** – patikrinta žaidime.

| Patikra | Būsena |
| --- | --- |
| Automatiniai testai, abi versijos | ✅ PASS OFFLINE, 0 klaidų |
| GPU regresija: 28, 153, 290 ir 23 patikrinimai | ✅ PASS OFFLINE, 0 klaidų |
| Abu stabilūs paketai žaidime | ✅ PASS LIVE |
| Nustatymai po žaidimo paleidimo iš naujo | ✅ PASS LIVE |
| Seni Share Settings kodai | ✅ PASS OFFLINE, žaidime NOT TESTED |
| 32 bitų HDR | 🟡 PARTIAL: GI Light Falloff ir Adaptive Light Glare tik PASS OFFLINE |
| Stabilūs 60 kadrų/s 4K raiška | ❌ FAIL |
| Kitos vaizdo plokštės, prenumerata iš Workshop | ⚪ NOT TESTED |

**Našumas, 0.1.5-d3.** 4K, 128 spinduliai, 75 % GI raiška, Stability 100 %, Trace Distance 32. Viena vieta, kamera užrakinta:

| | GI ON | GI OFF |
| --- | ---: | ---: |
| Kadrai per sekundę, stovint | 82 | 106 |
| GPU kadro laikas | 9,7 ms | 4,7 ms |
| Pagrindinė procesoriaus gija | 11,8 ms | 9,0 ms |

Einant buvo 77 kadrai/s, bet 5 % kadrų truko ilgiau nei 24–26 ms. Kitoje, lėčiausioje 0.1.4-d2 testo vietoje, buvo 50 kadrų/s su GI ir 58 be jos, o einant – 39 ir 46. Šių dviejų vietų skaičių tarpusavyje lyginti negalima. Jūsų rezultatas priklausys nuo kompiuterio, pasaulio ir nustatymų.

GI atmintis 4K raiška: 179–238 MiB. Bendra GPU, procesoriaus ir vaizdo atminties apkrova nematuota.

Visos lentelės: [docs/testing/README.md](docs/testing/README.md). Kas nepavyko ir ko išmokta: [docs/LESSONS_LEARNED.md](docs/LESSONS_LEARNED.md).

## 📥 Atsisiuntimas ir diegimas

| Paketas | Kam |
| --- | --- |
| [0.1.5 Public Edition](https://github.com/RidasLT/FortressCraft-Phoenix-Global-Illumination/releases/tag/v0.1.5-public) | Žaisti. Visos grafikos funkcijos, be kūrimo įrankių |
| [0.1.5 Development Edition](https://github.com/RidasLT/FortressCraft-Phoenix-Global-Illumination/releases/tag/v0.1.5) | Kurti ir testuoti. Papildomai yra Live Tuning ir diagnostika |

> ⚠️ Abi versijos turi tą patį modo ID ir aplanką. **Vienu metu įdiekite tik vieną.** Tai galioja ir Workshop kopijai.

1. Uždarykite žaidimą.
2. Ištrinkite seną aplanką `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\InferSSD.PhoenixGlobalIllumination`, jei jis yra. Nustatymai laikomi kitur ir išliks.
3. Išskleiskite ZIP į `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods`. Turi atsirasti `Mods\InferSSD.PhoenixGlobalIllumination\1\mod.config`.
4. Paleiskite žaidimą, įjunkite modą ir patvirtinkite įspėjimą dėl įskiepio.
5. Vietiniame vieno žaidėjo pasaulyje paspauskite **NUM \***.

## 🎮 Valdymas

| Mygtukas | Veiksmas |
| --- | --- |
| **NUM \*** | Atidaro ir uždaro meniu |
| Dešinysis pelės mygtukas meniu | Perjungia tarp meniu ir vaikščiojimo |

**Tik Development Edition, kai veikia Live Tuning:**

| Mygtukas | Veiksmas |
| --- | --- |
| **NUM 1, 2, 3** | Atsako į klausimą |
| **NUM .** | Uždaro pranešimą. Tai niekada nelaikoma sutikimu |
| **NUM 0** | Iškart atrakina ėjimą ir kamerą |
| **NUM \*** | Atidaro meniu ir sustabdo testą |

## 🛠️ Kompiliavimas iš programos kodo

Reikia .NET 10 SDK ir įdiegto žaidimo. Žaidimo failų saugykloje nėra.

```powershell
dotnet build src -c Release -p:GamePath="<žaidimo aplankas>"
dotnet build src -c Release -p:GamePath="<žaidimo aplankas>" -p:Edition=Public
```

Be žaidimo veikia modulio testai ir saugyklos patikra. Tai tikrina ir GitHub Actions:

```powershell
dotnet build tests/ModuleTests -c Release
dotnet build/bin/ModuleTests/Release/net10.0/ModuleTests.dll
python tools/check-repository.py
```

Visi testai, GPU regresija ir pakavimas: [docs/DEVELOPMENT.md](docs/DEVELOPMENT.md).

## 📦 Projekto versijos

Trumpa istorija yra [CHANGELOG.md](CHANGELOG.md), stabilūs paketai – [Releases](https://github.com/RidasLT/FortressCraft-Phoenix-Global-Illumination/releases), visų bandomųjų paketų būsenos – [releases/README.md](releases/README.md).

## ⚠️ Žinomi apribojimai

- Tai **compute shader Global Illumination**, o ne aparatinis RTX Ray Tracing ar Path Tracing.
- Stabilūs 60 kadrų/s 4K raiška negarantuojami.
- Veikia tik vietiniuose vieno žaidėjo pasauliuose.
- GI siekia 52 m ir naudoja iki 64 lempų.
- GI mato tik blokus. Mašinos šviesos nei užstoja, nei atspindi, o bazės viduje atspindėtos šviesos nėra.
- Prie lempų gali matytis maždaug 1 m šviesos dėmės.
- Retkarčiais vaizdas pritemsta 0,1–0,2 s. Kodėl žaidimas praranda ekspozicijos istoriją, nenustatyta.
- Augalų augintuvuose Adaptive Light Glare neveikia.

Visas sąrašas: [docs/KNOWN_ISSUES.md](docs/KNOWN_ISSUES.md).

## 🗺️ Tolesnis vystymas

Nauja versija nepradėta ir terminų nėra. Galimi darbai: našumas, naujas meniu, didesnis GI atstumas, mašinų palaikymas. Žinomi faktai ir pirmas žingsnis: [PROJECT_RESUME.md](PROJECT_RESUME.md). Užduotys: [Issues](https://github.com/RidasLT/FortressCraft-Phoenix-Global-Illumination/issues).

## 👤 Projekto autorius

**Ridas**

Kuriant naudojami DI programavimo asistentai. Jie yra įrankiai, ne autoriai. `InferSSD` modo ID ir failų pavadinimuose yra tik techninis identifikatorius.

Atvirojo kodo licencijos nėra, visos teisės priklauso autoriui. FortressCraft Phoenix, Unity ir kiti pavadinimai priklauso jų savininkams.
