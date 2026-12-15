# AngbandOS Game Play Documentation

**Status:** Initial planning document  
**Repository:** [marcjohnston/AngbandOS](https://github.com/marcjohnston/AngbandOS)  
**Working branch:** `dev`  
**Wiki:** https://angbandos.skarstech.com/wiki/  
**Related requirements:** [Wiki Content Architecture and Publishing Requirements](wiki-content-and-publishing-architecture.md)  
**Related visual standard:** [Wiki Visual Design Standard](wiki-design-standard.md)

## 1. Purpose

The purpose of this initiative is to document the gameplay framework implemented by `AngbandOS.Core` at the level of player-observable systems, rules, and mechanics. The documentation must explain how the framework works without depending on any particular game's races, classes, monsters, spells, items, numerical balance tables, lore, or other setting/content definitions.

Game Play documentation is therefore divided into two distinct stages and subject areas:

1. **Framework mechanics (current scope):** explain the reusable gameplay systems and mechanics that `AngbandOS.Core` implements. This is the only Game Play content to be inventoried and documented now.
2. **Game-specific content (future scope):** document the content of a particular game built on the framework. This work is explicitly deferred until the AngbandOS framework refactor is complete, expected in approximately another year. At that point, the target will be **vanilla Angband content only**. Cthangband-specific content is excluded; AngbandOS's historical origin as a Cthangband refactor does not make Cthangband the documentation target.

The immediate goal is a player-oriented explanation of the mechanics of everything in the framework, not a catalog of the content currently configured in the game. This document establishes the goals, boundaries, discovery approach, and working conventions for that framework-only effort.

## 2. Relationship to the six top-level Wiki documentation areas

The AngbandOS Wiki has six top-level **Wiki sections**. Use *Wiki section* for these major areas and *article* for the individual entries within them. They serve different purposes and should complement one another without duplicating their primary content.

### 2.1 Getting Started with Angband

**Audience:** New and returning players.

**Purpose:** Provide a guided, practical progression through starting the game, preparing for an adventure, exploring and progressing, surviving through good decisions, and ultimately winning. These articles focus on what players should do and how to apply the mechanics, while Game Reference remains the reference for how individual systems work.

The Getting Started with Angband section is the first player-facing category in the Table of Contents. It teaches only vanilla Angband and assumes no prior RPG or Angband knowledge. Instructions, examples and victory milestones should be concrete and verified against native Angband. It contains five articles: **Quick Start**, **Preparing for Your Adventure**, **Exploration and Progression**, **Survival and Strategy**, and **Winning the Game**.

### 2.2 User Interface

**Audience:** Players.

**Purpose:** Provide focused reference articles for understanding and customizing the game's interface and input experience. The section includes **Colors**, **Customization**, **Keymaps**, **Macros**, **Subwindows**, **User Preferences**, and **Visuals**. Each is a separate article; document only facilities actually supported by AngbandOS. The Macro article must distinguish any genuine macro facility from keymaps rather than duplicating the same feature under two names.

### 3. Game Reference — Game Play documentation

**Audience:** Players.

**Purpose:** Explain what happens in the game, how its systems and mechanics work, and what players need to understand to make decisions.

The Game Play initiative described here supplies the subject inventory and editorial foundation for the player-facing **Game Reference** area of the Wiki.

The Game Reference's current Table of Contents contains **59 alphabetized articles**. Eight are dedicated skill references, each named with the **Skill** suffix: Digging Skill, Disarming Skill, Fighting Skill, Magical Devices Skill, Saving Throws Skill, Searching Skill, Shooting Skill, and Stealth Skill. These article boundaries are provisional descriptions of player-facing capabilities; confirm the corresponding mechanics and terminology against AngbandOS before drafting.

### 4. Angband Catalog

**Audience:** Players seeking reference information about the specific game, including its content, setting, and objectives.

**Purpose:** Document the game-specific content configured for the game. The Angband Catalog is distinct from the framework-mechanics Game Reference: it describes what exists in the game rather than how reusable framework systems work.

The Angband Catalog is deferred until the AngbandOS framework refactor is complete. Its content baseline will be **vanilla Angband only**. Cthangband-specific content is excluded. The Game Reference will explain the general god system. The separate Getting Started with Angband section will guide players through the game and explain the player's objectives and route to victory. The Angband Catalog will provide the specific content listings, including ammunition; amulets; armor; books; bows and launchers; character classes; chests; digging tools; fixed artifacts; flasks and fuel; food and mushrooms; gods; gold and treasure; items; light sources; miscellaneous objects; monster lore; potions; races; rare enhancements; rings; rods; scrolls; spells; staffs; wands; and weapons.

### 5. Game Designer

**Audience:** People designing, configuring, extending, and balancing game content.

**Purpose:** Document the GameConfiguration model, including configuration classes and every property, their meanings, defaults, relationships, constraints, and usage.

Game Designer is a separate documentation effort. Its inventory is driven by GameConfiguration classes and properties. The Game Reference catalog may link to relevant Game Designer material, but must not become a duplicate catalog of configuration objects.

The initial source inventory has been extracted from `AngbandOS.Core.Interface.Configuration` on the `dev` branch. It contains **93 concrete configuration classes**. The abstract `CompositeSingletonGameConfiguration` and `NonCompositeSingletonGameConfiguration` base classes are excluded because they are not standalone configuration articles; the supporting `IGetKeyGameConfiguration` interface is also excluded. The complete class-by-class article inventory uses readable English titles that name the family or type of configuration objects documented, rather than mechanically reproducing singular C# class names. Titles use natural, plural wording where appropriate, preserve meaningful technical terms, and avoid awkward mechanical plurals. Original source class names remain unchanged in the inventory for traceability, and entries are alphabetized by displayed article title. The five `WeightedRandom` configuration families use the approved article-title term **Weighted Choices**, describing the collections of alternatives and their relative weights that designers configure. This wording follows the Game Designer naming convention; the underlying C# class names remain unchanged in the inventory for source traceability. The inventory is maintained in [the Table of Contents and existing content inventory](wiki-game-play-existing-content-inventory.md#5-game-designer). Each class entry is intended to document its role and all applicable properties, defaults, relationships, constraints, and usage. This inventory is a source-derived baseline and should be refreshed when the project changes.

### 6. AngbandOS Developer

**Audience:** People developing and maintaining AngbandOS.

**Purpose:** Explain source code, architecture, implementation decisions, development workflows, and technical details. This area includes manually authored Markdown articles and GhostDoc-generated API documentation.

AngbandOS Developer is a separate effort. The Game Reference catalog may reference implementation sources during research, but should not become a code or API reference.

## 3. Goals

1. **Comprehensive coverage:** Identify and document every meaningful gameplay system and mechanic implemented by AngbandOS, including inherited Angband behavior and features added or substantially changed by AngbandOS.
2. **Implementation accuracy:** Explain current behavior based on the actual AngbandOS implementation rather than assumptions, historical descriptions, or configuration names alone.
3. **Player-oriented explanations:** Explain concepts in terms of what players experience, what affects outcomes, and how the game behaves.
4. **Framework/content separation:** Keep reusable mechanics separate from game-specific definitions, balance, and lore. The latter is deferred to a separate future phase.
5. **Understandable organization:** Arrange topics into a navigable hierarchy of systems, mechanics, concepts, and reference material.
6. **Useful cross-references:** Connect related topics and, where appropriate, link to Game Designer and Developer documentation without duplicating those areas.
7. **Maintainability:** Keep the catalog and authored Markdown in GitHub under version control so documentation can evolve alongside the game.
8. **Traceability:** Record relevant implementation sources for researched topics so future code changes can be evaluated for documentation impact.
9. **Verifiability:** Make it possible to review coverage, research completeness, article quality, and publication status.

## 4. What the Game Play documentation covers

The catalog represents the player's conceptual view of the game. It identifies systems and mechanics because they affect gameplay or explain something a player can observe, not merely because a class, method, or configuration object exists.

Potential subject areas to investigate include, but are not limited to:

- Generic actor/character initialization and creation mechanics, without documenting selectable game identities.
- Generic attribute, skill, ability, and derived-value mechanics, without game-specific stat definitions or tables.
- Experience, levels, advancement, and progression mechanics, where implemented as reusable framework behavior.
- Movement, exploration, visibility, and interaction with the dungeon.
- Dungeon structure, level generation, terrain, doors, traps, and environmental behavior.
- Combat, including melee, ranged attacks, hit calculations, damage calculations, and special attack behavior.
- Items, equipment, inventory, item generation, identification, knowledge, and item use.
- Generic item, equipment, and weapon behaviors. Specific listings of items, rods, staffs, weapons, fixed artifacts, and armor belong in the deferred Angband Catalog.
- Monsters, monster abilities, AI, spells, movement, attacks, and interactions.
- Player spells, effects, status conditions, resistances, and other magical systems.
- Treasure, rewards, shops, economy, and resource management.
- Death, recovery, escape, recall, and other major game-state transitions.
- Other reusable systems or behaviors discovered in the current framework implementation.

These are discovery prompts, not an approved final taxonomy or a claim that each bullet requires exactly one article. Under the current scope, include a subject only when it describes reusable framework behavior. A mechanic must not be included merely because the current game happens to configure or expose a particular content type.

## 5. Scope boundaries and article granularity

The framework catalog should distinguish between a **gameplay system**, an individual **mechanic**, and a **player-facing concept**. It should not contain game-content reference entries.

For example:
- A system article might explain how melee combat works as a whole.
- A mechanic article might explain how melee hit chance is determined.
- A concept article might explain what a generic attribute or status means to a player, provided it is part of the reusable framework.

Specific content entries are not an article type in the current framework catalog. They belong to the deferred **Angband Catalog**. The Game Reference can still explain general systems such as how gods fit into play. Practical player guidance and the route to victory belong in the separate Getting Started with Angband section; individual god entries and item-class listings remain Angband Catalog material.

Do not create one article for every C# class, method, or configuration property. Those structures belong to Developer and Game Designer unless there is a distinct player-facing concept that needs explanation.

Avoid both extremes: a handful of broad articles that leave important behavior unexplained, and an enormous set of shallow articles that fragment related information without helping players.

The following subjects are to be treated as separate article candidates, not collapsed into broader catch-all articles: **Economy**, **Death**, **Save and Restore**, **Armor**, **Perception**, and **Map Knowledge**. Related mechanics may be cross-referenced, but each article should explain its own player-facing system and boundaries. In particular, perception is distinct from visibility/line of sight, map knowledge is distinct from perception, armor is distinct from general damage/mitigation calculations, economy is distinct from shop/transaction procedures, and death is distinct from saving/restoring or other game-state transitions. These are article-organization decisions; implementation research must still establish what behavior actually exists in AngbandOS.Core.

### Explicit exclusions from the current scope

Do not create or retain framework-catalog topics that document specific game content or its balance/data. This includes, but is not limited to:

- Character races, classes, backgrounds, professions, or other selectable identities.
- Specific character/stat/ability bonus tables, starting values, progression tables, and balance formulas tied to game content.
- Individual monsters, monster groups, monster lore, and monster-specific abilities.
- Individual spells, prayers, magical realms, and spell lists.
- Specific items, weapons, armor, artifacts, ego-item families, potions, devices, and their data tables.
- Individual gods and their specific lore, factions, named opponents, quests, and detailed game-content listings. These belong in the deferred **Angband Catalog**. The Game Reference may explain the general god system and the player's objectives without cataloging specific gods or other game content.
- Game-specific dungeon populations, fixed content lists, and numerical content/balance tables.

The framework may still need articles explaining the generic mechanics that make these things work. For example, document how attributes influence actions only if that is a reusable framework rule; do not document the Angband stat table or the specific stats/races/classes that use it. Document the generic monster-turn/AI/combat mechanisms, not individual monsters. Document the spellcasting system, not Angband's spell list or realms.

The deferred **Angband Catalog** phase will be planned separately after the framework is complete. Its source baseline will be vanilla Angband. Cthangband-specific material is not a target and must not be used to define the Angband Catalog.

## 6. Sources for discovering the catalog

The catalog must be compiled from multiple complementary sources. No single source is sufficient.

### 6.1 Current AngbandOS implementation

The current source code is the authority for what AngbandOS does now. Inspect it to discover player-observable systems and behavior, including relevant execution paths, calculations, state changes, interactions, and special cases. Do not assume that a type or method name fully describes the behavior.

### 6.2 Original Angband

Original Angband is **not a current discovery or content source** for this framework-only phase. The future **Angband Catalog** phase will use vanilla Angband as its content target, after the framework refactor is complete.

Do not use Cthangband as the target content baseline. AngbandOS's refactoring history from Cthangband is historical context only; it does not establish Cthangband content as in-scope.

### 6.3 AngbandOS Git history

The repository's commit history provides a longitudinal view of development. It can reveal features introduced over the project's lifetime, significant changes to existing systems, removed behavior, and features that may not be obvious from a current source inventory.

History should be analyzed for feature and behavior changes, not treated as a one-commit/one-article list. Multiple commits may describe one feature, and a single commit may affect several gameplay topics.

### 6.4 Reconciliation

Compare discoveries from the current framework implementation and AngbandOS history. Reconcile overlapping names and concepts, identify gaps, and determine whether a candidate is a distinct mechanic, a subtopic, or an implementation detail that belongs elsewhere. Do not use original Angband or Cthangband content inventories as inputs to this phase.

## 7. Framework/content separation

Every candidate topic must be classified before it enters the active catalog:

- **Framework mechanic:** reusable behavior implemented by `AngbandOS.Core`; eligible for the current catalog.
- **Game-specific content:** data, definitions, balance, lore, or named instances belonging to a particular game; excluded from the current framework catalog and deferred to the **Angband Catalog**.
- **Framework implementation detail:** internal code/API behavior that has no player-facing mechanical meaning; belongs in Developer documentation.
- **Designer configuration reference:** configuration classes/properties and their authoring semantics; belongs in Game Designer documentation.

A framework mechanic does not become game-specific merely because the current AngbandOS game uses it. Conversely, a content definition does not become a framework mechanic merely because it is represented by a Core configuration class.

During the current phase, do not add original-Angband-versus-AngbandOS content comparison fields to framework topic records. That comparison belongs to the future vanilla Angband content phase. Historical code lineage may be noted only when it helps explain a framework design decision.

## 8. Catalog organization and topic records

The catalog will be organized hierarchically by player-understandable gameplay systems and subjects. The initial hierarchy is provisional and should be refined as discovery progresses.

Every confirmed topic should receive a stable identifier. An identifier should not change merely because the topic title or its location in the hierarchy changes.

A topic record should ultimately capture:
- Stable topic ID and title.
- Parent system or topic.
- Topic/article type.
- Concise description and scope.
- Discovery and documentation status.
- Priority, when useful.
- Related gameplay topics.
- Relevant AngbandOS source files, types, and methods once investigated.
- Related Game Designer or Developer documentation, where useful.
- Research questions, findings, and unresolved issues.
- Corresponding Game Reference article path or published page once created.

The initial catalog should favor readable Markdown and clear topic records. If it becomes too large to maintain effectively as one document, it may be split into linked Markdown files while retaining one obvious master index and consistent record conventions.

## 9. Discovery and documentation workflow

1. **Establish the framework baseline.** Identify the AngbandOS source revision and confirm the boundaries of `AngbandOS.Core` for this phase.
2. **Discover candidate mechanics.** Inventory reusable player-observable mechanics from the current AngbandOS framework source and relevant AngbandOS history. Do not use Cthangband or vanilla Angband content inventories to seed the current framework catalog. Game-specific subjects are recorded separately for the future Angband Catalog.
3. **Build the proposed hierarchy.** Group candidates into systems, mechanics, concepts, and any agreed content-reference categories.
4. **Reconcile and review.** Remove duplicates, resolve boundaries, identify missing subjects, and review the proposed catalog before treating it as the working inventory.
5. **Investigate each topic.** Trace current behavior through the implementation. Record calculations, influencing factors, conditions, interactions, exceptions, and relevant configuration or UI behavior where these affect the player-facing explanation.
6. **Prepare the article.** Write from verified findings, clearly distinguishing confirmed behavior from unresolved questions.
7. **Review for accuracy and completeness.** Check the article against the current implementation and related topics.
8. **Publish and cross-link.** Publish the approved Game Reference article in the Wiki and connect it to related documentation.
9. **Maintain it.** Revisit affected topics when gameplay implementation changes.

### Initial milestone

The first milestone is **Game Reference catalog discovery and review only**. It should produce a proposed, source-informed hierarchy of reusable mechanics with stable topic IDs, scope descriptions, and recorded uncertainties. It should not begin bulk article drafting or Wiki publishing until the hierarchy is reviewed.

The existing WordPress Game Reference intake is retained as a historical source inventory only. See [Game Play — Existing WordPress Content Inventory](wiki-game-play-existing-content-inventory.md). Its legacy content-reference subjects, stat tables, races, classes, monsters, spells, items, gods, victory conditions, and lore are not active candidates for the current framework catalog. Extract only generic mechanic subjects from that inventory, and validate each against the current framework implementation. Record game-specific subjects as candidates for the future Angband Catalog, but do not begin that content work until the framework refactor is complete.

## 10. Status conventions

Use status to communicate the stage of work. Status is separate from priority and confidence.

| Status | Meaning |
|---|---|
| Proposed | Candidate topic identified but not yet validated as distinct. |
| Discovered | Topic confirmed and included in the catalog. |
| Investigating | Current behavior and relevant sources are being researched. |
| Ready | Research is sufficiently complete to support article drafting. |
| Drafting | Player-facing article is being written. |
| Review | Article is undergoing technical and editorial review. |
| Published | Article has been published in the Game Reference. |
| Needs Update | A change or review has identified that the article may no longer match current behavior. |

Where useful, record priority and confidence separately. An unverified candidate must not be presented as a confirmed gameplay feature.

## 11. Research and editorial standards

- Current AngbandOS behavior must be supported by inspection of the current implementation.
- Do not infer behavior solely from class names, method names, comments, configuration names, or historical commit messages.
- Trace important behavior far enough to understand the factors, conditions, calculations, and interactions that affect the player's experience.
- Record relevant source references during investigation so findings can be revisited.
- Distinguish confirmed behavior, historical context, interpretation, and unresolved questions.
- Do not invent mechanics to fill gaps in an explanation. Record uncertainty and investigate it.
- Explain terminology consistently and link to the article that defines a concept rather than repeatedly introducing conflicting definitions.
- Keep the writing player-oriented. Include implementation details only when they help explain gameplay; otherwise link to Developer documentation.
- Link to Game Designer documentation when configuration concepts are relevant, but explain the gameplay effect in the Game Reference itself.
- Use examples where they make a rule, calculation, or player decision easier to understand.
- Prefer complete explanations of related behavior over multiple thin articles that merely repeat one another.

## 12. Repository and publishing conventions

This Markdown document is maintained in the AngbandOS GitHub repository and serves as the planning entry point for the Game Play documentation effort.

The catalog and authored Markdown are version-controlled source materials. WordPress is the publishing destination for approved Game Reference content; it is not the sole authoring or planning location.

Update the catalog as topics are discovered, clarified, researched, drafted, reviewed, published, or identified as needing revision. Changes should be reviewable alongside the code and documentation changes they describe.

The published Wiki areas include **Getting Started with Angband**, **User Interface**, **Game Reference**, **Game Designer**, **AngbandOS Developer**, and the future **Angband Catalog**. **User Interface** is a separate seven-article reference area. Within player documentation, **Game Reference** is the reference for framework mechanics, while **Getting Started with Angband** is a separate five-article player-guidance category. A separate Game Reference article explains the general god system. **Angband Catalog** is the separate destination for deferred vanilla Angband content listings, including gods and the full range of item classes.

## 13. Open questions and discovery notes

Record decisions that must be made during catalog discovery. Resolve them explicitly rather than silently embedding assumptions in the topic hierarchy.

- [ ] Define the exact framework boundary and source revision for the current `AngbandOS.Core` mechanics inventory.
- [ ] Define how to flag and exclude game-specific content encountered during framework discovery.
- [ ] Define the practical boundary between a standalone article, a section within a system article, and a grouped reference.
- [ ] Establish the final topic ID convention after the initial hierarchy is understood.
- [ ] Establish the preferred source-reference format for implementation findings.
- [ ] Review and approve the proposed catalog hierarchy before beginning bulk article research and drafting.

---

**Current state:** The current phase is limited to reusable framework mechanics implemented by `AngbandOS.Core`, documented within Game Reference. The five-article **Getting Started with Angband** category is a separate player-guidance collection. Game-specific content is deferred to the separate **Angband Catalog** until the framework refactor is complete; the future content target is vanilla Angband only, not Cthangband. The existing WordPress Game Reference posts have been inventoried as historical input, but the framework mechanics catalog has not yet been compiled or validated against current source.
