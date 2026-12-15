# AngbandOS Game Play — Existing WordPress Content Inventory

**Status:** Initial source intake completed; implementation validation not started  
**Source site:** [AngbandOS Wiki — Game Reference](https://angbandos.skarstech.com/wiki/)  
**WordPress site:** `259717578` (`https://angbandos.skarstech.com/wiki`)  
**WordPress category:** Game Guide (category ID `1`)  
**Inventory date:** 2026-12-13  
**Related master document:** [Game Play Documentation Catalog](wiki-game-play-documentation-catalog.md)

## 1. Purpose and interpretation

This document records the existing published Game Reference posts as a historical source inventory. It is not an approved list of articles for the current Game Reference documentation phase.

The WordPress site contains **146 published posts** in total. Of those, **135 published posts** are assigned to the Game Reference category (category ID `1`). All 135 were retrieved for this intake and screened for their subject matter. The remaining 11 published posts belong to other documentation areas and are outside this Game Play intake: three AngbandOS Developer posts (category ID `70`) and eight Game Designer posts (category ID `69`).

This is an inventory of legacy source material, not an endorsement of its accuracy or a declaration that each post should become a new article.

**The existing WordPress content is not authoritative for current AngbandOS behavior.** Much of it is inherited from Angband/Cthangband-era documentation and player-contributed guides. It contains version-specific instructions, historical assumptions, repeated material, and details that may no longer apply. Every gameplay claim must be checked against the current AngbandOS implementation before it is reused in a new article.

The source posts are useful in three ways:

1. They identify gameplay subjects that the previous documentation considered important.
2. They contain terminology, explanations, tables, examples, and player advice that may be worth preserving after verification.
3. They provide a coverage checklist against which the eventual Game Reference catalog can be compared.

## 2. Initial findings

The existing Game Reference already touches a broad range of subjects:

- Character creation, races, classes, attributes, skills, character progression, and character identity.
- Spellcasting, prayers, spellbooks, magical devices, and special powers.
- Movement, exploration, dungeon navigation, town activity, terrain, doors, traps, mining, and stairs.
- Combat, melee, ranged attacks, monster attacks, speed, armor, resistances, and status effects.
- Items, inventory, equipment, curses, identification, consumables, ego items, artifacts, and treasure.
- Shops, townspeople, gold, item value, and resource management.
- Commands, keysets, selection prompts, resting, saving, messages, and user options.
- Winning, death, survival strategy, tactical advice, and frequently asked questions.

This confirms that the previous Game Reference is a useful discovery source, but it is not a complete inventory of AngbandOS gameplay systems. Its organization is uneven: some posts are broad chapters, some are narrow mechanics, some are raw reference tables, some are advice fragments, and some are legacy interface documentation.

### 2.1 Notable duplication and content-quality issues

The following items should be treated carefully during reconciliation:

- **Character Classes** (post 57) and **Character Characteristics** (post 451) cover substantially the same broad character overview.
- **Races Bonus Tables** (post 355) and **Classes** (post 357) appear to contain the same race bonus table content; the latter title does not match its body.
- **Special Keys** (posts 600 and 647) and **Command Counts** (posts 602 and 649) have duplicate or near-duplicate versions.
- **The Basics** (post 434) and **The basics** (post 709) are different pieces: one introduces basic controls and screen interaction; the other is a strategic guide to winning.
- The two **Monsters** posts are not equivalent: post 181 is a dynamically rendered product-catalog listing, while post 509 is a monster-symbol legend.
- **Items**, **Objects**, **Objects Found In The Dungeon**, and the individual ego-item posts overlap but serve different reference purposes.
- Several command articles are fragmented into many small pages. The new catalog should decide whether these belong in one command reference, task-oriented articles, or a combination.
- **Debug Command Descriptions** (post 353) documents debug/developer facilities and may not belong in player-facing Game Reference content.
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

## 3. Existing Game Reference posts

The following list accounts for all 135 published posts assigned to the Game Reference category at the time of intake. WordPress post IDs are included to make each source record unambiguous. Links point to the original published posts.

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

These posts are included in the 135-post Game Reference category inventory because they are currently published there. Their eventual placement in the new documentation architecture is not assumed.

| WordPress ID | Existing post | Initial disposition |
|---:|---|---|
| 350 | [Frequently Asked Questions](https://angbandos.skarstech.com/wiki/frequently-asked-questions/) | Inspect individual FAQ entries and route gameplay questions to Game Reference; project/development questions elsewhere. |
| 353 | [Debug Command Descriptions](https://angbandos.skarstech.com/wiki/debug-command-descriptions/) | Likely Developer material; not ordinary player guidance. |
| 826 | [How do I report a bug?](https://angbandos.skarstech.com/wiki/how-do-i-report-a-bug/) | Community/support guidance, not a gameplay mechanic. |
| 828 | [Dark monsters are hard to see](https://angbandos.skarstech.com/wiki/dark-monsters-are-hard-to-see/) | Interface/visibility question; verify whether the described setting still exists. |
| 830 | [Is there a way to disable that thing that pops up when you hit the enter key?](https://angbandos.skarstech.com/wiki/is-there-a-way-to-disable-that-thing-that-pops-up-when-you-hit-the-enter-key/) | Legacy keymap/interface support; verify current UI relevance. |
| 832 | [What are the current plans for the game?](https://angbandos.skarstech.com/wiki/what-are-the-current-plans-for-the-game/) | Project information, not Game Play. |
| 834 | [How do I suggest an idea/feature?](https://angbandos.skarstech.com/wiki/how-do-i-suggest-an-idea-feature/) | Community/project process. |
| 836 | [How do I get a copy of the source code?](https://angbandos.skarstech.com/wiki/how-do-i-get-a-copy-of-the-source-code/) | Developer onboarding. |
| 838 | [How do I compile the game?](https://angbandos.skarstech.com/wiki/how-do-i-compile-the-game/) | Developer onboarding. |
| 840 | [How do I contribute to the game?](https://angbandos.skarstech.com/wiki/how-do-i-contribute-to-the-game/) | Developer/community contribution guidance. |

### Getting Started — player onboarding and progression

This category provides a guided path from a new character's first steps through exploration, survival, and completing the game. Unlike Game Reference mechanics articles, these articles focus on what players should do, how to approach decisions, and how the different mechanics fit together during play.

| Article | Description / summary | Legacy posts that may help identify questions |
|---|---|---|
| Quick Start | Gives a new player a concise, practical introduction to starting a character, understanding the interface, and taking the first meaningful actions in the game. It should get the player playing without attempting to explain every system. | A quick demonstration; The Basics; Getting Started; Start from the Beginning |
| Preparing for Your Adventure | Guides players through character creation, initial preparation, understanding their starting resources, using the town, and setting out on the first adventure. | Creating a Character; The first trip; Town-related guidance; Some Basic Game Hints |
| Exploration and Progression | Guides players through exploring areas and levels, finding and using routes, managing exploration, gaining experience, and making decisions about when and where to progress. | Exploring the Dungeon; Within The Dungeon; Staircases, Secret Doors, Passages, and Rooms; Plan to be deep; Level 1 is still there |
| Survival and Strategy | Brings together practical advice for managing danger, combat, equipment, resources, retreat, and changing tactics. It should teach decision-making without duplicating the mechanics explanations in Game Reference. | A Players’ Guide to Angband; Fighting Power; On Bad Luck; Face-palm Tips; What to kill; What to ignore; What to avoid; RUN AWAY advice; Try a Different Strategy |
| Winning the Game | Explains the overall objective, major milestones, and the player's path to completing the game. Keep game-specific names, encounters, and content details in the Angband Catalog. | The Aim of the Game; Winning The Game; summary and end-goal guidance |




### 3.9 Other published Wiki articles — Game Designer and AngbandOS Developer

The WordPress site has 146 published posts in total. The 135 Game Guide-category posts are covered in sections 3.1–3.8. The remaining 11 published posts already belong to the separate Game Designer and Developer areas; they are not candidates for Game Reference or Angband Catalog.

| ID | Published article | Existing Wiki destination | Disposition |
|---:|---|---|---|
| 939 | Activations | Game Designer | Keep in Game Designer; configuration reference, not player-facing mechanics or game-content catalog. |
| 941 | Animations | Game Designer | Keep in Game Designer; document configuration and authoring concepts. |
| 943 | Artifact-Bias Weighted Randoms | Game Designer | Keep in Game Designer; configuration/generation design reference. |
| 945 | Attacks | Game Designer | Keep in Game Designer; document attack configuration and design properties. |
| 947 | Attribute Filters | Game Designer | Keep in Game Designer; configuration/filter reference. |
| 950 | Attributes | Game Designer | Keep in Game Designer; configuration reference, distinct from the player-facing Game Reference — Attributes article. |
| 952 | Character Class Abilities | Game Designer | Keep in Game Designer; configuration reference, not the Angband Catalog listing of classes or abilities. |
| 937 | Dungeons | Game Designer | Keep in Game Designer; document dungeon configuration and design. |
| 888 | Artwork | Developer | Keep in Developer; technical/art pipeline documentation. |
| 931 | Developer Design Notes and Insights | Developer | Keep in Developer; development notes and architecture/design discussion. |
| 929 | Random Number Generation | Developer | Keep in Developer; technical implementation documentation. |

**Result:** The full published Wiki inventory is 146 posts: 135 Game Guide-category posts plus 8 Game Designer posts and 3 Developer posts. The 11 Game Designer/Developer articles fit neither Game Reference nor Angband Catalog because those are separate documentation areas by design.

## Table of Contents

The **Table of Contents** is the master organization and naming authority for the AngbandOS Wiki. The eight top-level **Wiki sections** are listed below in their approved order. Use *Wiki section* for these eight major areas and *article* for the individual entries within them. Article titles and summaries are authoritative; use these names consistently in planning, cross-references, and future Wiki work.

### 1. Getting Started with Angband

A concrete, sequential guide to vanilla Angband, from creating a character to winning. Assume readers have never played an RPG or Angband. Explain terms as they come up and show what to do, why, and what to expect using verified native Angband mechanics. All five lessons use this same scope.

| # | Article | Summary |
|---:|---|---|
| 1 | Quick Start | Gives new players a concise introduction to starting a character, understanding the interface, and taking their first meaningful actions. |
| 2 | Preparing for Your Adventure | Covers character creation, initial preparation, starting resources, town activities, and setting out on the first adventure. |
| 3 | Exploration and Progression | Guides players through exploring areas and levels, finding routes, gaining experience, and deciding when and where to progress. |
| 4 | Survival and Strategy | Provides practical advice for managing danger, combat, equipment, resources, retreat, and changing tactics. |
| 5 | Winning the Game | Explains vanilla Angband’s objective, verified milestones, and route to victory for a first-time RPG player. |

### 2. History of Angband

A unified historical section covering the origins and evolution of Angband and the history of AngbandOS, including its Cthangband foundation, refactoring and architectural evolution evidenced by GitHub commits, and the long-term AngbandOS vision. Cross-reference the Angband Variants Encyclopedia rather than duplicating its family tree, listing or variant articles. The approved standalone articles, in TOC order, are:

- **Origins of Angband** — Rogue, Moria, UMoria, the creation of Angband, major releases, maintainership changes and historical evolution.
- **AngbandOS Chronology** — dated milestones from its Cthangband foundation through refactoring, modernization and architectural evolution, supported by GitHub commit history.
- **The Vision for AngbandOS** — project purpose, design philosophy, configurability, future direction and long-term objectives.
- **The Angband Community** — community history, collaboration and preservation, plus links to currently active forums, discussion groups and other community resources. Verify links periodically and distinguish inactive historical communities from active ones.
- **Credits** — standalone article acknowledging creators, maintainers and contributors to Angband, AngbandOS and their predecessor projects, with verified attribution.

Use dated milestones and primary-source references in historical coverage. Cross-reference variant articles rather than duplicating them.

### 3. Angband Variants Encyclopedia

The section's parent Page is itself the main encyclopedia article, containing the introduction, comprehensive family tree as a transparent PNG image, and Angband Variant Listing table. These are components of one article, not separate TOC entries. See [encyclopedia requirements](wiki-angband-flavors.md).

Every verified variant represented in the listing and tree receives exactly one dedicated child article. Order child articles chronologically by original release date, oldest first, not alphabetically. Unknown dates follow dated entries pending research; use name as a tie-breaker for identical dates. The full roster is established through research.

### 4. AngbandOS Web

A player-facing section specific to the AngbandOS Web client. Verify features and instructions against the AngbandOS Web implementation. Adapt relevant research articles to the actual web client, modifying or excluding unsupported or non-web behavior rather than reproducing native Angband or desktop-client instructions.

| # | Article | Summary |
|---:|---|---|
| 1 | Colors | Explains how players can change the colors used to display game elements and messages, where supported. |
| 2 | Commands | Command reference specific to the AngbandOS Web client. |
| 3 | Customization | Explains the overall options and configuration available to tailor gameplay and the user interface. |
| 4 | Keymaps | Explains how players map a key or key combination to a sequence of game commands. |
| 5 | Macros | Explains reusable command sequences or input automation, if AngbandOS supports a macro facility distinct from keymaps. |
| 6 | Subwindows | Explains how secondary information panels or windows can be displayed and configured. |
| 7 | Targeting | Explains target selection, navigation, commands and visual indicators by client. |
| 8 | User Preferences | Explains how interface and gameplay preferences are saved, loaded, and applied between sessions. |
| 9 | Visuals | Explains how the visual appearance of monsters, objects, terrain, and other game elements can be changed. |

### 5. Game Reference

The player-facing reference for reusable game systems and mechanics. It explains how the game works without becoming a listing of one particular game's content. Topics are alphabetized to make this reference section easier to scan; guided progression in native Angband remains the purpose of Getting Started with Angband.

| # | Article | Summary |
|---:|---|---|
| 1 | Abilities | Explains how characters use activated abilities and how those abilities affect gameplay. |
| 2 | Ability Scores | Explains the conceptual role of ability scores, distinct from the broader attribute system. |
| 3 | Armor | Explains how armor and armor class protect characters. |
| 4 | Attributes | Explains character attributes and how they influence abilities and gameplay. |
| 5 | Casting | Explains how characters cast spells and how casting is performed and resolved. |
| 6 | Character Advancement | Explains leveling, acquired abilities and progression benefits. |
| 7 | Character Classes | Explains how a character's class shapes starting abilities and gameplay options. |
| 8 | Character Creation | Explains how a new character is created and enters the game. |
| 9 | Character Status and Information | Explains how the player's current condition, attributes, and other character information are presented. |
| 10 | Combat | Explains how attacks are made and resolved, including how attacks connect with targets. |
| 11 | Cursed Items | Explains how curses affect items, characters, and the use or removal of cursed equipment. |
| 12 | Damage | Explains how damage is determined and how defenses and other effects change damage taken. |
| 13 | Death | Explains what happens when a character dies. |
| 14 | Digging and Mining | Explains digging and mining mechanics, terrain alteration and factors affecting digging performance. |
| 15 | Disarming | Explains the character capability used to safely disarm traps and, where supported, handle locks, including the factors that affect success. |
| 16 | Distance Attacks | Explains how characters attack creatures at a distance and how ranged attacks are resolved. |
| 17 | Doors | Explains how doors are encountered, opened, closed, discovered, and interacted with. |
| 18 | Dungeon Feelings | Explains indications of dungeon danger and treasure. |
| 19 | Dungeon Generation and Layout | Explains how dungeon levels are structured and generated, including their layouts and the features that shape exploration. |
| 20 | Economy | Explains value, costs, rewards, and other resources. |
| 21 | Equipment | Explains equipment containers, slots and equipment mechanics. |
| 22 | Experience | Explains how experience is earned, lost and restored. |
| 23 | Fighting | Explains the character's trained ability in close combat and how it contributes to melee attack outcomes. |
| 24 | Gods | Explains the general role of gods and how players interact with the god system. |
| 25 | Help | Explains how players access and use in-game help and reference information. |
| 26 | Hunger and Food | Explains how hunger develops, how food is used, and how hunger affects characters. |
| 27 | Input | Explains how player input is received and interpreted. |
| 28 | Inscriptions | Explains how notes and command-related inscriptions are attached to items and how the game uses them during item selection and interaction. |
| 29 | Inventory | Explains inventory containers, carrying and item management. |
| 30 | Item Enhancements | Explains how enhancements affect items. |
| 31 | Item Generation | Explains how items are generated. |
| 32 | Item Identification | Explains methods and processes for identifying items. |
| 33 | Item Knowledge | Explains known and unknown item properties and attributes. |
| 34 | Item Rarity | Explains rarity and availability conceptually. |
| 35 | Items | Introduces item mechanics and distinguishes generation, inventory, equipment, identification and knowledge. |
| 36 | Light and Darkness | Explains how illumination and darkness affect what characters can see and how they explore. |
| 37 | Line of Sight | Explains how walls, terrain, and other obstructions affect visibility. |
| 38 | Magical Devices | Explains the character capability used to operate magical devices and the factors that influence successful use. |
| 39 | Map Knowledge | Explains how explored areas and discovered information appear on the player's map. |
| 40 | Melee | Explains how characters make close-range attacks against adjacent creatures. |
| 41 | Messages and Notifications | Explains how the game communicates events, warnings, and action results to the player. |
| 42 | Monster Behavior | Explains how monsters perceive their surroundings, make decisions, move, attack, use abilities, and respond to the player and environment. |
| 43 | Monster Drops | Explains how monsters yield items and rewards. |
| 44 | Monster Knowledge | Explains what information characters learn and retain about monsters, and how that knowledge is presented. |
| 45 | Movement | Explains how characters move through the world and how movement attempts are handled. |
| 46 | Mutations and Racial Powers | Explains how mutations and racial powers are acquired or granted, affect characters, and influence gameplay. |
| 47 | Perception | Explains how characters notice or discover information about their surroundings and creatures. |
| 48 | Quests | Explains quest acceptance, progression, completion and failure. |
| 49 | Races | Explains how a character's race influences starting traits and gameplay. |
| 50 | Resistance | Explains how characters and creatures resist or reduce attacks and other harmful effects. |
| 51 | Resting and Recovery | Explains how characters rest, wait, and recover during play. |
| 52 | Running | Explains how characters move quickly across explored areas and respond to obstacles and interruptions. |
| 53 | Save and Restore | Explains how a game is saved and later resumed. |
| 54 | Saving Throws | Explains the character's ability to resist hostile effects and how saving throws are determined. |
| 55 | Scent | Explains how scent information is produced and used to track or locate creatures. |
| 56 | Searching | Explains active searching, discovery of hidden features, searching capability and its distinction from passive perception. |
| 57 | Shooting | Explains the character's ability to use ranged weapons and how it contributes to ranged attack outcomes. |
| 58 | Speed | Explains how speed affects the rate at which actors receive opportunities to act. |
| 59 | Stealth | Explains the character's ability to move without attracting attention and how stealth affects creature awareness and encounters. |
| 60 | Stores | Explains store mechanics, merchandise and transactions conceptually. |
| 61 | Targeting | Explains targeting mechanics, restrictions and valid targets. |
| 62 | Terrain | Explains how characters interact with terrain and environmental features. |
| 63 | Timed Effects | Explains how temporary effects begin, persist, influence gameplay, and expire. |
| 64 | Towns | Explains town facilities and their role in gameplay. |
| 65 | Traps | Explains how traps are encountered, detected, triggered, and affect characters. |
| 66 | Turn Scheduling and Energy | Explains the turn-based system, actor turns, action energy, and how actors receive opportunities to act. |
| 67 | Visibility | Explains when locations and creatures are visible to the player. |
| 68 | Wilderness | Explains how characters travel through and explore areas outside town and dungeon levels. |

### 6. Angband Catalog

A game-specific reference for native Angband entities, including applicable hidden, rare, disabled, inaccessible and unused entities. Use official Angband documentation and native Angband source, data and game behavior; do not use the current AngbandOS pack. Review calculations one at a time with the mechanic or entity they describe; do not assume a common formulas destination.

| # | Article | Summary |
|---:|---|---|
| 1 | Ability Scores | Catalogs individual ability scores and their numerical effects and tables. |
| 2 | Ammunition | Lists and describes shots, arrows, and bolts. |
| 3 | Amulets | Lists and describes the game's amulets and their properties. |
| 4 | Armor | Lists protective equipment, including body armor, cloaks, shields, helmets, crowns, gloves, and boots. |
| 5 | Books | Lists the game's spellbooks and prayer books. |
| 6 | Bows and Launchers | Lists bows, slings, and crossbows used to fire ammunition. |
| 7 | Character Classes | Lists AngbandOS character classes and describes their defining characteristics and game-specific abilities. |
| 8 | Chests | Lists chests and their game-specific properties. |
| 9 | Digging Tools | Lists picks, shovels, and other tools used for digging. |
| 10 | Fixed Artifacts | Lists the game's fixed artifacts, including their properties and lore. |
| 11 | Flasks and Fuel | Lists flasks of oil and other fuel items. |
| 12 | Food and Mushrooms | Lists food items and mushrooms. |
| 13 | Gods | Lists individual gods, their identities, descriptions, lore, relationships, and game-specific details. |
| 14 | Gold and Treasure | Describes gold, gems, and other treasure objects. |
| 15 | Items | Introduces the game's item families and provides navigation to the item-class catalog. |
| 16 | Light Sources | Lists torches, lanterns, and other light sources. |
| 17 | Miscellaneous Objects | Lists other general object types that do not fit the main item families. |
| 18 | Monster Lore | Catalogs AngbandOS monsters and their descriptions, lore, characteristics, and distinctive abilities. |
| 19 | Potions | Lists and describes the potions available in the game. |
| 20 | Quests | Catalogs configured quests, types, objectives and rewards. |
| 21 | Races | Lists AngbandOS races and describes their defining characteristics and game-specific traits. |
| 22 | Rare Enhancements | Lists and describes rare enhancements that can appear on items, including their distinctive properties and effects. |
| 23 | Rings | Lists the game's rings and their properties. |
| 24 | Rods | Lists and describes the rods available in the game. |
| 25 | Scrolls | Lists and describes the scrolls available in the game. |
| 26 | Spells | Lists individual vanilla Angband spells and describes their effects and game-specific properties. |
| 27 | Staffs | Lists and describes the staffs available in the game. |
| 28 | Stores | Catalogs configured store types and applicable pricing and inventory rules. |
| 29 | Wands | Lists and describes the wands available in the game. |
| 30 | Weapons | Lists melee weapons, including hafted weapons, polearms, and swords. |

### 7. Game Designer

Documents the GameConfiguration model for people designing, configuring, extending, and balancing game content. Coverage includes configuration classes and every property, their meanings, defaults, relationships, constraints, and usage. Its inventory is driven by configuration metadata.

The current source inventory is taken from the `AngbandOS.Core.Interface.Configuration` project on the `dev` branch. It contains **93 concrete configuration classes**. The two abstract singleton base classes, `CompositeSingletonGameConfiguration` and `NonCompositeSingletonGameConfiguration`, are excluded because they are not standalone configuration articles. The supporting `IGetKeyGameConfiguration` interface is also excluded. Each listed class is a planned Game Designer reference entry; documentation must cover the class role and every applicable property.

#### Game Designer article naming convention

Article titles name the **family or type of configuration objects** documented by the article, rather than mechanically reproducing the singular C# class name. Use natural, readable English and plural nouns when the article covers a family of configuration objects. Preserve meaningful technical terms from the source type, but do not add a plural ending if it makes the title awkward or changes the term's meaning. The displayed title should communicate the subject clearly; the original C# class name remains unchanged in the inventory for traceability. Alphabetize entries by their displayed article titles.

The five configuration families containing `WeightedRandom` use the approved article-title term **Weighted Choices**. This describes the collection of alternatives and their relative weights that the designer configures. It is a natural plural phrase consistent with the naming convention; the underlying C# class names remain unchanged for source traceability.

| Article title | Source class | Documentation scope |
|---|---|---|
| Ability Score Scripts | `AbilityScoreScriptGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Activations | `ActivationGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Animations | `AnimationGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Artifact Bias Nullable Reference Attributes | `ArtifactBiasNullableReferenceAttributeGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Artifact Bias Weighted Choices | `ArtifactBiasWeightedRandomGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Attacks | `AttackGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Attribute Filters | `AttributeFilterGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Bitwise Or Attributes | `BitwiseOrAttributeGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Cause Wounds Monster Spells | `CauseWoundsMonsterSpellGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Character Class Abilities | `CharacterClassAbilityGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Character Class Spells | `CharacterClassSpellGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Chest Traps | `ChestTrapGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Chest Trap Combinations | `ChestTrapCombinationGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Color Enum Attributes | `ColorEnumAttributeGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Conditionals | `ConditionalGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Conditional Scripts | `ConditionalScriptGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Conditional Widgets | `ConditionalWidgetGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Damage Learned Knowledge | `DamageLearnedKnowledgeGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Date Widgets | `DateWidgetGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Dungeons | `DungeonGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Dungeon Guardians | `DungeonGuardianGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Duration Learned Knowledge | `DurationLearnedKnowledgeGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Experience Learned Knowledge | `ExperienceLearnedKnowledgeGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Games | `GameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Game Commands | `GameCommandGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Game Message Widgets | `GameMessageWidgetGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Genders | `GenderGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Gods | `GodGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Help Groups | `HelpGroupGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Innate Totals | `InnateTotalsGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Int Widgets | `IntWidgetGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Item Classes | `ItemClassGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Item Enhancement Weighted Choices | `ItemEnhancementWeightedRandomGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Item Enhancements | `ItemEnhancementGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Item Factories | `ItemFactoryGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Item Factory Weighted Choices | `ItemFactoryWeightedRandomGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Item Filters | `ItemFilterGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Item Flavors | `ItemFlavorGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Item Identifications | `ItemIdentificationGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Label Widgets | `LabelWidgetGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Map Widgets | `MapWidgetGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Mapped Item Enhancements | `MappedItemEnhancementGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Mapped Spell Scripts | `MappedSpellScriptGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Martial Arts Attacks | `MartialArtsAttackGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Max Ranged Widgets | `MaxRangedWidgetGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Monster Races | `MonsterRaceGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Monster Race Filters | `MonsterRaceFilterGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Outfit Manifests | `OutfitManifestGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Patrons | `PatronGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Physical Attribute Sets | `PhysicalAttributeSetGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Plurals | `PluralGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Projectiles | `ProjectileGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Projectile Graphics | `ProjectileGraphicGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Projectile Monster Spells | `ProjectileMonsterSpellGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Projectile Script Weighted Choices | `ProjectileScriptWeightedRandomGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Projectile Scripts | `ProjectileScriptGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Races | `RaceGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Race Abilities | `RaceAbilityGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Race Genders | `RaceGenderGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Race Powers | `RacePowerGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Racial Power Tests | `RacialPowerTestGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Range Learned Knowledge | `RangeLearnedKnowledgeGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Ranged Weapon Bonuses | `RangedWeaponBonusGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Ranged Widgets | `RangedWidgetGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Realms | `RealmGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Realm Character Classes | `RealmCharacterClassGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Recharge Item Scripts | `RechargeItemScriptGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Render Message Scripts | `RenderMessageScriptGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Script Monster Spells | `ScriptMonsterSpellGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Scripts Attributes | `ScriptsAttributeGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Shopkeepers | `ShopkeeperGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Spells | `SpellGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Store Commands | `StoreCommandGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Store Factories | `StoreFactoryGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| String Nullable Reference Attributes | `StringNullableReferenceAttributeGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| String Widgets | `StringWidgetGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Summation Attributes | `SummationAttributeGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Summon Monster Spells | `SummonMonsterSpellGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Summon Scripts | `SummonScriptGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Summon Weighted Choices | `SummonWeightedRandomGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Sustenance Scripts | `SustenanceScriptGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Syllable Sets | `SyllableSetGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Symbols | `SymbolGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Talents | `TalentGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Teleport Self Scripts | `TeleportSelfScriptGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Text Widgets | `TextWidgetGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Tiles | `TileGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Time Widgets | `TimeWidgetGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Timer Scripts | `TimerScriptGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Towns | `TownGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Vaults | `VaultGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Views | `ViewGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
| Wizard Commands | `WizardCommandGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |

### 8. AngbandOS Developer

Documents AngbandOS source code, architecture, implementation decisions, development environment, build and contribution workflows, and technical details. This area includes manually authored Markdown articles and GhostDoc-generated API documentation.


## 4. Game Reference framework-mechanics candidates extracted from the legacy inventory

The legacy posts contain some useful pointers to generic mechanics, but their titles and descriptions often mix framework behavior with specific game content. The following are **candidate mechanics only**, not confirmed features or approved articles. The rows are separate article candidates where the subject warrants independent treatment; each must be traced through the current `AngbandOS.Core` implementation before entering the active catalog. In particular, perception, map knowledge, armor, economy, death, and save/restore are separate candidates rather than subsections of broader topics.

| Article | Description / summary | Legacy posts that may help identify questions |
|---|---|---|
| Character Creation | Explains how a new character is created and enters the game. | Creating a Character; Character Name |
| Character Classes | Explains how a character's class shapes its starting abilities and the options available during play. | Character Classes; Classes; Character Characteristics |
| Races | Explains how a character's race influences its starting traits and gameplay. | Races Bonus Tables; Character Characteristics |
| Attributes | Explains character attributes and how they influence abilities and gameplay. | Ability Scores; Stats; Skills; Stat rollers |
| Character Progression | Explains experience, levels, advancement, and character development. | Character Classes; Skills; Getting Started |
| Turn Scheduling and Energy | Explains the turn-based system, how the game schedules actor turns, how actions consume and accumulate energy, and how energy and speed determine when actors may act. | A note on speed; command and movement posts; Attacking monsters; Monster status effects; Monster Memories |
| Speed | Explains how speed affects the rate at which actors receive opportunities to act. | A note on speed |
| Movement | Explains how characters move through the world and how movement attempts are handled. | Movement Commands; Alter Commands |
| Running | Explains how characters move quickly across explored areas and how running responds to obstacles and interruptions. | Running commands; You can RUN AWAY; RUN AWAY! |
| Searching | Explains how characters search nearby areas for hidden features and other discoveries. | Exploring the Dungeon; Looking Commands; Searching-related commands |
| Visibility | Explains when locations and creatures are visible to the player. | The dungeon is dark; visibility-related posts |
| Wilderness | Explains how characters travel through and explore areas outside town and dungeon levels. | Exploring the Dungeon; legacy world and level-transition descriptions |
| Line of Sight | Explains how walls, terrain, and other obstructions affect visibility. | Features that block/do not block line of sight |
| Perception | Explains how characters notice or discover information about their surroundings and other creatures. | Looking Commands; visibility-related posts |
| Map Knowledge | Explains how explored areas and discovered information appear on the player's map. | Symbols On Your Map; Looking Commands |
| Experience Levels | Explains how characters gain experience, advance in level, and what reaching a new level means during play. | Character Classes; Skills; Getting Started |
| Hunger and Food | Explains how hunger develops, how food is used, and how hunger affects characters during play. | player survival and food-related legacy content |
| Terrain | Explains how characters interact with terrain and environmental features. | Alter Commands; Exploring the Dungeon |
| Doors | Explains how doors are encountered, opened, closed, discovered, and interacted with. | Staircases, Secret Doors, Passages, and Rooms; Alter Commands |
| Mining | Explains how characters alter or remove terrain through mining. | Mining |
| Traps | Explains how traps are encountered, detected, triggered, and affect characters. | Traps |
| Combat | Explains how attacks are made and resolved, including how attacks connect with targets. | Attacking monsters; A Fighting Chance |
| Melee | Explains how characters make close-range attacks against adjacent creatures and how those attacks are resolved. | Attacking monsters; Your Weapon; A Fighting Chance |
| Distance Attacks | Explains how characters attack creatures at a distance and how ranged attacks are resolved. | Missile Damage; Throwing and Missile Weapons; Ranged Attacks |
| Damage | Explains how damage is determined and how defenses and other effects change damage taken. | Non-melee attacks and resistances |
| Armor | Explains how armor and armor class protect characters. | Your Armor Class; armor-related legacy posts |
| Timed Effects | Explains how temporary effects begin, persist, influence gameplay, and expire. | Monster status effects |
| Resistance | Explains how characters and creatures resist or reduce attacks and other harmful effects. | Non-melee attacks and resistances |
| Casting | Explains how characters cast spells and how casting is performed and resolved. | Spells; Prayers; Spell Commands |
| Abilities | Explains how characters use activated abilities and how those abilities affect gameplay. | Magical Object Commands; ability-related implementation |
| Mutations and Racial Powers | Explains how mutations and racial powers are acquired or granted, affect characters, and influence gameplay. | Character Characteristics; mutation-related implementation |
| Items | Explains how items appear, are collected, carried, equipped, and used. | Objects Found In The Dungeon; Inventory Commands; Object Manipulation Commands |
| Cursed Items | Explains how curses affect items, characters, and the use or removal of cursed equipment. | Cursed Objects; item and curse-related implementation |
| Shops | Explains buying, selling, prices, and shop interactions. | The Town Level; Town Buildings; Black Market Deals |
| Town Level | Explains the town as a place to visit shops, interact with townspeople, and prepare for adventures. | The Town Level; Townspeople; Town Buildings |
| Economy | Explains value, costs, rewards, and other resources. | Black Market Deals; On Depth and Item Value |
| Death | Explains what happens when a character dies. | Upon Death and Dying |
| Save and Restore | Explains how a game is saved and later resumed. | Saving and Exiting Commands |
| Help | Explains how players access and use in-game help and reference information. | Help Commands; Frequently Asked Questions |
| Input | Explains how player input is received and interpreted. | Playing the Game; Command Descriptions; command-specific posts |
| Scent | Explains how scent information is produced and used to track or locate creatures. | Monster Memories; perception-related implementation |

| Gods | Explains the role of gods in the game and how players encounter or interact with the god system, without listing or detailing individual gods. | Great Ones; god-related mechanics and player-facing interactions |
| Light and Darkness | Explains how illumination and darkness affect what characters can see and how they explore. | The dungeon is dark; Dark monsters are hard to see |
| Resting and Recovery | Explains how characters rest, wait, and recover during play. | Resting Commands |
| Targeting and Inspection | Explains how players select targets and inspect creatures, locations, and other visible details. | Looking Commands; Information Awareness |
| Monster Knowledge | Explains what information characters learn and retain about monsters, and how that knowledge is presented. | Monster Memories; Information Awareness |
| Messages and Notifications | Explains how the game communicates events, warnings, and action results to the player. | Message Commands |
| Character Status and Information | Explains how the player's current condition, attributes, and other character information are presented. | Game Status Commands; Character Characteristics |

### Angband Catalog topics — active research

These topics belong to the future **Angband Catalog** documentation area, not the current Game Reference catalog. They are included here so the legacy source material has an explicit future destination.

| Topic | Description / summary | Legacy posts that may help identify questions |
|---|---|---|
| Ammunition | Lists and describes shots, arrows, and bolts. | Ammunition entries discovered during the future vanilla Angband content inventory |
| Amulets | Lists and describes the game's amulets and their properties. | Amulet entries discovered during the future vanilla Angband content inventory |
| Armor | Lists and describes protective equipment, including body armor, cloaks, shields, helmets and crowns, gloves, and boots. | Armor and equipment entries discovered during the future vanilla Angband content inventory |
| Books | Lists and describes the game's spellbooks and prayer books. | Book entries discovered during the future vanilla Angband content inventory |
| Bows and Launchers | Lists and describes bows, slings, and crossbows used to fire ammunition. | Launcher entries discovered during the future vanilla Angband content inventory |
| Character Classes | Lists vanilla Angband character classes and describes their defining characteristics and game-specific abilities. | Classes (455) |
| Chests | Lists and describes chests and their game-specific properties. | Chest entries discovered during the future vanilla Angband content inventory |
| Digging Tools | Lists and describes picks, shovels, and other tools used for digging. | Digging-tool entries discovered during the future vanilla Angband content inventory |
| Fixed Artifacts | Lists and describes the game's fixed artifacts, including their properties and lore. | Fixed artifact entries discovered during the future vanilla Angband content inventory |
| Flasks and Fuel | Lists and describes flasks of oil and other fuel items. | Flask and fuel entries discovered during the future vanilla Angband content inventory |
| Food and Mushrooms | Lists and describes food items and mushrooms. | Food and mushroom entries discovered during the future vanilla Angband content inventory |
| Gods | Provides the reference listing of the individual gods, including their identities, descriptions, lore, relationships, and game-specific details. | Great Ones (106); individual god entries discovered during the future vanilla Angband content inventory |
| Gold and Treasure | Describes the game's gold, gems, and other treasure objects. | Gold and treasure entries discovered during the future vanilla Angband content inventory |
| Items | Introduces the game's item families and provides navigation to the item-class catalog entries. | Items and item-reference material discovered during the future vanilla Angband content inventory |
| Light Sources | Lists and describes torches, lanterns, and other light sources. | Light-source entries discovered during the future vanilla Angband content inventory |
| Miscellaneous Objects | Lists and describes other general object types that do not fit the main item families. | Miscellaneous object entries discovered during the future vanilla Angband content inventory |
| Monster Lore | Catalogs vanilla Angband monsters and their descriptions, lore, characteristics, and distinctive abilities. | Monsters (181) |
| Potions | Lists and describes the potions available in the game. | Potions (183); potion entries discovered during the future vanilla Angband content inventory |
| Races | Lists vanilla Angband races and describes their defining characteristics and game-specific traits. | Races Bonus Tables (355), for topic discovery only |
| Rare Enhancements | Lists and describes rare enhancements that can appear on items, including their distinctive properties and effects. | Rare enhancement entries to identify during the vanilla Angband content inventory |
| Rings | Lists and describes the game's rings and their properties. | Ring entries discovered during the future vanilla Angband content inventory |
| Rods | Lists and describes the rods available in the game. | Rod entries discovered during the future vanilla Angband content inventory |
| Scrolls | Lists and describes the scrolls available in the game. | Scroll entries discovered during the future vanilla Angband content inventory |
| Spells | Lists individual vanilla Angband spells and describes their effects and game-specific properties. | Spells (361) |
| Staffs | Lists and describes the staffs available in the game. | Staff entries discovered during the future vanilla Angband content inventory |
| Wands | Lists and describes the wands available in the game. | Wand entries discovered during the future vanilla Angband content inventory |
| Weapons | Lists and describes melee weapons, including hafted weapons, polearms, and swords. | Weapon entries discovered during the future vanilla Angband content inventory |

### Explicitly excluded from the current framework catalog

Do not create active framework topics from the following legacy content, and do not carry its tables or values into current documentation:

- Specific races, classes, character builds, starting packages, and their bonuses.
- Stat/ability bonus tables, specific stat values, race/class modifiers, and game-specific progression tables.
- Named monsters, monster lists, monster symbols, lore, and individual monster abilities.
- Specific spells, prayers, spell realms, spell lists, and class-specific magic.
- Specific items, weapons, armor, ego items, artifacts, potions, devices, item lists, and item-generation tables.
- Individual gods, factions, named characters/opponents, setting lore, quests, and specific game-content listings are excluded from framework articles and belong in the **Angband Catalog**. The Game Reference may explain the general god system without cataloging individual gods.
- Any Cthangband-specific content or assumptions.

Generic mechanics that support these content types remain eligible. For example, the catalog may cover how a generic actor attacks, how an effect is resisted, how an item is identified, or how a spell action is resolved, provided the behavior is genuinely implemented as reusable framework functionality.

### Disposition rule

The 135-post inventory remains intact as a record of what was published. It is not to be mechanically converted into the Game Reference catalog. For the current phase, mine it only for generic mechanics questions; mark game-specific subjects as **Angband Catalog — research** or **Out of scope — Cthangband-specific**. Angband Catalog research is active now: gather and map relevant articles and content from the research corpus, then verify and finalize against native Angband source code and data. Vanilla Angband remains the sole game-content target.

## 5. Intake limitations and next steps

The existing posts have been inventoried and screened, but this does **not** mean their mechanics, numerical tables, or instructions have been validated against current AngbandOS.

Next steps:

1. Inventory reusable mechanics from the current `AngbandOS.Core` source and identify mechanics missing from the legacy guide.
2. Reconcile the candidate mechanics above against the actual framework implementation; remove content-specific assumptions.
3. Add stable topic IDs to the Game Reference catalog only after the hierarchy has been reviewed.
4. Record source files and implementation paths for each confirmed mechanic.
5. Gather and map Angband Catalog research now; finalize content against native Angband source code and data.

Do not copy old factual claims or tables into new Game Reference articles without implementation verification.


## 6. Verified cross-reference coverage

The live WordPress published-post inventory was checked on 2026-12-13. It contains exactly 146 posts: 135 in the legacy Game Guide category, eight in Game Designer, and three in AngbandOS Developer. Every post ID and title is matched to one row in the complete register in [wiki-game-play-legacy-article-cross-reference.md](wiki-game-play-legacy-article-cross-reference.md#7-verified-complete-register--all-146-published-wiki-posts).

The Table of Contents in section 3 is the canonical naming authority. The cross-reference register is the record of where each historical post's material belongs. This verifies inventory coverage and editorial routing; it does not validate legacy factual claims against the current AngbandOS implementation.


## 7. Supplemental vanilla Angband documentation research

External vanilla Angband documentation was reviewed to identify coverage gaps. The source URLs, article-to-topic mappings, and decisions are recorded in [Vanilla Angband Documentation Research](wiki-angband-catalog-vanilla-documentation-research.md). The resulting approved changes are incorporated in this Table of Contents: User Interface is section #2; the original baseline contained 59 Game Reference articles and 27 Angband Catalog articles; the canonical TOC above supersedes those historical counts. Eight individual Skill articles have been added; their exact behavior and scope must be validated against the current AngbandOS implementation.

## 8. Approved editorial reconciliation (2026-12-14)

The canonical TOC above incorporates the approved [editorial decisions](wiki-research-standards.md). Historical candidate lists and deferred-scope statements elsewhere in this inventory are retained as historical records and are superseded by the current TOC and research standards. Renamed topics: Character Progression → Character Advancement; Experience Levels → Experience; Shops → Stores; Town Level → Towns; Targeting and Inspection → Targeting. Attributes remains distinct from Ability Scores. Inspection and client interactions are routed during source mapping. Formula ownership and placement are reviewed individually; no cross-system formula article is approved. No WordPress changes are implied.

Approved subsequent refinement: remove the Skill suffix from Game Reference titles, merge Digging and Mining under Digging and Mining, and consolidate Searching Skill into Searching. Preserve both merged topics' coverage.
