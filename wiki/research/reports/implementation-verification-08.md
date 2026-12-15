# Phase 1I: Native Angband Catalog registration and scope

Static evidence at native Angband 4.2.6 (`f3082213b73f3e463e3d0d60bff4b00462beae6e`). Candidate material is actively being gathered. Source counts are not availability claims, runtime tests, or fully authored inventories. No current AngbandOS pack was used.

## Ability Scores

Native Angband defines Strength, Intelligence, Wisdom, Dexterity and Constitution. Race and class data use this five-stat structure. Do not include a sixth stat from a different game or borrow another stat scale.

Evidence: [native stat enumeration](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/list-stats.h#L14-L18), [race attributes](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/p_race.txt#L5-L22), [class modifier directives](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/class.txt#L11-L27).

Next: Verify score growth, caps, sustains and relationships individually rather than importing tables.

## Armor

The native object file has 58 active entries in boots, gloves, helms, crowns, shields, cloaks, soft armor, hard armor and dragon armor. The body data maps these across worn slots. Counts include artifact-only stand-ins; do not describe each as normally obtainable.

Evidence: [boots kind records](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/object.txt#L1412-L1484), [gloves kind records](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/object.txt#L1831-L1887), [helm kind records](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/object.txt#L1489-L1532), [crown kind records](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/object.txt#L1534-L5299), [shield kind records](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/object.txt#L1908-L1976), [cloak kind records](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/object.txt#L1780-L1825), [soft armor kind records](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/object.txt#L1575-L1629), [hard armor kind records](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/object.txt#L1631-L1776), [dragon armor kind records](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/object.txt#L4974-L5213), [wearable slots](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/body.txt#L11-L23).

Next: Complete per-kind availability and distinguish item armor properties from wearer effects.

## Books

The pinned class data contains 30 book directives across classes, including repeated books. The parser assigns magic realm, class placement and town/dungeon status and registers the corresponding kind, so counting only object.txt omits these books.

Evidence: [book registration format](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/class.txt#L90-L99), [parse_class_book](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/init.c#L3682-L3721), [magic realms](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/realm.txt#L9-L32).

Next: Deduplicate by native kind, preserve per-class availability and compare spell lists for shared books.

## Character Classes

Nine active class records: Warrior, Mage, Druid, Priest, Necromancer, Paladin, Rogue, Ranger and Blackguard. Data registers skills and equipment directives by class rather than providing a single starting kit.

Evidence: [class records](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/class.txt#L136-L1738), [class-specific starting gear](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/player-birth.c#L605-L636).

Next: Verify class features, spellbook access and any configured option dependencies per class.

## Digging Tools

Three base diggers: shovel, pick and mattock. Do not infer their digging ability from item name or base combat damage alone; modifiers and compatible overlays are separate.

Evidence: [digger kind records](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/object.txt#L1369-L1404), [digger base flags](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/object_base.txt#L50-L53).

Next: Trace tunneling and tool selection, plus per-tool and ego effects.

## Fixed Artifacts

The native artifact file contains 138 active named definitions with a base-object directive. Comments do not count. Generation separately checks the no-artifacts option, among other restrictions. Keep fixed definitions distinct from randomized variants and special-only entries.

Evidence: [active artifact definitions](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/artifact.txt#L108-L2439), [special artifact generation](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/obj-make.c#L573-L600), [artifact generation gate](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/obj-make.c#L651-L671).

Next: Verify base resolution, special allocation, activation and availability for each named artifact before publication.

## Flasks and Fuel

The flask base type has one active kind, the flask of oil. Refill checks an equipped light and its fuel flags, then filters usable fuel; do not assume any light can be refilled.

Evidence: [oil flask data](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/object.txt#L218-L232), [do_cmd_refill](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/cmd-obj.c#L1071-L1100).

Next: Trace other valid fuel sources and use limits; check thrown oil separately from lamp fuel.

## Gold and Treasure

Eleven active gold-type base records. Actual value is assigned at generation; it varies with depth and receives a separate no-selling adjustment in the dungeon. A type’s internal name does not establish exact display wording or typical payout.

Evidence: [gold kind records](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/object.txt#L5229-L5279), [make_gold](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/obj-make.c#L1294-L1321).

Next: Verify naming, pickup and variety selection; review the value formula individually if needed.

## Items

object.txt contains 375 active typed records across 31 types, including four internal placeholders and special bases. This is not the total list of player-available items because books are loaded from class data and artifacts and ego templates are separate.

Evidence: [base records](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/object.txt#L171-L5301), [internal kinds](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/obj-init.c#L3083-L3093), [class book registry](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/init.c#L3682-L3719).

Next: Build a deduplicated typed listing and distinguish internal, fixed-only, conditional, and player-available entries.

## Light Sources

Wooden torch and lantern are the two ordinary light kind records; one burns out and the other accepts fuel. Three fixed light artifacts use different bases. Effects and generation rules of artifacts and ego lights are separate from standard torch/lantern behavior.

Evidence: [light kind records](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/object.txt#L196-L217), [fixed light definitions](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/artifact.txt#L108-L157), [refill eligibility](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/cmd-obj.c#L1080-L1097).

Next: Verify illumination, fuel behavior, ego modification and special activations per entry.

## Monster Lore

The pinned monster file has 624 named records including an internal player record. The monster-base file has 56 base records including the internal player base. Counts are source inventories, not assertions that every record can generate or belongs in the player-facing lore list.

Evidence: [monster records](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/monster.txt#L233-L14798), [monster bases](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/monster_base.txt#L32-L522), [rarity parser](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/mon-init.c#L1255-L1266).

Next: Check generation flags, alternate forms, summon-only status, uniqueness and observed lore before deciding display coverage.

## Quests

Only Sauron on level 99 and Morgoth on level 100 are declared as fixed quests at this pin. Core completion checks matching depth and monster race and sets the winner flag when all fixed quests have been cleared. No distributed quest roster was imported.

Evidence: [fixed quest data](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/quest.txt#L1-L19), [completion logic](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/player-quest.c#L219-L257).

Next: Retain native-only scope; any expanded claims about alternate game modes or reward consequences require separate evidence.

## Races

Eleven records: Human, Half-Elf, Elf, Hobbit, Gnome, Dwarf, Half-Orc, Half-Troll, Dunadan, High-Elf and Kobold. These are playable race definitions, not monster races.

Evidence: [playable race definitions](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/p_race.txt#L67-L301), [playable race parser](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/init.c#L2847-L2854).

Next: Verify each race’s modifiers, traits and effects rather than merging legacy rosters.

## Rare Enhancements

107 active named ego templates are declared with allocation records. Native generation selects a legal template and applies it to an eligible base; already-artifact or already-ego items are excluded by the normal ego selection path. The count is not a general rarity ranking.

Evidence: [ego templates](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/ego_item.txt#L126-L1168), [make_ego_item](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/obj-make.c#L490-L509).

Next: Confirm editorial mapping between Rare Enhancements and native ego entries, per-kind compatibility and meaningful rarity.

## Spells

The class file contains 163 spell directives. The parser binds each to the current class book and realm and indexes it for that class. It is a directive count, not a unique-spell count or a combined cross-class balance table.

Evidence: [book and spell directives](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/class.txt#L206-L1737), [parse_class_spell](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/init.c#L3790-L3819).

Next: Deduplicate by semantics after checking shared names, class-specific costs, effects and realm.

## Stores

Store data has eight records: seven store types and a Home. Native sale handling distinguishes paid sales from no-selling mode. Home has its own storage path. This is not the AngbandOS-specific store roster.

Evidence: [store and home definitions](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/store.txt#L21-L228), [selling option](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/store.c#L1951-L1969), [home storage](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/store.c#L870-L900).

Next: Verify stock, trading and operating rules individually; do not carry over legacy prices.

## Weapons

There are 44 active sword, hafted and polearm records, including special bases that do not necessarily appear as normal drops. Launchers, ammo and digging tools have separate destinations.

Evidence: [sword kind records](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/object.txt#L665-L823), [hafted kind records](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/object.txt#L830-L5289), [polearm kind records](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/object.txt#L989-L1183), [melee type defaults](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/object_base.txt#L55-L71), [weapon magic application](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/obj-make.c#L753-L802).

Next: Check availability, damage dice and special attributes per kind, keeping artifact and ego overlays distinct.

The ledger now records evidence for 65 of 112 original destinations. All native Catalog destinations have at least one check; most still need per-entry or behavior verification. No TOC, WordPress or game code changes.
