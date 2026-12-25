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

The original Pendant of Ingwë is the historical visual reference for title and description typography. Use a traditional serif italic with moderate stroke contrast, bold title and medium-to-semibold description, centered in their existing regions with master-specific dark sepia ink. The thin, high-contrast Noto Serif Display Italic ESP treatment is rejected. Preserve inherited class lettering and all fixed artwork under the [asset inheritance gate](wiki-asset-namespace-standard.md#trading-card-asset-inheritance--mandatory-production-gate).

### Approved title typeface and crisp ink rendering

Approved December 24, 2026, from the revised Pendant of Ingwë crisp-title comparison. This is the mandatory title-rendering guardrail for Master Variation #1, not a modification to the typeface or PSD glyph source.

| Setting | Approved value |
| --- | --- |
| Typeface | AngbandOS Title, Bold Italic, version 1.000 |
| Project source font | `wiki-angbandos-title.ttf` |
| Font SHA-256 | `5b93419953a249323a21e7ff02134386612c9ff7c2cc24c1b9e76f5645bb4c50` |
| Native canvas | 1070 × 1470 px |
| Title font size | 76 px |
| Tracking | Font-native spacing and kerning; no added tracking |
| Alignment | Horizontally centered; proof center X=535 px, top glyph bounding-box placement Y=271 px |
| Text lines | One line; no wrapping or additional line spacing |
| Base ink RGB | `#44321F` (68, 50, 31), within the [Master Color Standard's card-specific tonal authority](wiki-color-standard.md#trading-cards--master-variation-1) |
| Stroke edge | Crisp, smooth antialiasing with subtle dark contour; no texture-driven opacity erosion, feathering or blur |
| Interior | Fine textured sepia ink derived from the approved master parchment; reduce the texture near the letter boundary |

Use the exact uploaded TTF, including its accented glyphs, without editing the TTF or PSD. Do not substitute a font or change the type size, tracking, ink, edge or texture treatment per card. Do not ask an image generator to draw text. Titles that cannot fit require an approved long-title fitting policy; never silently stretch, compress, truncate or resize the lettering.

**Deterministic reference rendering:** render the single-line glyph mask with the uploaded TTF at 4× native resolution (304 px). Center using the font's glyph bounding box at the approved title location, with the proof's top bounding-box position at Y=271 px. Apply a 5×5 minimum filter to the supersampled mask (slight stroke reduction), then BOX downsample to native resolution. Normalize coverage to `a` in [0,1] and sharpen using `a = clip((a - 0.5) * 1.45 + 0.5, 0, 1)`. No global sharpening or resampling of the artwork is permitted.

For the approved texture, derive the detail field from the unlettered class master red channel `R`: `detail = R - GaussianFilter(R, sigma=2.0)`. Generate a deterministic standard-normal grain array over the full native canvas using NumPy default_rng seed 219, apply GaussianFilter at sigma 0.65, and scale to standard deviation 13. Compute the Euclidean distance transform `d` inside pixels where `a > 0.5`, then `w = clip((d - 0.8) / 1.8, 0.10, 1.0)`. The sepia ink variation is `v = (detail * 2.65 + grain) * w - (1 - w) * 10`; ink is `clip([68,50,31] + v * [1,0.96,0.87], 0, 255)`. Use the alpha mask only for coverage: composite against the class master as `round(master * (1-a) + ink * a)`, clamped to RGB byte range. Grain modifies ink color, not glyph opacity. Reference environment: Pillow 13.0.0 / FreeType 2.14.3, NumPy 2.3.5 and SciPy 1.17.0 (Gaussian filters use the default reflect boundary mode). Verify fidelity if the rendering environment changes.

**Acceptance gate:** verify the exact font hash, native dimensions, placement and legibility at native and card display sizes. Inspect fine serifs, curves, counters and diacritics for crisp edges, visible but restrained interior grain, and no softened or mottled contours. Compare the output with the approved crisp-title proof; the previous less-crisp treatment is rejected. Require zero RGB/alpha changes outside the approved title lettering mask when assembling from a class master. Preserve the original TTF, PSD, fixed artwork and all other card layers. Stop on a missing font, mask or other prerequisite; a visually similar title is not a substitute.

**Approval evidence (not production pixel masters):** Project/Library review files `wiki-v2-trading-card-pendant-of-ingwe-crisp-title-proof.png` (SHA-256 `7abf337607b666bdeead5dc18322cf40aac891434a96c23e372d3f22650198de`) and `wiki-v2-pendant-of-ingwe-crisp-title-comparison.png` (SHA-256 `1d609198c6d63918cbb2e6a50bada19f8a3f4ad4789ed999273f9374a2a58da0`). The context proof used historical card artwork only for the typography comparison; the title was also rendered on the registered blank Amulet class master. Both tests retained zero changed pixels outside the proposed title test region. This approval establishes the title typography and rendering treatment only; it does not approve a production title mask or replace the historical card or its class master.

### Approved description typeface and crisp ink rendering

Approved December 24, 2026, from the Pendant of Ingwë description-font comparison, preserving the previously approved title pixels. The following is the mandatory description typography for Master Variation #1.

| Setting | Approved value |
| --- | --- |
| Typeface | AngbandOS Italic, version 1.000 |
| Project source font | `wiki-angbandos.ttf` |
| Font SHA-256 | `4aabb70bf7efe964cb558804fc0347d58d9c0c5cb5f53a6355c55d135159bde9` |
| Native canvas | 1070 × 1470 px |
| Description font size | 33 px |
| Tracking | Font-native spacing and kerning; no added tracking |
| Baseline-to-baseline line spacing | 40 px |
| Alignment | Center each line independently using its font glyph bounding box; proof center X=535 px |
| Vertical placement | Approved three-line proof: first line glyph bounding-box top Y=1230 px, subsequent drawing origins 40 px apart |
| Base ink RGB | `#3A2B1B` (58, 43, 27), within the Master Color Standard's card-specific tonal authority |
| Stroke edge and interior | Crisp antialiasing, gently reduced weight, restrained interior grain; no texture-driven opacity erosion or feathering |

Use the exact uploaded TTF without changing the font or PSD. Preserve spelling, punctuation and accented characters; no AI-generated lettering. Maintain the approved font size, spacing, weight, ink and rendering treatment. The three-line inscription fixes the reference placement, not a blanket approval of alternative line counts or overflow handling; obtain approval for any fitting or layout policy needed for different description lengths. Never silently shrink, distort or truncate descriptions.

**Deterministic reference rendering:** use the title reference environment and four-times supersampling; draw the description in the 33 px TTF at 132 px. At supersampled scale, center each line's glyph bounding box at X=2140, using a shared drawing origin `y = 4920 - firstLineBBox.top` plus 160 px per subsequent line, truncating drawing coordinates to integers as in the proof. Blend the original supersampled 8-bit glyph mask 50:50 with its 3×3 minimum-filtered version (gentler stroke reduction than the title). BOX downsample and normalize coverage to `a` in [0,1]. Sharpen coverage using `a = clip((a - 0.5) * 1.30 + 0.5, 0, 1)`.

Derive the `detail` and `grain` fields exactly as in the approved title procedure (same full native canvas, seed, Gaussian filters and grain standard deviation). Compute the Euclidean distance transform `d` of pixels where `a > 0.5`. For descriptions use `w = clip((d - 0.6) / 1.2, 0.10, 1.0)`, `v = (detail * 1.9 + grain * 0.70) * w - (1 - w) * 6`, and `ink = clip([58,43,27] + v * [1,0.96,0.87], 0, 255)`. Composite onto the registered unlettered class-master description parchment as `round(master * (1-a) + ink * a)`, clamp to RGB byte range, and preserve every pixel for which coverage is zero. Grain modulates ink color only. Do not resample or sharpen the card artwork itself.

**Acceptance gate:** verify font SHA-256, native geometry, line spacing and centering; inspect the actual description at native resolution and display size for sharp serifs, readable small letters, correct accents, no muddied strokes and appropriate sepia tone. Match the approved comparison and require zero pixel differences outside the approved description lettering mask. Preserve the already approved title, class lettering, illustration and all fixed artwork, as well as the original font and PSD source. Stop if a required production mask or another prerequisite is missing.

**Approval evidence (not production pixel masters):** Project/Library review files `wiki-v2-trading-card-pendant-of-ingwe-description-font-proof.png` (SHA-256 `7d136763380df9eb73b77308e02d8b3c54d2604693d424cbabe15cdb549e81cc`) and `wiki-v2-pendant-of-ingwe-description-font-comparison.png` (SHA-256 `ba96e26e50070904207c1fdb6bd8164df2d4552f5046c1107135d2afad483f95`). The historical-card context proof and blank Amulet class-master test each have zero differences outside the proposed description test region X=[142,920), Y=[1224,1353) on the 1070 × 1470 canvas; the approved title remains pixel-identical to its approved proof. This region was test evidence at the time of the typography approval. The variation-level title and description production masks were subsequently approved on December 24, 2026 and are registered in the [Asset Namespace Standard](wiki-asset-namespace-standard.md#approved-title-and-description-lettering-masks--master-variation-1). Title and description typography are approved for Master Variation #1; other class-master, archive and future text-fitting prerequisites remain subject to the asset inheritance gate.
