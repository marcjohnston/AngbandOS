# Vanilla Angband Documentation Research

**Status:** External-documentation review completed; approved Table of Contents changes recorded below.  
**Research date:** 2026-12-13  
**Target:** Vanilla Angband, using the current official manual (v4.2.6) as the primary reference.  
**Repository:** [marcjohnston/AngbandOS](https://github.com/marcjohnston/AngbandOS)  
**Working branch:** `dev`  
**Related Table of Contents:** [Game Play — Existing WordPress Content Inventory](game-play-existing-content-inventory.md#table-of-contents)

## 1. Purpose and scope

This document records useful vanilla Angband documentation discovered outside the existing AngbandOS WordPress inventory. Each source is mapped to the existing Table of Contents article that should cover its subject. Where no approved article currently covers the subject adequately, a recommendation is recorded.

The primary reference is the official Angband manual, currently documenting vanilla Angband v4.2.6. Its content is useful for discovering subject coverage, but its mechanics, commands, terminology, numerical examples, and game-specific data must not be copied as if they describe AngbandOS. The AngbandOS implementation remains authoritative for AngbandOS behavior.

This research is for the future **Angband Catalog** content phase and for identifying possible player-facing Game Guide gaps. It does not authorize immediate changes to the approved Table of Contents. The Angband Catalog remains vanilla-only; Cthangband-specific material is excluded.

## 2. Primary and supplementary sources

| Source | URL | Coverage / relevance | Reliability notes |
|---|---|---|---|
| Official Angband manual home | https://angband.readthedocs.io/en/stable/ | Master manual and navigation for vanilla Angband v4.2.6. | Primary documentation source; version is stated on the manual. |
| Official Angband project website | https://rephial.org/ | Official project entry point, downloads, and link to the user manual. | Primary project source. |
| Official Angband source repository | https://github.com/angband/angband | Source repository and documentation source files. | Primary implementation reference for vanilla Angband, not for AngbandOS. |
| Angband manual — A Players’ Guide to Angband | https://angband.readthedocs.io/en/stable/guide.html | Player strategy, survival, retreat, equipment use, and information awareness. | The manual explicitly says this guide was written for Angband 3.5.0 and is somewhat out of date. Use only as a discovery source; verify every claim. |
| Angband manual — Frequently Asked Questions | https://angband.readthedocs.io/en/stable/faq.html | Player questions, help, project participation, source access, and compilation. | Useful for Help and Developer routing; not a gameplay authority for AngbandOS. |
| Historical/manual mirror | https://github.com/icefyre127/angband/blob/master/Manual.html | Older full manual with table of contents and broad topic coverage. | Historical mirror; prefer the current official manual for current vanilla coverage. |

## 3. Existing Table of Contents coverage

The following source pages contain useful material that maps to articles already approved in the Table of Contents. The source page is recorded once per distinct subject grouping; the mapping is intentionally many-to-many where a manual chapter spans several Wiki articles.

| Vanilla Angband source article | URL | Existing AngbandOS Wiki topic(s) that should cover it | Subject coverage to consider |
|---|---|---|---|
| Welcome to Angband | https://angband.readthedocs.io/en/stable/ | Getting Started — Quick Start; Preparing for Your Adventure; Exploration and Progression; Winning the Game | Overall game loop, town preparation, dungeon exploration, character growth, and objective. Treat named vanilla content and win-condition details as Angband Catalog material. |
| Creating a Character | https://angband.readthedocs.io/en/stable/birth.html | Game Guide — Character Creation; Character Classes; Races; Attributes; Character Progression | Birth flow, selectable identities, stats, skills, and character setup. Specific race/class listings and stat tables are game-specific catalog material, not framework article content. |
| Exploring the Dungeon | https://angband.readthedocs.io/en/stable/dungeon.html | Game Guide — Map Knowledge; Town Level; Shops; Items; Cursed Items; Mining; Traps; Doors; Perception; Light and Darkness; Death; Getting Started — Winning the Game | Map symbols, town facilities, objects, curses, mining, traps, stairs, secret doors, level/object feelings, death, and victory. Individual monsters and objects belong in the Angband Catalog. |
| Attacking monsters | https://angband.readthedocs.io/en/stable/attack.html | Game Guide — Combat; Melee; Distance Attacks; Damage; Armor; Resistance; Timed Effects; Speed; Items; Monster Knowledge | Attack resolution, melee/ranged attacks, weapon use, equipment modifiers, monster memory, status effects, and resistances. Specific ego items and monster entries belong in the Angband Catalog. |
| Playing the Game | https://angband.readthedocs.io/en/stable/playing.html | Game Guide — Input; Running; Movement; Searching; Resting and Recovery; Items; Messages and Notifications; Save and Restore; Help | Command model, keysets, movement, repeat counts, running/resting interruptions, item selection, messages, and save/exit behavior. Do not assume AngbandOS uses the same keyboard model. |
| Command Descriptions | https://angband.readthedocs.io/en/stable/command.html | Game Guide — Input; Help; Items; Movement; Running; Searching; Casting; Abilities; Targeting and Inspection | Command reference and interaction patterns. Use only those concepts that exist in the current AngbandOS interface. |
| Option Descriptions | https://angband.readthedocs.io/en/stable/option.html | Game Guide — Character Creation; Input; Help; Light and Darkness; Items | Birth options, gameplay options, interface options, and configurable behavior. Most individual options are version-specific and should not be copied without implementation verification. |
| Customising the game | https://angband.readthedocs.io/en/stable/customize.html | Game Guide — Items; Input; Help; Character Status and Information | Item ignoring, inscriptions, user preference files, keymaps, subwindows, visuals, colours, and interface configuration. This source also identifies a gap discussed in section 4. |
| Version Information | https://angband.readthedocs.io/en/stable/version.html | AngbandOS Developer — versioning / project history, if appropriate | Historical project information only; not a player-facing gameplay article. |
| How It Works | https://angband.readthedocs.io/en/stable/hacking/how-it-works.html | AngbandOS Developer — architecture and implementation documentation | High-level vanilla Angband architecture and internal data structures. Do not place implementation details in Game Guide. |
| Documentation on documentation | https://angband.readthedocs.io/en/stable/hacking/metadoc.html | AngbandOS Developer — documentation workflow, if useful | Vanilla Angband's documentation format and conventions. This is not a player-facing article. |

## 4. Additional topics not adequately represented in the current Table of Contents

These are recommendations, not approved additions. The existing articles should not be stretched to cover a substantial independent subject merely to avoid adding a topic.

### 4.1 Game Guide recommendations

| Recommended topic | Why the current Table of Contents is insufficient | Recommendation |
|---|---|---|
| Interface and Customization | The official manual's Customising the game chapter covers options, item ignoring, inscriptions, keymaps, subwindows, visuals, colours, and user preference files. Input covers how input is received and interpreted, but does not clearly promise coverage of configuring the interface or changing how the game behaves and appears. | Add a **Game Guide — Interface and Customization** article. It should explain only customization capabilities that AngbandOS actually supports. Keep generic command/input behavior in Input and item-specific ignoring/inscriptions in Items, with cross-links. |
| Monster Behavior | Monster Knowledge explains what the player learns and remembers about monsters; it does not explain how creatures act. The vanilla manual discusses creatures moving, attacking, casting spells, using breaths, reacting to status effects, and interacting with terrain. | Add a **Game Guide — Monster Behavior** article if AngbandOS implements a distinct reusable creature decision/AI system. Cover movement, awareness, target selection, actions, and responses at the generic mechanics level. Keep individual monster abilities and entries in the Angband Catalog. |
| Dungeon Generation and Layout | Wilderness describes travel outside town/dungeon levels, while Terrain, Doors, Traps, and Map Knowledge describe what players encounter. None explicitly explains how dungeon levels and their layouts are generated or structured. | Consider adding **Game Guide — Dungeon Generation and Layout** if the player-facing generation rules are meaningful and reusable in AngbandOS. Otherwise cover only observable level structure in Exploration and Progression and reserve generation algorithms for AngbandOS Developer. |
| Skills | The vanilla manual has a Skills subsection under character creation, but the current Table of Contents has Attributes and Character Progression rather than a dedicated Skills article. | Do not add a topic based only on the vanilla manual's heading. First determine whether AngbandOS has a distinct, reusable player-facing skill system. If so, add **Game Guide — Skills**; otherwise cover the relevant mechanics in Attributes or Character Progression. |

### 4.2 Angband Catalog recommendations

The official manual and its content reference expose game-specific subject families that are not currently approved entries in the 22-article Angband Catalog. The existing cross-reference already marks several as deferred. They should remain deferred until the framework refactor is complete, but should be considered when the Catalog is expanded.

| Recommended catalog topic | Why no current approved topic exists | Recommendation |
|---|---|---|
| Creatures and Monsters | The current Angband Catalog has no creature/monster reference. The Game Guide's Monster Knowledge article is about the knowledge mechanic, not a list of vanilla creatures. | Add **Angband Catalog — Creatures and Monsters**. Include individual creature entries, descriptions, abilities, and other vanilla-specific data. |
| Spells | Casting explains the generic casting mechanic; Books lists spellbooks and prayer books. Neither lists the individual spells available in vanilla Angband. | Add **Angband Catalog — Spells** for individual spell entries and their game-specific details. Link from Books and Casting. |
| Races | Game Guide — Races explains the general role of race, but does not catalog the actual vanilla races. | Add **Angband Catalog — Races** for individual race entries and their vanilla-specific traits. |
| Character Classes | Game Guide — Character Classes explains the general role of class, but does not catalog the actual vanilla classes. | Add **Angband Catalog — Character Classes** for individual class entries, their abilities, and game-specific details. |
| Skills / skill definitions | The vanilla manual documents skills as character data, but the current 22-topic catalog has no skills reference. | Defer this until the AngbandOS implementation and vanilla data model are compared. If vanilla has a meaningful distinct skill catalog, add **Angband Catalog — Skills**; otherwise include skill details under the relevant Races, Character Classes, or Attributes entries. |

### 4.3 Subjects that should not become new articles

| Subject found in vanilla documentation | Existing destination | Reason |
|---|---|---|
| Item identification and learning item properties | Game Guide — Items | A separate Identification topic was previously dropped. Keep identification and item knowledge within Items if the current implementation supports them. |
| Item ignoring, inscriptions, and autopickup behavior | Proposed Interface and Customization; Game Guide — Items | These are configuration and item-interaction details, not a reason for separate narrow articles. |
| Keymaps and command keysets | Game Guide — Input; proposed Interface and Customization | Input covers command reception; customization covers remapping and preferences. |
| Subwindows, visuals, colours, and fonts | Proposed Interface and Customization | These are interface configuration subjects, not core gameplay mechanics. |
| Level/object feelings | Game Guide — Perception and Map Knowledge | Do not create a separate feelings article unless AngbandOS has a distinct, substantial mechanic. |
| Individual ego items, artifacts, monsters, spells, races, classes, and their numerical tables | Angband Catalog | Specific vanilla content belongs in the catalog, not framework-mechanics articles. Omit legacy stat and balance tables from player-facing framework documentation. |
| Vanilla command lists and key bindings | Game Guide — Input and Help | Document the current AngbandOS controls, not a second copy of the vanilla command reference. |

## 5. Research conclusions and next steps

1. The official vanilla manual provides strong coverage for most of the existing 48 Game Guide topics. The current Table of Contents is broadly sound; the largest potential player-facing gaps are interface customization, monster behavior, and possibly dungeon generation/layout.
2. The vanilla manual's character-creation material reinforces the need to distinguish generic mechanics from specific race/class/skill data.
3. The future Angband Catalog should consider explicit articles for Creatures and Monsters, Spells, Races, and Character Classes. These are distinct from the already-approved Game Guide mechanics articles.
4. Do not add a separate Identification article. Keep identification within Items, consistent with the earlier Table of Contents decision.
5. Before changing the Table of Contents, inspect the AngbandOS implementation to determine whether each proposed Game Guide subject is a distinct player-facing system. A vanilla manual heading alone is not proof that AngbandOS implements the same feature.
6. Use the official manual primarily as a subject-discovery and editorial-coverage checklist. Validate any reused information against the intended vanilla Angband version and the AngbandOS implementation; do not transfer old mechanics, key bindings, values, or content lists uncritically.

## 7. Approved Table of Contents decisions (2026-12-13)

The following decisions supersede the earlier proposed-gap status in section 4 and are reflected in the canonical Table of Contents in [game-play-existing-content-inventory.md](game-play-existing-content-inventory.md#table-of-contents).

### User Interface — new top-level section #2

The Wiki now has six top-level areas. **User Interface** is section #2, between Getting Started and Game Guide. It contains seven separate articles:

- **Colors**
- **Customization**
- **Keymaps**
- **Macros**
- **Subwindows**
- **User Preferences**
- **Visuals**

The official vanilla manual's [Customising the game](https://angband.readthedocs.io/en/stable/customize.html) chapter directly supports separate coverage for colors, keymaps, subwindows, visuals, and user preference files. It also discusses inscriptions, which remain a separate Game Guide article by editorial decision. The manual describes keymaps as a key trigger mapped to a sequence of keypresses; it does not present a separate player-facing "Macros" chapter. Keep **Macros** as a distinct planned article per the approved TOC, but verify whether AngbandOS has a separate macro feature. If it is only another name for keymaps, explain the distinction or consolidate during implementation validation rather than publishing duplicate explanations.

### Game Guide — approved additions

The Game Guide now includes three additional articles:

- **Dungeon Generation and Layout** — level structure, generation, and layout.
- **Inscriptions** — item inscriptions and how they affect item selection and interaction.
- **Monster Behavior** — monster perception, decision-making, movement, attacks, abilities, and responses.

The Game Guide topics are alphabetized for reference lookup. **Getting Started** remains the guided, sequential player path.

### Angband Catalog — approved additions

The Angband Catalog now includes:

- **Monster Lore** — a catalog of vanilla monsters, their descriptions, lore, characteristics, and distinctive abilities.
- **Spells** — individual vanilla spells and their game-specific effects and properties.
- **Races** — individual vanilla races and their defining characteristics.
- **Character Classes** — individual vanilla classes and their defining characteristics and abilities.

These are content-reference articles, distinct from the Game Guide mechanics articles **Monster Behavior**, **Casting**, **Races**, and **Character Classes**. Catalog work remains deferred until the framework refactor is complete and must use vanilla Angband content only.

### Skills — not yet added

The vanilla Angband manual has a dedicated **Skills** section under character creation. In Angband 4.2.6, "skills" are character capabilities such as fighting, shooting, disarming, device use, saving throws, stealth, searching, and digging. They are not the same thing as the five core attributes. The manual describes them as values influenced by race, class, level, attributes, and equipment; some are used for specific tasks (for example, disarming or using magical devices), while others affect combat or survival.

Recommendation: keep **Skills** as a candidate Game Guide article, but do not add it to the approved Table of Contents until the AngbandOS implementation is inspected. If AngbandOS has a distinct reusable skill model with player-observable rules, add a Game Guide article explaining how skills work generically. If "skills" are merely derived calculations or labels already fully explained by Attributes, Character Progression, Combat, and other existing topics, cover them there and avoid a redundant article. Do not import vanilla skill names, formulas, or tables into framework documentation without implementation verification.

## 6. Version and accuracy cautions

- The official manual home identifies its documented game version as **Angband v4.2.6**. Recheck the manual version when this research is used for catalog authoring.
- The Players’ Guide is explicitly identified by the manual as written for **Angband 3.5.0** and somewhat out of date. It is useful for discovering player-advice subjects, not as a current factual authority.
- The manual contains detailed game-specific values, race/class descriptions, monster capabilities, item properties, spell effects, and victory requirements. Those details are vanilla Angband content and must not be treated as AngbandOS behavior without verification.
- The AngbandOS Wiki must continue to exclude Cthangband-specific material.
