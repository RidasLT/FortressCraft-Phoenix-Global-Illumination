# 0.1.5 Public Edition · STABILI

**Aplinka:** FortressCraft Phoenix 1.00d, Unity 6000.2.7f2, HDRP 17.2, D3D12, RTX 4090, 4K.

Steam Workshop skirta 0.1.5 versija. Savininkas išbandė būtent šį paketą žaidime ir 2026-12-25 patvirtino jį kaip stabilų. **Dar nepublikuota:** įkelia tik savininkas pagal `releases\workshop\v0.1.5\PUBLISHING-LT.md`.

## Būsena

| | |
| --- | --- |
| Patikros be žaidimo | PASS OFFLINE, žr. `extra/tests-SUMMARY.txt` ir `extra/gi-SUMMARY.txt` |
| Vaizdo kodas toks pat kaip patvirtintos asmeninės 0.1.5 | PASS OFFLINE, palygintos pačios DLL |
| Live Tuning ir kitų vidinių įrankių nėra pačioje DLL | PASS OFFLINE |
| Būtent šis paketas žaidime: meniu ir funkcijos | PASS LIVE, savininko patvirtinta; žaidimo žurnale modo klaidų 0 |
| Mod Enabled OFF ir ON, meniu atidarymas ir uždarymas | PASS LIVE, po 3 kartus žurnale |
| Ankstesni nustatymai išliko | PASS LIVE |
| Reikšmių keitimas meniu ir Share Settings kodo įklijavimas | PASS OFFLINE. Su šiuo paketu žaidime atskirai neužfiksuota |
| Stabilūs 60 kadrų/s 4K | FAIL, kaip ir asmeninėje 0.1.5 |
| Įkėlimas į Steam Workshop | NOT TESTED |

## Diegimas

1. Uždarykite žaidimą.
2. Ištrinkite aplanką `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\InferSSD.PhoenixGlobalIllumination\1`. Nustatymai yra kitur ir išliks.
3. Išskleiskite ZIP į `Mods`. Turi atsirasti `Mods\InferSSD.PhoenixGlobalIllumination\1\mod.config`.
4. Paleiskite žaidimą ir, jei paklaus, patvirtinkite įspėjimą dėl įskiepio.

Asmeninė ir viešoji versijos naudoja tą patį aplanką ir tą patį ID, todėl vienu metu gali būti tik viena.

**Grįžimas prie asmeninės versijos:** ištrinkite tą patį aplanką `1` ir išskleiskite `releases\stable\v0.1.5\Phoenix-Global-Illumination-0.1.5.zip`.
