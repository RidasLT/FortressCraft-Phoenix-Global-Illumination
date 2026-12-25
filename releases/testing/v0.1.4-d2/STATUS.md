# 0.1.4-d2 · DIAGNOSTINIS PAKETAS

**Aplinka:** FortressCraft Phoenix 1.00d, Unity 6000.2.7f2, HDRP 17.2, D3D12. Tikslas: RTX 4090, 4K, 60 kadrų/s.

Tai 0.1.4 B etapas: naujas nustatymas **GI Light Falloff**. A etapo dalis (Live Tuning pranešimai, atsakymai, Stay Still) tokia pat kaip 0.1.4-d1, kuri žaidime patikrinta.

## Būsena

| | |
| --- | --- |
| Patikros be žaidimo | žr. `extra/tests-SUMMARY.txt` ir `extra/gi-SUMMARY.txt` |
| GI Light Falloff vaizdas ir našumas | žaidime dar netikrinta |

## Diegimas

1. Uždarykite žaidimą.
2. Ištrinkite aplanką `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\InferSSD.PhoenixGlobalIllumination`. Nustatymai yra kitur ir išliks.
3. Išskleiskite ZIP į `Mods`. Turi atsirasti `Mods\InferSSD.PhoenixGlobalIllumination\1\mod.config`.
4. Paleiskite žaidimą ir patvirtinkite įspėjimą dėl įskiepio.

**Grįžimas:** tuo pačiu būdu įdiekite 0.1.4-d1 iš `releases\testing\v0.1.4-d1` arba 0.1.3 iš `releases\testing\v0.1.3`. Jei GI Light Falloff nustatytas ne 0 %, prieš grįždami grąžinkite 0 %. Kitaip senesnė versija neperskaitys GI nustatymų ir naudos numatytuosius.

## Klavišai Live Tuning metu

| Klavišas | Veiksmas |
| --- | --- |
| NUM \* | atidaro meniu ir pristabdo seansą; Live Tuning OFF jį baigia |
| NUM 0 | atrakina judėjimą ir kamerą |
| NUM 1, 2, 3 | atsako į klausimą |
| NUM . | uždaro pranešimą, tai nėra atsakymas |
