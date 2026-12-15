# Phase 1I: Native Catalog item families

Static checks at native Angband 4.2.6 (`f3082213b73f3e463e3d0d60bff4b00462beae6e`). Counts are active base-kind records, not claims that every item currently drops. Named artifacts, ego overlays, random artifacts, flavors, starting gear, and shops are separate layers. Do not import AngbandOS pack data into the Catalog.

| Destination | Checked result | Still to verify |
|---|---|---|
| Wands | 30 wand base kinds. A wand draws on charges and can require targeting; available charges alone do not bypass the device-use check. | Verify per-kind effects, charges, target requirements, and current availability. |
| Staffs | 24 staff base kinds. Staff use requires a charge and uses the charged-device path; do not infer effect radius from the command. | Verify each staff’s effect, charge expression and generation range. |
| Rods | 25 rod base kinds. A stack can be used while at least one rod is not charging; activation uses the timeout path rather than spending charges. | Verify effect and recharge expression for each rod, plus display of stacks. |
| Potions | 41 potion base kinds. Quaffing selects a potion carried or on the floor and uses the single-item effect path. | Verify effects and availability per potion; distinguish drinking from thrown breakage. |
| Scrolls | 39 scroll base kinds. Reading requires passing the native reading check and normally uses a single item from the floor or pack; effects with prompts must be checked for failure and cancellation separately. | Verify per-scroll effects, restrictions and special cancellation semantics. |
| Food and Mushrooms | 14 food and 12 mushroom base kinds. Both types pass the native edible type test and use the single-item eating path. Do not assume their effects are all beneficial. | Verify nutrition, other effects and practical availability per kind. |
| Ammunition | Nine base ammo kinds across three types. Native firing compares ammo type with the current launcher’s required type; matching is not based on item name. | Inspect base damage, breakage and ego eligibility per type; review numbers separately. |
| Bows and Launchers | Five native launcher base kinds and six fixed artifact launcher definitions. Native launcher flags select shots, arrows or bolts, and the multiplier comes from the launcher. These are native catalog details, not AngbandOS damage calculations. | Verify per-kind parameters and artifact/ego availability. |
| Rings | 30 normal ring base kinds and six fixed artifact ring entries. Object descriptions add an artifact or identified kind name to an applicable base description; source fragments are not headed as exact display names. | Verify actual kind and artifact effects, activations and modes of availability. |
| Chests | Six chest base kinds. Native code checks locks, handles traps and generates contents when opening; trap and treasure outcomes are not implied merely by chest name. | Map the six kinds to size/material rules and generation; check exact traps and unlock behavior before writing advice. |

The [verification ledger](implementation-verification-ledger.json) records exact source paths and line ranges. It now has implementation evidence for 21 of the 112 original destinations. Native item name composition was also checked for the prior ring and amulet work. This is not a full per-entry inventory or runtime test.

Next: verify native starter and survival examples from data and commands, then trace AngbandOS UI commands, keymaps and macros separately. No changes to the TOC, game code or WordPress.
