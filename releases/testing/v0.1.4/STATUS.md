# 0.1.4 · TESTUOJAMA VERSIJA

**Aplinka:** FortressCraft Phoenix 1.00d, Unity 6000.2.7f2, HDRP 17.2, D3D12. Tikslas: RTX 4090, 4K, 60 kadrų/s.

## Būsena

| | |
| --- | --- |
| Patikros be žaidimo | PASS OFFLINE, žr. `extra/tests-SUMMARY.txt` ir `extra/gi-SUMMARY.txt` |
| Pranešimai, atsakymai, Stay Still | PASS LIVE (0.1.4-d1) |
| GI Light Falloff vaizdas, našumas, vaikščiojimas | PASS LIVE (0.1.4-d2) |
| GI Light Falloff reikšmė išlieka vėl paleidus žaidimą | PASS OFFLINE, žaidime NOT TESTED |
| Stabilūs 60 kadrų/s 4K | FAIL: lėčiausioje vietoje 45–59 stovint, 35–40 einant |
| Būtent šis paketas žaidime | NOT TESTED: nuo 0.1.4-d2 skiriasi tik versijos užrašas |

Paketas nepažymėtas kaip stabilus. Tam reikia, kad savininkas jį patikrintų ir patvirtintų.

## Diegimas

1. Uždarykite žaidimą.
2. Ištrinkite aplanką `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\InferSSD.PhoenixGlobalIllumination`. Nustatymai yra kitur ir išliks.
3. Išskleiskite ZIP į `Mods`. Turi atsirasti `Mods\InferSSD.PhoenixGlobalIllumination\1\mod.config`.
4. Paleiskite žaidimą ir patvirtinkite įspėjimą dėl įskiepio.

**Grįžimas:** tuo pačiu būdu įdiekite 0.1.4-d1 iš `releases\testing\v0.1.4-d1` arba 0.1.3 iš `releases\testing\v0.1.3`. Jei GI Light Falloff nustatytas ne 0 %, prieš grįždami grąžinkite 0 %. Kitaip senesnė versija neperskaitys GI nustatymų ir naudos numatytuosius.

## GI Light Falloff

Skiltis Global Illumination, 0–100 %, numatyta 0 % (kaip 0.1.3). Kad poveikis matytųsi, GI turi būti įjungtas, o Trace Distance – 16–32.

## Klavišai Live Tuning metu

| Klavišas | Veiksmas |
| --- | --- |
| NUM \* | atidaro meniu ir pristabdo seansą; Live Tuning OFF jį baigia |
| NUM 0 | atrakina judėjimą ir kamerą |
| NUM 1, 2, 3 | atsako į klausimą |
| NUM . | uždaro pranešimą, tai nėra atsakymas |
