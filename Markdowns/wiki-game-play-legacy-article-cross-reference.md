# AngbandOS Wiki — Complete Published Article Cross-Reference

**Branch:** `dev`  
**Source inventory:** [wiki-game-play-existing-content-inventory.md](wiki-game-play-existing-content-inventory.md)  
**Scope:** All 146 published Wiki posts across the legacy Game Guide category, Game Designer, and AngbandOS Developer. Each published post ID and title is checked against the live WordPress inventory; duplicate topical placement is consolidated to one row in the complete register.  
**Purpose:** Determine whether each legacy Game Reference article has a sensible destination in the current framework-mechanics candidate list, and identify gaps.

## 1. Conclusion

**No — not every published Wiki article belongs in Game Reference or Angband Catalog.** The complete published inventory has 146 posts: 135 in the legacy Game Guide category, eight in Game Designer, and three in Developer. The 135 legacy Game Reference posts are cross-referenced below; the other 11 are explicitly mapped to their existing separate documentation areas in section 2.9 and the unified register in section 7. They cover reusable gameplay mechanics and a general article about the god system. Player onboarding, practical progression, strategy, and victory guidance are organized separately in the five-article **Getting Started** section. The old guide also contains interface customization, creature/item reference material, lore, and support/developer content. Those subjects need distinct destinations rather than being forced into mechanics articles.

The best approach is to distinguish three outcomes:

- **Mechanics fit:** The legacy article contributes questions or explanations to an existing candidate topic.
- **New topic recommended:** The subject is useful to players but does not fit cleanly into an existing candidate.
- **Not a current Game Play article:** It is game-specific content, lore, obsolete interface detail, support, or developer material. Preserve it in the source inventory, but do not force it into the Game Reference catalog.

The mapping below is based on legacy titles and the existing inventory's screening. It is a content-architecture assessment, **not validation that the legacy claims still describe AngbandOS**.

## 2. Cross-reference of every published Wiki article

### 2.1 Character creation, attributes, races, classes, and progression

| ID | Legacy article | Best destination / disposition |
|---:|---|---|
| 57 | Character Classes | Character Classes; replace legacy class descriptions with current verified mechanics. |
| 61 | Ability Scores | Attributes. |
| 67 | Charisma | Attributes; specific stat details deferred until verified. |
| 69 | Constitution | Attributes; specific stat details deferred until verified. |
| 71 | Dexterity | Attributes; specific stat details deferred until verified. |
| 73 | Intelligence | Attributes; specific stat details deferred until verified. |
| 75 | Strength | Attributes; specific stat details deferred until verified. |
| 77 | Wisdom | Attributes; specific stat details deferred until verified. |
| 355 | Races Bonus Tables | Game Reference — Races for the generic mechanic; individual race entries belong in Angband Catalog — Races. Discard legacy tables. |
| 357 | Classes | Game Reference — Races / Character Classes as applicable; individual entries belong in Angband Catalog — Races / Character Classes. Inventory flags that its body appears to duplicate race bonus tables despite its title. |
| 359 | Attacks | Combat, Melee, and Distance Attacks; split by attack type rather than retain a broad legacy page. |
| 451 | Character Characteristics | Character Creation, Character Classes, Races, Attributes, and Character Progression; use only as a broad discovery source. |
| 455 | Classes | Game Reference — Character Classes; individual class entries belong in Angband Catalog — Character Classes. |
| 457 | Stats | Attributes. |
| 459 | Skills | The eight separate Skill articles: Digging Skill, Disarming Skill, Fighting Skill, Magical Devices Skill, Saving Throws Skill, Searching Skill, Shooting Skill, and Stealth Skill. Split source material by the capability it describes; do not create one catch-all Skills article. |
| 461 | Stat Bonus Tables | Attributes; omit old numerical tables. |
| 463 | Ability Tables | Attributes / Character Progression; omit specific content tables. |
| 465 | Stat rollers | Character Creation; verify whether the current character creation flow has an equivalent mechanic. |
| 467 | Character Name | Character Creation. |
| 331 | Creating a Character | Character Creation. |

### 2.2 Gods, lore, and content reference articles

| ID | Legacy article | Best destination / disposition |
|---:|---|---|
| 106 | Great Ones | **Game Reference — Gods** for the general god system; individual god descriptions and listings belong in **Angband Catalog — Gods**. |
| 181 | Monsters (dynamic product listing) | Not a framework-mechanics article; defer as a game-specific creature catalog. |
| 183 | Potions | Items can explain generic item behavior; potion catalog/details are game-specific and deferred. |
| 509 | Monsters (symbol legend) | Not a framework-mechanics article; defer as a game-specific symbol/reference catalog. |
| 507 | Objects (symbol legend) | Map Knowledge may explain map symbols generically; the actual object-symbol legend is game-specific reference content and deferred. |

### 2.3 Magic, attacks, combat, defense, and effects

| ID | Legacy article | Best destination / disposition |
|---:|---|---|
| 335 | Attacking monsters | Combat and Melee; separate general resolution from close-range attack behavior. |
| 361 | Spells | Casting for the generic casting mechanic; individual spells belong in Angband Catalog — Spells. |
| 363 | Prayers | Casting or Abilities, depending on the current implementation; individual prayers are deferred. |
| 552 | Monster Memories | **Game Reference — Monster Knowledge.** Covers what the player learns and remembers about creatures; do not mix this with perception of currently visible creatures. |
| 554 | Your Weapon | Items and Melee; listed once here although it appeared in two source-inventory subsections. |
| 557 | Your Armor Class | Armor. |
| 559 | Monster status effects | Timed Effects; verify which effects are temporary and how they apply to actors. |
| 561 | Non-melee attacks and resistances | Distance Attacks, Damage, and Resistance; split concepts into their respective articles. |
| 563 | A note on speed | Speed. |
| 735 | A Fighting Chance | Combat; strategic advice may be moved to Getting Started section. |
| 737 | Missile Damage | Distance Attacks and Damage. |
| 764 | Rangers have a bow | Distance Attacks as a mechanic example; ranger-specific assumptions and class advice are deferred. |
| 817 | Don’t forget your Ranged Attacks! | Distance Attacks; strategic advice may also be reused in Getting Started section. |

### 2.4 Items, equipment, inventory, identification, and treasure

| ID | Legacy article | Best destination / disposition |
|---:|---|---|
| 482 | Items | Items; use as a broad source, not as authority for current item categories. |
| 517 | Objects Found In The Dungeon | Items; generic discovery/collection behavior belongs here, while item catalog content is deferred. |
| 519 | Cursed Objects | Cursed Items. |
| 565 | Ego weapons and armor | Items; individual ego-item properties and lists are deferred game-specific content. |
| 567 | Ego Melee Weapons | Items and Melee; specific ego weapons deferred. |
| 569 | Ego Missile Launchers and Ammo | Items and Distance Attacks; specific equipment/ammunition deferred. |
| 571 | Ego Armors and Shields | Items and Armor; specific ego items deferred. |
| 573 | Ego Helms | Items and Armor; specific item catalog deferred. |
| 575 | Ego Cloaks | Items and Armor; specific item catalog deferred. |
| 577 | Ego Gloves | Items and Armor; specific item catalog deferred. |
| 579 | Ego Boots | Items and Armor; specific item catalog deferred. |
| 770 | Identifying your items | Fold into Items only if identification remains a current item mechanic. **Do not create a separate Identification topic** (previously explicitly dropped). |
| 780 | Black Market Deals | Shops and Economy; specific shop/content details deferred. |
| 784 | On Depth and Item Value | Economy and Items; legacy depth/value claims require verification. |
| 786 | The monster barely matters | Getting Started — Survival and Strategy; use as strategic guidance, not as a discrete mechanic. |
| 788 | Regarding Artifacts | Items; artifact catalog and specific artifact rules are deferred game-specific content. |
| 813 | Item Collecting | Items; general collection advice may also be used in Getting Started section. |

### 2.5 Dungeon, exploration, environment, and progression

| ID | Legacy article | Best destination / disposition |
|---:|---|---|
| 333 | Exploring the Dungeon | **New topic recommended: Exploration and Level Navigation.** Existing Movement, Visibility, Terrain, Doors, Wilderness, and Map Knowledge cover pieces, but not the overall exploration/level-travel loop. |
| 492 | Symbols On Your Map | Map Knowledge. |
| 500 | The Town Level | Town Level. |
| 503 | Features that do not block line of sight | Line of Sight; examples must be checked against current terrain. |
| 505 | Features that block line of sight | Line of Sight; examples must be checked against current terrain. |
| 511 | Townspeople | Town Level; specific townspeople and interactions deferred as game-specific content. |
| 513 | Town Buildings | Town Level and Shops. |
| 515 | Within The Dungeon | Exploration and Level Navigation, plus the recommended Light and Darkness topic; remove legacy-specific level/light assumptions. |
| 521 | Mining | Mining. |
| 523 | Traps | Traps. |
| 525 | Staircases, Secret Doors, Passages, and Rooms | Doors and the recommended Exploration and Level Navigation topic. |
| 527 | Level and object feelings | Perception may explain how information is sensed; recommend treating level/object assessments as **Environmental and Item Awareness** only if they are distinct current mechanics. |
| 529 | Winning The Game | **Getting Started — Winning the Game.** Explain the player's objectives and route to victory; specific vanilla Angband content details may be cross-referenced from the Angband Catalog where relevant. |
| 531 | Upon Death and Dying | Death. |
| 772 | The dungeon is dark | **New topic recommended: Light and Darkness.** Visibility and Line of Sight do not fully explain light sources, darkness, and their gameplay effects. |
| 778 | Level 1 is still there | Exploration and Level Navigation; the legacy depth/level model must be verified. |
| 811 | Start from the Beginning | Getting Started section. |

### 2.6 Commands, controls, and interface behavior

| ID | Legacy article | Best destination / disposition |
|---:|---|---|
| 337 | Playing the Game | Input; likely useful as a starting point for a current control/input guide, but legacy keyset details should not be copied. |
| 339 | Command Descriptions | Input; consolidate command explanations rather than recreate the fragmented legacy structure. |
| 596 | Original Keyset Command Summary | Input only if the current interface uses a comparable key mapping; otherwise obsolete interface material. |
| 598 | Roguelike Keyset Command Summary | Input only if the current interface uses a comparable key mapping; otherwise obsolete interface material. |
| 600 | Special Keys | Input or Interface Customization; verify current UI behavior. |
| 602 | Command Counts | Input only if repeat/count input remains a current player-facing feature; duplicate/near-duplicate legacy page. |
| 604 | Selection of Objects | Items and Input; explain selection as part of item interaction, not as a separate mechanic unless the current UI warrants it. |
| 606 | Shape Changes | **New topic recommended: Transformations.** Abilities may cover activation, but transformation has distinct state and behavior if supported by the current framework. |
| 616 | Inventory Commands | Items; command-specific instructions belong in a control reference, while inventory behavior belongs in Items. |
| 618 | Movement Commands | Movement and Input. |
| 620 | Resting Commands | **New topic recommended: Resting and Recovery.** Resting is a recognizable player action and is not adequately represented by Turn Scheduling and Energy. |
| 622 | Alter Commands | Doors, Terrain, Traps, and Mining; the legacy command combines several context-sensitive interactions. |
| 624 | Spell Commands | Casting and Input. |
| 626 | Object Manipulation Commands | Items and Input. |
| 628 | Magical Object Commands | Items and Abilities; individual devices/effects are game-specific content. |
| 630 | Throwing and Missile Weapons | Distance Attacks and Items. |
| 632 | Looking Commands | Perception, Visibility, Map Knowledge, and the recommended Targeting and Inspection topic. |
| 634 | Message Commands | **New topic recommended: Messages and Notifications** if messages are a meaningful player-facing system; otherwise document within Input/help. |
| 636 | Game Status Commands | **New topic recommended: Character Status and Information** if the current UI has a distinct status/character-information system. |
| 638 | Saving and Exiting Commands | Save and Restore; exit/control details belong in Input or Help. |
| 640 | Help Commands | Help. |
| 642 | Extra Commands | Distribute each command by its actual behavior among Input, Items, Help, and other applicable articles; do not preserve a miscellaneous article without reviewing its contents. |
| 645 | User Pref File Commands | **User Interface — User Preferences**, with specific settings routed to Keymaps, Macros, Colors, Visuals, and Subwindows as applicable; verify current support. |
| 647 | Special Keys | Same destination as post 600; duplicate/near-duplicate legacy article. |
| 649 | Command Counts | Same destination as post 602; duplicate/near-duplicate legacy article. |

### 2.7 Player guides, tactics, and survival advice

These legacy articles map to the five articles in the separate **Getting Started** category: **Quick Start**, **Preparing for Your Adventure**, **Exploration and Progression**, **Survival and Strategy**, and **Winning the Game**. The mappings below identify likely source material; they do not imply that legacy advice should be copied without validation.

These articles are not mechanics descriptions. Most should be consolidated into a small number of practical player-guidance articles rather than forced into the 42 mechanics topics.

| ID | Legacy article | Best destination / disposition |
|---:|---|---|
| 329 | A quick demonstration | Getting Started — Quick Start; retain only if a current, accurate introductory demonstration is useful. |
| 347 | A Players’ Guide to Angband | Getting Started — Survival and Strategy; use as a source for practical player guidance. |
| 434 | The Basics | Getting Started — Quick Start; distinguish from post 709. |
| 436 | The Aim of the Game | **Getting Started — Winning the Game.** Use as a source for the article's explanation of the game's objectives and victory. |
| 438 | Getting Started | Getting Started — Quick Start and Preparing for Your Adventure; consolidate with post 434 and other onboarding material. |
| 440 | Some Basic Game Hints | Getting Started section. |
| 709 | The basics | Getting Started — Survival and Strategy; distinct from post 434 and focused on strategic advice. |
| 718 | Fighting Power | Combat and Getting Started section. |
| 720 | Plan to be deep | Character Progression and Getting Started section; verify depth/progression assumptions. |
| 722 | On Bad Luck | Getting Started section; retain only useful, current advice. |
| 724 | Face-palm Tips | Getting Started section; curate rather than reproduce as a standalone legacy page. |
| 726 | Surviving to Dungeon Level 31 / 36 | Getting Started section; specific depth/class assumptions are obsolete or deferred. |
| 739 | Summary | Getting Started section; likely merge into the guide it summarizes. |
| 745 | The first trip | Getting Started section. |
| 747 | What to kill | Getting Started section; combat examples are game-specific. |
| 749 | What to ignore | Getting Started section; creature/item examples are game-specific. |
| 751 | What to avoid | Getting Started section; examples require current-game validation. |
| 758 | Start simple | Getting Started / Getting Started section. |
| 760 | Focus! | Getting Started section. |
| 762 | Use that stuff | Items and Getting Started section. |
| 766 | Stockpile! | Items and Getting Started section; avoid assuming current inventory limits. |
| 768 | An item you don’t use is useless | Items and Getting Started section. |
| 774 | You can RUN AWAY | Running and Getting Started section. |
| 776 | Get away NOW! | Running and Getting Started section. |
| 782 | Try a Different Strategy | Getting Started section. |
| 807 | RUN AWAY! | Running and Getting Started section; overlaps with posts 774 and 776. |
| 809 | Information Awareness | Perception, Map Knowledge, Monster Knowledge, and Getting Started section. |
| 815 | Take a Break | Getting Started section; this is advice, not a game mechanic. |

### 2.8 FAQ, support, and developer-facing posts

| ID | Legacy article | Best destination / disposition |
|---:|---|---|
| 350 | Frequently Asked Questions | Help / FAQ landing page; split individual questions into the relevant article or support destination. |
| 353 | Debug Command Descriptions | AngbandOS Developer documentation; remove from player-facing Game Play. |
| 826 | How do I report a bug? | Support / community information; not a Game Play mechanic. |
| 828 | Dark monsters are hard to see | Visibility and Light and Darkness; verify current rendering/UI behavior. |
| 830 | Is there a way to disable that thing that pops up when you hit the enter key? | Interface Customization if still applicable; otherwise obsolete support content. |
| 832 | What are the current plans for the game? | Project news/about page; not Game Play. |
| 834 | How do I suggest an idea/feature? | Community / feedback page; not Game Play. |
| 836 | How do I get a copy of the source code? | Developer documentation. |
| 838 | How do I compile the game? | Developer documentation. |
| 840 | How do I contribute to the game? | AngbandOS Developer / community contribution documentation. |



### 2.9 Other published Wiki articles — separate documentation areas

The WordPress site contains 11 additional published articles outside the 135-post legacy Game Guide category. These are already assigned to the correct documentation areas and should remain there rather than being forced into Game Reference or Angband Catalog.

| ID | Existing article | Destination | Reason |
|---:|---|---|---|
| 939 | Activations | Game Designer | Configuration and content-design reference. |
| 941 | Animations | Game Designer | Configuration and content-design reference. |
| 943 | Artifact-Bias Weighted Randoms | Game Designer | Configuration and generation-design reference. |
| 945 | Attacks | Game Designer | Attack configuration reference; distinct from player-facing combat mechanics. |
| 947 | Attribute Filters | Game Designer | Configuration/filter reference. |
| 950 | Attributes | Game Designer | Configuration reference; distinct from Game Reference — Attributes. |
| 952 | Character Class Abilities | Game Designer | Class-ability configuration reference; not a player-facing listing. |
| 937 | Dungeons | Game Designer | Dungeon configuration and design reference. |
| 888 | Artwork | AngbandOS Developer | Technical/art pipeline documentation. |
| 931 | Developer Design Notes and Insights | AngbandOS Developer | Development and architecture notes. |
| 929 | Random Number Generation | AngbandOS Developer | Technical implementation documentation. |

These 11 articles are part of the complete Wiki cross-check but are not Game Reference or Angband Catalog material. Their existing destinations should be retained.

## 3. Recommended additions to the candidate list

These are the gaps revealed by the cross-reference. They should be considered additions to the **candidate** list, not automatically approved articles. Confirm each against the current player experience and implementation before adding it to the active catalog.

| Recommended topic | Why the current framework-mechanics topics are insufficient | Legacy articles that reveal the gap |
|---|---|---|
| Exploration and Level Navigation | Movement and Wilderness explain travel, but not the broader process of exploring an area, navigating levels, using stairs, and transitioning between areas. This is not a return to a broad “Dungeons and Levels” article; it is specifically the player-facing navigation mechanic. | Exploring the Dungeon (333); Within The Dungeon (515); Staircases, Secret Doors, Passages, and Rooms (525); Level 1 is still there (778). |
| Light and Darkness | Visibility and Line of Sight explain whether something can be seen and what blocks sight, but not light sources, darkness, and effects of illumination. | Within The Dungeon (515); The dungeon is dark (772); Dark monsters are hard to see (828). |
| Resting and Recovery | Turn Scheduling and Energy explain action timing, not the player action of resting, waiting, or recovering. | Resting Commands (620); player advice in Take a Break (815), though that post is not itself a mechanic description. |
| Targeting and Inspection | Perception and Input do not clearly explain selecting a target, inspecting a creature/location, and obtaining detailed information. Avoid merging all of this into generic perception. | Looking Commands (632); Information Awareness (809); Playing the Game (337). |
| Monster Knowledge | Perception is about noticing what is currently present; Monster Memories is about retained information learned about creatures. These are different player-facing concepts. | Monster Memories (552); Information Awareness (809); Help Commands (640). |
| Messages and Notifications | Input describes how player actions enter the game; it does not describe how the game communicates results, warnings, and events back to the player. | Message Commands (634). |
| Character Status and Information | Attributes and Map Knowledge do not explain how current character condition and game status are presented to the player. Add only if this is a distinct current UI concept. | Game Status Commands (636); Character Characteristics (451); Information Awareness (809). |
| Transformations | Abilities may describe activation, but a transformation can change an actor's form and available behavior over time. Add only if this is a reusable framework mechanic. | Shape Changes (606). |
| Interface Customization | Input may describe interpreting controls, but not configuring key mappings, preferences, or interface behavior. Add only if these facilities remain part of the current product. | User Pref File Commands (645); Special Keys (600, 647); FAQ item 830. |

### Angband Catalog topics — deferred game-specific content

These are approved subject areas for the future **Angband Catalog**. The Game Reference explains the general god system; the Getting Started section guides players through the game and its objectives; the Angband Catalog supplies detailed reference listings of game-specific content.

| Topic | Scope | Legacy source |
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

### Topics not recommended as new framework mechanics

- **Identification:** Do not restore a standalone Identification topic; the previous decision was to drop it. If still present, item identification can be a subsection of Items.
- **Victory / Winning as a framework mechanic:** Do not add it to the framework-mechanics list. Its player-facing game-specific explanation belongs in the Angband Catalog, as listed above.
- **Separate ego-item, potion, artifact, monster, race, class, or spell catalog articles:** These are game-content reference articles, not reusable framework mechanics.
- **One article per command:** The legacy command pages are fragmented. Prefer mechanics articles for behavior and a single current control/help reference for how players invoke those behaviors.
- **A broad Dungeons and Levels article:** Do not reintroduce the broad topic that was previously removed. The narrower Exploration and Level Navigation proposal addresses the actual uncovered player-facing subject.

## 4. What fits well in the current framework-mechanics topics

The following existing candidates are well supported by the legacy material and do not need a new topic merely to accommodate old page titles:

- Character Creation, Character Classes, Races, Attributes, Character Progression, and Experience Levels.
- Turn Scheduling and Energy, Speed, Movement, Running, Searching, Visibility, Line of Sight, Perception, Map Knowledge, and Scent.
- Hunger and Food, Terrain, Doors, Mining, and Traps.
- Combat, Melee, Distance Attacks, Damage, Armor, Turn-Based System, Timed Effects, and Resistance.
- Casting, Abilities, Mutations and Racial Powers.
- Items, Cursed Items, Shops, Town Level, and Economy.
- Death, Save and Restore, Help, and Input.

The fact that a legacy page maps to a candidate does not mean the old page should be copied. Many are examples, tactical advice, class-specific content, numerical tables, or obsolete command instructions.

## 5. Recommended documentation architecture — Table of Contents order

The canonical Wiki Table of Contents has six top-level areas:

1. **Getting Started:** Five player-guidance articles: Quick Start, Preparing for Your Adventure, Exploration and Progression, Survival and Strategy, and Winning the Game.
2. **User Interface:** Seven articles covering Colors, Customization, Keymaps, Macros, Subwindows, User Preferences, and Visuals.
3. **Game Reference:** Alphabetized framework-mechanics reference articles, including the eight separate Skill articles and the general Gods article.
4. **Angband Catalog:** A separate future documentation area for vanilla Angband's game-specific content, including gods, items, rods, staffs, weapons, fixed artifacts, armor, monsters, spells, races, classes, and lore. Work remains deferred until the framework refactor is complete.
5. **Game Designer:** Configuration documentation driven by GameConfiguration classes and properties.
6. **AngbandOS Developer:** Source-code, architecture, implementation, and development-workflow documentation.

Support, community, and project information may have their own destinations, but they are not additional entries in this six-area Table of Contents.

This avoids treating all 146 published posts as 146 required articles. Many should be merged, split by concept, redirected, archived, or excluded.

## 6. Coverage and validation notes

- The source inventory contains 146 published posts: 135 Game Guide-category entries, eight Game Designer posts, and three Developer posts. Post 554 (Your Weapon) was listed in two topical subsections of that inventory; it is cross-referenced once here.
- Legacy duplicates and near-duplicates should be consolidated: posts 600/647 (Special Keys), 602/649 (Command Counts), and overlapping RUN AWAY advice (774/776/807).
- The class/race tables and specific creature, item, spell, artifact, gods, winning conditions, and lore references are deferred Angband Catalog content, not framework mechanics.
- This mapping uses titles and the source inventory's initial screening. Before migration, inspect the full body of each candidate legacy post and verify every retained claim against current AngbandOS.
- The current candidate inventory and this cross-reference remain planning documents; neither establishes that all listed systems are implemented in the current framework.


## 7. Verified complete register — all 146 published Wiki posts

The following register is the authoritative one-row-per-post cross-reference. Post IDs and titles were retrieved from the live WordPress published inventory on 2026-12-13. It includes all 135 Game Reference-category posts, all eight Game Designer posts, and all three AngbandOS Developer posts. The intended destination is aligned with the canonical six-area **Table of Contents** in [wiki-game-play-existing-content-inventory.md](wiki-game-play-existing-content-inventory.md#3-table-of-contents).

A destination can identify multiple articles when a legacy post spans several subjects. "Deferred" means a future Angband Catalog subject not yet approved as a Table of Contents article; "Out of scope" means the post does not belong in the six-area Table of Contents. These are explicit dispositions, not missing cross-reference entries.

| WordPress ID | Published article title | Existing category | Intended article or disposition |
|---:|---|---|---|
| 57 | Character Classes | Game Guide | Character Classes; replace legacy class descriptions with current verified mechanics. |
| 61 | Ability Scores | Game Guide | Attributes. |
| 67 | Charisma | Game Guide | Attributes; specific stat details deferred until verified. |
| 69 | Constitution | Game Guide | Attributes; specific stat details deferred until verified. |
| 71 | Dexterity | Game Guide | Attributes; specific stat details deferred until verified. |
| 73 | Intelligence | Game Guide | Attributes; specific stat details deferred until verified. |
| 75 | Strength | Game Guide | Attributes; specific stat details deferred until verified. |
| 77 | Wisdom | Game Guide | Attributes; specific stat details deferred until verified. |
| 106 | Great Ones | Game Guide | **Game Reference — Gods** for the general god system; individual god descriptions and listings belong in **Angband Catalog — Gods**. |
| 181 | Monsters | Game Guide | Deferred — Angband Catalog. Angband Catalog — Monster Lore; individual monster entries and lore are deferred until the catalog phase. |
| 183 | Potions | Game Guide | Angband Catalog — Potions. |
| 329 | A quick demonstration | Game Guide | Getting Started — Quick Start; retain only if a current, accurate introductory demonstration is useful. |
| 331 | Creating a Character | Game Guide | Character Creation. |
| 333 | Exploring the Dungeon | Game Guide | Getting Started — Exploration and Progression; supporting Game Reference articles: Wilderness, Movement, Map Knowledge, Terrain, and Doors. No separate Exploration and Level Navigation article. |
| 335 | Attacking monsters | Game Guide | Combat and Melee; separate general resolution from close-range attack behavior. |
| 337 | Playing the Game | Game Guide | Input; likely useful as a starting point for a current control/input guide, but legacy keyset details should not be copied. |
| 339 | Command Descriptions | Game Guide | Input; consolidate command explanations rather than recreate the fragmented legacy structure. |
| 347 | A Players’ Guide to Angband | Game Guide | Getting Started — Survival and Strategy; use as a source for practical player guidance. |
| 350 | Frequently Asked Questions | Game Guide | Help / FAQ landing page; split individual questions into the relevant article or support destination. |
| 353 | Debug Command Descriptions | Game Guide | AngbandOS Developer — development/debugging documentation; not a player-facing Game Reference article. |
| 355 | Races Bonus Tables | Game Guide | Game Reference — Races for generic mechanics; specific race listings are deferred to a future Angband Catalog race reference. Discard legacy bonus tables. |
| 357 | Classes | Game Guide | Game Reference — Character Classes for generic mechanics; specific class listings are deferred to a future Angband Catalog class reference. The post body appears to duplicate race bonus tables despite its title. |
| 359 | Attacks | Game Guide | Combat, Melee, and Distance Attacks; split by attack type rather than retain a broad legacy page. |
| 361 | Spells | Game Guide | Game Reference — Casting for generic casting mechanics; individual spells and spell lists are deferred to a future Angband Catalog spell reference. |
| 363 | Prayers | Game Guide | Game Reference — Casting for generic casting mechanics; individual prayers and prayer lists are deferred to a future Angband Catalog spell/prayer reference. |
| 434 | The Basics | Game Guide | Getting Started — Quick Start; distinguish from post 709. |
| 436 | The Aim of the Game | Game Guide | **Getting Started — Winning the Game.** Use as a source for the article's explanation of the game's objectives and victory. |
| 438 | Getting Started | Game Guide | Getting Started — Quick Start and Preparing for Your Adventure; consolidate with post 434 and other onboarding material. |
| 440 | Some Basic Game Hints | Game Guide | Getting Started section. |
| 451 | Character Characteristics | Game Guide | Character Creation, Character Classes, Races, Attributes, and Character Progression; use only as a broad discovery source. |
| 455 | Classes | Game Guide | Character Classes; specific class content deferred. |
| 457 | Stats | Game Guide | Attributes. |
| 459 | Skills | Game Guide | The eight separate Skill articles: Digging Skill, Disarming Skill, Fighting Skill, Magical Devices Skill, Saving Throws Skill, Searching Skill, Shooting Skill, and Stealth Skill. Split source material by the actual capability it describes; do not create one catch-all Skills article. |
| 461 | Stat Bonus Tables | Game Guide | Attributes; omit old numerical tables. |
| 463 | Ability Tables | Game Guide | Attributes / Character Progression; omit specific content tables. |
| 465 | Stat rollers | Game Guide | Character Creation; verify whether the current character creation flow has an equivalent mechanic. |
| 467 | Character Name | Game Guide | Character Creation. |
| 482 | Items | Game Guide | Items; use as a broad source, not as authority for current item categories. |
| 492 | Symbols On Your Map | Game Guide | Map Knowledge. |
| 500 | The Town Level | Game Guide | Town Level. |
| 503 | Features that do not block line of sight | Game Guide | Line of Sight; examples must be checked against current terrain. |
| 505 | Features that block line of sight | Game Guide | Line of Sight; examples must be checked against current terrain. |
| 507 | Objects | Game Guide | Game Reference — Map Knowledge for generic map-symbol behavior; specific object symbols/content are deferred to Angband Catalog. |
| 509 | Monsters | Game Guide | Game Reference — Map Knowledge for the role of map symbols; individual monster symbols and creature details are deferred to a future Angband Catalog creature/monster reference. |
| 511 | Townspeople | Game Guide | Town Level; specific townspeople and interactions deferred as game-specific content. |
| 513 | Town Buildings | Game Guide | Town Level and Shops. |
| 515 | Within The Dungeon | Game Guide | Getting Started — Exploration and Progression; supporting Game Reference articles: Wilderness, Visibility, Light and Darkness, and Map Knowledge. |
| 517 | Objects Found In The Dungeon | Game Guide | Items; generic discovery/collection behavior belongs here, while item catalog content is deferred. |
| 519 | Cursed Objects | Game Guide | Cursed Items. |
| 521 | Mining | Game Guide | Mining. |
| 523 | Traps | Game Guide | Traps. |
| 525 | Staircases, Secret Doors, Passages, and Rooms | Game Guide | Game Reference — Doors; Getting Started — Exploration and Progression for navigating and exploring levels. |
| 527 | Level and object feelings | Game Guide | Game Reference — Perception and Monster Knowledge. No separate Environmental and Item Awareness article unless a distinct current mechanic is verified. |
| 529 | Winning The Game | Game Guide | Getting Started — Winning the Game. Specific victory requirements and game-content details are deferred to the future vanilla Angband Catalog. |
| 531 | Upon Death and Dying | Game Guide | Death. |
| 552 | Monster Memories | Game Guide | **New topic recommended: Monster Knowledge.** Covers what the player learns and remembers about creatures; do not mix this with perception of currently visible creatures. |
| 554 | Your Weapon | Game Guide | Items and Melee; listed once here although it appeared in two source-inventory subsections. |
| 557 | Your Armor Class | Game Guide | Armor. |
| 559 | Monster status effects | Game Guide | Timed Effects; verify which effects are temporary and how they apply to actors. |
| 561 | Non-melee attacks and resistances | Game Guide | Distance Attacks, Damage, and Resistance; split concepts into their respective articles. |
| 563 | A note on speed | Game Guide | Speed. |
| 565 | Ego weapons and armor | Game Guide | Items; individual ego-item properties and lists are deferred game-specific content. |
| 567 | Ego Melee Weapons: | Game Guide | Items and Melee; specific ego weapons deferred. |
| 569 | Ego Missile Launchers and Ammo: | Game Guide | Items and Distance Attacks; specific equipment/ammunition deferred. |
| 571 | Ego Armors and Shields: | Game Guide | Items and Armor; specific ego items deferred. |
| 573 | Ego Helms: | Game Guide | Items and Armor; specific item catalog deferred. |
| 575 | Ego Cloaks: | Game Guide | Items and Armor; specific item catalog deferred. |
| 577 | Ego Gloves: | Game Guide | Items and Armor; specific item catalog deferred. |
| 579 | Ego Boots: | Game Guide | Items and Armor; specific item catalog deferred. |
| 596 | Original Keyset Command Summary | Game Guide | Input only if the current interface uses a comparable key mapping; otherwise obsolete interface material. |
| 598 | Roguelike Keyset Command Summary | Game Guide | Input only if the current interface uses a comparable key mapping; otherwise obsolete interface material. |
| 600 | Special Keys | Game Guide | Input or Interface Customization; verify current UI behavior. |
| 602 | Command Counts | Game Guide | Input only if repeat/count input remains a current player-facing feature; duplicate/near-duplicate legacy page. |
| 604 | Selection of Objects | Game Guide | Items and Input; explain selection as part of item interaction, not as a separate mechanic unless the current UI warrants it. |
| 606 | Shape Changes | Game Guide | Game Reference — Abilities and Mutations and Racial Powers only if current implementation supports the described transformations; no separate Transformations article in the approved Table of Contents. |
| 616 | Inventory Commands | Game Guide | Items; command-specific instructions belong in a control reference, while inventory behavior belongs in Items. |
| 618 | Movement Commands | Game Guide | Movement and Input. |
| 620 | Resting Commands | Game Guide | Game Reference — Resting and Recovery. |
| 622 | Alter Commands | Game Guide | Doors, Terrain, Traps, and Mining; the legacy command combines several context-sensitive interactions. |
| 624 | Spell Commands | Game Guide | Casting and Input. |
| 626 | Object Manipulation Commands | Game Guide | Items and Input. |
| 628 | Magical Object Commands | Game Guide | Items and Abilities; individual devices/effects are game-specific content. |
| 630 | Throwing and Missile Weapons | Game Guide | Distance Attacks and Items. |
| 632 | Looking Commands | Game Guide | Perception, Visibility, Map Knowledge, and the recommended Targeting and Inspection topic. |
| 634 | Message Commands | Game Guide | Game Reference — Messages and Notifications. |
| 636 | Game Status Commands | Game Guide | Game Reference — Character Status and Information. |
| 638 | Saving and Exiting Commands | Game Guide | Save and Restore; exit/control details belong in Input or Help. |
| 640 | Help Commands | Game Guide | Help. |
| 642 | Extra Commands | Game Guide | Distribute each command by its actual behavior among Input, Items, Help, and other applicable articles; do not preserve a miscellaneous article without reviewing its contents. |
| 645 | User Pref File Commands | Game Guide | Game Reference — Input or Help only if current player-configurable preferences are supported; no separate Interface Customization article is approved. |
| 647 | Special Keys | Game Guide | Same destination as post 600; duplicate/near-duplicate legacy article. |
| 649 | Command Counts | Game Guide | Same destination as post 602; duplicate/near-duplicate legacy article. |
| 709 | The basics | Game Guide | Getting Started — Survival and Strategy; distinct from post 434 and focused on strategic advice. |
| 718 | Fighting Power | Game Guide | Combat and Getting Started section. |
| 720 | Plan to be deep | Game Guide | Character Progression and Getting Started section; verify depth/progression assumptions. |
| 722 | On Bad Luck | Game Guide | Getting Started section; retain only useful, current advice. |
| 724 | Face-palm Tips | Game Guide | Getting Started section; curate rather than reproduce as a standalone legacy page. |
| 726 | Surviving to Dungeon Level 31 / 36 | Game Guide | Getting Started section; specific depth/class assumptions are obsolete or deferred. |
| 735 | A Fighting Chance | Game Guide | Combat; strategic advice may be moved to Getting Started section. |
| 737 | Missile Damage | Game Guide | Distance Attacks and Damage. |
| 739 | Summary | Game Guide | Getting Started section; likely merge into the guide it summarizes. |
| 745 | The first trip | Game Guide | Getting Started section. |
| 747 | What to kill | Game Guide | Getting Started section; combat examples are game-specific. |
| 749 | What to ignore | Game Guide | Getting Started section; creature/item examples are game-specific. |
| 751 | What to avoid | Game Guide | Getting Started section; examples require current-game validation. |
| 758 | Start simple | Game Guide | Getting Started / Getting Started section. |
| 760 | Focus! | Game Guide | Getting Started section. |
| 762 | Use that stuff | Game Guide | Items and Getting Started section. |
| 764 | Rangers have a bow | Game Guide | Distance Attacks as a mechanic example; ranger-specific assumptions and class advice are deferred. |
| 766 | Stockpile! | Game Guide | Items and Getting Started section; avoid assuming current inventory limits. |
| 768 | An item you don’t use is useless | Game Guide | Items and Getting Started section. |
| 770 | Identifying your items | Game Guide | Fold into Items only if identification remains a current item mechanic. **Do not create a separate Identification topic** (previously explicitly dropped). |
| 772 | The dungeon is dark | Game Guide | **New topic recommended: Light and Darkness.** Visibility and Line of Sight do not fully explain light sources, darkness, and their gameplay effects. |
| 774 | You can RUN AWAY | Game Guide | Running and Getting Started section. |
| 776 | Get away NOW! | Game Guide | Running and Getting Started section. |
| 778 | Level 1 is still there | Game Guide | Exploration and Level Navigation; the legacy depth/level model must be verified. |
| 780 | Black Market Deals | Game Guide | Shops and Economy; specific shop/content details deferred. |
| 782 | Try a Different Strategy | Game Guide | Getting Started section. |
| 784 | On Depth and Item Value | Game Guide | Economy and Items; legacy depth/value claims require verification. |
| 786 | The monster barely matters | Game Guide | Getting Started — Survival and Strategy; use as strategic guidance, not as a discrete mechanic. |
| 788 | Regarding Artifacts | Game Guide | Items; artifact catalog and specific artifact rules are deferred game-specific content. |
| 807 | RUN AWAY! | Game Guide | Running and Getting Started section; overlaps with posts 774 and 776. |
| 809 | Information Awareness | Game Guide | Perception, Map Knowledge, Monster Knowledge, and Getting Started section. |
| 811 | Start from the Beginning | Game Guide | Getting Started — Quick Start and Preparing for Your Adventure. |
| 813 | Item Collecting | Game Guide | Items; general collection advice may also be used in Getting Started section. |
| 815 | Take a Break | Game Guide | Getting Started section; this is advice, not a game mechanic. |
| 817 | Don’t forget your Ranged Attacks! | Game Guide | Distance Attacks; strategic advice may also be reused in Getting Started section. |
| 826 | How do I report a bug? | Game Guide | Out of scope for the six-area Table of Contents — Support / bug-reporting information. |
| 828 | Dark monsters are hard to see | Game Guide | Visibility and Light and Darkness; verify current rendering/UI behavior. |
| 830 | Is there a way to disable that thing that pops up when you hit the enter key? | Game Guide | Game Reference — Input or Help only if the described prompt remains a current player-facing setting; otherwise obsolete support content. |
| 832 | What are the current plans for the game? | Game Guide | Out of scope for the six-area Table of Contents — project news/about information. |
| 834 | How do I suggest an idea/feature? | Game Guide | Out of scope for the six-area Table of Contents — community feedback information. |
| 836 | How do I get a copy of the source code? | Game Guide | AngbandOS Developer — source code and repository access guidance. |
| 838 | How do I compile the game? | Game Guide | AngbandOS Developer — build and compile guidance. |
| 840 | How do I contribute to the game? | Game Guide | AngbandOS Developer — contribution guidance. |
| 888 | Artwork | AngbandOS Developer | AngbandOS Developer — Artwork. |
| 929 | Random Number Generation | AngbandOS Developer | AngbandOS Developer — Random Number Generation. |
| 931 | Developer Design Notes and Insights | AngbandOS Developer | AngbandOS Developer — Developer Design Notes and Insights. |
| 937 | Dungeons | Game Designer | Game Designer — Dungeons. |
| 939 | Activations | Game Designer | Game Designer — Activations. |
| 941 | Animations | Game Designer | Game Designer — Animations. |
| 943 | Artifact-Bias Weighted Randoms | Game Designer | Game Designer — Artifact Bias Weighted Choices. |
| 945 | Attacks | Game Designer | Game Designer — Attacks. |
| 947 | Attribute Filters | Game Designer | Game Designer — Attribute Filters. |
| 950 | Attributes | Game Designer | Game Designer — Attributes. |
| 952 | Character Class Abilities | Game Designer | Game Designer — Character Class Abilities. |

**Coverage verification:** 146 unique published post IDs; 135 Game Reference, 8 Game Designer, and 3 AngbandOS Developer. Every published post is represented exactly once in this register. The 135 Game Reference posts have existing subject mappings, reconciled to the approved Table of Contents; the 11 other posts are matched to their current category and title. This verifies inventory coverage and intended editorial routing, not the factual accuracy of legacy article content or the implementation status of mechanics.
