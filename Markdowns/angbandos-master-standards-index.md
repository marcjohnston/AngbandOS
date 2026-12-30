# AngbandOS Master Standards Index

GitHub is the source of truth. Start here for each AngbandOS task. Read the applicable current owners below before changing anything. A conversation or historical artifact is not a substitute.

## Retrieval efficiency — v2

- Pin the current remote `dev` commit at execution or batch start. Retrieve each applicable owner once; deduplicate overlapping routes. Reuse within that execution or batch while its revision remains current.
- Project copies are caches only. Verify exact file bytes against the Git blob identity at the pinned commit using repository metadata; on mismatch or missing verification, retrieve the authoritative file. Never rely on a filename, timestamp or remembered approval. Record the commit and applicable blob identities.
- Refresh affected standards when `dev` changes their contents or task scope expands. Do not retrieve unrelated owners or historical evidence unless needed to resolve a decision. Existing full-owner routes remain mandatory until explicitly migrated.
- Token budgets are optimization targets, never permission to omit requirements. Report revision, validation outcome and exceptions concisely; do not restate unchanged rules.
- Keep one authoritative owner per requirement. Separate active requirements from history and preserve prior approvals.

## Owners and required retrieval

| Task | Standards to retrieve |
| --- | --- |
| Any repository work or commit | [Source control strategy](github-and-source-control-strategy.md) plus all task-specific owners below |
| Image creation, edit, slicing or format conversion | [Asset Namespace](wiki-asset-namespace-standard.md), [Master Color](wiki-color-standard.md), and [Visual Design](wiki-design-standard.md) |
| Wiki illustration art direction and acceptance | [Illustrations](wiki-illustration-standard.md), plus the image standards above |
| Header button artwork | Image standards above plus [Button Image Generation](wiki-button-image-generation-standard.md) |
| Variant history or dataset | [Variant dataset and relationships](angband-flavors.md), [Encyclopedia editorial standard](wiki-angband-flavors.md), [Research](wiki-research-standards.md), and [TOC](wiki-table-of-contents-standard.md) |
| Variant tree rendering | Image standards above plus [Variants Tree](angbandos-wiki-variants-tree-standard.md); use the verified variant dataset |
| Routine Wiki article or TOC final approval (all sections) | [Wiki Approval](wiki-approval-standard.md) only for the approval operation, plus Source Control for repository writes; expand scope only for exceptions as specified there. |
| Routine Game Reference editorial QA and article authoring | [Game Reference](wiki-game-reference-standard.md) only; follow its scope-expansion rules. This explicit migration supersedes the full-owner article route below for routine work. |
| Other Wiki research and article authoring | [Research](wiki-research-standards.md), [TOC](wiki-table-of-contents-standard.md), [Publishing Architecture](wiki-content-and-publishing-architecture.md), and [Article Versioning](wiki-article-versioning.md) |
| WordPress layout, templates, nav, frames or CSS | [WordPress Rendering](wiki-wordpress-rendering-standard.md), [Visual Design](wiki-design-standard.md), [Master Color](wiki-color-standard.md), and [Asset Namespace](wiki-asset-namespace-standard.md); also use TOC or Publishing for relevant content changes |
| Wiki animated creatures, sprite playback, HTML interaction or creature behavior | [Creature Engine](wiki-creature-engine-standard.md), applicable character design (initially [Scrawny Cat](wiki-scrawny-cat-design.md)), WordPress Rendering, Visual Design, Master Color, Asset Namespace and Illustrations as linked above; source control for repository changes |
| MCP, Borg, structured player observations or command integration | [MCP Architecture](angbandos-mcp-architecture-standard.md), [Known Attribute](known-attribute-feature.md), and source control |
| Framework or GamePack changes | Source control and applicable technical specification, e.g. [Known Attribute](known-attribute-feature.md); verify code/configuration rather than assuming example defaults |

The [Gameplay Documentation Catalog](wiki-game-play-documentation-catalog.md) is a research/workflow reference. The [Existing Content Inventory](wiki-game-play-existing-content-inventory.md), [Legacy Cross-Reference](wiki-game-play-legacy-article-cross-reference.md), and [Vanilla Research](wiki-angband-catalog-vanilla-documentation-research.md) preserve background, not policy.

Shared technical contracts remain with their existing owners. When changing a shared contract, reconcile the compact Game Reference route if affected in the same coordinated change; do not add repetitive retrieval steps to routine editorial work.

## Wiki auto proof and reproof — execution efficiency

- Reuse revision-verified standards, section navigation, stable WordPress identities and shared prerequisites across articles and executions where accessible. Retrieve only required article fields, relevant source excerpts and changed evidence; use compact tool responses where supported. Never omit required evidence to meet a token target.
- For source-backed articles, share source-change inventories and analyzed evidence keyed by base and target commit across the batch and later executions where accessible. Apply each article's own dependency, ancestry and verification requirements under the Article Versioning owner; reuse overlapping ranges without assuming unrelated changes are harmless. Do not advance checkpoints on incomplete verification.
- Read each article and its required metadata once for initial assessment; reuse that snapshot until a write or evidence of external change. Compare intended changes to current values and write only changed fields where supported. Skip unchanged writes and ledger churn; preserve approvals, perform required readback after writes, and retain all required verification and rendering checks.
- Prefer reusable deterministic validators for mechanical requirements (HTML structure, duplicate footers, links, navigation, metadata, caption presence and rendered formatting). Return compact pass/fail results and actionable exceptions; inspect underlying evidence for failures or uncertain results. Use editorial judgment for accuracy, prose, context and visual requirements. Until a validator is implemented and verified, perform the existing required checks; do not claim automated validation or substitute structural checks for required rendering inspection.
- Benchmark representative routine proofs using available measurable proxies (tool calls, retrieved text volume, writes and elapsed time); report actual token usage only if exposed. Compare equivalent validation scope and separate illustration creation and substantial research from routine proofs. Keep reports concise and do not claim estimated savings as measured results.

## Wiki auto proof and reproof — illustration completeness

- For every Wiki article auto proof or reproof, check required featured illustration and caption completeness. Apply the [Illustration Standard](wiki-illustration-standard.md#featured-illustration-captions) and applicable visual-design requirements; this check applies across Wiki sections, including the compact Game Reference route.
- If a required illustration is missing, expand scope to the applicable illustration and image standards, create and validate the artwork, generate its caption together with the new illustration, and install both in WordPress using the native media Caption field. Use Instant for this workflow; no Medium escalation or separate browser-based image inspection is needed for caption generation. Preserve approved artwork; do not regenerate it merely to add a caption.
- If an existing illustration has no caption, visually inspect the actual image in the browser before writing and installing its caption. WordPress media metadata or a URL alone is not visual evidence. If an existing illustration already has a caption, review the caption text for editorial compliance without requiring separate visual inspection. Do not invent visual details. Verify actual desktop and mobile rendering of the illustration and caption as required by the applicable standards; this does not independently authorize Medium escalation. If a required capability is unavailable, report the blocker, continue unaffected work, and do not mark the article fully proofed.
- Prefer Instant for auto proof and reproof. Marc has explicitly authorized Medium without further approval only when browser access is needed to visually inspect an existing illustration that has no caption. Do not escalate for new illustration caption generation or for existing illustrations with captions. Return to Instant for remaining work where possible. All other escalation requirements remain unchanged.
- Preserve publication status and unrelated approved content. Retrieve additional owners only as needed for the expanded work.

## Required execution and validation

1. Identify the affected product, branch/environment, files, and owning standards. Read the current owner text (or verified exact cache); record the revision. If retrieval fails, proceed only on unaffected work.
2. Compare requirements before execution. Apply the authoritative owner for each requirement. Preserve approved files/behavior outside scope. Resolve apparent conflicts from recorded approvals; raise any policy conflict they do not settle.
3. Validate the actual deliverable against each applicable owner. For assets, check format, geometry, alpha, source preservation, naming, and approved colors. For WordPress, read back changes and test the affected browser states; document missing tests. For articles, verify scope, sources, navigation and update/verification metadata. For repository/code changes, check the diff and run appropriate checks.
4. Report the result and limitations. Keep approvals and revisions traceable. No silent deviations, unsupported compliance claims, or automatic QA/prod promotion. Do not alter an approved standard without explicit authorization; update the owner rather than maintaining duplicate rules.

## Change control

Keep current requirements separate from approved history. Use one coordinated change for cross-document edits, preserve baseline and approved behavior, and verify links and protected values before commit. A file being approved does not mean any site or feature is already implemented.
