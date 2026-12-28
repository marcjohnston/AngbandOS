# AngbandOS Wiki Research Standards

Status: Approved research plan; collection and implementation pending.
Branch: dev. Production promotion is manual.
Related: [Content and publishing architecture](wiki-content-and-publishing-architecture.md).

## Scope and editorial policy
Populate Getting Started with Angband, Game Reference (formerly Game Guide), Angband Catalog, and AngbandOS Web as needed using the approved TOC. Getting Started with Angband teaches native Angband to first-time players; Game Reference follows the [Game Reference standard](wiki-game-reference-standard.md) (the authoritative section-specific scope and routine editorial workflow); Angband Catalog documents the enhanced-vanilla AngbandOS default, starting with the native Angband baseline. The original WordPress articles will be replaced with newly authored content, not migrated as finished articles. Preserve Downloads and Play Now destinations. Work on wiki-qa drafts; do not change production until approved. Preserve relevant legacy URLs with redirects.

AngbandOS is an independent framework. Cthangband may be identified as a GamePack or discussed as verified historical ancestry in the appropriate lineage context. Do not use it as a citation outside those contexts, imply ongoing framework identity, or catalog the Cthangband GamePack. Getting Started and the Catalog's native baseline use official/native Angband evidence only. AngbandOS-specific claims in Game Reference and Web must use current implementation and applicable client evidence; distinguish pack-supplied examples from framework behavior. Preserve immutable historical sources verbatim without promoting them to current authority.

**Reader-facing examples and citations.** In framework documentation (including the Game Designer, Game Reference, AngbandOS Web, and Developer documentation), do not use Cthangband data, fixtures, or GamePack files as examples or reader-facing citations for framework behavior, even if labeled as GamePack-specific examples. Verify behavior against the relevant AngbandOS engine, configuration schema, or client code. When an example helps, write a clearly illustrative, pack-neutral example from that verified behavior. Do not simply remove the pack name while continuing to present its content as the example. Keep any pack fixtures used during verification in research records, not in reader-facing references. This does not prohibit an exact Cthangband reference in a dedicated discussion of the GamePack itself, or in the appropriate historical or variant context. Native Angband remains the authority for the beginner guide and the Catalog’s vanilla baseline. Check both visible text and link destinations before review.

## Approved beginner and formula scope (2026-12-15)

- **Getting Started with Angband** is entirely about vanilla Angband, including the five lessons and **Reading the Angband Screen**. Assume no prior RPG or Angband knowledge. Define terms at first use, show what the player does and what happens, and use concrete, verified mechanics and examples from the native game. Do not make the guide generic to accommodate different packs.
- **Angband Catalog (scope approved 2026-12-17):** Angband Catalog is the public name for the AngbandOS Default Configuration Catalog, the enhanced-vanilla default. Native Angband 4.2.6 is the current baseline and must be completed using native sources. Verify and label default-specific differences using a versioned source from the designated default configuration; do not assume the current Cthangband pack is that default. Other GamePacks, variant-exclusive entities and generic engine support are outside scope. Do not add variant designations, badges, or a Verified Appearances field. An engine mechanic such as Gods does not imply a populated default roster.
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

Keep original native formats unchanged: official Angband RST, WordPress XML/JSON export and article HTML. If optional normalization is performed, normalize eligible content to Markdown, not RST. Preserve headings, tables, links, code, admonitions, cross-references and attribution; record conversion losses. Keep manifests with checksums and source versions. Reference current AngbandOS code in place by commit, file and symbol; do not duplicate the codebase. Store media references separately from binary assets.

The repository is public: verify licensing, attribution, redistribution rights and privacy before committing any source. Do not commit credentials, private drafts, personal data or restricted exports. If full originals cannot be safely redistributed, retain them in an approved private archive and record their location, checksum and access restrictions in the registry; use permitted summaries or links in GitHub. The original production Wiki snapshot is immutable; official Angband snapshots are pinned to releases or commits and refreshed deliberately.

## Collection
Collect official Angband manuals and help files in bulk from upstream documentation sources, the original production Wiki's article pages and posts via read-only export, approved external references and existing AngbandOS design standards. Preserve titles, IDs, URLs, dates, categories, tags, links and media references where appropriate. Inventory all collected documents and report missing or inaccessible sources. A manually triggered GitHub Actions collection workflow is proposed: retrieve, normalize, checksum, deduplicate, update registry and report changes. Do not overwrite the historical snapshot.

## Source authority
For AngbandOS-specific mechanics, the current AngbandOS implementation and configurations determine actual behavior. For the beginner guide and Catalog's vanilla baseline, use official documentation and the native Angband release, source and data as authority. For default-specific Catalog facts, verify the designated version of the default configuration and relevant runtime behavior. Approved design documentation establishes intent and terminology. Legacy Wiki and official Angband documentation are research inputs requiring verification; approved community sources are supplementary. Record disagreements, implementation differences and uncertainties rather than assuming vanilla behavior.

## Registry and matrix
Use JSON as authoritative structured data; generate Markdown reports from it. The registry assigns stable source IDs and records title, author, publisher, original URL, publication/modification/retrieval dates, version or commit, license, attribution, source type, corpus path and SHA-256. Unknown metadata remains explicitly unknown.

The matrix maps individual meaningful topics (not merely entire documents) to stable TOC article identifiers, allowing many-to-many mappings. Record source ID, heading/locator, topic, summary, destination section/article, disposition, implementation references, verification status, recommendation, approval status, actual use in article, citation locator and public/internal citation visibility.

Every topic receives a disposition: mapped, multiple mappings, new article proposed, article expansion proposed, restructuring proposed, other Wiki section (deferred), not applicable, obsolete, duplicate, or requires verification. Explicitly mark excluded historical content. Never silently discard relevant content. Unmapped reports must include source, rationale and recommended resolution. Obtain user approval before changing the TOC. Distinguish deferred material from completed coverage.

## References and bibliography
Generate article References from actually used, publicly citable matrix entries joined to registry metadata. Use claim-level citations where appropriate; preserve required attribution. Generate a deduplicated global bibliography of eligible consulted sources, distinguishing sources used in published articles from internal-only research. Do not publish internal-only references or excluded material. Further Reading is optional and distinct from references. Templates render references from structured article metadata rather than hardcoded presentation; see [WordPress Rendering](wiki-wordpress-rendering-standard.md#shared-article-references) for the shared field and template contract.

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

Each dossier records purpose, scope, sources, verified mechanics, code symbols, configuration dependencies, vanilla differences, related articles, illustrations/screenshots, unresolved questions and proposed outline. Article content is independent of templates; authoring can proceed before presentation is complete. Catalog data must cite the applicable native release or designated default configuration and its implementation.

## Completion criteria
All collected documents inventoried; every meaningful topic explicitly classified; every applicable in-scope topic has an approved destination; every TOC article assessed for source sufficiency; proposed TOC changes reviewed; discrepancies resolved or explicitly documented; no relevant content silently unaccounted for. Aim for 100% reconciliation, not 100% reuse. Report collection gaps and unresolved verification blockers before authoring affected content.

No collection, workflow implementation, or publication is implied by approval of this standard.

## Normalization deferral
Approved 2026-12-14: Markdown normalization is deferred and is not a prerequisite for topic extraction, source mapping, verification or dossier preparation. Research directly from archived HTML and RST using stable source IDs and original heading or passage locators. Preserve the originals and retain the normalization utility for optional future use. Downloads is not documentation and is excluded from the active corpus, matrix, bibliography and documentation terminology audit. Record outstanding checksums, attribution and rights review separately; deferral does not waive those requirements. Phase 1C may proceed using the existing source registry.

## Research conflict precedence
Approved 2026-12-14: Whenever official Angband documentation conflicts with the original AngbandOS Wiki, prefer official Angband documentation as the research baseline. Record the rejected legacy claim and official source locator. Current AngbandOS implementation and configuration remain authoritative for actual game behavior; verify the baseline in Phase 1I before publication. Absence of an official counterpart is not a conflict and does not establish that a legacy claim is false.

## Expanded research scope and calculation ownership
Approved 2026-12-14: AngbandOS Web is now in scope for topic extraction, source mapping and article population as needed. Keyboard assignments, keysets, command input and interface customization belong to AngbandOS Web. Native Angband numerical detail belongs with its applicable game-specific topic in the Angband Catalog, subject to one-at-a-time review. Verify against native Angband and retain versioned source references. Do not infer common formula ownership from overlapping candidate research. Game Reference's mechanics and calculation scope is owned by the [Game Reference standard](wiki-game-reference-standard.md#scope-and-audience). Existing TOC approval requirements remain in force; propose new articles where needed rather than silently changing the TOC. Game Designer and AngbandOS Developer remain deferred.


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
13. **Calculations:** Check each native Angband calculation separately for its applicable entity or mechanic, with versioned source evidence. Do not create a shared cross-system formulas article or assume shared implementation is final design.
14. **Spoilers:** Getting Started with Angband avoids unnecessary spoilers. Game Reference and Angband Catalog provide comprehensive information without spoiler restrictions or warnings.
15. **Versioning:** Follow the two per-article models in [Article Versioning](wiki-article-versioning.md); never fabricate verification or update metadata.
16. **Language:** Mandatory American English; Americanize adapted documentation sources. Quote rendered AngbandOS messages exactly and mark British spellings produced by the game as software defects. Follow the detailed American English and game-message accuracy policy above.
17. **Keyboard and control terminology:** Call a physical keyboard control a **key**; call a clickable or tappable interface control a **button**; use **keystroke** for the input event, not the hardware. In beginner steps, write “Press the `i` key” or “Press the `Space` key,” and name the action, such as “to open your pack.” Use **press**, not **enter**, for a keystroke or a key combination; use **type** for a name or other text. For modifier combinations, name the resulting symbol and describe the keys the reader can find on their own keyboard, without naming a country or assuming every layout has the same key positions. For example: “If `>` is shown above `.` on your keyboard, hold the `Shift` key and press the period key.” Don’t assume a shifted symbol is printed on a dedicated key. Use semantic HTML `<kbd>` keycaps for user input and `<code>` for an on-screen glyph such as `@`, `<`, or `>`; don’t style map symbols as keys. Match the verified game/client controls and the approved scope of the article. Do not substitute keycap images for semantic markup.
18. **Measurement units:** Preserve native AngbandOS units. Explain meanings and relationships in Game Reference; numerical conversions, formulas and tables belong in Angband Catalog.
19. **Mathematical notation:** Use plain-text arithmetic and traditional dice notation (e.g., 3d6 + 5 and AC × 3 / 4). Explain variables, integer division and rounding explicitly. Use tables for numerical relationships. Do not require mathematical typesetting libraries or present formulas in C# syntax.
20. **Cross-references:** Place internal Wiki article links only in a dedicated Related Articles section at the bottom of each article, using canonical permalinks. Do not embed internal article cross-references throughout body prose. Keep Related Articles distinct from research-source References.
21. **Gameplay advice:** Getting Started with Angband focuses on practical strategies. Clearly labeled tips are formal exceptions to its native Angband scope and may describe explicitly identified AngbandOS-specific behavior; distinguish intended behavior from verified implementation. Game Reference tip selection and usage are owned by the [Game Reference standard](wiki-game-reference-standard.md#research-and-design-intelligence). Follow the WordPress Rendering Standard for tip formatting. Angband Catalog remains factual and objective.
22. **Catalog completeness:** Include every registered game entity applicable to Angband Catalog, including rare, hidden, disabled, inaccessible and unused entities. Never exclude entities based on inferred accessibility. Label disabled or inaccessible status only when conclusively verified. Flag suspected unused configurations as potential software defects for investigation. Angband Catalog documents entities themselves; Game Designer documents how entities are configured.

### Implementation follow-through

Reconcile the canonical TOC with the approved additions and alphabetize applicable sections. Reclassify research topics under these decisions and retain explicit dispositions for unmapped material. Incorporate keycap styling, Tip callouts, Related Articles, References and mandatory versioning metadata into article templates and authoring workflows. The approval of these standards does not establish that the TOC, templates, WordPress articles, defect annotations or verification automation have already been updated. Continue to verify actual game behavior against the implementation and apply the approved GamePack and ancestry citation boundary.


## Autonomous exhaustive review and decision queue

Review every eligible original document in full context and reconcile every extracted passage, validating boundaries and recording omitted substantive content if found. Preliminary source routing is not completion. Commit recoverable batches to dev and continue independent work without per-batch approval. Maintain cumulative counts and stable passage identifiers. Queue unresolved issues in `wiki/research/reports/decision-queue.json` with stable ID, evidence locators, affected articles, risk, options, recommendation and status. Critical issues block affected unsafe operations; high and medium risks remain provisional pending user decisions; low risks may be resolved under approved standards with rationale. Consolidate related questions and conduct a one-at-a-time user decision session after exhaustive research. Record approved resolutions in the repository and reconcile affected mappings. Do not change the approved TOC, publish WordPress content, promote branches, or silently resolve significant ambiguity. Preserve original archives. Implementation and numerical verification remain separate stages.


## Research matrix acceptance criteria

Complete phases 1C through 1G before the interactive phase 1H decision session. Produce an authoritative many-to-many JSON matrix, human-readable Markdown reports, and a filterable Excel workbook with master matrix, orphan research, TOC research gaps, passage mappings, conflicts and decision queue worksheets. Include every approved in-scope TOC article even when no research maps to it, and every eligible research source or passage lacking a destination. Distinguish partial mappings, unresolved orphans, research gaps, and explicitly deferred, excluded, obsolete or administrative material. Preserve stable source and passage identifiers and reconcile totals against the inventory. No TOC changes without approval. The workbook is derived from the authoritative JSON.

## Research scope synchronization

Use the [canonical TOC](wiki-table-of-contents-standard.md) for section order and destinations. Angband Catalog remains active; the native baseline uses native sources only, and default-specific entries require default-configuration evidence; AngbandOS Web is browser-only. Reconcile source mappings and coverage with the approved TOC without changing stable IDs. Include the approved History destinations and variants in research coverage. Verify historical milestones and attribution against primary records; verify active community links before publishing. Ground the vision article in approved direction, not speculation. See the [Phase 1I closeout](../wiki/research/reports/implementation-verification-closeout.md) for completed scope and remaining editorial disposition.

## Editorial language and pre-QA review (approved 2026-12-21)

**Chronology attribution (approved 2026-12-25):** In The Chronology of Angband, introduce Marc Johnston by his full name and community handle, Iggy Hunter. Use Iggy for subsequent narrative references. Preserve full handles in formal credits, author attribution, quotations and citations. Across the Angband Story, treat that introduction as section-wide: subsequent articles use Iggy without repeating the introduction (approved 2026-12-26).

Write professional, approachable, direct documentation. Explain purpose before action and expected result; establish context before details. Remove conversational filler, forced analogies, arbitrary restrictions and redundant qualifications, but retain exceptions necessary for accuracy. Use precise, consistent game terminology and American English. Use “press the [key] key” with keyboard markup for key instructions. Provide maximum useful subject-specific information rather than superficial descriptions; organize it logically without needless repetition. Check grammar, spelling, punctuation, factual accuracy and source scope.

Adapt the voice to each section: Getting Started uses sequential beginner instruction in a professional second-person voice, addressing the reader as you and your and using direct, action-oriented imperative section headings where appropriate. Preserve friendly instructional language without conversational filler; History uses professional historical narrative; Game Reference uses its [section-specific editorial standard](wiki-game-reference-standard.md#editorial-quality); AngbandOS Web uses practical software documentation; Catalog uses comprehensive factual reference descriptions; Game Designer uses technical configuration documentation; Variants Directory uses historical and comparative descriptions; Developer uses professional API and architecture documentation.

**Getting Started editorial refinement (approved 2026-12-21):** Edit conservatively and purposefully. Retain existing headings, sentences and passages that already meet the standards; do not paraphrase merely to make a change. Keep the reader-facing second-person voice and natural, action-oriented headings, including familiar expressions that convey a clear instructional objective. Improve unclear or awkward prose, grammar, terminology, keyboard instructions and practical explanations without flattening the friendly teaching voice into impersonal reference prose. Preserve the article's structure, anchors, navigation and references unless a specific defect requires correction. The revised Exploration and Progression chapter (WordPress QA page 1563, modified 2026-12-21 12:16:30 site time) is the approved editorial-style example, not a publication approval or gameplay verification. Its retained heading “Get your bearings on the first floor” illustrates compliant wording that should not be rewritten. Teach the normal default gameplay directly without introducing game settings, optional modes, configuration alternatives or instructions for changing them; reserve those topics for appropriate reference documentation. Name the action or command associated with a key when first teaching it (for example, the lowercase l key invokes Look around). Describe the exact player action needed to initiate a mechanic, including attempting to move into a monster's occupied tile to attack it, rather than merely moving in its direction.

Before presenting an unapproved article for editorial QA, perform an AI language and content review against these requirements and the applicable source authorities. Preserve illustrations, formatting, links, verified facts and approved manual edits. Record readiness in the QA ledger; unresolved defects block review. Pilot five representative drafts for user feedback before bulk processing, except for the explicitly approved Game Reference pilot and route in its section standard. Preserve existing approvals; do not rewrite approved articles as part of this pass without authorization.

## Incremental passage re-proof (approved 2026-12-24)

For long articles, extend the existing [QA ledger](../wiki/maintenance/qa-ledger.json) with passage-level review records nested under the article, not a separate queue. Track exact revision fingerprints, headings, preview links, reasons for changes, and pending, approved, or needs-correction status. Any foreground or scheduled edit must register the changed passages after saved-content verification, invalidate only the affected passage approvals, and preserve unaffected approvals. The ledger's `passage_review_policy` defines the fingerprint and reconciliation procedure. The `qa` command presents outstanding passage-level review items with direct preview links; `good` approves only the explicitly presented exact revisions. After all outstanding passages are approved, require final article-level QA and explicit publication approval. Keep the existing article-level priority, live draft counts, and manual production promotion rules. Passage approval never publishes an article by itself.
