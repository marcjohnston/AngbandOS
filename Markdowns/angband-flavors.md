# Angband Flavors

## Purpose

Create a comprehensive, evidence-based historical family tree and reference table covering Angband, its predecessors, variants, forks, renamed projects, multiplayer derivatives and related roguelike branches.  Preserve the distinct AngbandOS historical narrative while linking it to its ancestry.

## Wiki placement

The [current Encyclopedia standard](wiki-angband-flavors.md) supersedes the original placement plan. History is a separate unified section covering Angband and AngbandOS, with no child titles set yet. The Encyclopedia has one main article with the introduction, listing and tree, plus one child article per verified variant, oldest first by original public release.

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

## Canonical dataset and variants table

Every project receives a stable identifier.  Generate the public table with these columns:

| Column | Requirement |
|---|---|
| Variant | Canonical display name; link to tree node where practical |
| Description | Concise explanation of the project and its identity |
| Author | Original creator(s); distinguish subsequent maintainers |
| First release date | Earliest verified public release, with available precision |
| Last maintained | Most recent verified substantive maintenance date, with evidence and activity type |
| Website URL | Official site, or labeled archived site when unavailable |
| GitHub repository | Verified repository URL; identify unofficial mirrors explicitly |
| Variations | Bulleted list of distinctive mechanics, content, design or technical differences from the parent |

Add structured research-only fields: aliases, project classification, parent IDs, parent versions, relationship types, maintainers, latest release date, maintenance status, alternative source repository URLs, source IDs per claim, date precision, confidence, unresolved questions and research verification date.  Store variation bullets as arrays.  Distinguish original features from inherited features where evidence permits.  Unknown values must remain unknown; do not invent dates, authors or URLs.  A missing GitHub repository does not imply missing source code.  Last maintained is not necessarily the latest release or the latest mirror commit; record the distinction.  Use ISO dates at known precision (YYYY, YYYY-MM or YYYY-MM-DD).

## Historical relationships

Model the dataset as a directed graph rather than forcing all history into a strict tree.  Support direct source forks, inspiration, renames/continuations, substantial code contributions and uncertain relationships.  Record multiple parents where supported.  Distinguish project identity from release versions.  Deduplicate aliases without collapsing genuinely distinct forks.  Keep disputed edges explicitly marked until resolved.

Seed branches for investigation include Rogue, Hack, NetHack, Moria, UMoria, Angband, Zangband, PernAngband, ToME, Tales of Maj’Eyal, TomeNET, Hengband, Entroband, Chengband, PosChengband, ComPosband, FrogComposband, Oangband, FAangband, Sangband, NPPAngband, Sil, Sil-Q, Unangband, Steamband, MAngband, PWMAngband and Tangaria.  This is not the final inventory or a verified genealogy.

## Transparent tree image

- Include every verified project in the canonical scope, including minor and discontinued variants.
- Use a deterministic graph layout and lossless PNG master; no SVG deliverable.  Produce WebP only from the approved PNG master.
- Preserve a true alpha-transparent canvas, including space between nodes.  Do not bake in parchment, texture or a page background.
- Use readable typography and the approved Wiki palette after verifying the current standards.  Use restrained historical styling consistent with the Wiki.
- Show names, optionally first release years, and a legend.  Distinguish direct forks, inspiration, continuation and uncertain or cross-branch relationships by line styles as well as labels where necessary.
- Show NetHack as a related branch, not an Angband descendant.  Keep Cthangband and AngbandOS in a visually distinct linked lineage; future vision is not a released fork.
- Prefer chronological ordering where practical.  Avoid crossing connectors, overlapping labels and clipped nodes.  Allow the canvas to grow with the inventory; do not shrink text to force a fixed size.
- Publish a full-resolution image with zoom or scroll access and an accessible text/table equivalent.  Optional branch detail images may supplement but never replace the comprehensive master.
- Verify alpha, dimensions, legibility, complete node coverage and relationship accuracy before publishing.  Exact dimensions, typography and layout require approval after inventory completion.

## Execution path

1. Inventory every seed source and record each discovered project, alias and source URL.
2. Reconcile names and duplicates; classify predecessors, variants, related branches and continuations.  Produce a source coverage report and unresolved candidate list.
3. Research each project using primary evidence wherever available.  Populate all table fields and claim-level citations.  Record conflicts and missing evidence rather than guessing.
4. Verify every parent relationship and fork version.  Expand source discovery until all identified candidates are accounted for.
5. Research the AngbandOS lineage separately using the original Cthangband foundation, Git history, commits and architectural refactors.  Separate implemented milestones from planned capabilities and the long-term vision.
6. Review the canonical dataset, unresolved questions, exclusions and relationship graph with the user before publication.
7. Generate the variants table and deterministic transparent tree from the approved dataset.  Order the canonical listing and child articles by original public release date, oldest first. Unknown dates follow dated entries.
8. Validate that all in-scope projects appear in both outputs, that each relationship has evidence, and that all required fields are populated or explicitly marked unknown.  Check links and image rendering.
9. Publish to Wiki QA only after approval.  Preserve existing navigation and asset conventions.  Production promotion remains manual.
10. Maintain the canonical dataset as new evidence arrives; regenerate both outputs together and record changes.

## Acceptance criteria

- Every discovered candidate is included or has a documented exclusion or unresolved status.
- No unsupported genealogy, invented metadata or silently omitted variants.
- All required public table columns are present; variations are bulleted per project.
- Source register identifies URLs, topics, access dates and supporting claims.
- Tree and table reconcile against the canonical dataset, with a clear distinction between ancestry and inspiration.
- PNG master and WebP derivative preserve transparency and readability.
- AngbandOS history and aspirations are distinguished from vanilla Angband history.
- User approves unresolved historical decisions and final visual design before publishing.

## Status

Planning specification and seed inventory. The [initial cross-reference](../wiki/research/reports/history-variants-cross-reference.md) maps existing research and first-party sources to History and Variants, but the complete canonical dataset and tree are still pending. No WordPress changes.
