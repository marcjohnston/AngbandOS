# AngbandOS Wiki — Visual Design Standard

**Status:** Approved design direction  
**Scope:** AngbandOS Wiki homepage, six Wiki sections, article pages, navigation, diagrams, and supporting illustrations.

## 1. Core identity

The AngbandOS **Wiki** uses an approved warm parchment and sepia palette, inspired by an illustrated medieval fantasy codex. The separate **AngbandOS Game Site** retains its strictly grayscale visual identity; the Wiki palette must not be applied to the game site.

The Wiki should feel like an illustrated medieval fantasy codex or an ancient reference compendium. Its warm paper surfaces, ink-like typography, engraved borders, ornamentation, and graphite-style illustrations create the atmosphere. This is a deliberate Wiki-only color direction.

All six top-level Wiki sections share this identity:

- **Getting Started** — guided player onboarding and progression.
- **User Interface** — player-facing interface and input customization.
- **Game Reference** — reference articles explaining reusable game systems and mechanics.
- **Angband Catalog** — reference listings of the game's specific content.
- **Game Designer** — documentation for people configuring and designing game content.
- **AngbandOS Developer** — documentation for people working with the source code, architecture, and development tools.

The sections may have different navigation trees and subject-specific illustrations, but they must look like parts of one publication and one brand.

## 2. Color palette — warm parchment and sepia

Use the warm parchment and sepia color treatment shown in the approved layout mockup. The palette should feel like aged paper, ink, and leather-bound reference books.

| Use | Color |
|---|---|
| Deep ink / darkest text | `#0C0807` |
| Dark brown / navigation | `#37302A` |
| Ink brown | `#585149` |
| Engraving / border brown | `#585149` |
| Muted linework | `#817A71` |
| Parchment shadow | `#D6CBBE` |
| Parchment surface | `#F2E5D7` |
| Light parchment highlight | `#F7ECDE` |

The palette above is sampled from the approved 1536 × 1024 Wiki Mock PNG (median RGB values in luminance bands of the central article area). The intended sepia is muted, near-neutral graphite brown on pale beige parchment, not golden, orange, or saturated brown. Frame assets must use this same tonal range. Use transparent PNG for decorative frames and nine-slice components; do not use SVG assets. Preserve thin, asymmetrical linework and transparent centers.

### Color rules

- Use warm parchment, antique paper, and restrained sepia tones for the Wiki backgrounds, panels, cards, and decorative surfaces.
- Use dark brown or ink-like text for headings, body copy, and navigation.
- Use muted brown linework, borders, and engraved ornamentation.
- Keep contrast high enough for comfortable reading; decorative textures must remain subtle behind text.
- Avoid bright, saturated colors, glossy gradients, and modern neon accents.
- The palette belongs to the **Wiki only**. The AngbandOS Game Site remains strictly grayscale: black, white, and neutral grays only. Do not carry the Wiki's parchment, sepia, or brown tones into the game site.


### Mandatory image color validation workflow

Apply this workflow to every new or revised Wiki image, including illustrations, textures, mastheads, frames, and nine-slice PNG components. Image generation and palette enforcement are separate steps; the word "sepia" alone is not a sufficient color specification.

1. Reference an approved AngbandOS image, preferably the authoritative Wiki Mock or an approved asset of the same category.
2. Supply the exact palette in section 2, including parchment `#F2E5D7` and dark ink `#37302A`, as generation targets.
3. Explicitly exclude golden, yellow, orange, amber, and reddish-brown casts; preserve the muted, near-neutral graphite-brown character.
4. Generate the artwork in the established fantasy style.
5. Programmatically inspect actual RGB pixel values and compare color distributions within comparable luminance bands against the approved reference. Exclude transparent pixels from color statistics where applicable.
6. If the tone deviates, apply deterministic hue, saturation, and luminance correction to the raster artwork rather than repeatedly regenerating it. Preserve detail, texture, contrast, and the intended opacity or alpha channel.
7. Repeat numerical validation and visual comparison before presenting the final candidate for approval. Validate the corrected master before slicing or uploading assets; check derived slices for consistency.

Do not present an unvalidated candidate as palette-compliant. If validation cannot be performed, disclose that limitation. The objective is first-pass approval accuracy, not a guarantee that raw generative output will match the palette.

## 3. Illustration style

All custom imagery should use a **Leonardo da Vinci-inspired pencil line-drawing style**, presented in graphite, ink, and restrained sepia/earth-toned engraving.

Desired characteristics:

- Fine graphite-like pencil lines.
- Detailed linework and crosshatching.
- Monochrome shading and tonal depth.
- Hand-drawn architectural, mechanical, anatomical, creature, and landscape studies.
- The character of a Renaissance technical notebook or illustrated fantasy field journal.

Subject matter should support the page:

- **Wiki homepage:** castles, mountain strongholds, landscapes, dragons, and an illustrated codex.
- **Getting Started:** adventurers preparing for and undertaking their journeys.
- **User Interface:** interface panels, controls, and visual customization.
- **Game Reference:** game systems, mechanics, and rules.
- **Angband Catalog:** creatures, equipment, gods, spells, and other game-specific subjects.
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

### Enlarged initial capital standard

Use Almendra Bold for fantasy-styled bold display typography, with enlarged initial capitals (raised initials, not drop caps).

- Apply the treatment to the initial capital of every capitalized word in titles, headings, navigation buttons, section labels, and card titles throughout the Wiki, not merely the first word.
- Set each initial to 165% of the surrounding font size and compress its horizontal scale to 75% of its natural enlarged width.
- Keep initials baseline-aligned with the remaining letters. Compensate for the horizontal compression with appropriate letter-specific spacing to avoid excessive gaps or overlap.
- Preserve title capitalization and leave lowercase connecting words (such as of, the, and and) unchanged. Do not enlarge internal capitals within a word.
- Preserve the approved non-bold typography, ordinary body text, code, and icon-only navigation. Do not apply the treatment to the separate Game Site.
- Verify multiword headings, wrapping, spacing, and readability at desktop and mobile widths. This is a site-wide design requirement for the homepage and all six Wiki sections, including article templates.

## 5. Global site navigation

Use a consistent site header across all Wiki areas.

The header should provide:

- AngbandOS / Wiki identity.
- Header navigation buttons, in order: **Home** (home icon as shown in the mock), **Downloads**, **Forums**, **Play Now** (link to the separate AngbandOS Game Site), **About Us**, and **Contact Us**.
- Wiki-section navigation belongs in the left table of contents, not the header buttons.
- A prominent, consistent search entry point.

Users should be able to move between all six Wiki sections without feeling that they have entered a different website.

## 6. Sidebar article navigation

Use persistent, contextual **left-side article navigation** on documentation landing pages and article pages.

On the homepage, the left pane is the full Wiki table of contents (TOC), covering all six Wiki sections and their article hierarchies in the approved order.

Sidebar behavior and presentation:

- Show the current documentation area clearly.
- Organize articles hierarchically into understandable groups.
- Indicate the current page and its parent section.
- Support nested entries where the documentation hierarchy requires them.
- Remain usable on smaller screens, where it may collapse into an accessible navigation control.

The sidebar should resemble the table of contents of an illustrated reference work, while remaining compact and practical.

## 7. Homepage

The homepage follows the approved mock's three-column composition, with these implementation requirements overriding the mock's original labels and card count:

- **Left pane:** the full Wiki table of contents.
- **Center pane:** welcome text and fantasy illustration, followed by six illustrated blocks, one for each Wiki section, in TOC order:
  1. Getting Started
  2. User Interface
  3. Game Reference
  4. Angband Catalog
  5. Game Designer
  6. AngbandOS Developer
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

- One AngbandOS brand across all six Wiki sections.
- Fantasy manuscript layout with the approved warm parchment and sepia Wiki palette.
- Leonardo da Vinci-inspired pencil line drawings and engraved illustrations.
- Keep the Wiki palette separate from the strictly grayscale AngbandOS Game Site.
- Persistent contextual left sidebar for article navigation.
- Clean, spacious article content with restrained decoration.
- Responsive behavior is required.
- Do not replace or substantially restructure existing documentation content without preserving it and validating the replacement.

## 11. Approved visual direction

The approved visual direction is the original homepage mockup image, [Wiki Mock.png](Wiki%20Mock.png), stored alongside this document. Use this image as the authoritative visual reference for the palette, masthead, ornamentation, page framing, navigation, and homepage composition.

![Approved AngbandOS Wiki layout mockup](Wiki%20Mock.png)

The approved visual direction is the concept showing:

- A Wiki homepage with an illustrated dragon/castle masthead, a castle landscape, and six Wiki-section entry blocks as specified in section 7, replacing the mock's original card grouping.
- A Game Designer page with a contextual left sidebar, article content, and monochrome technical pencil illustration.
- A Developer page using the same structure, with mechanical and engineering pencil illustrations.

Treat the linked mockup as the visual reference for the Wiki's warm parchment and sepia treatment, overall composition, and atmosphere. The written rules in this document govern implementation details and resolve ambiguity. The Game Site is a separate surface and must remain strictly grayscale.


## 12. Wiki media asset namespace

All Wiki design image filenames must begin with the approved, case-sensitive prefix `Wiki-`. This prefix establishes a logical namespace in the WordPress Media Library, separating Wiki design assets from other media. Use PNG exclusively for these assets. The recommended filename pattern is `Wiki-{Category}-{Description}.png`, for example `Wiki-Masthead-Title-Approved.png`, `Wiki-Frame-Master.png`, and `Wiki-Parchment-Texture.png`.
