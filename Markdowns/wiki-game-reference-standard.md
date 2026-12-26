# AngbandOS Wiki — Game Reference Standard

Approved direction: 2026-12-26. Routine article editorial work uses this compact standard as its sole section-specific retrieval route. The master standards index still governs revision-verified caching, scope expansion and validation. Shared technical contracts remain owned by their linked standards; the operational summaries here are their routine application, not independent overrides.

## Scope and audience

- Explain how the game works to novice and experienced players: mechanics, rules, interactions, limitations, exceptions and practical consequences. Establish the Angband baseline where applicable; clearly distinguish AngbandOS behavior and relevant variant differences. Never imply that native Angband data describes AngbandOS.
- Explain reusable systems rather than beginner instructions, individual Catalog records, configuration-schema details or software internals. Game Designer owns property-level configuration documentation; Developer owns code and implementation detail.
- Provide comprehensive coverage without spoiler warnings. Explain relevant calculations conceptually; native numerical tables, entity-specific values and calculations belong in the Catalog. Preserve native units; use plain arithmetic (e.g. AC × 3 / 4) and dice notation (3d6 + 5), explaining variables, rounding and integer division when needed. Review formula ownership per mechanic; do not assume shared formulas.
- Respect the approved article titles, scopes and alphabetical order in the [TOC](wiki-table-of-contents-standard.md#5-game-reference). Preserve topic boundaries; retrieve the relevant TOC portion only if uncertain or changing navigation. No TOC changes without approval.

## Editorial quality

- Open with a clear definition and significance; introduce terminology before details. Use logical subject-specific headings, substantive explanations and useful, clearly illustrative examples. Do not force a fixed outline or paraphrase good text merely to change it.
- Write professional, approachable, objective player-oriented prose in American English. Avoid unnecessary second person, programming jargon, vague qualifications, filler and repetition. Explain purpose, behavior and consequences; preserve necessary exceptions. Prefer “the game will” where natural.
- Use key for physical controls, button for clickable/tappable controls, keystroke for input events; press keys and type text. Mark actual keys with `<kbd>` and map glyphs with `<code>`; describe modifier keys without assuming keyboard layout. Quote game messages exactly, flag British spelling in AngbandOS output as a defect in research records, and retain exact technical identifiers where needed.

- Write excerpts as concise, complete declarative sentences defining the mechanic and its purpose; describe the subject rather than the article. Avoid second person, unnecessary qualifications and openings such as “How,” “Learn,” “Discover” or “Explains.”
- Keep narrative evergreen: use Angband and AngbandOS without version numbers unless a historical change or version-dependent distinction requires one. Retain exact versions and commits in references and verification metadata.
- Write with an authoritative, player-oriented voice. Describe gameplay behavior and consequences directly, including in defect tips; avoid research-process wording such as “the inspected source” and unnecessary code-level diagnostics. Preserve material uncertainty and verification limitations in appropriate supporting records.
- Use precise established game terminology (e.g. mutation power rather than generic player power); italicize formal named game elements in prose and explain ambiguous categories where relevant.

## Research and design intelligence

- Reuse existing research dossiers and verified source dependencies; perform targeted research for gaps, unclear claims and changed implementation. Use official Angband sources and pinned release data for native behavior, current AngbandOS engine/schema/client evidence for framework behavior, and appropriately labeled authoritative evidence for other variants. Distinguish design intent, configured behavior, actual implementation and runtime verification; report unresolved discrepancies.
- Keep framework examples pack-neutral. Do not cite or adapt Cthangband fixtures or pack data as framework examples; historical/explicit GamePack discussion is the only appropriate context. Preserve source attribution and avoid unverified claims.
- For each mechanic, independently assess actual behavior, implementation defects, existing configurability and missing configurability. Explain existing AngbandOS options in normal prose, with relevant Game Designer cross-references in Related Articles. Do not imply proposed options already exist.
- Call out verified implementation defects and their gameplay consequences as **Tip** blocks; label suspected defects as such. Keep code-level diagnostics in research records or Developer documentation. Do not hide a known defect behind a generic qualification.
- Call out meaningful opportunities for additional configurability as separate **Tip** blocks. Exercise design judgment about hardcoded behavior, strengths, limits, durations and formulas; explain why the option would benefit designers. These are recommendations, not automatically approved development requirements. For Scent, assess configurable scent strength and trail length/persistence.
- Reuse the approved unframed tip format: bold title prefixed `Tip - `, single line break before advice within the same paragraph; left-aligned, normal body size/color, 24px side margins, 1em external vertical margins, 1.15 line-height, zero internal paragraph margins. Scope styling to the tip only; [Rendering](wiki-wordpress-rendering-standard.md#text-tip-formatting) owns the shared format.

## References, related articles and preservation

- Include only actually used, publicly citable sources with correct attribution and claim-level citations where useful. Use pinned source file/symbol links for technical Sources; keep them separate from editorial References. Preserve research registry/matrix traceability, internal-only evidence and immutable archives under [Research](wiki-research-standards.md#references-and-bibliography); do not rerun collection for routine edits.
- Use the existing ACF `article_references` field for editorial References (ordered-list HTML only, preserving links and anchor IDs; no heading or block comments). The shared template owns presentation. Check stored field and rendered behavior before removing a migrated list.
- Put internal wiki cross-references only in Related Articles at the bottom, using verified canonical permalinks (draft previews for QA review); keep References and technical Sources distinct. Do not guess destinations.
- Update the existing WordPress QA Page at its stable identity and `/game-reference/<topic>/` path. Preserve approved content outside scope, breadcrumbs, headings/anchors used by links, illustrations, featured media, metadata, template, navigation and publication status. Do not publish or promote without Marc's approval.

## Source verification and QA

- Use the commit-based model owned by [Article Versioning](wiki-article-versioning.md): full SourceCommitSha (last causal source change) and VerifiedCommitSha (verified checkpoint), GeneratedDate, VerifiedDate, SourceFiles and SourceSymbols in structured metadata. Unknown values are null. Display linked abbreviations as updated.verified; no fabricated values.
- Compare the verified checkpoint to pinned dev. If equal, reuse verified evidence; otherwise inspect relevant changes, including indirect dependencies and new/renamed/deleted symbols. Full verification if checkpoint invalid or ancestry unavailable. Editorial-only edits do not advance SourceCommitSha; advance verification only after successful checks, never after incomplete verification. Maintain separate deployed and development verification.
- Complete routine work in one execution: read actual draft → assess and verify → revise → save → read back → check affected rendering, sources, cross-references and metadata → report preview link and material findings. Prefer Instant, reuse batch prerequisites and avoid unnecessary research or administrative steps. Continue unaffected work; ask only for real blockers or authorization.
- Before presenting QA, perform substantive editorial and factual review. Flag unresolved defects or verification gaps; do not mark blocked articles ready. Pilot Scent for feedback before scaling these revisions to other unapproved Game Reference articles; retain the broader five-draft pilot requirement for other editorial work.
- Maintain existing QA readiness tracking. For long articles, register changed passages after saved-content verification in the existing QA ledger using its fingerprint policy (exact revisions, headings, preview links, reasons and status); invalidate only affected approvals. Explicit final article approval is required after passage approval. Do not reopen approved articles without authorization.

## Retrieval boundaries

Routine Game Reference editorial work does not require full Research, TOC, Publishing Architecture, Article Versioning or Rendering retrieval; the compact workflow above applies and shared owners remain authoritative. Retrieve relevant owner sections when changing their contracts, handling a special case not covered here, or if their changes affect this workflow. Retrieve source control for repository commits and additional standards for illustration, layout, navigation, research-corpus or other expanded tasks. Keep this compact route synchronized with shared contracts when they change.
