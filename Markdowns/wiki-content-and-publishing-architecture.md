# AngbandOS Wiki — Content Architecture and Publishing Requirements

**Status:** Approved requirements and implementation direction  
**Repository:** [marcjohnston/AngbandOS](https://github.com/marcjohnston/AngbandOS)  
**Wiki:** https://angbandos.skarstech.com/wiki/  
**Branch:** `dev`  
**Related standard:** [wiki-design-standard.md](wiki-design-standard.md)

This document extends the AngbandOS Wiki visual design standard with the approved content architecture, publishing workflows, documentation integration, and navigation requirements. It is a separate implementation specification; it does not replace the visual design standard.

## 1. Purpose and governing principles

The AngbandOS Wiki is a unified, WordPress-managed documentation and publishing platform. It must support player documentation, game configuration/design documentation, and software development documentation while maintaining one consistent AngbandOS visual identity.

The Wiki is not merely a place to display generated API reference pages. It is an actively maintained publication. ChatGPT is expected to help create, edit, organize, and maintain official content in WordPress using the same editorial standards and page components as the rest of the site.

Governing principles:

- One WordPress site and one consistent visual identity.
- Five broad documentation destinations: **Player Documentation**, **The Angband Story**, **Angband Variants Encyclopedia**, **Game Designer**, and **AngbandOS Developer**. Player Documentation contains the four player-facing Wiki sections: Getting Started with Angband, AngbandOS Web, Game Reference, and Angband Catalog.
- A dedicated **Downloads** destination with its existing URL preserved exactly.
- A rebuilt **Forums** destination.
- Site-wide search that can find content across the documentation areas.
- Stable, explicit links from AngbandOS configuration metadata to the relevant Game Designer Wiki articles.
- Generated documentation is an editorial input, not automatically authoritative finished content.
- Existing content and valuable information must be preserved during redesign and migration.

All visual presentation on the Wiki must follow the warm parchment and sepia fantasy manuscript treatment, with illustrations governed by the [Visual Design Standard’s line-art requirements](wiki-design-standard.md#3-illustration-style). The [Wiki color standard](wiki-color-standard.md) is the sole palette authority and applies only to the Wiki. The separate AngbandOS Game Site remains strictly grayscale.

### Bookmark SLA by environment

- **Production (`/wiki`), non-chapter Wiki sections only:** Once published, these public permalinks are covered by the bookmark SLA. Keep them stable. If an approved migration must change one, provide a permanent HTTP 301 from the old production URL directly to the corresponding new production URL. Update internal links to the canonical destination and verify that the old URL still reaches the intended content. Do not rely on WordPress to infer a redirect for renamed or moved Pages.
- **Production (`/wiki`), chapter-based Wiki sections:** There is no bookmark SLA for these sections. When an approved chapter or section URL changes, update maintained internal links directly. Do not require redirects solely to preserve old chapter-section bookmarks.
- **Non-production (`/wiki-qa` and other test/preview environments):** There is no bookmark SLA, even for pages published within QA. QA slugs may change as part of approved work. Do not create redirects solely to preserve old QA URLs or editor previews. Update the affected Table of Contents, sidebar, breadcrumbs, and other maintained links to the new QA destinations.
- Promotion establishes a bookmark commitment only for a public production URL in a non-chapter Wiki section. It does not turn earlier QA URLs into redirect obligations. This policy does not override specifically protected URLs (such as Downloads) or authorize a production promotion.

### Canonical Wiki paths

Paths below are relative to the current Wiki environment root. A section's landing page is its Table of Contents; do not append a separate `table-of-contents` path. Use lowercase slugs with hyphens between words. The chapter path segment is `chapter` followed immediately by its assigned number.

| Wiki section | Index path | Article path |
| --- | --- | --- |
| Getting Started with Angband | `/getting-started/` | `/getting-started/chapter1/` |
| The Angband Story | `/history-of-angband/` | `/history-of-angband/chapter1/` |
| Angband Variant Directory | `/variants/` | `/variants/<variant>/` |
| AngbandOS Web | `/angbandos-web/` | `/angbandos-web/chapter1/` |
| Game Reference | `/game-reference/` | `/game-reference/<topic>/` |
| Angband Catalog | `/angband-catalog/` | `/angband-catalog/<class>/<item>/` |
| Game Designer | `/game-designer/` | `/game-designer/<family>/` and `/game-designer/<family>-<property>/` |

The Catalog covers the enhanced-vanilla AngbandOS default, starting from the source-backed vanilla baseline. The public name remains **Angband Catalog**. Do not add variant designations or a cross-variant appearances field. The Catalog class landing page is its own index (`/angband-catalog/<class>/`). Do not insert generic Items, Weapons, Armor, or Books levels. List the nine native armor types and the Arcane, Divine, Nature, and Shadow book realms at the class level. Do not give internal placeholders their own Catalog category. Native Swords, Hafted Weapons, and Polearms are peers of Digging Tools and Bows and Launchers. Abilities indexes the five vanilla Angband 4.2.6 stats plus the owner-approved AngbandOS Charisma article, which must be labeled as an AngbandOS addition and kept separate from the vanilla roster. Gems and Metals indexes native money kinds at `/angband-catalog/gems-and-metals/`, including the individual gold record. Do not publish a separate Ego Items Catalog class or articles for reusable ego templates; their general behavior and any separately labeled native comparison belong in Game Reference. Item articles may still identify which enhancements apply to that item. Cross-indexes link to the canonical entry and do not create duplicate pages. Do not create a standalone Fixed Artifacts Catalog index. Place each fixed artifact under its actual item class and use the approved green marker and hover tint. The Fixed Artifacts chapter in Game Reference explains how the AngbandOS mechanic works. The same model applies to non-inventory entries, including `/angband-catalog/monsters/<monster>/` and spells keyed by class and spell identity under `/angband-catalog/spells/`. A topic with no catalogable native entries belongs in a scope note or in the appropriate mechanics reference, not an invented item index. Game Designer's **Overview** is a navigation label, not a separate URL suffix. Preserve the flat, source-generated family–property path. Non-chapter named slugs derive from the approved displayed titles, with documented disambiguation where a name needs it.

An assigned chapter number identifies an article; do not implicitly renumber URLs when changing sidebar order. Drafts retain their intended slug and parent, but their QA editor links continue to use the page-ID preview until published. A plain QA publication never changes production or creates a bookmark SLA.

## 2. Wiki sections and other site destinations

The major documentation areas are called **Wiki sections**; see the [approved hierarchy](wiki-table-of-contents-standard.md). Individual pages within a section are **articles**; the subjects covered by an article are **topics**.

### WordPress content structure

Use a WordPress Page for the homepage and a parent Page for each of the eight Wiki sections. Articles are child Pages under their section, including individual Angband Catalog entries. Generate the table of contents from the Page hierarchy in the approved section and article order. Use Posts for Latest News, development announcements and release announcements.

### Chronology first, News second

Enter a new AngbandOS milestone in The Chronology of Angband first, then write its companion Latest News post. Every new chronology milestone gets a companion News post; use an existing matching post rather than duplicating it. Link the two entries when the milestone already has a companion. A News post does not by itself justify or authorize a chronology entry.

Use the first verified source commit as the chronology milestone date when there is one, displayed at month and year granularity. Distinguish an experiment, a QA installation and a release. For a retrospective, record the historical milestone separately from the actual date the post is published; do not imply it was reported at the time. Review and promotion remain governed by the site's existing environment rules.

## 2.1 Primary site areas and destinations

The site should present these destinations as prominent, first-class navigation items.

### 2.1 Player Documentation

Audience: players.

Purpose: provide the four player-facing Wiki sections—Getting Started with Angband, AngbandOS Web, Game Reference, and Angband Catalog. These are separate top-level Wiki sections. **Player Documentation** is an umbrella label for the homepage entry point and audience grouping, not a parent section in the Table of Contents.

Expected subject areas include:

- Getting started and gameplay fundamentals.
- Character creation and development.
- Skills, attributes, and progression.
- Items, equipment, and inventory.
- Monsters, spells, combat, and other game systems.
- Game-world concepts and practical player guidance.

The four player-facing sections should be maintained as editorial documentation, not as a raw dump of technical configuration.

### The Angband Story

Use the [approved History article hierarchy](wiki-table-of-contents-standard.md#2-history-of-angband) and the [history and variants cross-reference](../wiki/research/reports/history-variants-cross-reference.md). Document verified historical ancestry without treating it as current framework identity.

### Angband Variants Encyclopedia

Follow the [TOC](wiki-table-of-contents-standard.md#3-angband-variants-encyclopedia) and the [Encyclopedia editorial standard](wiki-angband-flavors.md) for placement, article order and what belongs in the listing.

### 2.2 Game Designer

Audience: people designing, configuring, extending, and balancing AngbandOS game content.

**The Game Designer area must be a prominent part of the Wiki and a first-class publishing destination.** It must not be treated as a minor subsection of the Developer area.

ChatGPT is expected to create, publish, revise, and maintain official Game Designer articles in WordPress. Content should be written for the intended designer audience and consistently formatted using the site's approved article templates.

Expected subject areas include:

- Game configuration concepts and organization.
- Configuration objects and their purposes.
- Configuration properties, data types, defaults, and semantics.
- Configuration collections, categories, tuples, and foreign-key relationships.
- Dependencies and relationships between configuration objects.
- Practical configuration examples and usage guidance.
- Design implications, constraints, and cross-references.
- Links between related configuration articles.

Articles should explain what a configuration object or property means, how it is used, and how it relates to other parts of the game. They should not simply reproduce C# declarations or attribute text.

#### Official content ownership and maintenance

- WordPress is the publication destination for official Game Designer articles.
- ChatGPT may draft and maintain article content directly in WordPress using the site's consistent templates and editorial conventions.
- New and revised articles should preserve technical accuracy and align with the current AngbandOS source and configuration metadata.
- Content should be reviewed against the actual source definitions when necessary; do not invent property behavior or configuration semantics.
- Article organization and terminology should remain consistent across the Game Designer area.
- Changes to an article should preserve its stable permalink unless a deliberate migration is required.

### 2.3 Developer

Audience: software developers working on AngbandOS.

**The AngbandOS Developer area must be a complete, WordPress-oriented documentation area, not merely a location for GhostDoc output.** It must be designed and maintained as part of the same Wiki publication as Player Documentation and Game Designer.

ChatGPT must be able to create, read, edit, reorganize, format, and maintain Developer pages in WordPress using the same shared visual system, navigation conventions, article templates, and editorial quality as the other areas.

Expected subject areas include:

- Developer overview and project orientation.
- Getting started and development environment setup.
- Architecture and major design concepts.
- Source-code organization and important subsystems.
- Development workflow, conventions, and standards.
- C# framework API reference, based on versioned source and optionally supplemented by generated metadata.
- Developer design notes.
- Technical explanations, implementation guidance, and cross-references.

The Developer Table of Contents has two ordered groups: **Developer Guides** first, **Framework API Reference** second. Guides are maintained editorial articles, with archived design intent distinguished from verified current behavior. The API Reference is a source-versioned .NET type and member catalog with signatures, namespaces, assemblies, parameters, return values, applicable exceptions, and verification links. The toolchain for extracting signatures may be changed without replacing WordPress as the reader-facing publication. Verify behavior against implementations when XML comments disagree.

#### Developer design notes

Developer design notes are part of the Developer area. They should be integrated into its navigation and article structure rather than maintained as a disconnected site or unrelated document collection.

Design notes may explain architectural decisions, implementation approaches, tradeoffs, constraints, and future technical direction. They should be presented as maintained documentation and linked to relevant architecture or API pages.

#### WordPress as the maintained publication

- Developer pages should be WordPress-managed content.
- Use reusable page/article templates and consistent WordPress content structures.
- ChatGPT must be able to maintain the pages without introducing a separate visual system.
- The Developer area must support both manually authored editorial content and generated technical reference material.
- Organize navigation so readers can distinguish conceptual developer guidance, design notes, and API reference material.

### 2.4 Downloads

Downloads is a required top-level destination.

**The existing URL must remain exactly:**

https://angbandos.skarstech.com/wiki/downloads/

Do not change the slug, move the page to a different path, or replace it with a redirect to a different URL. The existing destination must continue resolving after the redesign.

The Downloads area may be redesigned and its content reorganized. It should support game releases, downloadable files, supporting resources, and version information as appropriate.

### 2.5 Forums

The existing forums may be rebuilt. They should be integrated visually and navigationally with the Wiki while retaining a clear distinction between discussion/community content and official documentation.

The implementation may replace the existing forum presentation and organization. Preserve useful existing discussions or user information when feasible and appropriate; do not assume that rebuilding the interface requires discarding all forum data.

### 2.6 Play Now

The prominent **Play Now** action must remain available and functional.

- Inspect the existing Play Now destination before changing the site.
- Preserve its actual AngbandOS game-site destination.
- Do not guess or substitute a URL.
- Test the link from the redesigned header or landing page and verify that it reaches the game site.

## 3. GhostDoc publishing and editorial workflow

GhostDoc is intended to provide generated technical documentation for the Developer area. Its output should be publishable into WordPress as a **draft**, not automatically treated as finished official Wiki content.

The desired workflow is:

1. GhostDoc generates documentation from the source code.
2. A publishing or import integration sends the generated content to the WordPress Developer area as draft content.
3. The draft remains unpublished and available for editorial review.
4. ChatGPT reads the generated WordPress draft and its technical content.
5. ChatGPT converts or reformats the material into the official AngbandOS Wiki presentation and editorial structure.
6. ChatGPT checks terminology, headings, navigation, links, and consistency with related Developer documentation.
7. The resulting content is reviewed and published as appropriate.

### Integration requirements

- Investigate a direct GhostDoc-to-WordPress publishing integration.
- Prefer a workflow that creates or updates WordPress drafts.
- Do not publish raw generated output automatically.
- Preserve the technical meaning of generated API documentation during editorial conversion.
- Keep generated source material distinguishable from the final, editorially maintained article until the conversion is complete.
- Avoid creating duplicate articles on repeated publishing runs; investigate a stable source identifier or mapping between generated API entities and WordPress drafts.
- Where feasible, update the matching draft when GhostDoc republishes the same API entity rather than creating another copy.
- Provide a clear review path for content that has already been converted into an official article.

The specific transport mechanism—such as a WordPress REST API integration, a GhostDoc publishing extension, or an intermediate publishing process—remains an implementation decision to be investigated. Do not assume that a particular GhostDoc version or plugin supports a capability until verified.

## 4. Game Designer permalink and source-metadata integration

A critical requirement is that AngbandOS configuration metadata must be able to direct users to the corresponding official Game Designer Wiki article.

A person using the Game Designer or a tool that displays AngbandOS configuration metadata should be able to click a documentation link and open the applicable Game Designer article.

### Required behavior

- Each documented configuration object or other applicable metadata target must be able to identify its corresponding Game Designer article.
- The metadata-to-documentation relationship must resolve to a stable, canonical WordPress permalink.
- The link must open the specific relevant article, not merely the Game Designer landing page or a generic search page.
- Links should remain valid when article text, titles, or surrounding navigation are revised.
- The destination article should be maintained as official Game Designer content.
- Where a configuration object has no dedicated article, the metadata should not point to an unrelated or guessed page.

### Automatic Game Designer help links

WordPress publishing and Game Designer help must use the same naming rules. Derive links from the configuration type and optional property name without manually maintained URLs, documentation keys or per-article lookup tables.

1. Start with `https://angbandos.skarstech.com/wiki/game-designer/`.
2. Remove the terminal `GameConfiguration` suffix from the type name. Split PascalCase into words and apply the [Game Designer title conventions](wiki-table-of-contents-standard.md#7-game-designer). Use the approved natural plural and terminology, including **Weighted Choices** for the WeightedRandom families.
3. Lowercase the title and join words with single hyphens to form the article slug.
4. For property help, split the property identifier into words, lowercase them and join them with hyphens. Preserve the property's singular or plural form. Append one hyphen and the property slug to the article slug in the same path segment.

| Source | Result |
| --- | --- |
| `CharacterClassGameConfiguration` | Character Class → Character Classes → `character-classes` |
| Article help | `https://angbandos.skarstech.com/wiki/game-designer/character-classes` |
| `CharacterClassGameConfiguration.Name` | `https://angbandos.skarstech.com/wiki/game-designer/character-classes-name` |

The property URL must open the documentation for **Name** within **Character Classes**. The generated URL uses neither a slash nor a fragment before the property name.

### Publication and validation

- Generate and check article and property paths together. Flag duplicate paths, mismatches with published titles and missing targets before exposing help links.
- Verify each link reaches the intended published article or property. Suppress links for unpublished targets.
- When a title or identifier changes the generated path, apply the [environment bookmark SLA](#bookmark-sla-by-environment): preserve affected URLs in published production non-chapter sections with permanent redirects; QA-only URLs carry no redirect requirement.

## 5. Integrated site search

Search is a first-class Wiki feature, not merely a small default WordPress search widget.

### Search placement and experience

- Provide a prominent search entry point in the global header.
- Provide a dedicated search results page.
- Make search available from all Wiki areas.
- Present results in a readable, consistent style.
- Where useful, show which area contains each result.
- Support filtering or grouping results by Getting Started with Angband, AngbandOS Web, Game Reference, Angband Catalog, The Angband Story, Angband Variants Encyclopedia, Game Designer, AngbandOS Developer, and Downloads.

### Search coverage

Search should cover published, visitor-accessible content across:

- Getting Started with Angband.
- AngbandOS Web.
- Game Reference.
- Angband Catalog.
- The Angband Story.
- Angband Variants Encyclopedia.
- Game Designer.
- AngbandOS Developer, including official API reference pages and Developer design notes.
- Downloads.

Drafts and unpublished GhostDoc imports must not appear in public search results.

### Technical search needs

Search should be useful for both ordinary readers and technical users. It should support exact searches for identifiers and technical terms, including C# class names, configuration object names, property names, and other code identifiers.

For example, searching for `ProjectileScriptGameConfiguration` should find the relevant published article even if the user does not know which documentation area contains it.

The implementation should evaluate indexing titles, article content, headings, and other useful metadata. Search results should link directly to the canonical article permalink.

## 6. Unified WordPress content and design architecture

All eight Wiki sections must be part of one coherent WordPress-managed publication.

- Use shared global branding, header, footer, typography, warm parchment/sepia Wiki palette, and article components.
- Use consistent article templates while allowing each area to have its own navigation hierarchy and content organization.
- Make it practical for ChatGPT to maintain articles and pages directly in WordPress.
- Avoid separate themes or disconnected visual systems for Developer and Game Designer.
- Support long technical articles, code blocks, tables, diagrams, and cross-references.
- Keep the site responsive and accessible.
- Maintain a clear distinction between public published content and editorial drafts.

The implementation may change the existing theme, menus, page templates, plugins, and site organization as needed. The Downloads permalink and Play Now destination are explicit functional constraints and must be preserved.

## 6.1 Getting Started with Angband article template

**Approved for Getting Started with Angband.** Follow the [beginner scope](wiki-research-standards.md). Use a child WordPress Page with a conversational, blog-style body. Keep the shared Wiki header, left-hand Table of Contents, sepia palette, Palatino Linotype headings and readable homepage body type. Omit bylines, publication dates and comments.

### Article sequence

1. Show the breadcrumb trail and article title. Open with a short introduction explaining what the reader will be able to do.
2. Optionally set the scene with a featured pencil illustration.
3. Let the author choose headings, length and sequence. Interleave prose, examples, screenshots and illustrations as often as useful. A first adventure might move from creating a character to exploring town and entering the dungeon.
4. Close with **What's Next**. Explain how the reader can use what they learned; the shared article navigation supplies the next lesson link. In the last lesson, point to a useful follow-up elsewhere in the Wiki.
5. Generate **Previous** and **Next** links from the approved reading order using the shared template part, including the section TOC as the first article. See [WordPress Rendering](wiki-wordpress-rendering-standard.md#technical-sources-spacing) for boundary, placement and presentation rules.

Write directly to the reader in a friendly, encouraging voice. Assume no prior Angband experience. Introduce terminology when the player first needs it and teach through practical examples.

### Illustrations and screenshots

Plan for image-rich articles throughout the section. Authors can repeat both kinds of media anywhere in the body, with or without a featured image.

- Use borderless illustrations that meet the [line-art standard](wiki-design-standard.md#3-illustration-style) to introduce a scene or mark a transition.
- Place actual gameplay screenshots beside the instructions they illustrate. Preserve interface colors and legibility. Use a thin ornamental PNG frame and a caption that tells the reader what to look for.
- Fit images to the reading column without distortion. Allow readers to open detailed screenshots at full size. Provide meaningful alternative text for informative images and empty alt text for purely decorative artwork.

### Template and presentation

Use the optional reusable blocks and contextual right pane in [WordPress Rendering](wiki-wordpress-rendering-standard.md). Keep [article version metadata](wiki-article-versioning.md) distinct from a byline or publication date.

## 7. Implementation and migration requirements

For Getting Started with Angband and Angband Catalog, follow the [Wiki research standards](wiki-research-standards.md). For routine Game Reference editorial work, follow the [Game Reference standard](wiki-game-reference-standard.md). Shared research-corpus work remains governed by the Research standards. The original Wiki articles are historical research inputs and will be replaced by newly authored articles, not migrated as finished content. Preserve valuable information through the archive and reconciliation process.

Before redesigning or migrating content:

1. Inspect the current WordPress installation, theme, plugins, content, navigation, forum implementation, and Play Now destination.
2. Back up the WordPress database and relevant files.
3. Inventory existing pages, posts, media, URLs, and useful forum data.
4. Identify content that belongs in each of the eight Wiki sections.
5. Establish the new shared templates and navigation.
6. Preserve the exact Downloads URL.
7. Preserve and verify the Play Now destination.
8. Implement and validate search.
9. Establish the Developer draft/import workflow.
10. Establish the Game Designer permalink/metadata contract.
11. Archive and reconcile original articles, then author replacement content without silently discarding valuable information.
12. Test navigation, search, links, publishing, drafts, permalinks, and responsive layouts.

Do not claim that GhostDoc publishing, metadata linking, search indexing, or other integrations work until they have been implemented and tested.

## 8. Acceptance criteria

The Wiki redesign and content architecture are not complete until the following requirements are satisfied:

- [ ] Game Reference is a prominent, maintained player-facing Wiki section.
- [ ] Game Designer is a prominent, maintained publishing area for official configuration/design documentation.
- [ ] Developer is a complete WordPress-oriented documentation area, not just a GhostDoc output repository.
- [ ] Developer design notes are integrated into Developer navigation and content.
- [ ] GhostDoc output can be brought into WordPress as drafts, subject to verification of the selected integration.
- [ ] ChatGPT can read and convert GhostDoc drafts into consistent official Developer content.
- [ ] Official Developer content uses the same site-wide design and editorial standards as the other areas.
- [ ] Game Designer articles have stable canonical permalinks.
- [ ] AngbandOS metadata can reference the applicable Game Designer article using the shared title and slug rules.
- [ ] A user can click a metadata documentation link and reach the correct published Game Designer article.
- [ ] Search is prominent, available throughout the site, and searches all four documentation destinations.
- [ ] Draft and unpublished content is excluded from public search.
- [ ] Downloads continues to resolve at https://angbandos.skarstech.com/wiki/downloads/.
- [ ] Play Now continues to point to and open the existing AngbandOS game site.
- [ ] Forums have been rebuilt and are accessible from site navigation.
- [ ] All Wiki areas use the approved warm parchment and sepia fantasy visual identity.
- [ ] The separate AngbandOS Game Site remains strictly grayscale and is not restyled by the Wiki changes.
- [ ] Existing valuable content is preserved or deliberately migrated.
- [ ] Desktop, tablet, and mobile experiences are tested.

## 9. Decisions still requiring technical investigation

The requirements above are approved; the following implementation details are intentionally not assumed:

- Which GhostDoc version and publishing capabilities are available.
- Whether GhostDoc can publish directly to WordPress or requires an intermediate integration.
- The exact WordPress content type and draft-update strategy for imported API documentation.
- How WordPress will resolve generated property paths to the relevant article sections.
- Which WordPress search implementation best supports exact technical identifier searches and area filtering.
- Which forum platform/plugin will be used for the rebuilt forums.

Investigate these against the actual AngbandOS source, current WordPress installation, and available tool versions before choosing an implementation.

## 10. Relationship to the visual design standard

This document defines the content architecture, publishing workflows, and integration requirements.

The related `wiki-design-standard.md` remains authoritative for the visual identity and presentation rules, including:

- Warm parchment and sepia palette for the Wiki only.
- Fantasy manuscript / illustrated codex atmosphere.
- Illustrations that follow the [Visual Design Standard](wiki-design-standard.md#3-illustration-style).
- The separate AngbandOS Game Site remains strictly grayscale.
- Shared AngbandOS identity across all eight Wiki sections.
- Persistent contextual left navigation.
- Spacious, readable article layouts.
- Responsive and accessible presentation.

Both documents should be followed together when designing, implementing, and maintaining the AngbandOS Wiki.
