# AngbandOS Wiki Research Standards

Status: Approved research plan; collection and implementation pending.
Branch: dev. Production promotion is manual.
Related: [Content and publishing architecture](wiki-content-and-publishing-architecture.md).

## Scope and editorial policy
Populate Getting Started with Angband, Game Reference (formerly Game Guide), Angband Catalog, and AngbandOS Web as needed using the approved TOC. Getting Started with Angband teaches native Angband to first-time players; Game Reference explains AngbandOS mechanics; Angband Catalog documents native Angband entities. The original WordPress articles will be replaced with newly authored content, not migrated as finished articles. Preserve Downloads and Play Now destinations. Work on wiki-qa drafts; do not change production until approved. Preserve relevant legacy URLs with redirects.

Exclude Cthangband-specific sources, terminology, articles, historical commentary and references from the active corpus and published content. **The term `Cthangband` is strictly prohibited in all AngbandOS Wiki documentation, including drafts and published articles, regardless of capitalization.** This prohibition applies to titles, body text, headings, captions, alternative text, citations, references, bibliographies, metadata, link labels and URLs embedded in articles. Do not mention the term even in historical explanations or comparisons. Validate documentation case-insensitively before publication and reject any occurrence. The internal exclusion policy itself and the immutable historical source archive are not Wiki documentation and are exempt solely for policy enforcement and archival integrity. An immutable original Wiki archive may retain historical material verbatim, but excluded material must not enter the active research corpus or new articles. Document inherited mechanics solely as current AngbandOS mechanics verified against implementation.

## Approved beginner and formula scope (2026-12-15)

- **Getting Started with Angband** is entirely about vanilla Angband, including **Winning the Game** and all four other lessons. Assume no prior RPG or Angband knowledge. Define terms at first use, show what the player does and what happens, and use concrete, verified mechanics and examples from the native game. Do not make the guide generic to accommodate different packs.
- **Angband Catalog** uses official Angband documentation and the native Angband game and upstream source. Do not use the current AngbandOS pack or implementation as authority for Catalog entries or their numerical values. For AngbandOS-specific mechanics elsewhere, verify against AngbandOS itself.
- **Formulas:** Review each formula individually and decide its scope and placement. Do not create a shared formulas article or assume a shared formula across mechanics. The AngbandOS design target is for each mechanic to own its formula in the finished product. This is not a request to change implementation in this research phase.

## Corpus and storage
The corpus is a collection of actual research documents, not merely links or summaries. GitHub is the authoritative version-controlled research store; ChatGPT Spaces is optional working storage and WordPress is the publication destination. Use the following structure:

    wiki/research/
      corpus/
        angband-official/{original,normalized}/
        angbandos-legacy-wiki/{original,normalized}/
        external/
      registry/sources.json
      matrices/source-matrix.json
      reports/{bibliography,content-coverage,unmapped-content,conflicting-content,obsolete-content,proposed-toc-changes}.md
      dossiers/{getting-started,game-reference,angband-catalog}/

Keep original native formats unchanged: official Angband RST, WordPress XML/JSON export and article HTML. Normalize eligible content to Markdown, not RST. Preserve headings, tables, links, code, admonitions, cross-references and attribution; record conversion losses. Keep manifests with checksums and source versions. Reference current AngbandOS code in place by commit, file and symbol; do not duplicate the codebase. Store media references separately from binary assets.

The repository is public: verify licensing, attribution, redistribution rights and privacy before committing any source. Do not commit credentials, private drafts, personal data or restricted exports. If full originals cannot be safely redistributed, retain them in an approved private archive and record their location, checksum and access restrictions in the registry; use permitted summaries or links in GitHub. The original production Wiki snapshot is immutable; official Angband snapshots are pinned to releases or commits and refreshed deliberately.

## Collection
Collect official Angband manuals and help files in bulk from upstream documentation sources, the original production Wiki's article pages and posts via read-only export, approved external references and existing AngbandOS design standards. Preserve titles, IDs, URLs, dates, categories, tags, links and media references where appropriate. Inventory all collected documents and report missing or inaccessible sources. A manually triggered GitHub Actions collection workflow is proposed: retrieve, normalize, checksum, deduplicate, update registry and report changes. Do not overwrite the historical snapshot.

## Source authority
For AngbandOS-specific mechanics, the current AngbandOS implementation and configurations determine actual behavior. For the beginner guide and Catalog, use official documentation and the native Angband release, source and data as authority. Approved design documentation establishes intent and terminology. Legacy Wiki and official Angband documentation are research inputs requiring verification; approved community sources are supplementary. Record disagreements, implementation differences and uncertainties rather than assuming vanilla behavior.

## Registry and matrix
Use JSON as authoritative structured data; generate Markdown reports from it. The registry assigns stable source IDs and records title, author, publisher, original URL, publication/modification/retrieval dates, version or commit, license, attribution, source type, corpus path and SHA-256. Unknown metadata remains explicitly unknown.

The matrix maps individual meaningful topics (not merely entire documents) to stable TOC article identifiers, allowing many-to-many mappings. Record source ID, heading/locator, topic, summary, destination section/article, disposition, implementation references, verification status, recommendation, approval status, actual use in article, citation locator and public/internal citation visibility.

Every topic receives a disposition: mapped, multiple mappings, new article proposed, article expansion proposed, restructuring proposed, other Wiki section (deferred), not applicable, obsolete, duplicate, or requires verification. Explicitly mark excluded historical content. Never silently discard relevant content. Unmapped reports must include source, rationale and recommended resolution. Obtain user approval before changing the TOC. Distinguish deferred material from completed coverage.

## References and bibliography
Generate article References from actually used, publicly citable matrix entries joined to registry metadata. Use claim-level citations where appropriate; preserve required attribution. Generate a deduplicated global bibliography of eligible consulted sources, distinguishing sources used in published articles from internal-only research. Do not publish internal-only references or excluded material. Further Reading is optional and distinct from references. Templates should render references from structured article metadata rather than hardcoded presentation; implementation remains to be designed.

## Research and publication phases
1. A: Collect and archive source documents.
2. B: Inventory and index sources.
3. C: Extract and classify meaningful topics.
4. D: Build content-to-TOC matrix for the four in-scope sections.
5. E: Report unmapped topics and recommendations.
6. F: Report conflicting, obsolete and excluded material.
7. G: Propose TOC revisions.
8. H: Obtain approval for revisions.
9. I: Verify against current AngbandOS code and configuration.
10. J: Produce article research dossiers.
11. Phase 2: Author coordinated article batches.
12. Phase 3: Create WordPress QA draft child Pages with stable permalinks and semantic blocks.
13. Phase 4: Develop illustrations and screenshots.
14. Phase 5: Apply shared and section-specific templates.
15. Phase 6: Review and approve.
16. Phase 7: Publish after approval.

Each dossier records purpose, scope, sources, verified mechanics, code symbols, configuration dependencies, vanilla differences, related articles, illustrations/screenshots, unresolved questions and proposed outline. Article content is independent of templates; authoring can proceed before presentation is complete. Catalog data should be verified against the native Angband release and its upstream data and implementation.

## Completion criteria
All collected documents inventoried; every meaningful topic explicitly classified; every applicable in-scope topic has an approved destination; every TOC article assessed for source sufficiency; proposed TOC changes reviewed; discrepancies resolved or explicitly documented; no relevant content silently unaccounted for. Aim for 100% reconciliation, not 100% reuse. Report collection gaps and unresolved verification blockers before authoring affected content.

No collection, workflow implementation, or publication is implied by approval of this standard.

## Normalization deferral
Approved 2026-12-14: Markdown normalization is deferred and is not a prerequisite for topic extraction, source mapping, verification or dossier preparation. Research directly from archived HTML and RST using stable source IDs and original heading or passage locators. Preserve the originals and retain the normalization utility for optional future use. Downloads is not documentation and is excluded from the active corpus, matrix, bibliography and documentation terminology audit. Record outstanding checksums, attribution and rights review separately; deferral does not waive those requirements. Phase 1C may proceed using the existing source registry.

## Research conflict precedence
Approved 2026-12-14: Whenever official Angband documentation conflicts with the original AngbandOS Wiki, prefer official Angband documentation as the research baseline. Record the rejected legacy claim and official source locator. Current AngbandOS implementation and configuration remain authoritative for actual game behavior; verify the baseline in Phase 1I before publication. Absence of an official counterpart is not a conflict and does not establish that a legacy claim is false.

## Expanded research scope and calculation ownership
Approved 2026-12-14: AngbandOS Web is now in scope for topic extraction, source mapping and article population as needed. Keyboard assignments, keysets, command input and interface customization belong to AngbandOS Web. Native Angband numerical detail belongs with its applicable game-specific topic in the Angband Catalog, subject to one-at-a-time review. Verify against native Angband and retain versioned source references. Do not infer common formula ownership from overlapping candidate research. Game Reference explains mechanics conceptually and may link to Catalog calculations. Existing TOC approval requirements remain in force; propose new articles where needed rather than silently changing the TOC. Game Designer and AngbandOS Developer remain deferred.


## American English and game-message accuracy

Approved 2026-12-14. American English is mandatory throughout AngbandOS Wiki documentation, including drafts, headings, captions, metadata and source-derived prose. Americanize material adapted from documentation sources; do not reproduce British spelling in published source-derived prose or present an altered passage as a verbatim quotation. Preserve immutable original research archives unchanged.

Messages rendered by AngbandOS must be quoted exactly as displayed, including spelling and punctuation. Any British spelling produced by AngbandOS is a software defect, not an acceptable language convention. Mark such occurrences in article research and verification records with a spelling-defect annotation, including the exact rendered message, expected American spelling, source location or symbol when known, and verification commit. Do not silently correct a quoted game message or imply that the defect has been fixed. Remove the defect annotation only after verifying the correction. Exact technical identifiers must not be silently renamed in documentation; flag British-spelled identifiers for review and avoid them in ordinary prose.

Validate authored documentation for British spelling before publication. The exact rendered-message exception must be explicitly identified; historical archives are exempt solely for archival integrity. Defect markup and automated validation implementation remain pending.


## Approved editorial decisions

All 22 decisions below were approved on 2026-12-14. These rules supersede earlier conflicting editorial recommendations. Article names below are approved TOC additions where not already present; implementation details and actual gameplay remain subject to verification.

1. **Ability Scores:** Game Reference explains ability scores conceptually. Angband Catalog contains individual score descriptions, numerical effects, tables and calculations.
2. **Character Creation:** Getting Started with Angband provides a practical walkthrough; Game Reference explains creation mechanics, choices and restrictions; Angband Catalog provides race, class and ability score details.
3. **Inventory and Equipment:** Separate Inventory and Equipment articles in Game Reference. AngbandOS Web covers commands and interactions; Angband Catalog covers equipment types, numerical limits and calculations.
4. **Item Identification and Item Knowledge:** Separate Game Reference articles. Identification covers methods and processes; knowledge covers what the player knows about items, properties and attributes.
5. **Item Generation:** Separate Item Generation, Item Rarity, Item Enhancements and Monster Drops articles in Game Reference. Numerical probabilities, formulas and tables belong in Angband Catalog.
6. **Experience and Character Advancement:** Separate Game Reference articles. Numerical thresholds, modifiers, tables and calculations belong in Angband Catalog.
7. **Towns and Stores:** Separate Towns, Stores and Economy articles in Game Reference. Getting Started with Angband covers practical use; AngbandOS Web covers commands and interactions; Angband Catalog covers store types, pricing, inventory generation and numerical rules.
8. **Dungeon Feelings:** Dedicated Game Reference article; practical interpretation in Getting Started with Angband; display and interactions in AngbandOS Web; thresholds and calculations in Angband Catalog.
9. **Quests:** Game Reference covers mechanics, acceptance, progression, completion and failure; Getting Started with Angband covers practical guidance; AngbandOS Web covers commands and displays; Angband Catalog covers individual quests, types, objectives, rewards and calculations.
10. **Targeting:** Separate Targeting articles in AngbandOS Web and Game Reference. UI covers selection, navigation, commands and visual indicators; Game Reference covers mechanics, restrictions and valid targets. Getting Started with Angband covers practical guidance; Angband Catalog covers applicable calculations.
11. **Command Reference:** One concise Commands article in AngbandOS Web, not separate command-category articles. Documentation must remain brief and specific to the AngbandOS Web client; verify actual web behavior and adapt or exclude incompatible source instructions. Avoid duplicating gameplay explanations.
12. **Game Options:** Distribute settings among existing Customization, User Preferences, Colors, Visuals and Key Maps articles. No additional settings articles are required. Distinguish client-specific functionality as needed.
13. **Calculations:** Use a hybrid Catalog structure: entity-specific calculations belong in corresponding entity articles; calculations spanning multiple entities or systems receive dedicated articles. Numerical verification is a later native-code validation stage; catalog source gathering and mapping are active now. Retain source references and identify deferred verification.
14. **Spoilers:** Getting Started with Angband avoids unnecessary spoilers. Game Reference and Angband Catalog provide comprehensive information without spoiler restrictions or warnings.
15. **Versioning:** Every article must carry commit-based verification metadata and support incremental verification as defined in [Wiki Article Versioning and Verification](wiki-article-versioning.md). SourceCommitSha identifies the latest causal source revision for substantive article changes; VerifiedCommitSha is the successful verification checkpoint. Do not fabricate verification metadata.
16. **Language:** Mandatory American English; Americanize adapted documentation sources. Quote rendered AngbandOS messages exactly and mark British spellings produced by the game as software defects. Follow the detailed American English and game-message accuracy policy above.
17. **Keyboard notation:** Use semantic HTML `<kbd>` elements styled as keycaps matching the sepia Wiki theme. Assignments must accurately reflect the applicable client. Use semantic markup rather than keycap images.
18. **Measurement units:** Preserve native AngbandOS units. Explain meanings and relationships in Game Reference; numerical conversions, formulas and tables belong in Angband Catalog.
19. **Mathematical notation:** Use plain-text arithmetic and traditional dice notation (e.g., 3d6 + 5 and AC × 3 / 4). Explain variables, integer division and rounding explicitly. Use tables for numerical relationships. Do not require mathematical typesetting libraries or present formulas in C# syntax.
20. **Cross-references:** Place internal Wiki article links only in a dedicated Related Articles section at the bottom of each article, using canonical permalinks. Do not embed internal article cross-references throughout body prose. Keep Related Articles distinct from research-source References.
21. **Gameplay advice:** Getting Started with Angband focuses on practical strategies. Game Reference may include occasional clearly designated illustrated Tip callouts using the established lantern design. Angband Catalog remains factual and objective.
22. **Catalog completeness:** Include every registered game entity applicable to Angband Catalog, including rare, hidden, disabled, inaccessible and unused entities. Never exclude entities based on inferred accessibility. Label disabled or inaccessible status only when conclusively verified. Flag suspected unused configurations as potential software defects for investigation. Angband Catalog documents entities themselves; Game Designer documents how entities are configured.

### Implementation follow-through

Reconcile the canonical TOC with the approved additions and alphabetize applicable sections. Reclassify research topics under these decisions and retain explicit dispositions for unmapped material. Incorporate keycap styling, Tip callouts, Related Articles, References and mandatory versioning metadata into article templates and authoring workflows. The approval of these standards does not establish that the TOC, templates, WordPress articles, defect annotations or verification automation have already been updated. Continue to verify actual game behavior against the implementation and preserve the approved terminology exclusion.


## Autonomous exhaustive review and decision queue

Review every eligible original document in full context and reconcile every extracted passage, validating boundaries and recording omitted substantive content if found. Preliminary source routing is not completion. Commit recoverable batches to dev and continue independent work without per-batch approval. Maintain cumulative counts and stable passage identifiers. Queue unresolved issues in `wiki/research/reports/decision-queue.json` with stable ID, evidence locators, affected articles, risk, options, recommendation and status. Critical issues block affected unsafe operations; high and medium risks remain provisional pending user decisions; low risks may be resolved under approved standards with rationale. Consolidate related questions and conduct a one-at-a-time user decision session after exhaustive research. Record approved resolutions in the repository and reconcile affected mappings. Do not change the approved TOC, publish WordPress content, promote branches, or silently resolve significant ambiguity. Preserve original archives. Implementation and numerical verification remain separate stages.


## Research matrix acceptance criteria

Complete phases 1C through 1G before the interactive phase 1H decision session. Produce an authoritative many-to-many JSON matrix, human-readable Markdown reports, and a filterable Excel workbook with master matrix, orphan research, TOC research gaps, passage mappings, conflicts and decision queue worksheets. Include every approved in-scope TOC article even when no research maps to it, and every eligible research source or passage lacking a destination. Distinguish partial mappings, unresolved orphans, research gaps, and explicitly deferred, excluded, obsolete or administrative material. Preserve stable source and passage identifiers and reconcile totals against the inventory. No TOC changes without approval. The workbook is derived from the authoritative JSON.

## Approved research synchronization — 2026-12-15

The canonical eight-section TOC is authoritative. History of Angband is section 2, followed by Angband Variants Encyclopedia and AngbandOS Web. Angband Catalog is no longer deferred: gather and map relevant research articles and passages now, preserve source locators, and finalize factual content against native Angband upstream code and data, never the current Cthangband pack. AngbandOS Web replaces User Interface and is web-client-specific; adapt mapped research to verified web behavior, excluding or modifying incompatible instructions. Reconcile existing matrices, dossiers, coverage reports and decision queues to the renamed section and active catalog scope, preserving stable identifiers and prior research. Continue the active research workflow without waiting for framework refactoring. These approved changes supersede conflicting earlier scope or deferral instructions. History of Angband has five approved standalone articles, in TOC order:

- **Origins of Angband** — Rogue, Moria, UMoria, the creation of Angband, major releases, maintainership changes and historical evolution.
- **AngbandOS Chronology** — dated milestones from its Cthangband foundation through refactoring, modernization and architectural evolution, supported by GitHub commit history.
- **The Vision for AngbandOS** — project purpose, design philosophy, configurability, future direction and long-term objectives.
- **The Angband Community** — community history, collaboration and preservation, plus links to currently active forums, discussion groups and other community resources. Verify links periodically and distinguish inactive historical communities from active ones.
- **Credits** — standalone article acknowledging creators, maintainers and contributors to Angband, AngbandOS and their predecessor projects, with verified attribution.

Include all five articles in research mappings and coverage reports. Verify historical milestones and contributor attribution against upstream credits, documentation, announcements and repository history. Verify active community links and distinguish historical resources. Ground the vision article in approved project direction, not speculation. Do not invent additional child articles.
