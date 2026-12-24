# AngbandOS Wiki — Visual Design Standard

**Status:** Approved design direction  
**Scope:** AngbandOS Wiki homepage, seven Wiki sections, article pages, navigation, diagrams, and supporting illustrations.

## 1. Core identity

The AngbandOS **Wiki** uses an approved muted parchment and sepia palette, inspired by an illustrated medieval fantasy codex. The separate **AngbandOS Game Site** retains its strictly grayscale visual identity; the Wiki palette must not be applied to the game site.

The Wiki should feel like an illustrated medieval fantasy codex or an ancient reference compendium. Its warm paper surfaces, ink-like typography, engraved borders, ornamentation, and pencil-and-charcoal line illustrations create the atmosphere. This is a deliberate Wiki-only color direction.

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

The [AngbandOS Wiki Master Color Standard](wiki-color-standard.md) is the sole authority for the approved RGB colors and mandatory image color validation. It supersedes all earlier palettes. The palette and any narrowly scoped visual color exceptions are governed by the Master Color Standard. For illustration treatment, named-color examples and acceptance criteria, see the [Illustration Standard](wiki-illustration-standard.md). The original `Wiki Mock.webp` is a layout reference only.

Maintain readable contrast, subtle decorative textures and thin asymmetrical linework where specified. [Asset format and preservation](wiki-asset-namespace-standard.md) and [transparency](wiki-color-standard.md) have separate owners.

## 3. Illustration style

Follow the [Illustration Standard](wiki-illustration-standard.md) for subject selection, pencil-and-charcoal treatment, transparency, named-color interpretation, and production acceptance. Actual gameplay screenshots are separate; preserve the interface colors and legibility.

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
- Use the active header destinations and their order from the [WordPress Rendering Standard](wiki-wordpress-rendering-standard.md).
- Wiki-section navigation belongs in the left table of contents, not the header buttons.
- A prominent, consistent search entry point.

Users should be able to move between all approved Wiki sections without feeling that they have entered a different website.

## 6. Sidebar article navigation

Use persistent, contextual **left-side article navigation** on documentation landing pages and article pages.

On the homepage, the left pane is the full Wiki table of contents (TOC), covering all approved Wiki sections and their article hierarchies in the approved order.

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
- **Center pane:** welcome text, a fantasy illustration, and the approved illustrated section entry blocks. Do not derive the homepage card count from the number of TOC entries.
- **Right pane:** replace Quick Links with **Leaderboard**; retain **Latest News** and the decorative Adventure Awaits panel shown in the mock.
- **Header:** use the navigation destinations governed by the WordPress Rendering Standard and retain Wiki search.

Each section block links to its corresponding Wiki section and uses a distinct supporting pencil illustration in the approved muted sepia palette. Downloads is a header destination, not a Wiki-section block. The leaderboard data source and presentation details remain to be specified.

The homepage should make it immediately obvious where each type of reader should begin.

## 8. Documentation article appearance

Keep articles clean and spacious. Use restrained decoration, legible headings, and images that aid understanding. For article structure and presentation requirements see [Publishing Architecture](wiki-content-and-publishing-architecture.md) and [WordPress Rendering](wiki-wordpress-rendering-standard.md).

## 9. Responsive and accessibility requirements

- The design must work on desktop, tablet, and mobile.
- Sidebar navigation must adapt to narrow screens without hiding the article.
- Maintain strong text/background contrast.
- Do not communicate meaning through grayscale shade alone; use labels, structure, and icons as appropriate.
- Ensure links, navigation, and interactive controls are clearly identifiable.
- Keep body text comfortably readable and code blocks usable on small screens.

## 10. Consistency rules

These are governing requirements for future Wiki design and content work:

- One AngbandOS brand across all approved Wiki sections.
- Fantasy manuscript layout with the approved warm parchment and sepia Wiki palette.
- Leonardo da Vinci–inspired pencil-and-charcoal line art.
- Keep the Wiki palette separate from the strictly grayscale AngbandOS Game Site.
- Persistent contextual left sidebar for article navigation.
- Clean, spacious article content with restrained decoration.
- Responsive behavior is required.
- Do not replace or substantially restructure existing documentation content without preserving it and validating the replacement.

## 11. Approved visual direction

The approved visual direction is the original homepage mockup image, the approved Wiki Mock project reference. Use this image as a layout reference for masthead, ornamentation, page framing, navigation, and homepage composition. For color, only the separate [master color standard](wiki-color-standard.md) take precedence.

The approved visual direction is the concept showing:

- A Wiki homepage with an illustrated dragon/castle masthead, a castle landscape, and the approved Wiki-section entry blocks, separate from the complete left TOC.
- A Game Designer page with a contextual left sidebar, article content, and monochrome technical pencil illustration.
- A Developer page using the same structure, with mechanical and engineering pencil illustrations.

Treat the linked mockup as the visual reference for overall composition and atmosphere; use the master color standard for all color decisions. The [WordPress Rendering Standard](wiki-wordpress-rendering-standard.md) governs technical implementation. The Game Site is a separate surface and must remain strictly grayscale.


## 12. Wiki media asset namespace

The [AngbandOS Wiki Asset Namespace Standard](wiki-asset-namespace-standard.md) is the authoritative reference for Wiki asset filenames, lowercase `wiki-` namespace, versioning, and nine-slice suffixes. It supersedes the previous uppercase `Wiki-` prefix. All image work and masters use lossless PNG; WebP is reserved for final publishing derivatives. SVG is prohibited.

### Breadcrumb ornaments

- Use matched long, tapered rules with hollow diamonds nearest the breadcrumb text. On the left the tail points outward to the left; on the right it points outward to the right. Use moderately weighted, deepest-shadow ink (`#40372D`) for the ornaments. Keep the diamonds hollow and use semibold breadcrumb lettering so the trail stands apart from article prose.
- Between crumbs use the approved calligraphic arrowhead: a compact, right-facing tapered ink point, with no shaft, curl or extra mark. Keep the separators visually quieter than the outer diamonds.
- Keep the two outer ornaments distinct from the existing long flourish above the breadcrumb. Verify legibility over the actual parchment and allow the trail to wrap on narrow screens; shorten only the on-screen scale of the end ornaments when room is tight. Presentation lives in the [shared WordPress template part](wiki-wordpress-rendering-standard.md#shared-article-breadcrumbs).

### Fixed-artifact table-of-contents marker

In the Angband Catalog class lists, replace the hollow bullet for a verified fixed artifact with a small faceted diamond. Use a deepest-shadow outline (`#40372D`), natural parchment for the setting (`#F2E7DC`), and the approved muted green inset (`#53634D`). Keep it close to the original bullet footprint and align it to the first line of the row and the same hanging bullet column as the hollow dots. The diamond silhouette, not just the green, distinguishes it from the ordinary hollow dot. On hover, use softened sage (`#B5BEAB`) behind the fixed-artifact link without changing its ordinary dark text. Ordinary TOC entries retain their usual shading. See the [scoped color exception](wiki-color-standard.md#fixed-artifact-toc-marker-exception).

## Trading card typography — Master Variation #1

The approved Pendant of Ingwë title and description are the visual typography reference. Use a traditional serif italic with moderate stroke contrast, bold title and medium-to-semibold description, centered in the existing regions with master-specific dark sepia ink. The thin, high-contrast Noto Serif Display Italic ESP treatment is rejected. Establish and approve the exact font family, font files/version, weights, pixel sizes, line spacing, tracking and ink color once per master variation before further production. Do not substitute fonts or vary these settings per card without approval; define any necessary long-title fitting policy separately. Exact font identity cannot be established from the raster reference alone and remains pending a matching proof. Preserve inherited class lettering and all fixed artwork under the [asset inheritance gate](wiki-asset-namespace-standard.md#trading-card-asset-inheritance--mandatory-production-gate).
