# Angband Flavors

## Purpose

Create a comprehensive, evidence-based historical family tree and reference table covering Angband, its predecessors, variants, forks, renamed projects, multiplayer derivatives and related roguelike branches.  Preserve the distinct AngbandOS historical narrative while linking it to its ancestry.

## Scope boundaries

Use the [TOC](wiki-table-of-contents-standard.md) and [Encyclopedia editorial standard](wiki-angband-flavors.md) for Wiki placement and publication. This file owns dataset research and genealogy evidence.

## Deliverables

| Filename | Purpose |
|---|---|
| `angband-flavors.md` | This research and publishing specification |
| `angband-flavors.json` | Canonical structured dataset |
| `angband-flavors-sources.md` | Source register and evidence log |
| `wiki-angband-flavors-tree.png` | Lossless transparent master |
| `wiki-angband-flavors-tree.webp` | Transparent publishing derivative |
| `angband-flavors-table.md` | Generated variant reference table |

Proposed filenames are relative to the appropriate research or Wiki asset directory; repository directory placement remains to be approved.

## Research scope

Include every identifiable variant across the source inventory, not merely popular or actively maintained projects.  Include discontinued, experimental, historical, multiplayer and renamed variants.  Record related projects such as Rogue, Hack and NetHack as historical context rather than falsely classifying them as Angband forks.  Cthangband belongs in the AngbandOS lineage, linked from Zangband.  Avoid duplicating its canonical record.

### Initial source inventory

- [AngbandPlus Variant Repository](https://nickmcconnell.github.io/AngbandPlus/)
- [RogueBasin — List of Angband variants](https://www.roguebasin.com/index.php/List_of_Angband_variants)
- [Angband Forums — Family Tree](https://angband.live/forums/forum/angband/variants/9959-family-tree)
- [Angband Ladder](https://angband.live/ladder/)
- Original project websites, archived websites, release announcements, changelogs, source archives, README files and GitHub repositories discovered during research.

These are seed sources from the preceding discussion, not an audited or exhaustive source register.  Verify accessibility and contents during research.  Use the union of all discovered variant inventories.  Ladder submissions may indicate historical participation but must not be treated as unique players or current popularity.

## Canonical dataset fields

Use stable project IDs, aliases, project classification, relationship types, parent IDs and versions, authors and maintainers, release dates and precision, maintenance dates and evidence types, official and alternative repositories, source IDs per claim, confidence, unresolved questions and verification dates. Store variation bullets as arrays. Separate original features from inherited features. Distinguish a mirror commit, a release and the last substantive maintenance. Use ISO dates at known precision, and explicitly mark unknown values. The [public listing spec](wiki-angband-flavors.md) owns displayed fields and differences.

## Historical relationships

Model the dataset as a directed graph rather than forcing all history into a strict tree.  Support direct source forks, inspiration, renames/continuations, substantial code contributions and uncertain relationships.  Record multiple parents where supported.  Distinguish project identity from release versions.  Deduplicate aliases without collapsing genuinely distinct forks.  Keep disputed edges explicitly marked until resolved.

Seed branches for investigation include Rogue, Hack, NetHack, Moria, UMoria, Angband, Zangband, PernAngband, ToME, Tales of Maj’Eyal, TomeNET, Hengband, Entroband, Chengband, PosChengband, ComPosband, FrogComposband, Oangband, FAangband, Sangband, NPPAngband, Sil, Sil-Q, Unangband, Steamband, MAngband, PWMAngband and Tangaria.  This is not the final inventory or a verified genealogy.

## Tree evidence handoff

Provide the approved graph, verified dates and sources to the [Variants Tree Standard](angbandos-wiki-variants-tree-standard.md). Keep related predecessors/context distinct from descendants, and current AngbandOS framework identity separate from historical ancestry. Do not infer lineage from the visual rendering.

## Execution path

1. Inventory every seed source and record each discovered project, alias and source URL.
2. Reconcile names and duplicates; classify predecessors, variants, related branches and continuations.  Produce a source coverage report and unresolved candidate list.
3. Research each project using primary evidence wherever available.  Populate all table fields and claim-level citations.  Record conflicts and missing evidence rather than guessing.
4. Verify every parent relationship and fork version.  Expand source discovery until all identified candidates are accounted for.
5. Research the AngbandOS lineage separately using the original Cthangband foundation, Git history, commits and architectural refactors.  Separate implemented milestones from planned capabilities and the long-term vision.
6. Review the canonical dataset, unresolved questions, exclusions and relationship graph with the user before publication.
7. Generate the variants table and deterministic transparent tree from the approved dataset.  In the canonical directory and sidebar, list AngbandOS first in bold, followed by all other variants alphabetically. Keep raw release-date precision independent from directory order and preserve the genealogy tree's historical chronology.
8. Validate that all in-scope projects appear in both outputs, that each relationship has evidence, and that all required fields are populated or explicitly marked unknown.  Check links and image rendering.
9. Publish to Wiki QA only after approval.  Preserve existing navigation and asset conventions.  Production promotion remains manual.
10. Maintain the canonical dataset as new evidence arrives; regenerate both outputs together and record changes.

## Acceptance criteria

- Every discovered candidate is included or has a documented exclusion or unresolved status.
- No unsupported genealogy, invented metadata or silently omitted variants.
- All required public table columns are present; variations are bulleted per project.
- Source register identifies URLs, topics, access dates and supporting claims.
- Tree and table reconcile against the canonical dataset, with a clear distinction between ancestry and inspiration.
- Artwork deliverables are independently checked under the Variants Tree Standard.
- AngbandOS history and aspirations are distinguished from vanilla Angband history.
- User approves unresolved historical decisions and final visual design before publishing.

## Status

Planning specification and seed inventory. The [initial cross-reference](../wiki/research/reports/history-variants-cross-reference.md) maps existing research and first-party sources to History and Variants, but the complete canonical dataset and tree are still pending. No WordPress changes.
