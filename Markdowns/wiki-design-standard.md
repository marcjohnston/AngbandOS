# AngbandOS Wiki — Visual Design Standard

**Status:** Approved design direction  
**Scope:** AngbandOS Wiki homepage, seven Wiki sections, article pages, navigation, diagrams, and supporting illustrations.

## 1. Core identity

The AngbandOS **Wiki** uses an approved muted parchment and sepia palette, inspired by an illustrated medieval fantasy codex. The separate **AngbandOS Game Site** retains its strictly grayscale visual identity; the Wiki palette must not be applied to the game site.

The Wiki should feel like an illustrated medieval fantasy codex or an ancient reference compendium. Its warm paper surfaces, ink-like typography, engraved borders, ornamentation, and graphite-style illustrations create the atmosphere. This is a deliberate Wiki-only color direction.

All seven top-level Wiki sections share this identity:

- **Getting Started** — guided player onboarding and progression.
- **User Interface** — player-facing interface and input customization.
- **Game Reference** — reference articles explaining reusable game systems and mechanics.
- **Angband Catalog** — reference listings of the game's specific content.
- **Angband Variants Encyclopedia** — maintained directory and individual articles for Angband variants.
- **Game Designer** — documentation for people configuring and designing game content.
- **AngbandOS Developer** — documentation for people working with the source code, architecture, and development tools.

The sections may have different navigation trees and subject-specific illustrations, but they must look like parts of one publication and one brand.

## 2. Color standard

The [AngbandOS Wiki Master Color Standard](wiki-color-standard.md) is the sole authority for the approved RGB colors and mandatory image color validation. It supersedes all earlier palettes. No gradients, continuous tonal ranges, interpolation or additional colors are permitted. The original `Wiki Mock.webp` is a layout reference only.

Maintain readable contrast and subtle decorative textures. Use raster PNG for decorative frames and nine-slice components; do not use SVG assets. Use binary transparency where needed and preserve thin asymmetrical linework where specified.

## 3. Illustration style

All custom imagery should use a **Leonardo da Vinci-inspired pencil line-drawing style**, presented in graphite, ink, and restrained sepia/earth-toned engraving.

Desired characteristics:

- Fine graphite-like pencil lines.
- Detailed linework and crosshatching.
- Discrete palette shading through pencil strokes and crosshatching.
- Hand-drawn architectural, mechanical, anatomical, creature, and landscape studies.
- The character of a Renaissance technical notebook or illustrated fantasy field journal.

Subject matter should support the page:

- **Wiki homepage:** castles, mountain strongholds, landscapes, dragons, and an illustrated codex.
- **Getting Started:** adventurers preparing for and undertaking their journeys.
- **User Interface:** interface panels, controls, and visual customization.
- **Game Reference:** game systems, mechanics, and rules.
- **Angband Catalog:** creatures, equipment, gods, spells, and other game-specific subjects.
- **Angband Variants Encyclopedia:** one main article containing an introduction, family tree image and variant listing table, with dedicated variant articles ordered by original release date (oldest first).
- **Game Designer:** maps, scrolls, diagrams, instruments, objects, and studies of game elements.
- **Developer:** gears, mechanisms, architectural studies, technical diagrams, and engineering sketches.

### Image restrictions

- Images should use graphite, ink, and restrained sepia/earth-toned engraving consistent with the approved parchment palette.
- No colorful fantasy concept art, glossy 3D renders, stock-photo aesthetic, or unrelated decorative imagery.
- Avoid images that compete with the documentation text.
- Use illustrations purposefully; not every article needs a large image.
- Technical diagrams and code-related visuals should prioritize clarity over decoration.

## 4. Layout and atmosphere

Use a fantasy manuscript / medieval codex layout, adapted for a modern, readable documentation website.

Visual elements may include:

- An illustrated masthead with the AngbandOS identity.
- Fine ornamental rules and restrained engraved corner details.
- Serif display typography for major headings.
- Highly readable body typography for articles.
- Monospace typography for code, identifiers, and technical examples.
- Subtle graphite and sepia engraving or line-art details.
- Clearly separated navigation, article content, and supporting information.

The design should feel crafted and atmospheric, not cluttered or difficult to use. Decorative elements must never interfere with reading, navigation, accessibility, or mobile layouts.

### Typography

Use Palatino Linotype for bold display typography and fixed-label button lettering. Preserve approved ordinary body and code typography. Follow the [button image generation standard](wiki-button-image-generation-standard.md) for button-specific settings.

## 5. Global site navigation

Use a consistent site header across all Wiki areas.

The header should provide:

- AngbandOS / Wiki identity.
- Header navigation buttons, in order: **Home** (home icon as shown in the mock), **Downloads**, **Forums**, **Play Now** (link to the separate AngbandOS Game Site), **About Us**, and **Contact Us**.
- Wiki-section navigation belongs in the left table of contents, not the header buttons.
- A prominent, consistent search entry point.

Users should be able to move between all seven Wiki sections without feeling that they have entered a different website.

## 6. Sidebar article navigation

Use persistent, contextual **left-side article navigation** on documentation landing pages and article pages.

On the homepage, the left pane is the full Wiki table of contents (TOC), covering all seven Wiki sections and their article hierarchies in the approved order.

Sidebar behavior and presentation:

- Show the current documentation area clearly.
- Organize articles hierarchically into understandable groups.
- Preserve the current page and parent section semantically and through expansion state; do not add persistent selection decoration to TOC section headings.
- Support nested entries where the documentation hierarchy requires them.
- Remain usable on smaller screens, where it may collapse into an accessible navigation control.

The sidebar should resemble the table of contents of an illustrated reference work, while remaining compact and practical.

## 7. Homepage

The homepage follows the approved mock's three-column composition, with these implementation requirements overriding the mock's original labels and card count:

- **Left pane:** the full Wiki table of contents.
- **Center pane:** welcome text and fantasy illustration, followed by seven illustrated blocks, one for each Wiki section, in TOC order:
  1. Getting Started
  2. User Interface
  3. Game Reference
  4. Angband Catalog
  5. Angband Variants Encyclopedia
  6. Game Designer
  7. AngbandOS Developer
- **Right pane:** replace Quick Links with **Leaderboard**; retain **Latest News** and the decorative Adventure Awaits panel shown in the mock.
- **Header:** use the six navigation buttons specified in section 5 and retain Wiki search.

Each section block links to its corresponding Wiki section and uses a distinct supporting pencil illustration in the approved muted sepia palette. Downloads is a header destination, not a Wiki-section block. The leaderboard data source and presentation details remain to be specified.

The homepage should make it immediately obvious where each type of reader should begin.

## 8. Documentation article template

Article pages should share a consistent template:

1. Global AngbandOS Wiki header and area navigation.
2. Contextual left sidebar.
3. Breadcrumb navigation.
4. Clear article title and concise introduction.
5. Main article content with a readable heading hierarchy.
6. Optional table of contents for long articles.
7. Code blocks, tables, diagrams, and illustrations where they improve understanding.
8. Related articles and useful cross-references.
9. Previous / next navigation where appropriate.

Keep the article surface clean and spacious. The fantasy styling should frame the content rather than compete with it. Technical reference pages should favor precision, scanability, and useful examples.

## 9. Responsive and accessibility requirements

- The design must work on desktop, tablet, and mobile.
- Sidebar navigation must adapt to narrow screens without hiding the article.
- Maintain strong text/background contrast.
- Do not communicate meaning through grayscale shade alone; use labels, structure, and icons as appropriate.
- Ensure links, navigation, and interactive controls are clearly identifiable.
- Keep body text comfortably readable and code blocks usable on small screens.

## 10. Consistency rules

These are governing requirements for future Wiki design and content work:

- One AngbandOS brand across all seven Wiki sections.
- Fantasy manuscript layout with the approved warm parchment and sepia Wiki palette.
- Leonardo da Vinci-inspired pencil line drawings and engraved illustrations.
- Keep the Wiki palette separate from the strictly grayscale AngbandOS Game Site.
- Persistent contextual left sidebar for article navigation.
- Clean, spacious article content with restrained decoration.
- Responsive behavior is required.
- Do not replace or substantially restructure existing documentation content without preserving it and validating the replacement.

## 11. Approved visual direction

The approved visual direction is the original homepage mockup image, [Wiki Mock.png](Wiki%20Mock.png), stored alongside this document. Use this image as a layout reference for masthead, ornamentation, page framing, navigation, and homepage composition. For color, only the separate [master color standard](wiki-color-standard.md) take precedence.

![Approved AngbandOS Wiki layout mockup](Wiki%20Mock.png)

The approved visual direction is the concept showing:

- A Wiki homepage with an illustrated dragon/castle masthead, a castle landscape, and seven Wiki-section entry blocks as specified in section 7, replacing the mock's original card grouping.
- A Game Designer page with a contextual left sidebar, article content, and monochrome technical pencil illustration.
- A Developer page using the same structure, with mechanical and engineering pencil illustrations.

Treat the linked mockup as the visual reference for overall composition and atmosphere; use the master color standard for all color decisions. The written rules in this document govern implementation details and resolve ambiguity. The Game Site is a separate surface and must remain strictly grayscale.


## 12. Wiki media asset namespace

The [AngbandOS Wiki Asset Namespace Standard](wiki-asset-namespace-standard.md) is the authoritative reference for Wiki asset filenames, lowercase `wiki-` namespace, versioning, and nine-slice suffixes. It supersedes the previous uppercase `Wiki-` prefix. All image work and masters use lossless PNG; WebP is reserved for final publishing derivatives. SVG is prohibited.

## 13. Approved WordPress TOC and frame rendering requirements (December 15, 2026)

These requirements supersede earlier conflicting interaction or frame styling guidance. Preserve them during content-only changes, template revisions and stylesheet refactoring.

### TOC interaction and geometry

- Section headings use background highlighting only on hover. No hover underline, persistent selection box, selection background or mouse-focus outline. Expanded and collapsed headings use identical styling except for the disclosure arrow. Preserve keyboard-visible focus indicators and semantic navigation state.
- Article links retain hover highlighting without underlining.
- Preserve existing horizontal section dividers exactly, including their color, thickness, length and positioning. Do not introduce vertical borders. The approved QA implementation retains the existing divider declaration `1px solid #817A71` and hover background `#D6CBBE`. These are existing implementation values to preserve, not additions to the master artwork palette; do not silently recolor them.
- Use 5px top and bottom padding on each TOC summary and 5px top and bottom padding on its enclosing details element. This provides equal internal highlight padding and equal unhighlighted spacing above and below collapsed headings, without changing the original total vertical spacing. Scope these rules to the TOC.
- The TOC grows naturally when sections expand: height auto, no maximum height, visible overflow, no internal scrollbar. The enclosing decorative frame must grow with its content; text must never extend across the bottom frame.

### Heavy and light frame rendering

- All decorative frame containers must have transparent backgrounds so the underlying page parchment texture shows through exterior transparent pixels. Do not add solid or translucent parchment fills to the container. Preserve intentional artwork backgrounds and interactive hover fills.
- The heavy nine-slice frame uses a 1px overlap at each adjoining edge to eliminate visible seams caused by independent browser scaling/positioning. Keep corner dimensions and positions fixed; extend horizontal and vertical edge spans by 2px total, centered, and extend the center slice by 2px in both dimensions. Preserve the existing corner-first background layer order and nonrepeating slices.
- QA CSS reference: `--w:calc(100% - 2 * var(--c) + 2px)` and `--h:calc(100% - 2 * var(--c) + 2px)`. Preserve asset-specific corner sizes (42px for the main heavy frame, 28px for the TOC and narrow-screen heavy frames) and existing content padding.
- The overlap is a rendering correction only; do not change, regenerate, or overlap the source PNG slices themselves. See the [asset namespace standard](wiki-asset-namespace-standard.md).

### Regression checks before publishing

- On QA, hover, click, expand and collapse TOC headings; check keyboard focus separately. Verify balanced spacing, unchanged dividers and no persistent mouse selection decoration or underline.
- Expand a long TOC section and confirm the frame follows the content without clipping or internal scrolling.
- Inspect all four corners and edges of each heavy frame at multiple viewport widths and browser zoom levels for white seams or dark overlap artifacts.
- Inspect the exterior of heavy and light frames for uninterrupted underlying parchment texture; confirm that no container background masks transparent asset pixels.
- Verify existing images, links, masthead, buttons, cards, colors and layout remain unchanged outside the authorized scope. Read back saved CSS and distinguish that check from actual browser visual verification. Do not promote QA changes to production without user authorization.
