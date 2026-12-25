# AngbandOS Master Standards Index

GitHub is the source of truth. Start here for each AngbandOS task. Open the current documents below at a recorded revision before changing anything. A conversation or historical artifact does not substitute for those files.

## Owners and required retrieval

| Task | Standards to retrieve |
| --- | --- |
| Any repository work or commit | [Source control strategy](github-and-source-control-strategy.md) plus all task-specific owners below |
| Image creation, edit, slicing or format conversion | [Asset Namespace](wiki-asset-namespace-standard.md), [Master Color](wiki-color-standard.md), and [Visual Design](wiki-design-standard.md) |
| Wiki illustration art direction and acceptance | [Illustrations](wiki-illustration-standard.md), plus the image standards above |
| Header button artwork | Image standards above plus [Button Image Generation](wiki-button-image-generation-standard.md) |
| Variant history or dataset | [Variant dataset and relationships](angband-flavors.md), [Encyclopedia editorial standard](wiki-angband-flavors.md), [Research](wiki-research-standards.md), and [TOC](wiki-table-of-contents-standard.md) |
| Variant tree rendering | Image standards above plus [Variants Tree](angbandos-wiki-variants-tree-standard.md); use the verified variant dataset |
| Wiki research and article authoring | [Research](wiki-research-standards.md), [TOC](wiki-table-of-contents-standard.md), [Publishing Architecture](wiki-content-and-publishing-architecture.md), and [Article Versioning](wiki-article-versioning.md) |
| WordPress layout, templates, nav, frames or CSS | [WordPress Rendering](wiki-wordpress-rendering-standard.md), [Visual Design](wiki-design-standard.md), [Master Color](wiki-color-standard.md), and [Asset Namespace](wiki-asset-namespace-standard.md); also use TOC or Publishing for relevant content changes |
| Wiki animated creatures, sprite playback, HTML interaction or creature behavior | [Creature Engine](wiki-creature-engine-standard.md), applicable character design (initially [Scrawny Cat](wiki-scrawny-cat-design.md)), WordPress Rendering, Visual Design, Master Color, Asset Namespace and Illustrations as linked above; source control for repository changes |
| MCP, Borg, structured player observations or command integration | [MCP Architecture](angbandos-mcp-architecture-standard.md), [Known Attribute](known-attribute-feature.md), and source control |
| Framework or GamePack changes | Source control and applicable technical specification, e.g. [Known Attribute](known-attribute-feature.md); verify code/configuration rather than assuming example defaults |

The [Gameplay Documentation Catalog](wiki-game-play-documentation-catalog.md) is a research/workflow reference. The [Existing Content Inventory](wiki-game-play-existing-content-inventory.md), [Legacy Cross-Reference](wiki-game-play-legacy-article-cross-reference.md), and [Vanilla Research](wiki-angband-catalog-vanilla-documentation-research.md) preserve background, not policy.

## Required execution and validation

1. Identify the affected product, branch/environment, files, and owning standards. Read the current owner text; record the revision. If retrieval fails, proceed only on unaffected work.
2. Compare requirements before execution. Apply the authoritative owner for each requirement. Preserve approved files/behavior outside scope. Resolve apparent conflicts from recorded approvals; raise any policy conflict they do not settle.
3. Validate the actual deliverable against each applicable owner. For assets, check format, geometry, alpha, source preservation, naming, and approved colors. For WordPress, read back changes and test the affected browser states; document missing tests. For articles, verify scope, sources, navigation and update/verification metadata. For repository/code changes, check the diff and run appropriate checks.
4. Report the result and limitations. Keep approvals and revisions traceable. No silent deviations, unsupported compliance claims, or automatic QA/prod promotion. Do not alter an approved standard without explicit authorization; update the owner rather than maintaining duplicate rules.

## Change control

Keep current requirements separate from approved history. Use one coordinated change for cross-document edits, preserve baseline and approved behavior, and verify links and protected values before commit. A file being approved does not mean any site or feature is already implemented.
