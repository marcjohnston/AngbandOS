# AngbandOS Wiki Table of Contents Standard

This file owns the approved Wiki hierarchy, section order, article titles, and placement. Changes require explicit approval; research mappings, legacy records, and live menus do not redefine this hierarchy. Do not change permalinks or WordPress merely to reconcile documentation.

## Table of Contents

The **Table of Contents** is the master organization and naming authority for the AngbandOS Wiki. The eight top-level **Wiki sections** are listed below in their approved order. Use *Wiki section* for these eight major areas and *article* for the individual entries within them. Article titles and summaries are authoritative; use these names consistently in planning, cross-references, and future Wiki work.

In the shared Wiki navigation, put a **Table of Contents** link first under each Wiki section. Link it to the section’s parent Page, not to an additional child article. For Angband Variant Directory, the main directory article is that parent Page. Keep all child articles in their established order. Do not count the parent Page as a chapter. The section contents pages may share the approved contents illustration. Regular articles use distinct, subject-specific illustrations, not the shared contents image.

Getting Started with Angband and The Angband Story use numbered chapters. Their parent Pages list chapters in order, and each article’s breadcrumb links to its parent and shows `Chapter N of M`. AngbandOS Web and Angband Variant Directory articles instead end their breadcrumb with the current article title, as plain text. The three listing topics also link through Game Listings.

### 1. Getting Started with Angband

A concrete, sequential guide to vanilla Angband, from creating a character to winning. Assume readers have never played an RPG or Angband. Explain terms as they come up and show what to do, why, and what to expect using verified native Angband mechanics. The five lessons and the screen reference use this same scope.

| # | Article | Summary |
|---:|---|---|
| 1 | Quick Start | Gives new players a concise introduction to starting a character, understanding the interface, and taking their first meaningful actions. |
| 2 | Preparing for Your Adventure | Covers character creation, initial preparation, starting resources, town activities, and setting out on the first adventure. |
| 3 | Reading the Angband Screen | Reference for status abbreviations, ability scores, town store numbers, and common map symbols in vanilla Angband. |
| 4 | Exploration and Progression | Guides players through exploring areas and levels, finding routes, gaining experience, and deciding when and where to progress. |
| 5 | Survival and Strategy | Provides practical advice for managing danger, combat, equipment, resources, retreat, and changing tactics. |
| 6 | Winning the Game | Explains vanilla Angband’s objective, verified milestones, and route to victory for a first-time RPG player. |

### 2. The Angband Story

A unified section covering the origins and evolution of Angband and the history of AngbandOS, including its Cthangband foundation, refactoring and architectural evolution evidenced by GitHub commits, and the long-term AngbandOS vision. Cross-reference the Angband Variant Directory rather than duplicating its family tree, listing or variant articles. The approved standalone articles, in TOC order, are:

- **The Chronology of Angband** — dated milestones covering Rogue, Moria, UMoria, the creation and evolution of Angband, major releases and maintainership changes, and AngbandOS from its Cthangband foundation through refactoring, modernization and architectural evolution, supported by primary sources and GitHub commit history.
- **AngbandOS, the Wiki and the Vision** — project purpose, design philosophy, configurability, future direction, interactive 3-D Wiki, VR, gallery picture book and trading cards.
- **The Angband Community** — community history, collaboration and preservation, plus links to currently active forums, discussion groups and other community resources. Verify links periodically and distinguish inactive historical communities from active ones.
- **Credits** — standalone article acknowledging creators, maintainers and contributors to Angband, AngbandOS and their predecessor projects, with verified attribution.
- **Design Inspirations** — the games, films, and early computing experiences that inspired AngbandOS and its Wiki.
- **The Archivist: An Interactive 3D Illustration** — interactive wizard prototype.
- **The Scrawny Cat: An Interactive Wiki Creature** — experimental HTML creature engine test article.
- **The Angband Trading Card Series** — interactive three-dimensional trading card prototype with rotation, zoom, pan controls, and angle-dependent imagery across a variable number of card images; supersedes the original flip-only and separate image-count-specific lenticular demos.
- **ASCII Art Generator** — interactive browser-based image-to-ASCII utility with exact column and row dimensions, presets, proportional fit or crop, alignment, shading controls, and TXT/PNG export. Image processing is local to the visitor’s browser.
- **The Art of AngbandOS** — Open a blank gallery book, turn its parchment pages and inspect the binding from different angles.


Use dated milestones and primary-source references in historical coverage. Cross-reference variant articles rather than duplicating them.

### 3. Angband Variant Directory

The section's parent Page is itself the main directory article, containing the introduction, comprehensive family tree as a transparent PNG image, and Angband Variant Listing table. These remain components of the main directory article. In the sidebar, add a direct **Genealogy Tree** shortcut immediately after **Table of Contents**; the shortcut does not count as a variant article or chapter. See [directory requirements](wiki-angband-flavors.md).

Every verified variant represented in the listing and tree receives exactly one dedicated child article. List **AngbandOS first in bold** in the directory and sidebar, followed by every other variant alphabetically by displayed title. Continue researching original release dates; they do not determine display order. The full roster is established through research.

### 4. AngbandOS Web

A player-facing section specific to the AngbandOS Web client. Verify features and instructions against the AngbandOS Web implementation. Adapt relevant research articles to the actual web client, modifying or excluding unsupported or non-web behavior rather than reproducing native Angband or desktop-client instructions.

| # | Article | Summary |
|---:|---|---|
| 1 | Accounts and Sign-In | Explains how browser sign-in opens access to personal games and preferences. |
| 2 | Colors | Explains supported display colors and what can be changed. |
| 3 | Customization | Explains available settings for the browser view. |
| 4 | Game Listings | Introduces the lobby's live, saved, and recoverable game listings. |
| 5 | Active Games | Explains how to view a live game without taking control. |
| 6 | Your Saved Games | Explains Play, View when a recording exists, and Delete. |
| 7 | Recoverable Games | Explains View, Recover to a new save, and Delete. |
| 8 | Keymap | Explains how the browser maps physical keys to game input and how the default keymap interprets it. |
| 9 | Macros | Explains reusable command sequences, separately from the keymap. |
| 10 | Managing Games and Saves | Covers starting a new game and leaving with a save. |
| 11 | Replay and Recovery | Explains playback and building a new playable save from a retained recording. |
| 12 | Subwindows | Explains supported secondary panels and windows. |
| 13 | UI Designer | Describes the browser UI layout editor and preview. |
| 14 | User Preferences | Explains how browser preferences are saved, loaded, and applied. |
| 15 | Visuals | Explains the browser display, symbols, and supported visual appearance settings. |
| 16 | Watching Live Games | Explains what spectator mode shows and how it differs from replay. |
| 17 | Web Chat | Explains the browser chat workflow. |

### 5. Game Reference

The player-facing reference for reusable game systems and mechanics. Its editorial scope is owned by the [Game Reference standard](wiki-game-reference-standard.md). Topics are alphabetized to make this reference section easier to scan; guided progression in native Angband remains the purpose of Getting Started with Angband.

| # | Article | Summary |
|---:|---|---|
| 1 | Abilities | Explains fundamental character abilities, their scores, bonuses, drains and restoration. |
| 2 | Activations | Explains item activations, device skill, failed attempts and recharging. |
| 3 | Armor | Explains how armor and armor class protect characters. |
| 4 | Attributes | Explains character attributes and how they influence abilities and gameplay. |
| 5 | Casting | Explains how characters cast spells and how casting is performed and resolved. |
| 6 | Character Advancement | Explains leveling, acquired abilities and progression benefits. |
| 7 | Character Classes | Explains how a character's class shapes starting abilities and gameplay options. |
| 8 | Character Creation | Explains how a new character is created and enters the game. |
| 9 | Commands | Explains prompt context, default commands, and how enabled AngbandOS commands are dispatched. |
| 10 | Cursed Items | Explains how curses affect items, characters, and the use or removal of cursed equipment. |
| 11 | Damage | Explains how damage is determined and how defenses and other effects change damage taken. |
| 12 | Death | Explains what happens when a character dies. |
| 13 | Digging and Mining | Explains digging and mining mechanics, terrain alteration and factors affecting digging performance. |
| 14 | Disarming | Explains the character capability used to safely disarm traps and, where supported, handle locks, including the factors that affect success. |
| 15 | Doors | Explains how doors are encountered, opened, closed, discovered, and interacted with. |
| 16 | Dungeon Feelings | Explains indications of dungeon danger and treasure. |
| 17 | Dungeon Generation and Layout | Explains how dungeon levels are structured and generated, including their layouts and the features that shape exploration. |
| 18 | Economy | Explains value, costs, rewards, and other resources. |
| 19 | Ego Items | Explains named rare enhancements, reusable properties, and why an ego item is not an artifact. |
| 20 | Equipment | Explains equipment containers, slots and equipment mechanics. |
| 21 | Exceptional Notation | Explains threshold-and-suffix numeric display, formatting options, exact conversion and overflow. |
| 22 | Experience | Explains how experience is earned, lost and restored. |
| 23 | Fixed Artifacts | Explains predefined artifact identities, compatible generation, rarity checks, and GamePack mappings. |
| 24 | Gods | Explains the general role of gods and how players interact with the god system. |
| 25 | Haggling | Explains final shop offers without counteroffers in AngbandOS, with a clearly labeled comparison to vanilla Angband and Moria. |
| 26 | Help | Explains how players access and use in-game help and reference information. |
| 27 | Hunger and Food | Explains how hunger develops, how food is used, and how hunger affects characters. |
| 28 | Input | Explains how player input is received and interpreted. |
| 29 | Inscriptions | Explains how notes and command-related inscriptions are attached to items and how the game uses them during item selection and interaction. |
| 30 | Inventory | Explains inventory containers, carrying and item management. |
| 31 | Item Identification | Explains methods and processes for identifying items. |
| 32 | Item Knowledge | Explains known and unknown item properties and attributes. |
| 33 | Items | Introduces item kinds, generation, rarity, and item state; links to Ego Items, Random Artifacts, and Fixed Artifacts. |
| 34 | Light and Darkness | Explains how illumination and darkness affect what characters can see and how they explore. |
| 35 | Line of Sight / LOS | Explains how walls, terrain, and other obstructions affect visibility. |
| 36 | Magical Devices | Explains the character capability used to operate magical devices and the factors that influence successful use. |
| 37 | Map Knowledge | Explains how explored areas and discovered information appear on the player's map. |
| 38 | Melee Combat | Explains melee attacks, the Fighting accuracy rating, attack resolution, contact effects, damage, monster attacks and retreat. |
| 39 | Messages and Notifications | Explains how the game communicates events, warnings, and action results to the player. |
| 40 | Monster Behavior | Explains how monsters perceive their surroundings, make decisions, move, attack, use abilities, and respond to the player and environment. |
| 41 | Monster Drops | Explains how monsters yield items and rewards. |
| 42 | Monster Knowledge | Explains what information characters learn and retain about monsters, and how that knowledge is presented. |
| 43 | Movement | Explains how characters move through the world and how movement attempts are handled. |
| 44 | Mutations | Explains acquired changes to characters, including active, passive and random effects. |
| 45 | Perception | Explains how characters notice or discover information about their surroundings and creatures. |
| 46 | Pets | Explains how friendly monsters join, follow and fight alongside characters, and how they affect mana recovery. |
| 47 | Quests | Explains quest acceptance, progression, completion and failure. |
| 48 | Races | Explains how a character's race influences starting traits and gameplay. |
| 49 | Racial Powers | Explains race-granted powers, their availability, concentration and resource costs. |
| 50 | Random Artifacts | Explains how AngbandOS generates artifact properties and names for an existing item. |
| 51 | Ranged Attacks | Explains how characters attack creatures at a distance and how ranged attacks are resolved. |
| 52 | Resistance | Explains how characters and creatures resist or reduce attacks and other harmful effects. |
| 53 | Resting and Recovery | Explains how characters rest, wait, and recover during play. |
| 54 | Running | Explains how characters move quickly across explored areas and respond to obstacles and interruptions. |
| 55 | Save and Restore | Explains how a game is saved and later resumed. |
| 56 | Saving Throws | Explains the character's ability to resist hostile effects and how saving throws are determined. |
| 57 | Scent | Explains how scent information is produced and used to track or locate creatures. |
| 58 | Searching | Explains active searching, discovery of hidden features, searching capability and its distinction from passive perception. |
| 59 | Shooting | Explains the character's ability to use ranged weapons and how it contributes to ranged attack outcomes. |
| 60 | Speed | Explains how speed affects the rate at which actors receive opportunities to act. |
| 61 | Stealth | Explains the character's ability to move without attracting attention and how stealth affects creature awareness and encounters. |
| 62 | Stores | Explains store mechanics, merchandise and transactions conceptually. |
| 63 | Sums of Products | Explains Boolean groups of conditions, how AngbandOS evaluates them, and how the arithmetic meaning differs. |
| 64 | Targeting | Explains targeting mechanics, restrictions and valid targets. |
| 65 | Terrain | Explains how characters interact with terrain and environmental features. |
| 66 | Timed Effects | Explains how temporary effects begin, persist, influence gameplay, and expire. |
| 67 | Town Level Generation and Layout | Explains settlement layout, facility placement, travel connections, stairs and population. |
| 68 | Towns | Explains town facilities and their role in gameplay. |
| 69 | Traps | Explains how traps are encountered, detected, triggered, and affect characters. |
| 70 | Turn Scheduling and Energy | Explains the turn-based system, actor turns, action energy, and how actors receive opportunities to act. |
| 71 | Visibility | Explains when locations and creatures are visible to the player. |
| 72 | Wilderness | Explains how characters travel through and explore areas outside town and dungeon levels. |
| 73 | Wilderness Generation and Layout | Explains surface terrain, region features, paths, entrances and population. |

### 6. Angband Catalog

A Catalog overview is an index of identifiable, source-backed entries, not a general mechanics chapter. Character Sheet is an owner-approved standalone native display reference rather than a category roster or general mechanic. GamePack-configured views, widgets and commands that render views belong in Game Designer once implemented. Give each real native entry its own canonical detail article. Spells and Monsters are catalogable entries even though they are not inventory objects: use one page per native monster and per class-specific spell record, including variant spell costs and effects rather than merging by display name. Show related cross-index links without creating duplicate articles. If a proposed overview has no identifiable native entries, treat it as a Game Reference candidate or an explicit scope note; do not invent a roster. **Abilities** indexes the five vanilla Angband 4.2.6 stats. Also include Charisma as the owner-approved AngbandOS addition, explicitly separate from the vanilla roster. Keep the structure flat: section → class → entry. Do not add generic Items or Weapons parents. Swords, Polearms and Hafted Weapons sit alongside Digging Tools and Bows and Launchers. Use native base types, including axes under Polearms. Armor is split into nine native types, and books are split by the four native realms without generic Armor or Books parents. The four untyped display/implementation records are not collectible Catalog entries; explain the player-visible markers in Reading the Angband Screen. Do not move native Angband data into Game Reference as if it described AngbandOS; distinguish the baseline and framework behavior according to the [Game Reference standard](wiki-game-reference-standard.md).

Fixed artifacts have one canonical detail article under their actual item class, identified by the approved green marker and matching hover tint. Do not add a separate Fixed Artifacts Catalog index. The Fixed Artifacts chapter in Game Reference owns general AngbandOS mechanics; Catalog detail pages keep the individual source-backed native records.

In the Catalog sidebar and each class index's detail roster, keep **Table of Contents** first where applicable, then list non-fixed entries alphabetically by displayed article title, followed by verified fixed artifacts alphabetically by displayed article title. Omit the fixed-artifact group entirely when there are no fixed-artifact entries. On the sidebar, the existing green diamond and hover treatment distinguish the fixed group without adding another level or heading. Keep existing class-level scope notes and source record ordering intact; sorting is for navigation and linked rosters only. Reapply and verify both groups whenever a batch adds links.

Ego enhancements are not an item class and do not get separate Catalog articles. Explain them in the Ego Items Game Reference chapter. An actual Catalog item may list applicable enhancements as properties and link to the chapter.

Angband Catalog is the public name for the AngbandOS Default Configuration Catalog, the enhanced-vanilla default. Native Angband 4.2.6 is the current baseline and must be completed using native sources. Verify and label default-specific differences using a versioned source from the designated default configuration; do not assume the current Cthangband pack is that default. Other GamePacks, variant-exclusive entities and generic engine support are outside scope. Do not add variant designations, badges, or a Verified Appearances field. An engine mechanic such as Gods does not imply a populated default roster. The table below lists baseline categories. Review calculations one at a time with the mechanic or entity they describe; do not assume a common formulas destination.

| # | Article | Summary |
|---:|---|---|
| 1 | Abilities | Catalogs individual ability scores and their numerical effects and tables. |
| 2 | Ammunition | Lists and describes shots, arrows, and bolts. |
| 3 | Amulets | Lists and describes the game's amulets and their properties. |
| 4 | Arcane Books | Indexes physical books of the native arcane realm, preserving each class assignment. |
| 5 | Boots | Indexes native boots and their distinct source-backed entries. |
| 6 | Bows and Launchers | Lists bows, slings, and crossbows used to fire ammunition. |
| 7 | Character Classes | Lists native Angband character classes and describes their defining characteristics and game-specific abilities. |
| 8 | Character Sheet | Describes the native character sheet, displayed character information, equipment properties, and display commands. |
| 9 | Chests | Lists chests and their game-specific properties. |
| 10 | Cloaks | Indexes native cloaks and their distinct source-backed entries. |
| 11 | Crowns | Indexes native crowns and their distinct source-backed entries. |
| 12 | Digging Tools | Lists picks, shovels, and other tools used for digging. |
| 13 | Divine Books | Indexes physical books of the native divine realm, preserving each class assignment. |
| 14 | Dragon Armor | Indexes native dragon armor and their distinct source-backed entries. |
| 15 | Dungeons | Indexes the native dungeon and distinguishes level-generation profiles from separate dungeons. |
| 16 | Flasks and Fuel | Lists flasks of oil and other fuel items. |
| 17 | Food | Indexes native food kinds and their distinct source-backed entries. |
| 18 | Gems and Metals | Lists native gems and metals that are collected as money, including gold. |
| 19 | Gloves | Indexes native gloves and their distinct source-backed entries. |
| 20 | Gods | Approved destination; editorial disposition pending. Native evidence supports lore references, not a player-selectable deity roster. |
| 21 | Hafted Weapons | Lists native hafted weapon kinds, including whips, flails, maces, and hammers. |
| 22 | Hard Armor | Indexes native hard armor and their distinct source-backed entries. |
| 23 | Helms | Indexes native helms and their distinct source-backed entries. |
| 24 | Light Sources | Lists torches, lanterns, and other light sources. |
| 25 | Monsters | Indexes individual native monsters and their lore, characteristics, and distinctive abilities. |
| 26 | Mushrooms | Indexes native mushroom kinds and their distinct source-backed entries. |
| 27 | Nature Books | Indexes physical books of the native nature realm, preserving each class assignment. |
| 28 | Polearms | Lists native polearm kinds, including axes, spears, and scythes. |
| 29 | Potions | Lists and describes the potions available in the game. |
| 30 | Quests | Catalogs configured quests, types, objectives and rewards. |
| 31 | Races | Lists native Angband races and describes their defining characteristics and game-specific traits. |
| 32 | Rings | Lists the game's rings and their properties. |
| 33 | Rods | Lists and describes the rods available in the game. |
| 34 | Scrolls | Lists and describes the scrolls available in the game. |
| 35 | Shadow Books | Indexes physical books of the native shadow realm, preserving each class assignment. |
| 36 | Shields | Indexes native shields and their distinct source-backed entries. |
| 37 | Soft Armor | Indexes native soft armor and their distinct source-backed entries. |
| 38 | Spells | Lists individual vanilla Angband spells and describes their effects and game-specific properties. |
| 39 | Staffs | Lists and describes the staffs available in the game. |
| 40 | Stores | Catalogs configured store types and applicable pricing and inventory rules. |
| 41 | Swords | Lists native sword kinds, including daggers and other blades. |
| 42 | Towns | Indexes the single native surface town, distinct from stores and Game Designer town definitions. |
| 43 | Vaults | Indexes named native lesser, medium, and greater vault layouts; excludes records classified as Interesting room. |
| 44 | Wands | Lists and describes the wands available in the game. |

### 7. Game Designer

Documents the GameConfiguration model for people designing, configuring, extending, and balancing game content. Coverage includes configuration classes and every property, their meanings, defaults, relationships, constraints, and usage. Its inventory is driven by configuration metadata.

The current source inventory is taken from the `AngbandOS.Core.Interface.Configuration` project on the `dev` branch. It contains **93 concrete configuration classes**. The two abstract singleton base classes, `CompositeSingletonGameConfiguration` and `NonCompositeSingletonGameConfiguration`, are excluded because they are not standalone configuration articles. The supporting `IGetKeyGameConfiguration` interface is also excluded. Each listed class is a planned Game Designer reference entry; documentation must cover the class role and every applicable property.

#### Game Designer article naming convention

Article titles name the **family or type of configuration objects** documented by the article, rather than mechanically reproducing the singular C# class name. Use natural, readable English and plural nouns when the article covers a family of configuration objects. Preserve meaningful technical terms from the source type, but do not add a plural ending if it makes the title awkward or changes the term's meaning. The displayed title should communicate the subject clearly; the original C# class name remains unchanged in the inventory for traceability. Alphabetize entries by their displayed article titles.

For a documented configuration family, use an expandable sidebar heading with **Overview** first and one link for each documented designer property underneath. **Table of Contents** remains the section-level index label. The family overview uses **Property / Description** with links to the individual property articles, using the annotated editor titles and order. Use the stable family-property permalinks in the [Publishing Architecture](wiki-content-and-publishing-architecture.md#4-game-designer-permalink-and-source-metadata-integration). Animations is the first QA implementation; this does not imply that the other families have been migrated.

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
| Bitwise-Or Attributes | `BitwiseOrAttributeGameConfiguration` | Documents the role and property contract of this configuration type, including applicable defaults, relationships, constraints, and usage. |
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

Documents AngbandOS source code, architecture, implementation decisions, development environment, build and contribution workflows, and technical details. After the section’s Table of Contents link, organize the remaining entries in this order:

1. **Developer Guides** — maintained editorial articles, including source-checked adaptations of the repository’s design decks. Preserve historical intent, correct outdated details against versioned code, and keep sensitive setup examples out of reader-facing content.
2. **Framework API Reference** — source-versioned .NET type and member reference in an MSDN-style layout. Keep classes and interfaces as stable entries; list their properties, methods and overloads on the corresponding type pages. Do not interpret C# public visibility as a compatibility guarantee.

Use the shared Titled Article template and Wiki breadcrumb in both groups. Preserve existing published article permalinks and keep new articles as QA drafts until reviewed.
