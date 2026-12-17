# AngbandOS Wiki — Master Color Standard

**Version:** 2.5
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

**Artifact inset green:** `#53634D` (83, 99, 77), approved December 17, 2026. Use this color only for the small faceted inset and the hover background of verified fixed-artifact links in the Angband Catalog table of contents. Use existing pale parchment (`#F2E7DC`) for the hovered link text. The outline and pale facets use the existing palette. This is not a general accent color and does not apply to other navigation, body text, backgrounds, the Game Site, or illustration palettes. The only background exception is the fixed-artifact link hover described above.

## Mandatory restrictions and validation

- Use only the approved discrete colors for new artwork and Wiki CSS; the fixed-artifact marker and link hover share the single scoped exception above. No gradients, continuous tonal ranges or new intermediate source RGB shades. Preserve the documented existing TOC CSS values in the [WordPress Rendering Standard](wiki-wordpress-rendering-standard.md); these are implementation exceptions, not artwork swatches.
- Create shading through pencil strokes, hatching and crosshatching. Button hover uses the medium graphite swatch, not arbitrary percentage darkening.
- All alpha values from 0 to 255 are valid. Prefer partial transparency for new and legacy artwork where it preserves smooth edges, fine strokes or ornaments. Outside the intended artwork, where the surface should show through, the background must be fully transparent. Binary alpha remains acceptable where appropriate; do not force it onto approved artwork. Validate underlying RGB for every nonzero-alpha source pixel; alpha-zero RGB and colors produced by display compositing are exempt.
- For surgical preservation and source formats, follow the [asset standard](wiki-asset-namespace-standard.md). Report existing unapproved source colors; do not silently recolor or degrade approved legacy artwork.
- Validate every nontransparent master pixel against the whitelist and check alpha. Record exceptions and do not claim compliance where validation fails. Audit publishing derivatives for visual fidelity, dimensions and transparency.
- The original Wiki mock is a layout reference, not a color authority.
- Changes to this palette require explicit approval and a version update.

See [button image generation](wiki-button-image-generation-standard.md), [asset namespace](wiki-asset-namespace-standard.md) and [visual design](wiki-design-standard.md) for non-color requirements.
