# AngbandOS Game Play Documentation

**Status:** Initial planning document  
**Repository:** [marcjohnston/AngbandOS](https://github.com/marcjohnston/AngbandOS)  
**Working branch:** `dev`  
**Wiki:** https://angbandos.skarstech.com/wiki/  
**Related requirements:** [Wiki Content Architecture and Publishing Requirements](angbandos-wiki-content-and-publishing-architecture.md)  
**Related visual standard:** [Wiki Visual Design Standard](angbandos-wiki-design-standard.md)

## 1. Purpose

The purpose of this initiative is to create a comprehensive, accurate, player-facing explanation of AngbandOS: its gameplay systems, mechanics, rules, content, and observable behaviors.

The result should become the authoritative player reference for understanding how the game works and how to play it. It is not a collection of disconnected tips, a source-code reference, or a reproduction of configuration definitions.

Documentation must describe the game AngbandOS actually implements today. Original Angband is an important source of historical and conceptual context, but the current AngbandOS implementation is authoritative whenever behavior differs.

This document establishes the goals, boundaries, discovery approach, and working conventions for building the Game Play documentation catalog. It is the starting point for that work, not a completed inventory. No topic inventory or implementation research is implied to have been completed.

## 2. Relationship to the three Wiki documentation areas

The AngbandOS Wiki has three distinct documentation areas. They serve different purposes and should complement one another without duplicating their primary content.

### 2.1 Game Guide — Game Play documentation

**Audience:** Players.

**Purpose:** Explain what happens in the game, how its systems and mechanics work, and what players need to understand to make decisions.

The Game Play initiative described here supplies the subject inventory and editorial foundation for the player-facing **Game Guide** area of the Wiki.

### 2.2 Game Designer

**Audience:** People designing, configuring, extending, and balancing game content.

**Purpose:** Document the GameConfiguration model, including configuration classes and every property, their meanings, defaults, relationships, constraints, and usage.

Game Designer is a separate documentation effort. Its inventory is driven by GameConfiguration classes and properties. The Game Play catalog may link to relevant Game Designer material, but must not become a duplicate catalog of configuration objects.

### 2.3 Developer

**Audience:** People developing and maintaining AngbandOS.

**Purpose:** Explain source code, architecture, implementation decisions, development workflows, and technical details. This area includes manually authored Markdown articles and GhostDoc-generated API documentation.

Developer is a separate effort. The Game Play catalog may reference implementation sources during research, but should not become a code or API reference.

## 3. Goals

1. **Comprehensive coverage:** Identify and document every meaningful gameplay system and mechanic implemented by AngbandOS, including inherited Angband behavior and features added or substantially changed by AngbandOS.
2. **Implementation accuracy:** Explain current behavior based on the actual AngbandOS implementation rather than assumptions, historical descriptions, or configuration names alone.
3. **Player-oriented explanations:** Explain concepts in terms of what players experience, what affects outcomes, and how the game behaves.
4. **Historical awareness:** Identify where AngbandOS retains, modifies, replaces, or removes behavior associated with original Angband, and identify gameplay that is new to AngbandOS.
5. **Understandable organization:** Arrange topics into a navigable hierarchy of systems, mechanics, concepts, and reference material.
6. **Useful cross-references:** Connect related topics and, where appropriate, link to Game Designer and Developer documentation without duplicating those areas.
7. **Maintainability:** Keep the catalog and authored Markdown in GitHub under version control so documentation can evolve alongside the game.
8. **Traceability:** Record relevant implementation sources for researched topics so future code changes can be evaluated for documentation impact.
9. **Verifiability:** Make it possible to review coverage, research completeness, article quality, and publication status.

## 4. What the Game Play documentation covers

The catalog represents the player's conceptual view of the game. It identifies systems and mechanics because they affect gameplay or explain something a player can observe, not merely because a class, method, or configuration object exists.

Potential subject areas to investigate include, but are not limited to:

- Character creation, identity, races, and classes.
- Character attributes, skills, abilities, and progression.
- Experience, levels, advancement, and character development.
- Movement, exploration, visibility, and interaction with the dungeon.
- Dungeon structure, level generation, terrain, doors, traps, and environmental behavior.
- Combat, including melee, ranged attacks, hit calculations, damage calculations, and special attack behavior.
- Items, equipment, inventory, item generation, identification, knowledge, and item use.
- Weapons, armor, artifacts, consumables, and other item behaviors.
- Monsters, monster abilities, AI, spells, movement, attacks, and interactions.
- Player spells, effects, status conditions, resistances, and other magical systems.
- Treasure, rewards, shops, economy, and resource management.
- Death, recovery, escape, recall, and other major game-state transitions.
- Other systems or behaviors discovered in the current implementation or original Angband.

These are discovery prompts, not an approved final taxonomy or a claim that each bullet requires exactly one article. The catalog will establish the actual hierarchy after the source and gameplay inventories have been examined.

## 5. Scope boundaries and article granularity

The catalog should distinguish between a **gameplay system**, an individual **mechanic**, a **concept**, and a **content reference**.

For example:
- A system article might explain how melee combat works as a whole.
- A mechanic article might explain how melee hit chance is determined.
- A concept article might explain what a character attribute means to a player.
- A content reference might describe a particular spell, monster, item, artifact, race, or class, if individual entries are included in the agreed scope.

Do not create one article for every C# class, method, or configuration property. Those structures belong to Developer and Game Designer unless there is a distinct player-facing concept that needs explanation.

Avoid both extremes: a handful of broad articles that leave important behavior unexplained, and an enormous set of shallow articles that fragment related information without helping players.

### Scope decision to resolve during discovery

The exact treatment of individual game-content entries remains to be decided. Discovery must determine whether the Game Guide should include individual reference articles for every applicable race, class, monster, spell, item, artifact, and similar entry, or whether some subjects should be covered through system articles, grouped references, or in-game data.

Do not assume that every individual content instance automatically requires a separate article. Record candidates and make this decision deliberately as the catalog takes shape.

## 6. Sources for discovering the catalog

The catalog must be compiled from multiple complementary sources. No single source is sufficient.

### 6.1 Current AngbandOS implementation

The current source code is the authority for what AngbandOS does now. Inspect it to discover player-observable systems and behavior, including relevant execution paths, calculations, state changes, interactions, and special cases. Do not assume that a type or method name fully describes the behavior.

### 6.2 Original Angband

Original Angband provides a baseline for inherited gameplay concepts and mechanics. It helps identify subjects that may otherwise be overlooked and provides context for understanding how AngbandOS evolved.

The specific original Angband source/version used as the comparison baseline should be recorded when selected. Original behavior is not proof of current AngbandOS behavior.

### 6.3 AngbandOS Git history

The repository's commit history provides a longitudinal view of development. It can reveal features introduced over the project's lifetime, significant changes to existing systems, removed behavior, and features that may not be obvious from a current source inventory.

History should be analyzed for feature and behavior changes, not treated as a one-commit/one-article list. Multiple commits may describe one feature, and a single commit may affect several gameplay topics.

### 6.4 Reconciliation

Compare discoveries from the current implementation, original Angband, and AngbandOS history. Reconcile overlapping names and concepts, identify gaps, and determine whether a candidate is a distinct topic, a subtopic, a content entry, or an implementation detail that belongs elsewhere.

## 7. Original Angband relationship

For applicable topics, record how AngbandOS relates to original Angband. Use these classifications as research findings, not assumptions:

- **Retained:** The relevant behavior is substantially carried forward.
- **Modified:** The behavior exists in both, but AngbandOS changes how it works.
- **New in AngbandOS:** The gameplay behavior has no identified counterpart in the selected original Angband baseline.
- **Removed or replaced:** Original behavior is absent or has been superseded in AngbandOS.
- **Not applicable / undetermined:** A comparison is not relevant or has not yet been established.

An article should explain differences when they matter to a player's understanding. Historical details should not overwhelm the explanation of current gameplay.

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
- Original Angband relationship, when applicable.
- Related gameplay topics.
- Relevant AngbandOS source files, types, and methods once investigated.
- Related Game Designer or Developer documentation, where useful.
- Research questions, findings, and unresolved issues.
- Corresponding Game Guide article path or published page once created.

The initial catalog should favor readable Markdown and clear topic records. If it becomes too large to maintain effectively as one document, it may be split into linked Markdown files while retaining one obvious master index and consistent record conventions.

## 9. Discovery and documentation workflow

1. **Establish the discovery baseline.** Identify the AngbandOS source revision and original Angband baseline to be examined.
2. **Discover candidate topics.** Inventory gameplay concepts from original Angband, current AngbandOS source, and AngbandOS history.
3. **Build the proposed hierarchy.** Group candidates into systems, mechanics, concepts, and any agreed content-reference categories.
4. **Reconcile and review.** Remove duplicates, resolve boundaries, identify missing subjects, and review the proposed catalog before treating it as the working inventory.
5. **Investigate each topic.** Trace current behavior through the implementation. Record calculations, influencing factors, conditions, interactions, exceptions, and relevant configuration or UI behavior where these affect the player-facing explanation.
6. **Prepare the article.** Write from verified findings, clearly distinguishing confirmed behavior from unresolved questions.
7. **Review for accuracy and completeness.** Check the article against the current implementation and related topics.
8. **Publish and cross-link.** Publish the approved Game Guide article in the Wiki and connect it to related documentation.
9. **Maintain it.** Revisit affected topics when gameplay implementation changes.

### Initial milestone

The first milestone is **catalog discovery and review only**. It should produce a proposed, source-informed topic hierarchy with stable topic IDs, scope descriptions, and recorded uncertainties. It should not begin bulk article drafting or Wiki publishing. Review the catalog and agree on its boundaries before detailed topic investigations and article production.

The first source-intake pass has now been completed for the existing published WordPress Game Guide posts. See [Game Play — Existing WordPress Content Inventory](game-play-existing-content-inventory.md) for the 135-post inventory, preliminary subject map, duplicates, and legacy-content cautions. This is only one discovery input; current AngbandOS implementation analysis, Git-history analysis, and original Angband comparison remain outstanding.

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
| Published | Article has been published in the Game Guide. |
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
- Link to Game Designer documentation when configuration concepts are relevant, but explain the gameplay effect in the Game Guide itself.
- Use examples where they make a rule, calculation, or player decision easier to understand.
- Prefer complete explanations of related behavior over multiple thin articles that merely repeat one another.

## 12. Repository and publishing conventions

This Markdown document is maintained in the AngbandOS GitHub repository and serves as the planning entry point for the Game Play documentation effort.

The catalog and authored Markdown are version-controlled source materials. WordPress is the publishing destination for approved Game Guide content; it is not the sole authoring or planning location.

Update the catalog as topics are discovered, clarified, researched, drafted, reviewed, published, or identified as needing revision. Changes should be reviewable alongside the code and documentation changes they describe.

The published Wiki area is named **Game Guide** in the existing Wiki architecture and design requirements. **Game Play** in this document refers to the player-facing documentation subject and initiative within that area.

## 13. Open questions and discovery notes

Record decisions that must be made during catalog discovery. Resolve them explicitly rather than silently embedding assumptions in the topic hierarchy.

- [ ] Select and record the original Angband source/version used as the comparison baseline.
- [ ] Decide how individual content entries (races, classes, monsters, spells, items, artifacts, and similar content) are represented.
- [ ] Define the practical boundary between a standalone article, a section within a system article, and a grouped reference.
- [ ] Establish the final topic ID convention after the initial hierarchy is understood.
- [ ] Establish the preferred source-reference format for implementation findings.
- [ ] Review and approve the proposed catalog hierarchy before beginning bulk article research and drafting.

---

**Current state:** The purpose, goals, boundaries, discovery sources, and process are established. The existing WordPress Game Guide posts have been inventoried in a companion document. The consolidated gameplay topic catalog has not yet been compiled or validated against current AngbandOS source.
