# 0.1.2 · TESTUOJAMA

**Aplinka:** FortressCraft Phoenix 1.00d, Unity 6000.2.7f2, HDRP 17.2, D3D12. Tikslas: RTX 4090, 4K, 60 kadrų/s.

## Būsena

| | |
| --- | --- |
| Kodėl GI nebuvo matomas | nustatyta iš gyvo 0.1.1 žurnalo, žr. `CHANGELOG.md` |
| Patikros be žaidimo | žr. `extra/tests-SUMMARY.txt` ir `extra/gi-SUMMARY.txt` |
| Žaidime | dar nepaleista. Matomas GI nepatvirtintas |

## Diegimas

1. Uždarykite žaidimą.
2. Ištrinkite aplanką `%LOCALAPPDATA%\ProjectorGames\FortressCraftPhoenix\Mods\InferSSD.PhoenixGlobalIllumination`. Nustatymai yra kitur ir išliks.
3. Išskleiskite ZIP į `Mods`. Turi atsirasti `Mods\InferSSD.PhoenixGlobalIllumination\1\mod.config`.
4. Paleiskite žaidimą ir patvirtinkite įspėjimą dėl įskiepio. Control Center ir senas `InferSSD.PhoenixReflections` turi būti išjungti.

**Grįžimas:** tuo pačiu būdu įdiekite 0.1.1 iš `releases\testing\v0.1.1`.

## Bandymas žaidime

Žaidimo grafikos nustatymų nekeiskite: HDR spalva (32 bitai) ir Terrain Texture Detail (Medium) turi likti tokie, su kuriais 0.1.1 GI neveikė.

1. Įeikite į pasaulį ir atsistokite prie raudonos šviesos iš nuotraukos `image(20261224-163010)`, kad matytųsi ir sienos.
2. NUM \* > Global Illumination: įjunkite **Mod Enabled** ir **Global Illumination**, GI Intensity nustatykite **1.0x** (dabar įrašyta 8.0x).
3. Diagnostics > GI status turi rodyti „GI: ACTIVE“. Jei rodo „BLOCKED“ ar „ZERO RADIANCE“, atsiųskite tą tekstą.
4. Diagnostics > įjunkite **Live Tuning**, uždarykite meniu su NUM \* ir nejudėkite. Toliau matuoja agentas.
