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
