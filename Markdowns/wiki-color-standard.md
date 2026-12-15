# AngbandOS Wiki — Master Color Standard

**Version:** 2.2
**Status:** Authoritative color standard
**Scope:** WordPress Wiki only. The separate Game Site remains strictly grayscale.

The following ten exact RGB colors are approved. The original nine swatches derive from the castle pencil illustration approved December 14, 2026. True black and the explicit hover role reflect the December 15 button decisions.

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

## Mandatory restrictions and validation

- Use only the approved discrete colors for new artwork and Wiki CSS. No gradients, continuous tonal ranges or unapproved intermediate shades.
- Create shading through pencil strokes, hatching and crosshatching. Button hover uses the medium graphite swatch, not arbitrary percentage darkening.
- Anti-aliasing, opacity blending and resampling must not introduce additional colors into compliant PNG artwork. Fully transparent pixels are exempt from RGB validation; use binary alpha.
- Preserve existing approved artwork surgically. Audit legacy source pixels and report exceptions; do not silently recolor or regenerate approved artwork to force compliance.
- All image creation, editing, slicing and masters must use lossless PNG. Intentional WebP conversion is reserved for final publishing derivatives made from approved lossless PNG masters. Automatic platform conversion during upload is acceptable for reference images; use preserved dimensions for geometric measurements, but do not use compressed pixel samples to override the approved palette.
- Validate every nontransparent master pixel against the whitelist and check alpha. Record exceptions and do not claim compliance where validation fails. Audit publishing derivatives for visual fidelity, dimensions and transparency.
- The original Wiki mock is a layout reference, not a color authority.
- Changes to this palette require explicit approval and a version update.

See [button image generation](wiki-button-image-generation-standard.md), [asset namespace](wiki-asset-namespace-standard.md) and [visual design](wiki-design-standard.md) for non-color requirements.
