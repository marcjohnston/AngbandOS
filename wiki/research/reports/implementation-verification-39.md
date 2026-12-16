# Phase 1I implementation verification 39: active-character save and restore

Source pin: AngbandOS `be3546f6617cae9e893ebe386947e7779d7cb9ed`. This is a same-build AngbandOS Game Reference test, not a native Angband Catalog source.

Two disposable characters were created through the normal console birth flow using the unmodified build. Each entered the starting map and selected **Save and Quit** from the in-game menu. A new `GameServer` loaded each returned byte array with the same configuration. Both were level 1 with 100 gold before and after; all eight flags matched in order for each of 24,948 initialized tiles in both runs. The save payloads were 614,591 and 627,903 bytes. A third clean run also matched the name, map coordinates, depth and health, resumed the loaded game, waited, and saved again. See the [runtime results](angbandos-active-save-restore-verification.json).

This resolves the active-character gap from [report 38](implementation-verification-38.md). Do not infer cross-version compatibility, deployment persistence, or untested map contents from this check.

**Ledger:** 111 of 112 destinations have verified core claims. The remaining Catalog Gods entry is source-checked and held for editorial disposition, not missing a gameplay test.
