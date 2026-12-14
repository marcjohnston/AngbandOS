# AngbandOS Wiki — Master Color Standard

**Version:** 2.0  
**Status:** Authoritative color standard  
**Source:** Castle pencil illustration supplied December 14, 2026; nine swatches explicitly approved as the replacement palette.  
**Scope:** Wiki only; the separate Game Site remains strictly grayscale.

## Exclusive master palette

Only the following nine exact RGB colors are permitted. This palette supersedes every previous palette, including the original Wiki Mock.webp color standard.

| Role | RGB hex | RGB decimal |
|---|---|---|
| Parchment highlight | #FDF3E8 | 253, 243, 232 |
| Light parchment | #F6EBE0 | 246, 235, 224 |
| Natural parchment | #F2E7DC | 242, 231, 220 |
| Subtle shading | #E9DED3 | 233, 222, 211 |
| Light graphite | #D2C7BC | 210, 199, 188 |
| Medium graphite | #A2978C | 162, 151, 140 |
| Dark graphite | #797065 | 121, 112, 101 |
| Deep graphite | #595045 | 89, 80, 69 |
| Deepest shadow | #40372D | 64, 55, 45 |

## Mandatory restrictions

- Use only these nine discrete colors. No additional colors, gradients, continuous tonal ranges, interpolation, blended colors, or intermediate shades are permitted.
- Create shading and detail using discrete palette colors, pencil strokes, hatching and crosshatching.
- Anti-aliasing, opacity blending and resampling must not introduce additional colors into delivered artwork. Fully transparent pixels are exempt from RGB validation; use binary transparency where needed to avoid blended shades.
- Use lossless PNG for artwork. The original Wiki Mock.webp remains a layout reference, not an alternative color authority.

## Mandatory color workflow

1. Use the exact nine-color palette for all generation and design work.
2. Generate artwork in the established pencil and engraving style.
3. Quantize artwork to the nine exact RGB values if necessary, without interpolation or gradients.
4. Validate every nontransparent pixel against the nine-color whitelist. Reject assets containing any other RGB value or partial alpha. Validate master images before slicing and validate derived PNG slices independently.
5. Record validation results; if validation cannot be performed, disclose it and do not claim compliance.

Apply this standard to illustrations, mastheads, frames, buttons, textures and Wiki CSS colors. Existing assets require an audit before being considered compliant. Changes require explicit approval and a version update.

The nine values are the user-approved swatches from the preceding discussion; exact sampling methodology has not been independently verified.

See [Wiki visual design standard](angbandos-wiki-design-standard.md) for non-color design requirements.
