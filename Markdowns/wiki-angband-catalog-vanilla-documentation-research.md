# Vanilla Angband Documentation Research

> **Historical record.** Retained historical research record. Earlier TOC names and decisions are not current instructions. See the [canonical TOC](wiki-table-of-contents-standard.md) and [Research Standards](wiki-research-standards.md).

**Status:** External-documentation review completed; approved Table of Contents changes recorded below.  
**Research date:** 2026-12-13  
**Target:** Vanilla Angband, using the current official manual (v4.2.6) as the primary reference.  
**Repository:** [marcjohnston/AngbandOS](https://github.com/marcjohnston/AngbandOS)  
**Working branch:** `dev`  
**Related Table of Contents:** [Game Play — Existing WordPress Content Inventory](wiki-table-of-contents-standard.md#table-of-contents)

## 1. Purpose and scope

This document records useful vanilla Angband documentation discovered outside the existing AngbandOS WordPress inventory. Each source is mapped to the existing Table of Contents article that should cover its subject. Where no approved article currently covers the subject adequately, a recommendation is recorded.

The primary reference is the official Angband manual, currently documenting vanilla Angband v4.2.6. Its content is useful for discovering subject coverage, but its mechanics, commands, terminology, numerical examples, and game-specific data must not be copied as if they describe AngbandOS. The AngbandOS implementation remains authoritative for AngbandOS behavior.

This research is for the future **Angband Catalog** content phase and for identifying possible player-facing Game Reference gaps. It does not authorize immediate changes to the approved Table of Contents. The Angband Catalog remains vanilla-only; Cthangband-specific material is excluded.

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
| Creating a Character | https://angband.readthedocs.io/en/stable/birth.html | Game Reference — Character Creation; Character Classes; Races; Attributes; Character Progression | Birth flow, selectable identities, stats, skills, and character setup. Specific race/class listings and stat tables are game-specific catalog material, not framework article content. |
| Exploring the Dungeon | https://angband.readthedocs.io/en/stable/dungeon.html | Game Reference — Map Knowledge; Town Level; Shops; Items; Cursed Items; Mining; Traps; Doors; Perception; Light and Darkness; Death; Getting Started — Winning the Game | Map symbols, town facilities, objects, curses, mining, traps, stairs, secret doors, level/object feelings, death, and victory. Individual monsters and objects belong in the Angband Catalog. |
| Attacking monsters | https://angband.readthedocs.io/en/stable/attack.html | Game Reference — Combat; Melee; Distance Attacks; Damage; Armor; Resistance; Timed Effects; Speed; Items; Monster Knowledge | Attack resolution, melee/ranged attacks, weapon use, equipment modifiers, monster memory, status effects, and resistances. Specific ego items and monster entries belong in the Angband Catalog. |
| Playing the Game | https://angband.readthedocs.io/en/stable/playing.html | Game Reference — Input; Running; Movement; Searching; Resting and Recovery; Items; Messages and Notifications; Save and Restore; Help | Command model, keysets, movement, repeat counts, running/resting interruptions, item selection, messages, and save/exit behavior. Do not assume AngbandOS uses the same keyboard model. |
| Command Descriptions | https://angband.readthedocs.io/en/stable/command.html | Game Reference — Input; Help; Items; Movement; Running; Searching; Casting; Abilities; Targeting and Inspection | Command reference and interaction patterns. Use only those concepts that exist in the current AngbandOS interface. |
| Option Descriptions | https://angband.readthedocs.io/en/stable/option.html | Game Reference — Character Creation; Input; Help; Light and Darkness; Items | Birth options, gameplay options, interface options, and configurable behavior. Most individual options are version-specific and should not be copied without implementation verification. |
| Customising the game | https://angband.readthedocs.io/en/stable/customize.html | Game Reference — Items; Input; Help; Character Status and Information | Item ignoring, inscriptions, user preference files, keymaps, subwindows, visuals, colours, and interface configuration. This source also identifies a gap discussed in section 4. |
| Version Information | https://angband.readthedocs.io/en/stable/version.html | AngbandOS Developer — versioning / project history, if appropriate | Historical project information only; not a player-facing gameplay article. |
| How It Works | https://angband.readthedocs.io/en/stable/hacking/how-it-works.html | AngbandOS Developer — architecture and implementation documentation | High-level vanilla Angband architecture and internal data structures. Do not place implementation details in Game Reference. |
| Documentation on documentation | https://angband.readthedocs.io/en/stable/hacking/metadoc.html | AngbandOS Developer — documentation workflow, if useful | Vanilla Angband's documentation format and conventions. This is not a player-facing article. |

## 4. Gap analysis that informed the Table of Contents

This section preserves the original gap analysis. The approved decisions in section 7 supersede its earlier proposed status. The canonical Table of Contents in [wiki-game-play-existing-content-inventory.md](wiki-table-of-contents-standard.md#table-of-contents) is authoritative.

### 4.1 Game Reference recommendations

| Recommended topic | Why the current Table of Contents is insufficient | Recommendation |
|---|---|---|
| Interface and Customization | The official manual's Customising the game chapter covers options, item ignoring, inscriptions, keymaps, subwindows, visuals, colours, and user preference files. | Resolved by creating the separate top-level **User Interface** section with seven focused articles. Inscriptions is a separate Game Reference article. |
| Monster Behavior | Monster Knowledge explains what the player learns and remembers about monsters; it does not explain how creatures act. | Approved as **Game Reference — Monster Behavior**. Its actual scope and behaviors must be validated against AngbandOS. Individual creature entries remain in Monster Lore. |
| Dungeon Generation and Layout | Existing topics describe travel and individual dungeon features but not level structure and layout generation. | Approved as one **Game Reference — Dungeon Generation and Layout** article. Keep player-observable structure in Game Reference and implementation algorithms in Developer documentation. |
| Skills | The vanilla manual has a Skills subsection under character creation, but the current Table of Contents has Attributes and Character Progression rather than a dedicated Skills article. | Do not add a topic based only on the vanilla manual's heading. First determine whether AngbandOS has a distinct, reusable player-facing skill system. If so, add **Game Reference — Skills**; otherwise cover the relevant mechanics in Attributes or Character Progression. |

### 4.2 Angband Catalog recommendations

The official manual and its references identify game-specific families in the active 30-article Angband Catalog. Earlier mapping notes that call this work deferred are historical. Research the approved destinations now and finalize against native Angband upstream code and data.

| Recommended catalog topic | Why no current approved topic exists | Recommendation |
|---|---|---|
| Monster Lore | The Game Reference's Monster Knowledge article is about the knowledge mechanic, not a list of vanilla creatures or their lore. | Approved as **Angband Catalog — Monster Lore**. Include vanilla monster entries, descriptions, lore, characteristics, and distinctive abilities. |
| Spells | Casting explains the generic casting mechanic; Books lists spellbooks and prayer books. Neither lists the individual spells available in vanilla Angband. | Add **Angband Catalog — Spells** for individual spell entries and their game-specific details. Link from Books and Casting. |
| Races | Game Reference — Races explains the general role of race, but does not catalog the actual vanilla races. | Add **Angband Catalog — Races** for individual race entries and their vanilla-specific traits. |
| Character Classes | Game Reference — Character Classes explains the general role of class, but does not catalog the actual vanilla classes. | Add **Angband Catalog — Character Classes** for individual class entries, their abilities, and game-specific details. |
| Skills / skill definitions | The vanilla manual documents skills as character data, but the approved Angband Catalog does not include a separate skills reference. | Defer this until the AngbandOS implementation and vanilla data model are compared. If vanilla has a meaningful distinct skill catalog, add **Angband Catalog — Skills**; otherwise include skill details under the relevant Races, Character Classes, or Attributes entries. |

### 4.3 Subjects that should not become new articles

| Subject found in vanilla documentation | Existing destination | Reason |
|---|---|---|
| Item identification and learning item properties | Game Reference — Items | A separate Identification topic was previously dropped. Keep identification and item knowledge within Items if the current implementation supports them. |
| Item ignoring, inscriptions, and autopickup behavior | Proposed Interface and Customization; Game Reference — Items | These are configuration and item-interaction details, not a reason for separate narrow articles. |
| Keymaps and command keysets | Game Reference — Input; proposed Interface and Customization | Input covers command reception; customization covers remapping and preferences. |
| Subwindows, visuals, colours, and fonts | Proposed Interface and Customization | These are interface configuration subjects, not core gameplay mechanics. |
| Level/object feelings | Game Reference — Perception and Map Knowledge | Do not create a separate feelings article unless AngbandOS has a distinct, substantial mechanic. |
| Individual ego items, artifacts, monsters, spells, races, classes, and their numerical tables | Angband Catalog | Specific vanilla content belongs in the catalog, not framework-mechanics articles. Omit legacy stat and balance tables from player-facing framework documentation. |
| Vanilla command lists and key bindings | Game Reference — Input and Help | Document the current AngbandOS controls, not a second copy of the vanilla command reference. |

## 5. Research conclusions and next steps

1. The official vanilla manual provides useful coverage for the 59 alphabetized Game Reference topics. The major gaps identified in this review have been addressed through the new User Interface section, the approved Game Reference articles for Monster Behavior and Dungeon Generation and Layout, and eight separate Skill articles. The skill articles' implementation details remain subject to source validation.
2. The vanilla manual's character-creation material reinforces the need to distinguish generic mechanics from specific race/class/skill data.
3. The future Angband Catalog should consider explicit articles for Creatures and Monsters, Spells, Races, and Character Classes. These are distinct from the already-approved Game Reference mechanics articles.
4. Do not add a separate Identification article. Keep identification within Items, consistent with the earlier Table of Contents decision.
5. Before changing the Table of Contents, inspect the AngbandOS implementation to determine whether each proposed Game Reference subject is a distinct player-facing system. A vanilla manual heading alone is not proof that AngbandOS implements the same feature.
6. Use the official manual primarily as a subject-discovery and editorial-coverage checklist. Validate any reused information against the intended vanilla Angband version and the AngbandOS implementation; do not transfer old mechanics, key bindings, values, or content lists uncritically.

## 7. Approved Table of Contents decisions (2026-12-13)

The following decisions supersede the earlier proposed-gap status in section 4 and are reflected in the canonical Table of Contents in [wiki-game-play-existing-content-inventory.md](wiki-table-of-contents-standard.md#table-of-contents).

### User Interface — new top-level section #2

The Wiki now has six top-level areas. **User Interface** is section #2, between Getting Started and Game Reference. It contains seven separate articles:

- **Colors**
- **Customization**
- **Keymaps**
- **Macros**
- **Subwindows**
- **User Preferences**
- **Visuals**

The official vanilla manual's [Customising the game](https://angband.readthedocs.io/en/stable/customize.html) chapter directly supports separate coverage for colors, keymaps, subwindows, visuals, and user preference files. It also discusses inscriptions, which remain a separate Game Reference article by editorial decision. The manual describes keymaps as a key trigger mapped to a sequence of keypresses; it does not present a separate player-facing "Macros" chapter. Keep **Macros** as a distinct planned article per the approved TOC, but verify whether AngbandOS has a separate macro feature. If it is only another name for keymaps, explain the distinction or consolidate during implementation validation rather than publishing duplicate explanations.

### Game Reference — approved additions

The Game Reference now includes three previously approved articles plus eight dedicated skill articles:

- **Dungeon Generation and Layout** — level structure, generation, and layout.
- **Inscriptions** — item inscriptions and how they affect item selection and interaction.
- **Monster Behavior** — monster perception, decision-making, movement, attacks, abilities, and responses.

The Game Reference topics are alphabetized for reference lookup and now total 59 articles. **Getting Started** remains the guided, sequential player path.

### Angband Catalog — approved additions

The Angband Catalog now includes:

- **Monster Lore** — a catalog of vanilla monsters, their descriptions, lore, characteristics, and distinctive abilities.
- **Spells** — individual vanilla spells and their game-specific effects and properties.
- **Races** — individual vanilla races and their defining characteristics.
- **Character Classes** — individual vanilla classes and their defining characteristics and abilities.

These are content-reference articles, distinct from the Game Reference mechanics articles **Monster Behavior**, **Casting**, **Races**, and **Character Classes**. Catalog work is active and uses vanilla Angband only.

### Skills — eight dedicated Game Reference articles

The vanilla Angband v4.2.6 manual identifies eight primary skills: disarming, magical devices, saving throws, stealth, searching, fighting, shooting, and digging. These are separate from the five core attributes. The manual describes the skills as character capabilities influenced by race, class, level, attributes, and equipment; their effects range from trap handling and device use to combat, detection, and survival. This is a subject-discovery reference only; AngbandOS terminology and mechanics must be established from its own implementation. [Creating a Character — Skills](https://angband.readthedocs.io/en/stable/birth.html#skills) and the [Angband manual PDF](https://angband.readthedocs.io/_/downloads/en/stable/pdf/).

The Table of Contents now provides a separate article for each capability, using the **Skill** suffix consistently:

- **Digging Skill**
- **Disarming Skill**
- **Fighting Skill**
- **Magical Devices Skill**
- **Saving Throws Skill**
- **Searching Skill**
- **Shooting Skill**
- **Stealth Skill**

Keep each article narrowly focused on its own skill. Cross-reference related topics such as Attributes, Character Progression, Mining, Traps, Combat, Distance Attacks, Perception, and Items rather than combining the eight skills into a single overview. Do not import vanilla formulas, labels, or numerical tables without verifying AngbandOS behavior.

## 6. Version and accuracy cautions

- The official manual home identifies its documented game version as **Angband v4.2.6**. Recheck the manual version when this research is used for catalog authoring.
- The Players’ Guide is explicitly identified by the manual as written for **Angband 3.5.0** and somewhat out of date. It is useful for discovering player-advice subjects, not as a current factual authority.
- The manual contains detailed game-specific values, race/class descriptions, monster capabilities, item properties, spell effects, and victory requirements. Those details are vanilla Angband content and must not be treated as AngbandOS behavior without verification.
- The AngbandOS Wiki must continue to exclude Cthangband-specific material.
