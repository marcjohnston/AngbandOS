# AngbandOS Game Play — Existing WordPress Content Inventory

**Status:** Initial source intake completed; implementation validation not started  
**Source site:** [AngbandOS Wiki — Game Guide](https://angbandos.skarstech.com/wiki/)  
**WordPress site:** `259717578` (`https://angbandos.skarstech.com/wiki`)  
**WordPress category:** Game Guide (category ID `1`)  
**Inventory date:** 2026-12-13  
**Related master document:** [Game Play Documentation Catalog](game-play-documentation-catalog.md)

## 1. Purpose and interpretation

This document records the existing published Game Guide posts that were reviewed as the first source for building the AngbandOS Game Play topic inventory.

The WordPress site contains **146 published posts** in total. Of those, **135 published posts** are assigned to the Game Guide category (category ID `1`). All 135 were retrieved for this intake and screened for their subject matter. The remaining 11 published posts belong to other documentation areas and are outside this Game Play intake: three Developer posts (category ID `70`) and eight Game Designer posts (category ID `69`).

This is an inventory of legacy source material, not an endorsement of its accuracy or a declaration that each post should become a new article.

**The existing WordPress content is not authoritative for current AngbandOS behavior.** Much of it is inherited from Angband/Cthangband-era documentation and player-contributed guides. It contains version-specific instructions, historical assumptions, repeated material, and details that may no longer apply. Every gameplay claim must be checked against the current AngbandOS implementation before it is reused in a new article.

The source posts are useful in three ways:

1. They identify gameplay subjects that the previous documentation considered important.
2. They contain terminology, explanations, tables, examples, and player advice that may be worth preserving after verification.
3. They provide a coverage checklist against which the eventual Game Play catalog can be compared.

## 2. Initial findings

The existing Game Guide already touches a broad range of subjects:

- Character creation, races, classes, attributes, skills, character progression, and character identity.
- Spellcasting, prayers, spellbooks, magical devices, and special powers.
- Movement, exploration, dungeon navigation, town activity, terrain, doors, traps, mining, and stairs.
- Combat, melee, ranged attacks, monster attacks, speed, armor, resistances, and status effects.
- Items, inventory, equipment, curses, identification, consumables, ego items, artifacts, and treasure.
- Shops, townspeople, gold, item value, and resource management.
- Commands, keysets, selection prompts, resting, saving, messages, and user options.
- Winning, death, survival strategy, tactical advice, and frequently asked questions.

This confirms that the previous Game Guide is a useful discovery source, but it is not a complete inventory of AngbandOS gameplay systems. Its organization is uneven: some posts are broad chapters, some are narrow mechanics, some are raw reference tables, some are advice fragments, and some are legacy interface documentation.

### 2.1 Notable duplication and content-quality issues

The following items should be treated carefully during reconciliation:

- **Character Classes** (post 57) and **Character Characteristics** (post 451) cover substantially the same broad character overview.
- **Races Bonus Tables** (post 355) and **Classes** (post 357) appear to contain the same race bonus table content; the latter title does not match its body.
- **Special Keys** (posts 600 and 647) and **Command Counts** (posts 602 and 649) have duplicate or near-duplicate versions.
- **The Basics** (post 434) and **The basics** (post 709) are different pieces: one introduces basic controls and screen interaction; the other is a strategic guide to winning.
- The two **Monsters** posts are not equivalent: post 181 is a dynamically rendered product-catalog listing, while post 509 is a monster-symbol legend.
- **Items**, **Objects**, **Objects Found In The Dungeon**, and the individual ego-item posts overlap but serve different reference purposes.
- Several command articles are fragmented into many small pages. The new catalog should decide whether these belong in one command reference, task-oriented articles, or a combination.
- **Debug Command Descriptions** (post 353) documents debug/developer facilities and may not belong in player-facing Game Guide content.
- Several FAQ entries concern contributing, compiling, source code, or project plans rather than gameplay.

### 2.2 Legacy assumptions requiring explicit verification

Examples of claims or terminology in the old material that must not be carried forward without checking current AngbandOS include:

- Cthangband-specific descriptions and recommendations.
- Angband 3.5.0 references and advice written for a particular version.
- The old terminal/keyboard command model, keysets, special keys, and user preference files.
- Quiver terminology and inventory selection behavior.
- Fixed counts of equipment slots, backpack items, shops, quests, or dungeon levels.
- References to Sauron, Morgoth, and a particular win condition.
- The old town, wilderness, sewers, dungeon, and level-transition model.
- Legacy spell realms, character classes, races, monster types, and item tables.
- Specific numerical formulas, stat tables, resistance percentages, damage values, and item generation claims.

These are examples of validation targets, not claims that the current game differs in every case.

## 3. Existing Game Guide posts

The following list accounts for all 135 published posts assigned to the Game Guide category at the time of intake. WordPress post IDs are included to make each source record unambiguous. Links point to the original published posts.

### 3.1 Character creation, attributes, races, classes, and progression

| WordPress ID | Existing post |
|---:|---|
| 57 | [Character Classes](https://angbandos.skarstech.com/wiki/character-classes/) |
| 61 | [Ability Scores](https://angbandos.skarstech.com/wiki/ability-scores/) |
| 67 | [Charisma](https://angbandos.skarstech.com/wiki/charisma/) |
| 69 | [Constitution](https://angbandos.skarstech.com/wiki/constitution/) |
| 71 | [Dexterity](https://angbandos.skarstech.com/wiki/dexterity/) |
| 73 | [Intelligence](https://angbandos.skarstech.com/wiki/intelligence/) |
| 75 | [Strength](https://angbandos.skarstech.com/wiki/strength/) |
| 77 | [Wisdom](https://angbandos.skarstech.com/wiki/wisdom/) |
| 355 | [Races Bonus Tables](https://angbandos.skarstech.com/wiki/races-2/) |
| 357 | [Classes](https://angbandos.skarstech.com/wiki/classes/) |
| 359 | [Attacks](https://angbandos.skarstech.com/wiki/attacks/) |
| 451 | [Character Characteristics](https://angbandos.skarstech.com/wiki/character-characteristics/) |
| 455 | [Classes](https://angbandos.skarstech.com/wiki/classes-2/) |
| 457 | [Stats](https://angbandos.skarstech.com/wiki/stats/) |
| 459 | [Skills](https://angbandos.skarstech.com/wiki/skills/) |
| 461 | [Stat Bonus Tables](https://angbandos.skarstech.com/wiki/stat-bonus-tables/) |
| 463 | [Ability Tables](https://angbandos.skarstech.com/wiki/ability-tables/) |
| 465 | [Stat rollers](https://angbandos.skarstech.com/wiki/stat-rollers/) |
| 467 | [Character Name](https://angbandos.skarstech.com/wiki/character-name/) |
| 331 | [Creating a Character](https://angbandos.skarstech.com/wiki/creating-a-character/) |

### 3.2 Gods, lore, and content references

| WordPress ID | Existing post |
|---:|---|
| 106 | [Great Ones](https://angbandos.skarstech.com/wiki/great-ones/) |
| 181 | [Monsters](https://angbandos.skarstech.com/wiki/monsters/) — dynamically rendered product listing |
| 183 | [Potions](https://angbandos.skarstech.com/wiki/potions/) — potion reference listing |
| 509 | [Monsters](https://angbandos.skarstech.com/wiki/monsters-2/) — monster-symbol legend |
| 507 | [Objects](https://angbandos.skarstech.com/wiki/objects/) — object-symbol legend |

### 3.3 Magic, attacks, combat, defense, and status effects

| WordPress ID | Existing post |
|---:|---|
| 335 | [Attacking monsters](https://angbandos.skarstech.com/wiki/attacking-monsters/) |
| 361 | [Spells](https://angbandos.skarstech.com/wiki/spells/) |
| 363 | [Prayers](https://angbandos.skarstech.com/wiki/prayers/) |
| 552 | [Monster Memories](https://angbandos.skarstech.com/wiki/monster-memories/) |
| 554 | [Your Weapon](https://angbandos.skarstech.com/wiki/your-weapon/) |
| 557 | [Your Armor Class](https://angbandos.skarstech.com/wiki/your-armor-class/) |
| 559 | [Monster status effects](https://angbandos.skarstech.com/wiki/monster-status-effects/) |
| 561 | [Non-melee attacks and resistances](https://angbandos.skarstech.com/wiki/non-melee-attacks-and-resistances/) |
| 563 | [A note on speed](https://angbandos.skarstech.com/wiki/a-note-on-speed/) |
| 735 | [A Fighting Chance](https://angbandos.skarstech.com/wiki/a-fighting-chance/) |
| 737 | [Missile Damage](https://angbandos.skarstech.com/wiki/missile-damage/) |
| 764 | [Rangers have a bow](https://angbandos.skarstech.com/wiki/rangers-have-a-bow/) |
| 817 | [Don’t forget your Ranged Attacks!](https://angbandos.skarstech.com/wiki/dont-forget-your-ranged-attacks/) |

### 3.4 Items, equipment, inventory, identification, and treasure

| WordPress ID | Existing post |
|---:|---|
| 482 | [Items](https://angbandos.skarstech.com/wiki/items/) |
| 517 | [Objects Found In The Dungeon](https://angbandos.skarstech.com/wiki/objects-found-in-the-dungeon/) |
| 519 | [Cursed Objects](https://angbandos.skarstech.com/wiki/cursed-objects/) |
| 554 | [Your Weapon](https://angbandos.skarstech.com/wiki/your-weapon/) |
| 565 | [Ego weapons and armor](https://angbandos.skarstech.com/wiki/ego-weapons-and-armor/) |
| 567 | [Ego Melee Weapons](https://angbandos.skarstech.com/wiki/ego-melee-weapons/) |
| 569 | [Ego Missile Launchers and Ammo](https://angbandos.skarstech.com/wiki/ego-missile-launchers-and-ammo/) |
| 571 | [Ego Armors and Shields](https://angbandos.skarstech.com/wiki/ego-armors-and-shields/) |
| 573 | [Ego Helms](https://angbandos.skarstech.com/wiki/ego-helms/) |
| 575 | [Ego Cloaks](https://angbandos.skarstech.com/wiki/ego-cloaks/) |
| 577 | [Ego Gloves](https://angbandos.skarstech.com/wiki/ego-gloves/) |
| 579 | [Ego Boots](https://angbandos.skarstech.com/wiki/ego-boots/) |
| 770 | [Identifying your items](https://angbandos.skarstech.com/wiki/identifying-your-items/) |
| 780 | [Black Market Deals](https://angbandos.skarstech.com/wiki/black-market-deals/) |
| 784 | [On Depth and Item Value](https://angbandos.skarstech.com/wiki/on-depth-and-item-value/) |
| 786 | [The monster barely matters](https://angbandos.skarstech.com/wiki/the-monster-barely-matters/) |
| 788 | [Regarding Artifacts](https://angbandos.skarstech.com/wiki/regarding-artifacts/) |
| 813 | [Item Collecting](https://angbandos.skarstech.com/wiki/item-collecting/) |

### 3.5 Dungeon, exploration, environment, and game progression

| WordPress ID | Existing post |
|---:|---|
| 333 | [Exploring the Dungeon](https://angbandos.skarstech.com/wiki/exploring-the-dungeon/) |
| 492 | [Symbols On Your Map](https://angbandos.skarstech.com/wiki/symbols-on-your-map/) |
| 500 | [The Town Level](https://angbandos.skarstech.com/wiki/the-town-level/) |
| 503 | [Features that do not block line of sight](https://angbandos.skarstech.com/wiki/features-that-do-not-block-line-of-sight/) |
| 505 | [Features that block line of sight](https://angbandos.skarstech.com/wiki/features-that-block-line-of-sight/) |
| 511 | [Townspeople](https://angbandos.skarstech.com/wiki/townspeople/) |
| 513 | [Town Buildings](https://angbandos.skarstech.com/wiki/town-buildings/) |
| 515 | [Within The Dungeon](https://angbandos.skarstech.com/wiki/within-the-dungeon/) |
| 521 | [Mining](https://angbandos.skarstech.com/wiki/mining/) |
| 523 | [Traps](https://angbandos.skarstech.com/wiki/traps/) |
| 525 | [Staircases, Secret Doors, Passages, and Rooms](https://angbandos.skarstech.com/wiki/staircases-secret-doors-passages-and-rooms/) |
| 527 | [Level and object feelings](https://angbandos.skarstech.com/wiki/level-and-object-feelings/) |
| 529 | [Winning The Game](https://angbandos.skarstech.com/wiki/winning-the-game/) |
| 531 | [Upon Death and Dying](https://angbandos.skarstech.com/wiki/upon-death-and-dying/) |
| 772 | [The dungeon is dark](https://angbandos.skarstech.com/wiki/the-dungeon-is-dark/) |
| 778 | [Level 1 is still there](https://angbandos.skarstech.com/wiki/level-1-is-still-there/) |
| 811 | [Start from the Beginning](https://angbandos.skarstech.com/wiki/start-from-the-beginning/) |

### 3.6 Commands, controls, and interface behavior

| WordPress ID | Existing post |
|---:|---|
| 337 | [Playing the Game](https://angbandos.skarstech.com/wiki/playing-the-game/) |
| 339 | [Command Descriptions](https://angbandos.skarstech.com/wiki/command-descriptions/) |
| 596 | [Original Keyset Command Summary](https://angbandos.skarstech.com/wiki/original-keyset-command-summary/) |
| 598 | [Roguelike Keyset Command Summary](https://angbandos.skarstech.com/wiki/roguelike-keyset-command-summary/) |
| 600 | [Special Keys](https://angbandos.skarstech.com/wiki/special-keys/) |
| 602 | [Command Counts](https://angbandos.skarstech.com/wiki/command-counts/) |
| 604 | [Selection of Objects](https://angbandos.skarstech.com/wiki/selection-of-objects/) |
| 606 | [Shape Changes](https://angbandos.skarstech.com/wiki/shape-changes/) |
| 616 | [Inventory Commands](https://angbandos.skarstech.com/wiki/inventory-commands/) |
| 618 | [Movement Commands](https://angbandos.skarstech.com/wiki/movement-commands/) |
| 620 | [Resting Commands](https://angbandos.skarstech.com/wiki/resting-commands/) |
| 622 | [Alter Commands](https://angbandos.skarstech.com/wiki/alter-commands/) |
| 624 | [Spell Commands](https://angbandos.skarstech.com/wiki/spell-commands/) |
| 626 | [Object Manipulation Commands](https://angbandos.skarstech.com/wiki/object-manipulation-commands/) |
| 628 | [Magical Object Commands](https://angbandos.skarstech.com/wiki/magical-object-commands/) |
| 630 | [Throwing and Missile Weapons](https://angbandos.skarstech.com/wiki/throwing-and-missile-weapons/) |
| 632 | [Looking Commands](https://angbandos.skarstech.com/wiki/looking-commands/) |
| 634 | [Message Commands](https://angbandos.skarstech.com/wiki/message-commands/) |
| 636 | [Game Status Commands](https://angbandos.skarstech.com/wiki/game-status-commands/) |
| 638 | [Saving and Exiting Commands](https://angbandos.skarstech.com/wiki/saving-and-exiting-commands/) |
| 640 | [Help Commands](https://angbandos.skarstech.com/wiki/help-commands/) |
| 642 | [Extra Commands](https://angbandos.skarstech.com/wiki/extra-commands/) |
| 645 | [User Pref File Commands](https://angbandos.skarstech.com/wiki/user-pref-file-commands/) |
| 647 | [Special Keys](https://angbandos.skarstech.com/wiki/special-keys-2/) |
| 649 | [Command Counts](https://angbandos.skarstech.com/wiki/command-counts-2/) |

### 3.7 Player guides, tactics, and survival advice

| WordPress ID | Existing post |
|---:|---|
| 329 | [A quick demonstration](https://angbandos.skarstech.com/wiki/a-quick-demonstration/) |
| 347 | [A Players’ Guide to Angband](https://angbandos.skarstech.com/wiki/a-players-guide-to-angband/) |
| 434 | [The Basics](https://angbandos.skarstech.com/wiki/the-basics/) |
| 436 | [The Aim of the Game](https://angbandos.skarstech.com/wiki/the-aim-of-the-game/) |
| 438 | [Getting Started](https://angbandos.skarstech.com/wiki/getting-started/) |
| 440 | [Some Basic Game Hints](https://angbandos.skarstech.com/wiki/some-basic-game-hints/) |
| 709 | [The basics](https://angbandos.skarstech.com/wiki/the-basics-2/) |
| 718 | [Fighting Power](https://angbandos.skarstech.com/wiki/fighting-power/) |
| 720 | [Plan to be deep](https://angbandos.skarstech.com/wiki/plan-to-be-deep/) |
| 722 | [On Bad Luck](https://angbandos.skarstech.com/wiki/on-bad-luck/) |
| 724 | [Face-palm Tips](https://angbandos.skarstech.com/wiki/face-palm-tips/) |
| 726 | [Surviving to Dungeon Level 31 / 36](https://angbandos.skarstech.com/wiki/surviving-to-clvl-31-dlvl-36/) |
| 739 | [Summary](https://angbandos.skarstech.com/wiki/summary/) |
| 745 | [The first trip](https://angbandos.skarstech.com/wiki/the-first-trip/) |
| 747 | [What to kill](https://angbandos.skarstech.com/wiki/what-to-kill/) |
| 749 | [What to ignore](https://angbandos.skarstech.com/wiki/what-to-ignore/) |
| 751 | [What to avoid](https://angbandos.skarstech.com/wiki/what-to-avoid/) |
| 758 | [Start simple](https://angbandos.skarstech.com/wiki/start-simple/) |
| 760 | [Focus!](https://angbandos.skarstech.com/wiki/focus/) |
| 762 | [Use that stuff](https://angbandos.skarstech.com/wiki/use-that-stuff/) |
| 766 | [Stockpile!](https://angbandos.skarstech.com/wiki/stockpile/) |
| 768 | [An item you don’t use is useless](https://angbandos.skarstech.com/wiki/an-item-you-dont-use-is-useless/) |
| 774 | [You can RUN AWAY](https://angbandos.skarstech.com/wiki/you-can-run-away/) |
| 776 | [Get away NOW!](https://angbandos.skarstech.com/wiki/get-away-now/) |
| 782 | [Try a Different Strategy](https://angbandos.skarstech.com/wiki/try-a-different-strategy/) |
| 807 | [RUN AWAY!](https://angbandos.skarstech.com/wiki/run-away/) |
| 809 | [Information Awareness](https://angbandos.skarstech.com/wiki/information-awareness/) |
| 815 | [Take a Break](https://angbandos.skarstech.com/wiki/take-a-break/) |

### 3.8 Frequently asked questions, support, and developer-facing legacy posts

These posts are included in the 135-post Game Guide category inventory because they are currently published there. Their eventual placement in the new documentation architecture is not assumed.

| WordPress ID | Existing post | Initial disposition |
|---:|---|---|
| 350 | [Frequently Asked Questions](https://angbandos.skarstech.com/wiki/frequently-asked-questions/) | Inspect individual FAQ entries and route gameplay questions to Game Guide; project/development questions elsewhere. |
| 353 | [Debug Command Descriptions](https://angbandos.skarstech.com/wiki/debug-command-descriptions/) | Likely Developer material; not ordinary player guidance. |
| 826 | [How do I report a bug?](https://angbandos.skarstech.com/wiki/how-do-i-report-a-bug/) | Community/support guidance, not a gameplay mechanic. |
| 828 | [Dark monsters are hard to see](https://angbandos.skarstech.com/wiki/dark-monsters-are-hard-to-see/) | Interface/visibility question; verify whether the described setting still exists. |
| 830 | [Is there a way to disable that thing that pops up when you hit the enter key?](https://angbandos.skarstech.com/wiki/is-there-a-way-to-disable-that-thing-that-pops-up-when-you-hit-the-enter-key/) | Legacy keymap/interface support; verify current UI relevance. |
| 832 | [What are the current plans for the game?](https://angbandos.skarstech.com/wiki/what-are-the-current-plans-for-the-game/) | Project information, not Game Play. |
| 834 | [How do I suggest an idea/feature?](https://angbandos.skarstech.com/wiki/how-do-i-suggest-an-idea-feature/) | Community/project process. |
| 836 | [How do I get a copy of the source code?](https://angbandos.skarstech.com/wiki/how-do-i-get-a-copy-of-the-source-code/) | Developer onboarding. |
| 838 | [How do I compile the game?](https://angbandos.skarstech.com/wiki/how-do-i-compile-the-game/) | Developer onboarding. |
| 840 | [How do I contribute to the game?](https://angbandos.skarstech.com/wiki/how-do-i-contribute-to-the-game/) | Developer/community contribution guidance. |

## 4. Preliminary candidate subject map

The following is a first-pass mapping from the existing posts to broader gameplay subjects. It is deliberately provisional. It does not yet assign final topic IDs or assert that a new article is required for every old post.

| Candidate subject | Existing material that informs discovery |
|---|---|
| Character creation and birth options | Creating a Character; Character Classes; Character Characteristics; Character Name; Stat rollers |
| Races and racial characteristics | Races Bonus Tables; Character Characteristics; Stat Bonus Tables; Ability Tables |
| Classes and class abilities | Classes; Character Classes; Attacks; Spells; Prayers; Stat Bonus Tables; Ability Tables |
| Attributes and derived statistics | Ability Scores; Strength; Intelligence; Wisdom; Dexterity; Constitution; Charisma; Stats |
| Skills and proficiency | Skills; Ability Tables; Stat Bonus Tables |
| Character resources and progression | Character Classes; Constitution; Wisdom; Intelligence; Charisma; Stats; Getting Started |
| Gods, worship, and favour | Great Ones; Prayers; Classes |
| Spellcasting and prayers | Spells; Prayers; Spell Commands; Ability Scores; Intelligence; Wisdom; Charisma |
| Magical devices and item activations | Items; Magical Object Commands; Ability Scores; Intelligence |
| Melee combat | Attacking monsters; Your Weapon; Attacks; Strength; Dexterity; A Fighting Chance |
| Ranged combat and throwing | Attacking monsters; Throwing and Missile Weapons; Missile Damage; Rangers have a bow; Don’t forget your Ranged Attacks |
| Armor, defense, and damage mitigation | Your Armor Class; Ego Armors and Shields; Constitution; Non-melee attacks and resistances |
| Monster attacks and special effects | Attacking monsters; Monster status effects; Non-melee attacks and resistances; Monster Memories |
| Speed, energy, and turn timing | A note on speed; Strength; inventory/encumbrance advice |
| Monsters and monster knowledge | Monsters (both posts); Monster Memories; Monster status effects; player tactics |
| Dungeon structure and level travel | Within The Dungeon; Staircases, Secret Doors, Passages, and Rooms; The Aim of the Game; Winning The Game |
| Dungeon visibility and mapping | Symbols On Your Map; Features that block/do not block line of sight; The dungeon is dark; Looking Commands |
| Terrain, doors, and mining | Mining; Traps; Alter Commands; Staircases, Secret Doors, Passages, and Rooms |
| Traps and disarming | Traps; Skills; Ability Tables; Alter Commands |
| Town, shops, and economy | The Town Level; Town Buildings; Townspeople; Charisma; Black Market Deals |
| Item generation, drops, and value | Objects Found In The Dungeon; On Depth and Item Value; The monster barely matters; Regarding Artifacts |
| Item identification and knowledge | Identifying your items; Items; Game Status Commands |
| Inventory, equipment, and encumbrance | Inventory Commands; Your Weapon; Strength; Items; Item Collecting |
| Curses, ego items, and artifacts | Cursed Objects; Ego weapons and armor; all ego equipment subarticles; Regarding Artifacts |
| Food, light, and survival resources | Object Manipulation Commands; Some Basic Game Hints; The dungeon is dark; Stockpile! |
| Commands and player interaction | Playing the Game; Command Descriptions; all command-specific articles; keyset summaries |
| Death, victory, and campaign goals | The Aim of the Game; Winning The Game; Upon Death and Dying; escape and survival advice |
| Player strategy and risk management | A Players’ Guide to Angband; Some Basic Game Hints; the player-contributed survival/tactics posts |

This map is a discovery aid. It must be reconciled with the actual AngbandOS implementation and the original Angband baseline before becoming the final catalog.

## 5. Intake limitations and next steps

The existing posts have been inventoried and screened, but this does **not** mean their mechanics, numerical tables, or instructions have been validated against current AngbandOS.

Next steps:

1. Compare this legacy subject map with the current AngbandOS implementation to identify which subjects still exist and discover gameplay systems missing from the old guide.
2. Select and record the original Angband version/source baseline for historical comparison.
3. Resolve duplicates and decide which legacy material should be consolidated, rewritten, retained as reference data, moved to another Wiki area, or retired.
4. Add stable Game Play topic IDs to the master catalog only after the candidate hierarchy has been reconciled.
5. For each topic, record the current source files and implementation paths during the subsequent research phase.

Do not copy old factual claims or tables into new Game Guide articles without implementation verification.
