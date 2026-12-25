# AngbandOS Wiki — Master Color Standard

**Version:** 2.12
**Status:** Authoritative color standard
**Scope:** WordPress Wiki only. The separate Game Site remains strictly grayscale.

The following ten exact RGB colors are approved for general Wiki use. The original nine swatches derive from the castle pencil illustration approved December 14, 2026. True black and the explicit hover role reflect the December 15 button decisions.

| Color | RGB hex | RGB decimal | Application |
| --- | --- | --- | --- |
| Parchment highlight | #FDF3E8 | 253, 243, 232 | Parchment highlights |
| Light parchment | #F6EBE0 | 246, 235, 224 | Light paper surfaces |
| Natural parchment | #F2E7DC | 242, 231, 220 | Natural paper surfaces |
| Subtle shading | #E9DED3 | 233, 222, 211 | Subtle paper shading |
| Light graphite | #D2C7BC | 210, 199, 188 | Light graphite linework and shading |
| Medium graphite | #A2978C | 162, 151, 140 | Medium graphite; approved button hover shading |
| Dark graphite | #797065 | 121, 112, 101 | Dark graphite linework and shading |
| Deep graphite | #595045 | 89, 80, 69 | Deep graphite linework and shading |
| Deepest shadow | #40372D | 64, 55, 45 | Deepest sepia shadows |
| True black | #000000 | 0, 0, 0 | Button lettering in normal and hover states |

## Fixed-artifact TOC marker exception

**Artifact inset green:** `#53634D` (83, 99, 77). Use only in the small faceted inset of a verified fixed-artifact bullet in the Angband Catalog table of contents. The outline and pale facets use the existing palette.

**Fixed-artifact hover sage:** `#B5BEAB` (181, 190, 171). Approved December 17, 2026 for the fixed-artifact link’s hover background only. Retain the link’s ordinary dark text; do not invert it. Neither green is a general Wiki accent, an illustration color, a trading-card color, or a Game Site color.

## Named-color exception for Catalog item illustrations

An item illustration may use exactly one exception word from the item's displayed name when that word expressly identifies color. A hyphenated term counts as one word. The limit is one name word, not one hue: **Blue** permits a blue tint on the scales of Blue Dragon Scale Mail; **Multi-Hued** permits multiple distinct tints on the scales of Multi-Hued Dragon Scale Mail. Color inferred only from lore, appearance, or effects does not qualify.

**Target approximately 90% color coverage on the part named or implied by the color word, not on the entire illustration.** Use pale or restrained washes over that material without flattening the pencil and charcoal drawing. For scale mail the test region is the scale faces; leave neckline, straps, buckles, waist and hem trim, arm openings, stitching and laces sepia. For a blue-tailed lizard the test region is the tail, not the body. Leave other material and the background outside the exception. Retain clear graphite outlines, hatching, neutral detail and transparent exterior. The remaining area within the target part can carry neutral highlights and overlap shadows.

For quality review, measure visible pixels within a recorded mask of the named part, or report the coverage as a representative sample if the mask is approximate. Exclude unrelated materials and transparent background from the denominator. Count allowed hue pixels against other pixels in that same region; for **Multi-Hued**, count the approved hues together, not 90% per hue. Record the classification method and representative results. Confirm visually at intended Wiki size on parchment that the named color reads first on its intended part and that the trim and linework remain distinct. The 90% figure is an artistic target, not a substitute for that visual check.

For the approved **Multi-Hued** treatment, feather the selected hues together **within each scale**, retaining their identity rather than assigning one solid color per scale. Use tightly interleaved discrete color strokes where practical to achieve the soft visual blend; this scoped treatment does not permit unrelated fills or change the approved RGB set. See the [Illustration Standard](wiki-illustration-standard.md#named-color-interpretation) for the owner’s visual interpretation and acceptance examples.

Use a discrete set of tint swatches and record the exception word and approved RGB values for the asset. The base whitelist still applies outside the target part. Preserve master alpha and validate both transparency and the palette before installing any approved PNG. This illustration exception does not change the general palette, TOC greens, screenshots or Game Site. Trading cards have the separate scoped rule below.

## Trading cards — Master Variation #1

Approved December 24, 2026. Trading cards using Master Variation #1 have their own color authority: the approved master artwork, identified in the project files as `wiki-trading-card-master-variation1.webp`. Preserve its neutral sepia and graphite tonal range and fixed design; the general Wiki ten-color whitelist and discrete-shade restriction do not apply to this card variation. The repository PNG master archival remains to be verified.

Apply the named-color eligibility rule and regional coverage target above to the central item illustration only: exactly one explicit color word in the displayed item name may authorize color; a hyphenated term such as Multi-Hued counts as one word, not one hue. Target approximately 90% of the named or implied material, retaining graphite contours, hatching and neutral highlights. For Multi-Hued, mingle the hues within the named material as described above. Record the exception word, target region, tint swatches and coverage assessment. The named-color exception and its approximately 90% regional target remain unchanged.

### Required single-hue illustration highlight

Effective December 24, 2026, **every trading card must use one additional accent hue by default**, regardless of its displayed item name. This supersedes the former optional-accent rule. Select one meaningful focal material or feature of the central item illustration and highlight it with that hue (for example, an amulet gemstone or the purple eye of the Amulet of ESP). Tonal variations of the selected hue are permitted, but a second discretionary accent hue is not. This required accent is independent of the named-color exception; when the latter applies, its authorized hues and regional coverage remain separate.

Keep the accent restrained, visible and intentional at card display size, with the underlying graphite contours, pencil hatching, shading and neutral highlights intact. Do not tint unrelated portions of the item or use the accent on the frame, masthead, scroll, parchment, plaque or text. The single-hue accent has no mandatory percentage coverage target. Record the selected hue and its RGB swatches or representative tonal range, the intended highlight region, and the visual validation result for every card.

### No-color exception

A fully monochromatic, master-specific sepia illustration is an exception, not a default alternative. A no-color treatment may be proposed when an accent would misrepresent the item, obscure its defining material or detail, or conflict with its established visual identity. Do not invent an incongruous color simply to meet the default requirement. Obtain explicit approval for the particular card (or an explicitly defined class-wide exception) before final acceptance; record the item's identity, rationale and approved exception in its production record. An approved no-color exception uses no discretionary accent or named-color tint; if the item name expressly identifies a color, the exception approval must also expressly waive that named-color treatment. In the absence of a recorded exception, reject an illustration with no accent. Missing or incomplete artwork is not an approved exception.

Keep the frame, masthead, parchment, title scroll, class plaque and description outside the color exception. Preserve approved fixed artwork and validate the item region visually against the master. This card-specific exception does not alter the general Wiki palette, Catalog illustration requirements, TOC colors or Game Site. Existing card artwork is not automatically recolored by this policy.

## Mandatory restrictions and validation

- Use only the approved discrete colors for new artwork and Wiki CSS; apply only the scoped exceptions described above. Named-color exceptions apply only to eligible item illustrations and the scoped trading-card treatment above, not Wiki CSS. No gradients, continuous tonal ranges or new intermediate source RGB shades. Preserve the documented existing TOC CSS values in the [WordPress Rendering Standard](wiki-wordpress-rendering-standard.md); these are implementation exceptions, not artwork swatches.
- Create shading through pencil strokes, hatching and crosshatching. Button hover uses the medium graphite swatch, not arbitrary percentage darkening.
- All alpha values from 0 to 255 are valid. Prefer partial transparency for new and legacy artwork where it preserves smooth edges, fine strokes or ornaments. Outside the intended artwork, where the surface should show through, the background must be fully transparent. Binary alpha remains acceptable where appropriate; do not force it onto approved artwork. Validate underlying RGB for every nonzero-alpha source pixel; alpha-zero RGB and colors produced by display compositing are exempt.
- For surgical preservation and source formats, follow the [asset standard](wiki-asset-namespace-standard.md). Report existing unapproved source colors; do not silently recolor or degrade approved legacy artwork.
- Validate every nontransparent master pixel against the applicable whitelist and check alpha; for Master Variation #1 trading cards, validate against the card-specific rule above instead of the general Wiki whitelist. Record scoped exceptions and do not claim compliance where validation fails. Audit publishing derivatives for visual fidelity, dimensions and transparency.
- The original Wiki mock is a layout reference, not a color authority.
- Changes to this palette require explicit approval and a version update.

See [button image generation](wiki-button-image-generation-standard.md), [asset namespace](wiki-asset-namespace-standard.md) and [visual design](wiki-design-standard.md) for non-color requirements.
