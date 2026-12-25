# Phoenix Global Illumination 0.1.1 · ataskaita

2026-12-24. Paketas paruoštas bandymui. **Žaidime jis dar nepaleistas**, todėl matomas GI ir 60 kadrų/s nepatvirtinti.

## Kodėl GI nesimatė

GI neveikė. Jis reikalavo tikslaus blokų tekstūros dydžio, kuris būna tik su Terrain Texture Detail „High“. Atstačius numatytąjį „Medium“ GI sustodavo visam laikui. Tai rodo ir jūsų šiandienos 0.1.0 žurnalas (`blocker atlas`, `draws=0`). Tą pačią klaidą turi ir 0.3.17.

## Kas padaryta

| Reikalavimas | Rezultatas |
| --- | --- |
| GI atkūrimas | Tinka visi tekstūros lygiai, laikinai sustojęs GI bando iš naujo |
| Judančios dėmės | Pataisytos dvi priežastys: lempų dingimas pasukus kamerą ir mirksinčios lemputės, išjungdavusios Stability. Nejudančios 1 m dėmės lieka |
| Šachta | GI gavo skirtingas lempas pagal žvilgsnio kryptį. Modelyje dabar rezultatas vienodas visomis kryptimis |
| Automatinis paleidimas | Išsaugoti nustatymai įsijungia įėjus į pasaulį |
| Mod Enabled | Sustabdo visas modo funkcijas, nustatymai ir būsena išlieka |
| Meniu | Mažesnis, lieka po Alt+Tab, prisimena vietą. Maketas peržiūrėtas 1080p, 1440p ir 4K, bet ne žaidime |
| Eye Adaptation, Natural Vision | Skaičiavimai nepakeisti |

## Patikros

Visi rinkiniai be klaidų. Šešėliuokliai identiški 0.1.0, naujo Unity surinkimo nereikėjo. 0.1.0 paketas nepakeistas. GPU sparta nepalyginta, nes veikė kitos GPU programos.

## Kitas žingsnis

Įdiekite 0.1.1 ir atlikite `STATUS.md` 1–4 žingsnius. Jei nejudančios 1 m dėmės trukdys, jų sprendimui reikės naujų šešėliuoklių ir jūsų leidimo surinkti juos su Unity.
