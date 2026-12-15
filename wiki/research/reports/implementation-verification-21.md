# AngbandOS Wiki Phase 1I: Complete native fixed artifact registry

Angband 4.2.6, `f3082213b73f3e463e3d0d60bff4b00462beae6e`. [Per-artifact evidence](native-fixed-artifacts-verification.json) matches all 138 active fixed records one-to-one to the compiled game’s artifact output, with base kind, displayed parameters, allocation, and source activation/recharge fields.

- **Bases:** 124 link to declared object kinds; 14 have bases created by artifact initialization (three lights, six rings, five amulets). A created base does not imply a separately obtainable ordinary item.
- **Activations:** 67 fixed declarations name an activation. For the three special lights, the parser stores the activation and recharge on the base kind. The evidence preserves the configured effect directives; the research does not claim observed success rates or interactive results.
- **Availability:** The ordinary and special generation paths apply different checks; both use the no-artifacts setting. Grond and the Massive Iron Crown of Morgoth follow a separately coded quest-drop path. Do not treat a data row, allocation bound, displayed level, or valuation as a guaranteed find.
- **Armor audit correction:** The base-object tokens `soft armour`, `hard armour` and `dragon armour` account for 13 definitions missed by the first weapon/armor pass. Report 18 and its dataset now contain all 53 fixed armor names rather than 40. These 13 are the only new records in the corpus-wide engine-matched item count; the other 125 were already checked in category reports.

All claims here concern the pinned standard registry. The compiled artifact report is not a random-artifact, drop, or live activation test.
