# AngbandOS Game Guide — Legacy Article Cross-Reference

**Branch:** `dev`  
**Source inventory:** [game-play-existing-content-inventory.md](game-play-existing-content-inventory.md)  
**Scope:** All 135 Game Guide-category inventory entries, with duplicate placement of post 554 consolidated to one record.  
**Purpose:** Determine whether each legacy Game Guide article has a sensible destination in the current framework-mechanics candidate list, and identify gaps.

## 1. Conclusion

**No — the 42 current topics do not provide a clean destination for every legacy Game Guide article.** They cover most reusable gameplay mechanics, but the old guide also contains player strategy, onboarding, interface customization, creature/item reference material, lore, and support/developer content. Forcing those subjects into mechanics articles would make the new documentation confusing.

The best approach is to distinguish three outcomes:

- **Mechanics fit:** The legacy article contributes questions or explanations to an existing candidate topic.
- **New topic recommended:** The subject is useful to players but does not fit cleanly into an existing candidate.
- **Not a current Game Play article:** It is game-specific content, lore, obsolete interface detail, support, or developer material. Preserve it in the source inventory, but do not force it into the framework-mechanics catalog.

The mapping below is based on legacy titles and the existing inventory's screening. It is a content-architecture assessment, **not validation that the legacy claims still describe AngbandOS**.

## 2. Cross-reference of every legacy Game Guide article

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
| 355 | Races Bonus Tables | Races; discard legacy tables and defer specific race data. |
| 357 | Classes | Races / Character Classes; inventory flags that its body appears to duplicate race bonus tables despite its title. |
| 359 | Attacks | Combat, Melee, and Distance Attacks; split by attack type rather than retain a broad legacy page. |
| 451 | Character Characteristics | Character Creation, Character Classes, Races, Attributes, and Character Progression; use only as a broad discovery source. |
| 455 | Classes | Character Classes; specific class content deferred. |
| 457 | Stats | Attributes. |
| 459 | Skills | Character Progression, or a future Skills topic if current implementation exposes a distinct player-facing skill system. |
| 461 | Stat Bonus Tables | Attributes; omit old numerical tables. |
| 463 | Ability Tables | Attributes / Character Progression; omit specific content tables. |
| 465 | Stat rollers | Character Creation; verify whether the current character creation flow has an equivalent mechanic. |
| 467 | Character Name | Character Creation. |
| 331 | Creating a Character | Character Creation. |

### 2.2 Gods, lore, and content reference articles

| ID | Legacy article | Best destination / disposition |
|---:|---|---|
| 106 | Great Ones | **Game Catalog — Gods.** Defer as game-specific content until the Game Catalog phase. |
| 181 | Monsters (dynamic product listing) | Not a framework-mechanics article; defer as a game-specific creature catalog. |
| 183 | Potions | Items can explain generic item behavior; potion catalog/details are game-specific and deferred. |
| 509 | Monsters (symbol legend) | Not a framework-mechanics article; defer as a game-specific symbol/reference catalog. |
| 507 | Objects (symbol legend) | Map Knowledge may explain map symbols generically; the actual object-symbol legend is game-specific reference content and deferred. |

### 2.3 Magic, attacks, combat, defense, and effects

| ID | Legacy article | Best destination / disposition |
|---:|---|---|
| 335 | Attacking monsters | Combat and Melee; separate general resolution from close-range attack behavior. |
| 361 | Spells | Casting; individual spells and spell lists are deferred game-specific content. |
| 363 | Prayers | Casting or Abilities, depending on the current implementation; individual prayers are deferred. |
| 552 | Monster Memories | **New topic recommended: Monster Knowledge.** Covers what the player learns and remembers about creatures; do not mix this with perception of currently visible creatures. |
| 554 | Your Weapon | Items and Melee; listed once here although it appeared in two source-inventory subsections. |
| 557 | Your Armor Class | Armor. |
| 559 | Monster status effects | Timed Effects; verify which effects are temporary and how they apply to actors. |
| 561 | Non-melee attacks and resistances | Distance Attacks, Damage, and Resistance; split concepts into their respective articles. |
| 563 | A note on speed | Speed. |
| 735 | A Fighting Chance | Combat; strategic advice may be moved to Player Strategy and Survival. |
| 737 | Missile Damage | Distance Attacks and Damage. |
| 764 | Rangers have a bow | Distance Attacks as a mechanic example; ranger-specific assumptions and class advice are deferred. |
| 817 | Don’t forget your Ranged Attacks! | Distance Attacks; strategic advice may also be reused in Player Strategy and Survival. |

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
| 786 | The monster barely matters | **New topic recommended: Player Strategy and Survival.** This is advice, not a discrete mechanic. |
| 788 | Regarding Artifacts | Items; artifact catalog and specific artifact rules are deferred game-specific content. |
| 813 | Item Collecting | Items; general collection advice may also be used in Player Strategy and Survival. |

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
| 529 | Winning The Game | **Game Catalog — Winning the Game.** Defer until the Game Catalog phase; verify the actual vanilla Angband victory conditions then. |
| 531 | Upon Death and Dying | Death. |
| 772 | The dungeon is dark | **New topic recommended: Light and Darkness.** Visibility and Line of Sight do not fully explain light sources, darkness, and their gameplay effects. |
| 778 | Level 1 is still there | Exploration and Level Navigation; the legacy depth/level model must be verified. |
| 811 | Start from the Beginning | Player Strategy and Survival / Getting Started; this is advice, not a mechanic. |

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
| 645 | User Pref File Commands | **New topic recommended: Interface Customization** only if the current game supports player-configurable controls/preferences; otherwise obsolete/out of scope. |
| 647 | Special Keys | Same destination as post 600; duplicate/near-duplicate legacy article. |
| 649 | Command Counts | Same destination as post 602; duplicate/near-duplicate legacy article. |

### 2.7 Player guides, tactics, and survival advice

These articles are not mechanics descriptions. Most should be consolidated into a small number of practical player-guidance articles rather than forced into the 42 mechanics topics.

| ID | Legacy article | Best destination / disposition |
|---:|---|---|
| 329 | A quick demonstration | Getting Started; retain only if a current, accurate walkthrough is useful. |
| 347 | A Players’ Guide to Angband | **New topic recommended: Player Strategy and Survival** as a curated guide or collection, not a framework mechanic. |
| 434 | The Basics | Getting Started; distinguish from post 709. |
| 436 | The Aim of the Game | **Game Catalog — Winning the Game.** Use as a source for the game-specific objectives and victory explanation. |
| 438 | Getting Started | Getting Started; consolidate with post 434 and other onboarding material. |
| 440 | Some Basic Game Hints | Player Strategy and Survival. |
| 709 | The basics | Player Strategy and Survival; distinct from post 434 and focused on strategic advice. |
| 718 | Fighting Power | Combat and Player Strategy and Survival. |
| 720 | Plan to be deep | Character Progression and Player Strategy and Survival; verify depth/progression assumptions. |
| 722 | On Bad Luck | Player Strategy and Survival; retain only useful, current advice. |
| 724 | Face-palm Tips | Player Strategy and Survival; curate rather than reproduce as a standalone legacy page. |
| 726 | Surviving to Dungeon Level 31 / 36 | Player Strategy and Survival; specific depth/class assumptions are obsolete or deferred. |
| 739 | Summary | Player Strategy and Survival; likely merge into the guide it summarizes. |
| 745 | The first trip | Getting Started and Exploration and Level Navigation. |
| 747 | What to kill | Player Strategy and Survival; combat examples are game-specific. |
| 749 | What to ignore | Player Strategy and Survival; creature/item examples are game-specific. |
| 751 | What to avoid | Player Strategy and Survival; examples require current-game validation. |
| 758 | Start simple | Getting Started / Player Strategy and Survival. |
| 760 | Focus! | Player Strategy and Survival. |
| 762 | Use that stuff | Items and Player Strategy and Survival. |
| 766 | Stockpile! | Items and Player Strategy and Survival; avoid assuming current inventory limits. |
| 768 | An item you don’t use is useless | Items and Player Strategy and Survival. |
| 774 | You can RUN AWAY | Running and Player Strategy and Survival. |
| 776 | Get away NOW! | Running and Player Strategy and Survival. |
| 782 | Try a Different Strategy | Player Strategy and Survival. |
| 807 | RUN AWAY! | Running and Player Strategy and Survival; overlaps with posts 774 and 776. |
| 809 | Information Awareness | Perception, Map Knowledge, Monster Knowledge, and Player Strategy and Survival. |
| 815 | Take a Break | Player Strategy and Survival; this is advice, not a game mechanic. |

### 2.8 FAQ, support, and developer-facing posts

| ID | Legacy article | Best destination / disposition |
|---:|---|---|
| 350 | Frequently Asked Questions | Help / FAQ landing page; split individual questions into the relevant article or support destination. |
| 353 | Debug Command Descriptions | Developer documentation; remove from player-facing Game Play. |
| 826 | How do I report a bug? | Support / community information; not a Game Play mechanic. |
| 828 | Dark monsters are hard to see | Visibility and Light and Darkness; verify current rendering/UI behavior. |
| 830 | Is there a way to disable that thing that pops up when you hit the enter key? | Interface Customization if still applicable; otherwise obsolete support content. |
| 832 | What are the current plans for the game? | Project news/about page; not Game Play. |
| 834 | How do I suggest an idea/feature? | Community / feedback page; not Game Play. |
| 836 | How do I get a copy of the source code? | Developer documentation. |
| 838 | How do I compile the game? | Developer documentation. |
| 840 | How do I contribute to the game? | Developer / community contribution documentation. |

## 3. Recommended additions to the candidate list

These are the gaps revealed by the cross-reference. They should be considered additions to the **candidate** list, not automatically approved articles. Confirm each against the current player experience and implementation before adding it to the active catalog.

| Recommended topic | Why the current framework-mechanics topics are insufficient | Legacy articles that reveal the gap |
|---|---|---|
| Exploration and Level Navigation | Movement and Wilderness explain travel, but not the broader process of exploring an area, navigating levels, using stairs, and transitioning between areas. This is not a return to a broad “Dungeons and Levels” article; it is specifically the player-facing navigation mechanic. | Exploring the Dungeon (333); Within The Dungeon (515); Staircases, Secret Doors, Passages, and Rooms (525); Level 1 is still there (778). |
| Light and Darkness | Visibility and Line of Sight explain whether something can be seen and what blocks sight, but not light sources, darkness, and effects of illumination. | Within The Dungeon (515); The dungeon is dark (772); Dark monsters are hard to see (828). |
| Resting and Recovery | Turn Scheduling and Energy explain action timing, not the player action of resting, waiting, or recovering. | Resting Commands (620); player advice in Take a Break (815), though that post is not itself a mechanic description. |
| Targeting and Inspection | Perception and Input do not clearly explain selecting a target, inspecting a creature/location, and obtaining detailed information. Avoid merging all of this into generic perception. | Looking Commands (632); Information Awareness (809); Playing the Game (337). |
| Monster Knowledge | Perception is about noticing what is currently present; Monster Memories is about retained information learned about creatures. These are different player-facing concepts. | Monster Memories (552); Information Awareness (809); Help Commands (640). |
| Player Strategy and Survival | A large portion of the legacy guide is advice, tactics, and decision-making rather than descriptions of mechanics. A curated guide is a better destination than forcing every tip into a mechanic article. | A Players’ Guide (347); Some Basic Game Hints (440); Face-palm Tips (724); Surviving to Dungeon Level 31 / 36 (726); and the other strategy posts in §2.7. |
| Getting Started | The current candidate list starts at Character Creation but has no article that introduces the first play session, basic goals, and the path into normal play. Could be an introductory article rather than a mechanic. | A quick demonstration (329); The Basics (434); Getting Started (438); Start simple (758). |
| Messages and Notifications | Input describes how player actions enter the game; it does not describe how the game communicates results, warnings, and events back to the player. | Message Commands (634). |
| Character Status and Information | Attributes and Map Knowledge do not explain how current character condition and game status are presented to the player. Add only if this is a distinct current UI concept. | Game Status Commands (636); Character Characteristics (451); Information Awareness (809). |
| Transformations | Abilities may describe activation, but a transformation can change an actor's form and available behavior over time. Add only if this is a reusable framework mechanic. | Shape Changes (606). |
| Interface Customization | Input may describe interpreting controls, but not configuring key mappings, preferences, or interface behavior. Add only if these facilities remain part of the current product. | User Pref File Commands (645); Special Keys (600, 647); FAQ item 830. |

### Game Catalog topics — deferred game-specific content

These are approved subject areas for the future **Game Catalog**, not additions to the framework-mechanics topic list.

| Topic | Scope | Legacy source |
|---|---|---|
| Gods | Game-specific gods, their identities, lore, roles, relationships, and interactions. | Great Ones (106) |
| Winning the Game | Game-specific objectives, victory conditions, and the progression or events required to complete the game. | Winning The Game (529); The Aim of the Game (436) |

### Topics not recommended as new framework mechanics

- **Identification:** Do not restore a standalone Identification topic; the previous decision was to drop it. If still present, item identification can be a subsection of Items.
- **Victory / Winning as a framework mechanic:** Do not add it to the framework-mechanics list. Its player-facing game-specific explanation belongs in the Game Catalog, as listed above.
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

## 5. Recommended documentation architecture

To keep the Game Play section coherent, I recommend three kinds of content:

1. **Framework-mechanics articles:** The 49 current candidate topics, subject to implementation review and validation.
2. **Player guides:** Getting Started and a curated Player Strategy and Survival guide. These explain how to approach the game rather than how an individual system works.
3. **Game Catalog:** A separate future documentation area for vanilla Angband's game-specific content, including Gods and Winning the Game, as well as creature, item, spell, race, class, and lore reference material. Work remains deferred until the framework refactor is complete.
4. **Reference and support destinations:** Help / FAQ, current controls and interface customization (if applicable), project/community support.

This avoids treating all 135 historical posts as 135 required articles. Many should be merged, split by concept, redirected, archived, or excluded.

## 6. Coverage and validation notes

- The source inventory contains 135 category entries. Post 554 (Your Weapon) was listed in two topical subsections of that inventory; it is cross-referenced once here.
- Legacy duplicates and near-duplicates should be consolidated: posts 600/647 (Special Keys), 602/649 (Command Counts), and overlapping RUN AWAY advice (774/776/807).
- The class/race tables and specific creature, item, spell, artifact, gods, winning conditions, and lore references are deferred Game Catalog content, not framework mechanics.
- This mapping uses titles and the source inventory's initial screening. Before migration, inspect the full body of each candidate legacy post and verify every retained claim against current AngbandOS.
- The current candidate inventory and this cross-reference remain planning documents; neither establishes that all listed systems are implemented in the current framework.
