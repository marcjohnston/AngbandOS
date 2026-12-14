# AngbandOS Wiki — Master Color Standard

**Version:** 1.0  
**Status:** Authoritative color standard  
**Source:** Original `Wiki Mock.webp` supplied in the AngbandOS project source (1536 × 1024 reference).  
**Scope:** Wiki only; the separate Game Site remains strictly grayscale.

## Master palette

The original WebP is the sole visual color authority. Previously approved assets and earlier palette definitions are superseded. The following agreed tonal anchors are based on the reference palette presented for approval.

| Role | RGB hex |
|---|---|
| Bright parchment | #FFF8EC |
| Parchment highlights | #F4E8DB |
| Primary parchment | #EADDCF |
| Parchment shadows | #D3C6B8 |
| Light pencil shading | #B7AB9E |
| Medium pencil shading | #968C7F |
| Dark pencil shading | #786E61 |
| Deep shadows | #5A5044 |
| Dark ink | #3C3227 |
| Deepest ink | #21180D |

Use muted, nearly monochromatic graphite-brown on aged ivory parchment. Avoid golden, yellow, orange, amber and saturated reddish-brown casts. Use primary parchment and dark ink as default CSS roles, subject to accessibility contrast requirements.

## Mandatory color workflow

1. Use the original WebP and this palette as generation references; never use a previously generated asset as a replacement color authority.
2. Generate artwork in the established pencil and engraving style.
3. Measure actual RGB values by luminance band, excluding fully transparent pixels. Compare against the master reference and tonal anchors.
4. Where needed, apply deterministic luminance-based interpolation between the ordered palette anchors (using their actual luminances), preserving detail, contrast and alpha. Do not repeatedly regenerate merely to correct color.
5. Recheck RGB distributions and visually compare with the original WebP before presenting artwork for approval. Validate the master before slicing and check derived PNG slices for consistency.
6. Record the source, correction method and validation results. If validation cannot be performed, disclose it; do not claim compliance.

Apply this standard to illustrations, mastheads, frames, buttons, textures and CSS colors. Existing assets require an audit before being considered compliant. Changes to this palette require explicit approval and a version update.

The source WebP is currently supplied in the ChatGPT project; its repository location is not verified. The palette anchors are the agreed values from the preceding discussion; exact sampling masks and band boundaries have not been independently reproduced in this commit.

See [Wiki visual design standard](angbandos-wiki-design-standard.md) for non-color design requirements.
