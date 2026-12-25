# 0.1.5 Public Edition · TESTUOJAMA

Steam Workshop skirta 0.1.5 versija. Paruošta publikuoti, bet **nepublikuota**. Jūsų asmeninė 0.1.5 su Live Tuning lieka `releases\stable\v0.1.5` ir nepakeista.

**Aplinka:** FortressCraft Phoenix 1.00d, Unity 6000.2.7f2, HDRP 17.2, D3D12, RTX 4090, 4K.

## Būsena

| | |
| --- | --- |
| Patikros be žaidimo | PASS OFFLINE, žr. `extra/tests-SUMMARY.txt` ir `extra/gi-SUMMARY.txt` |
| Vaizdo kodas toks pat kaip patvirtintos 0.1.5 | PASS OFFLINE, palygintos pačios DLL |
| Live Tuning ir kitų vidinių įrankių nėra pačioje DLL | PASS OFFLINE |
| Būtent šis paketas žaidime | NOT TESTED, laukia jūsų patikros |
| Įkėlimas į Steam Workshop | NOT TESTED, laukia atskiro jūsų leidimo |

## Diegimas

1. Uždarykite žaidimą.
2. Ištrinkite aplanką `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\InferSSD.PhoenixGlobalIllumination`. Nustatymai yra kitur ir išliks.
3. Išskleiskite ZIP į `Mods`. Turi atsirasti `Mods\InferSSD.PhoenixGlobalIllumination\1\mod.config`.
4. Paleiskite žaidimą ir, jei paklaus, patvirtinkite įspėjimą dėl įskiepio.

Asmeninė ir viešoji versijos naudoja tą patį aplanką ir tą patį ID, todėl vienu metu gali būti tik viena.

## Ką patikrinti žaidime

1. Mods meniu matyti „Phoenix Global Illumination“.
2. Pasaulyje NUM * atidaro meniu. Viršuje dešinėje parašyta „Version 0.1.5 Public Edition“.
3. Yra dvi skiltys: Global Illumination ir Eye Adaptation. Apačioje – Share Settings ir Restore Game Defaults.
4. Skilties Diagnostics, Live Tuning, Stay Still ir GI View nėra.
5. Jūsų ankstesni nustatymai išliko.
6. GI Enabled ON ir OFF: spalvota atspindėta šviesa atsiranda ir dingsta.
7. Eye Adaptation, Natural Vision ir Adaptive Light Glare veikia kaip anksčiau.
8. Meniu užsidaro ir vėl atsidaro. Atidarant ir uždarant judėjimas ir pelė veikia įprastai.
9. Mod Enabled OFF grąžina įprastą žaidimo vaizdą, ON – jūsų nustatymus.
10. Nukopijuotas Share Settings kodas vėl priimamas.

**Grįžimas prie asmeninės versijos:** ištrinkite tą patį aplanką ir išskleiskite `releases\stable\v0.1.5\Phoenix-Global-Illumination-0.1.5.zip`.
