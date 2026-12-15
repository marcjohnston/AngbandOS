# AngbandOS Wiki Research Standards

Status: Approved research plan; collection and implementation pending.
Branch: dev. Production promotion is manual.
Related: [Content and publishing architecture](angbandos-wiki-content-and-publishing-architecture.md).

## Scope and editorial policy
Populate Getting Started, Game Reference (formerly Game Guide), Angband Catalog, and User Interface as needed using the approved TOC. Getting Started teaches practical progression; Game Reference explains mechanics; Angband Catalog identifies actual game entities. The original WordPress articles will be replaced with newly authored content, not migrated as finished articles. Preserve Downloads and Play Now destinations. Work on wiki-qa drafts; do not change production until approved. Preserve relevant legacy URLs with redirects.

Exclude Cthangband-specific sources, terminology, articles, historical commentary and references from the active corpus and published content. **The term `Cthangband` is strictly prohibited in all AngbandOS Wiki documentation, including drafts and published articles, regardless of capitalization.** This prohibition applies to titles, body text, headings, captions, alternative text, citations, references, bibliographies, metadata, link labels and URLs embedded in articles. Do not mention the term even in historical explanations or comparisons. Validate documentation case-insensitively before publication and reject any occurrence. The internal exclusion policy itself and the immutable historical source archive are not Wiki documentation and are exempt solely for policy enforcement and archival integrity. An immutable original Wiki archive may retain historical material verbatim, but excluded material must not enter the active research corpus or new articles. Document inherited mechanics solely as current AngbandOS mechanics verified against implementation.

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
Current AngbandOS implementation and configurations determine actual behavior. Approved design documentation establishes intent and terminology. Legacy Wiki and official Angband documentation are research inputs requiring verification; approved community sources are supplementary. Record disagreements, implementation differences and uncertainties rather than assuming vanilla behavior.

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

Each dossier records purpose, scope, sources, verified mechanics, code symbols, configuration dependencies, vanilla differences, related articles, illustrations/screenshots, unresolved questions and proposed outline. Article content is independent of templates; authoring can proceed before presentation is complete. Catalog data should be verified against actual game configurations.

## Completion criteria
All collected documents inventoried; every meaningful topic explicitly classified; every applicable in-scope topic has an approved destination; every TOC article assessed for source sufficiency; proposed TOC changes reviewed; discrepancies resolved or explicitly documented; no relevant content silently unaccounted for. Aim for 100% reconciliation, not 100% reuse. Report collection gaps and unresolved verification blockers before authoring affected content.

No collection, workflow implementation, or publication is implied by approval of this standard.

## Normalization deferral
Approved 2026-12-14: Markdown normalization is deferred and is not a prerequisite for topic extraction, source mapping, verification or dossier preparation. Research directly from archived HTML and RST using stable source IDs and original heading or passage locators. Preserve the originals and retain the normalization utility for optional future use. Downloads is not documentation and is excluded from the active corpus, matrix, bibliography and documentation terminology audit. Record outstanding checksums, attribution and rights review separately; deferral does not waive those requirements. Phase 1C may proceed using the existing source registry.

## Research conflict precedence
Approved 2026-12-14: Whenever official Angband documentation conflicts with the original AngbandOS Wiki, prefer official Angband documentation as the research baseline. Record the rejected legacy claim and official source locator. Current AngbandOS implementation and configuration remain authoritative for actual game behavior; verify the baseline in Phase 1I before publication. Absence of an official counterpart is not a conflict and does not establish that a legacy claim is false.

## Expanded research scope and calculation ownership
Approved 2026-12-14: User Interface is now in scope for topic extraction, source mapping and article population as needed. Keyboard assignments, keysets, command input and interface customization belong to User Interface. Gameplay calculations and numerical formulas belong to Angband Catalog and will be updated later against the implementation and configurations; retain their source references and mark numerical verification deferred. Game Reference explains mechanics conceptually and may link to Catalog calculations. Existing TOC approval requirements remain in force; propose new articles where needed rather than silently changing the TOC. Game Designer and AngbandOS Developer remain deferred.


## American English and game-message accuracy

Approved 2026-12-14. American English is mandatory throughout AngbandOS Wiki documentation, including drafts, headings, captions, metadata and source-derived prose. Americanize material adapted from documentation sources; do not reproduce British spelling in published source-derived prose or present an altered passage as a verbatim quotation. Preserve immutable original research archives unchanged.

Messages rendered by AngbandOS must be quoted exactly as displayed, including spelling and punctuation. Any British spelling produced by AngbandOS is a software defect, not an acceptable language convention. Mark such occurrences in article research and verification records with a spelling-defect annotation, including the exact rendered message, expected American spelling, source location or symbol when known, and verification commit. Do not silently correct a quoted game message or imply that the defect has been fixed. Remove the defect annotation only after verifying the correction. Exact technical identifiers must not be silently renamed in documentation; flag British-spelled identifiers for review and avoid them in ordinary prose.

Validate authored documentation for British spelling before publication. The exact rendered-message exception must be explicitly identified; historical archives are exempt solely for archival integrity. Defect markup and automated validation implementation remain pending.
