# AngbandOS Wiki — Button Image Generation Standard

**Status:** Governing workflow; approved Home hover reference establishes geometry.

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

Use Palatino Linotype at final pixel size; no substitute fonts or stretching rasterized labels. Use true black in both states, as defined in the [color standard](wiki-color-standard.md). The approved Home reference is text-only. Preserve its typography, baseline, alignment and spacing. Do not invent icons. Downloads is plural. Use the production settings in section 9; exact historical font rasterization is not established. Do not introduce unapproved intermediate colors; report legacy exceptions instead of silently changing artwork.

## 5. Exterior transparency

Use geometry-based transparency masking, not color-based removal. Trace a closed exterior silhouette of the assembled ornamental frame, including irregular corners and flourishes. Define a protective mask that includes the entire frame and parchment interior. Manually correct the contour wherever necessary; light or low-contrast frame pixels must remain protected.

- Never use global RGB, brown-intensity, brightness or color-to-alpha thresholds to decide transparency. An unconstrained color-based flood fill is prohibited.
- If exterior flood fill is used, constrain it to the region outside the closed protective contour. Close gaps in the mask, not in the original artwork.
- Every pixel inside the protected contour must have alpha 255, regardless of RGB value. Only pixels outside the contour may be removed; partial alpha is permitted only along the outermost antialiased silhouette.
- Apply the mask to the original assembled lossless PNG without altering its RGB values. Preserve the original frame and parchment; do not repaint or regenerate missing pixels.
- When the contour is ambiguous, favor pixel preservation over aggressive background removal. Retain a few exterior parchment pixels rather than remove any legitimate frame pixels.
- Reuse the exact same alpha mask for normal and hover states. The hover highlight and lettering must not modify alpha.
- Inspect at native size and magnified against contrasting backgrounds and the Wiki background. Compare the masked unlettered artwork with the original assembly pixel-for-pixel; verify RGB preservation, full opacity throughout the protected region, and no interior holes or leaks. Correct failures before approval.

The revised Downloads buttons approved on December 15, 2026 establish the accepted conservative, manually defined contour approach for all six buttons.

## 6. Normal and hover

Produce two precomposed states with identical dimensions, frame geometry, label placement and alpha. Preserve normal frame and parchment. Hover shading uses the medium graphite color explicitly assigned in the [color standard](wiki-color-standard.md) (#A2978C); lettering remains true black (#000000). The color standard is authoritative for these values. Match approved Home hover treatment; use the rectangular highlight geometry in section 9. Do not invent percentage darkening, gradients, tints or alternate text colors.

## 7. Masters and publishing

Save lossless RGBA PNG masters: wiki-v2-button-<label>.png and wiki-v2-button-<label>-hover.png. Intentional WebP conversion is exclusively a final publishing step from approved lossless PNG masters, for file-size reduction. Platform-imposed PNG-to-WebP conversion on upload is acceptable for references. Use such references for geometric measurements when dimensions are preserved, not as exact palette authorities or replacement masters. Prefer lossless WebP and preserve dimensions and alpha; never replace masters. Verify canonical Home filename before changing existing references. Use precomposed images for fixed-label navigation, not runtime nine-slice reconstruction. Preserve accessible link names, keyboard focus, responsive behavior, the exact Downloads permalink https://angbandos.skarstech.com/wiki/downloads/ and verified existing Play Now destination. Do not deploy until approved.

## 8. Validation gate

- Verify source mapping, all nine slices, target dimensions and original frame/texture preservation.
- Verify spelling, actual font identity, typography and black lettering.
- Check seams, clipped ornaments, exterior remnants and interior transparency leaks.
- Compare alpha masks pixel-for-pixel; verify every protected frame and interior pixel is fully opaque, with partial alpha confined to the outer silhouette. Compare the unlettered masked artwork against the original assembly for RGB preservation; reject any interior pixel loss. Favor conservative contour retention over frame erosion.
- Verify visible hover contrast and approved color use.
- Audit PNG colors and alpha against the color standard; report legacy exceptions without unauthorized recoloring.
- Verify WebP dimensions, transparency and visual fidelity; compare decoded visible pixels for lossless derivatives.
- Present both states for approval and record actual settings and checks. Never claim unperformed validation.

## 9. Approved Home reference and production settings

The user approved the text-only Home hover reference on December 15, 2026. It supersedes earlier provisional bold typography and padding settings.

| Setting | Value |
| --- | --- |
| Home canvas | 151 × 53 px |
| Home visible ink bounds | approximately 52 × 14 px |
| Font | Palatino Linotype |
| Font size | 20 px (reference-based estimate) |
| Font weight | Regular (400; reference-based estimate) |
| Additional letter spacing | 0 px (production default) |
| Home hover rectangle | 73 × 26 px |
| Hover horizontal padding | approximately 10–11 px per side |
| Hover vertical padding | 6 px per side |
| Hover corner radius | 0 px |
| Alignment | Center label and highlight on canvas |
| Text color | #000000 in both states |
| Hover color | #A2978C, authoritative palette |

Use fixed 53 px canvas height and adjust width relative to the Home reference: canvas width = 151 + (new label ink width − 52) px. This preserves approximately 99 px total horizontal clearance, or 49–50 px per side; vertical ink clearance for Home is approximately 19–20 px per side. Highlight width = label ink width + 21 px; highlight height = 26 px. These derived sizing rules are production defaults based on the approved reference, not recovered historical source settings. Preserve native corners and verify fit. Draw the centered rectangular highlight before the black lettering. Normal and hover states must share identical label placement and alpha.

## 10. Verification limitations

The uploaded WebP is valid for geometric reference if not resized. Compression may affect sampled colors and edge pixels; use the exact approved palette instead. Font size and weight are estimates, not recovered source metadata. Validate the actual Palatino Linotype rendering against the approved reference before publishing. No new images or deployment are authorized by this document alone.

## 11. References

- [Color standard](wiki-color-standard.md)
- [Asset namespace](wiki-asset-namespace-standard.md)
- [Visual design](wiki-design-standard.md)
- [Publishing architecture](wiki-content-and-publishing-architecture.md)
- [Source control](github-and-source-control-strategy.md)
- December 15 approved Home hover reference and user clarifications.
