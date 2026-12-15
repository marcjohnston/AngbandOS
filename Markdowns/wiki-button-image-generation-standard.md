# AngbandOS Wiki — Button Image Generation Standard

**Status:** Governing workflow, with explicitly unresolved numeric settings below.

## 1. Surgical construction only

Use existing approved artwork and deterministic raster operations. Never regenerate, redraw, restyle, or replace the original frame or parchment. A request to generate a button is not a request for a mockup. Preserve original pixels and work exclusively in lossless PNG. If supplied legacy sources are WebP, decode once to PNG before working; do not treat them as new masters or claim lost detail was recovered. No SVG.

## 2. Source and output mapping

| Label | Original nine-slice basename | Output basename |
| --- | --- | --- |
| Home | wiki-v2-button1 | wiki-v2-button-home |
| Downloads | wiki-v2-button2 | wiki-v2-button-downloads |
| Forums | wiki-v2-button3 | wiki-v2-button-forums |
| Play Now | wiki-v2-button4 | wiki-v2-button-play-now |
| About Us | wiki-v2-button5 | wiki-v2-button-about-us |
| Contact Us | wiki-v2-button6 | wiki-v2-button-contact-us |

Each source requires top-left, top-center, top-right, middle-left, middle-center, middle-right, bottom-left, bottom-center and bottom-right. Follow [asset namespace](wiki-asset-namespace-standard.md). Never substitute another button's slices.

## 3. Assembly

Inspect all nine slices, dimensions, alpha and identity. Stop if missing or inconsistent. Establish target dimensions from approved reference: Home is 151 × 53 pixels; do not assume other widths. Keep corners native size, fit edges only along their respective axes and fill center with original parchment. Avoid interpolation, seams, gaps, overlaps and repetitive artifacts. Keep an unlettered PNG for comparison and preserve source slices.

## 4. Lettering

Use Palatino Linotype at final pixel size; no substitute fonts or stretching rasterized labels. Use true black in both states, as defined in the [color standard](wiki-color-standard.md). Preserve approved Home icon and typography, baseline, alignment and spacing. Do not invent other icons. Downloads is plural. Exact font size, weight, spacing, antialiasing and icon source must be recovered from approved Home assets or confirmed. Do not introduce unapproved intermediate colors; report legacy exceptions instead of silently changing artwork.

## 5. Exterior transparency

The approximate half-brown-intensity cutoff is an asset-specific contour aid, not a global RGB or alpha threshold. Identify the irregular exterior frame contour. Construct a temporary protective barrier mask, closing tiny gaps in the mask without painting repairs onto the artwork. Flood-fill only the exterior connected to the canvas boundary. Protect the entire frame and interior explicitly: light frame pixels must not permit leaks into parchment. Apply the mask to the original assembled artwork, retaining opaque interior and natural irregular outline. Never use global color-to-alpha or rectangular cropping. Inspect magnified and at native size against contrasting backgrounds and Wiki background. Correct leaks before proceeding. Reuse the exact same alpha mask for both states.

## 6. Normal and hover

Produce two precomposed states with identical dimensions, frame geometry, label placement and alpha. Preserve normal frame and parchment. Hover shading uses the medium graphite color explicitly assigned in the [color standard](wiki-color-standard.md) (#A2978C); lettering remains true black (#000000). The color standard is authoritative for these values. Match approved Home hover treatment; exact pixel mapping is not yet recovered. Do not invent percentage darkening, gradients, tints or alternate text colors.

## 7. Masters and publishing

Save lossless RGBA PNG masters: wiki-v2-button-<label>.png and wiki-v2-button-<label>-hover.png. WebP is exclusively a final publishing derivative from approved lossless PNG masters, for file-size reduction. Prefer lossless WebP and preserve dimensions and alpha; never replace masters. Verify canonical Home filename before changing existing references. Use precomposed images for fixed-label navigation, not runtime nine-slice reconstruction. Preserve accessible link names, keyboard focus, responsive behavior, the exact Downloads permalink https://angbandos.skarstech.com/wiki/downloads/ and verified existing Play Now destination. Do not deploy until approved.

## 8. Validation gate

- Verify source mapping, all nine slices, target dimensions and original frame/texture preservation.
- Verify spelling, actual font identity, typography and black lettering.
- Check seams, clipped ornaments, exterior remnants and interior transparency leaks.
- Compare alpha masks pixel-for-pixel; verify interior opaque and exterior transparent.
- Verify visible hover contrast and approved color use.
- Audit PNG colors and alpha against the color standard; report legacy exceptions without unauthorized recoloring.
- Verify WebP dimensions, transparency and visual fidelity; compare decoded visible pixels for lossless derivatives.
- Present both states for approval and record actual settings and checks. Never claim unperformed validation.

## 9. Numeric typography and highlight settings

Recovered original Home instructions: double the original text padding on each axis; enlarge the original hover highlight padding by 50%. These are relative to the respective original padding values, not to each other. The original numeric baselines could not be recovered.

The following are newly selected provisional implementation settings, not verified historical measurements:

| Setting | Value |
| --- | --- |
| Font | Palatino Linotype |
| Font size | 24 px |
| Font weight | Bold (700) |
| Additional letter spacing | 0 px |
| Horizontal text padding | 24 px per side |
| Vertical text padding | 14 px per side |
| Hover highlight horizontal padding | 12 px per side |
| Hover highlight vertical padding | 6 px per side |
| Text alignment | Center measured ink bounds in both axes |
| Text color, both states | True black, per color standard |
| Highlight color | Medium graphite, per color standard |

Measure actual ink bounds of the final label (including approved icon and gap where applicable). Canvas width = ink width + 48 px; canvas height = ink height + 28 px. Highlight width = ink width + 24 px; highlight height = ink height + 12 px. Center highlight behind the label, restrict to interior parchment and preserve frame and alpha. Draw lettering last. Use native font proportions. If these dimensions conflict with the native slice geometry or approved Home reference (151 × 53), stop and reconcile before publishing. Do not claim these provisional settings reproduce the historical Home until verified.

## 10. Unresolved implementation details

Verify the provisional numeric settings against the approved Home masters before production; recover icon source and exact historical hover pixel mapping. The failed Downloads attempt's substitute font, 10% darkening and assumed Home width are not approved defaults. No new images are authorized by this document alone.

## 11. References

- [Color standard](wiki-color-standard.md)
- [Asset namespace](wiki-asset-namespace-standard.md)
- [Visual design](wiki-design-standard.md)
- [Publishing architecture](wiki-content-and-publishing-architecture.md)
- [Source control](github-and-source-control-strategy.md)
- December 15 Home and Downloads discussions and subsequent user clarifications.
