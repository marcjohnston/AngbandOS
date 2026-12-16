# Phase 1I implementation verification 37: native survival follow-up

Pinned source: native Angband 4.2.6, `f3082213b73f3e463e3d0d60bff4b00462beae6e`. Corpus baseline: AngbandOS `be3546f6617cae9e893ebe386947e7779d7cb9ed`; research only.

## Findings

- **Refueling a Lantern.** Three native terminal trials used the normal equipment and refuel commands. A Lantern displayed 7,500 turns before accepting a flask of oil and 15,000 after; one of two flasks remained, with full-lamp feedback. To control equipment availability, the disposable fixture added a Lantern and two flasks to the Warrior's starting kit instead of the Wooden Torch. The binary and refuel mechanics were unchanged. This is not evidence for normal acquisition. Earlier native trials showed that the installed Wooden Torch was refused.
- **Recovering after damage.** With stock gamedata, two fresh characters fought on dungeon level one after a fruit bat or rock lizard wounded them. Each remained at 19/20 HP immediately before Rest until recovered, and reached 20/20 using the actual Rest input. Other bounded trials showed interruption or continued harm when an attacker remained. Do not promise a fixed rest time, safety, or instant escape via Recall.
- The beginner article now has its remaining core behavior verified. Record supporting details in the ledger and [native trial results](native-survival-positive-verification.json); do not turn fixture loadouts or observed timings into player instructions.

**Ledger:** 110 of 112 with verified core claims; 2 partial (AngbandOS Save and Restore and the editorial-only Catalog Gods destination). No article, TOC, game, tree, or WordPress changes.
