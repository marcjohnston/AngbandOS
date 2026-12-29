# AngbandOS Wiki Asset Namespace Standard

## 1. Purpose

Establish a consistent filename namespace for all AngbandOS Wiki assets.

## 2. Naming rules

- All filenames and extensions must be lowercase.
- All Wiki asset filenames must begin with the `wiki-` namespace prefix.
- Separate words using a single hyphen (`-`).
- Do not use spaces, underscores, PascalCase or camelCase.
- Use descriptive, meaningful asset names.
- Numeric identifiers may be appended directly to a name, as in `button1` through `button6`.
- When versioning is needed, place the version immediately after the namespace prefix, as in `wiki-v2-button1`.
- Preserve the asset namespace when generating derivative assets.
- This standard supersedes the previous uppercase `Wiki-` prefix convention.

## 3. Filename structure

```text
wiki-[version-]<asset-name>[-<variant>][-<slice-position>].<extension>
```

Bracketed segments are optional. Examples:

- `wiki-masthead.webp`
- `wiki-parchment-background.png`
- `wiki-v2-button1.png`
- `wiki-v2-button1-top-left.png`

## 4. Nine-slice image assets

A nine-slice image consists of nine separate raster assets. Each slice must retain the complete source asset basename and append exactly one of the following positional suffixes before the file extension.

| Row | Left | Center | Right |
| --- | --- | --- | --- |
| Top | `-top-left` | `-top-center` | `-top-right` |
| Middle | `-middle-left` | `-middle-center` | `-middle-right` |
| Bottom | `-bottom-left` | `-bottom-center` | `-bottom-right` |

### Example

Source: `wiki-v2-button1.png`

```text
wiki-v2-button1-top-left.png
wiki-v2-button1-top-center.png
wiki-v2-button1-top-right.png
wiki-v2-button1-middle-left.png
wiki-v2-button1-middle-center.png
wiki-v2-button1-middle-right.png
wiki-v2-button1-bottom-left.png
wiki-v2-button1-bottom-center.png
wiki-v2-button1-bottom-right.png
```

Use `middle-center`, not `center`, and `center`, not `centre`. All nine positions are required for a complete nine-slice set.

## 5. Image format and preservation

- Use lossless PNG for all image creation, editing, slicing and masters. WebP is reserved for final publishing derivatives from approved PNG masters.
- Preserve original pixels, colors, backgrounds and transparency when slicing.
- Do not regenerate or resample an image merely to slice it.
- Do not use SVG for Wiki image assets.
- Slice dimensions are asset-specific and are not encoded in filenames.

### Mandatory lossless WebP policy — December 24, 2026

All AngbandOS WebP assets, including Wiki, game site, trading cards, animated assets and publishing derivatives, must use lossless encoding. Lossy and near-lossless encoding are prohibited. Encode from the approved lossless source, preserve dimensions, exact decoded RGBA values (including transparent RGB), and applicable color profiles. For animation, preserve frame count, decoded composited frames, durations and loop behavior. Inspect the WebP bitstream for lossless VP8L image payloads and compare decoded pixels against the source; reject any mismatch. A quality setting of 100 alone is not evidence of lossless encoding. Validate served WordPress derivatives and disable or correct any processing that introduces lossy WebP.

Audit existing WebP assets; recover authoritative originals and regenerate affected derivatives. Re-encoding a lossy file cannot restore discarded information. Where originals cannot be recovered, retain historical evidence and obtain explicit approval for a new baseline before treating it as authoritative. Preserve existing deployed assets until replacements are verified. The three existing trading cards are historical references pending rebuilding from locked masters under the inheritance gate.

### WordPress installation and image preservation

Give each approved new or edited Wiki image its final namespace-compliant filename and upload the full-resolution lossless PNG to the authorized WordPress Media Library. Use the same asset basename for publishing derivatives and verify the uploaded asset against the approved master. Do not upload Wiki image binaries to GitHub. Separate image source control and archival arrangements are reserved for Marc; do not make GitHub archival a prerequisite for installation. Preserve existing repository images and historical references until explicitly authorized otherwise.

## 6. Validation

Before publishing an asset, verify its lowercase filename, `wiki-` prefix, hyphen separators and correct extension. For nine-slice sets, verify that all nine uniquely named components exist and can reconstruct the original image without gaps, overlaps or pixel changes.

Existing references must be updated alongside any asset renaming. Do not rename deployed assets independently of their references.

## 7. Precomposed buttons

Follow the [button image generation standard](wiki-button-image-generation-standard.md) for construction, typography, transparency, states and validation. The [color standard](wiki-color-standard.md) is the sole palette authority. Fixed-label masters use `wiki-v2-button-<label>.png` and `wiki-v2-button-<label>-hover.png`, with corresponding final WebP derivatives.

## 8. Decorative frame transparency and rendering

Preserve intended alpha in heavy and light frame masters and derived slices. Do not bake parchment into transparent exterior regions. Validate master and final derivative alpha. CSS backgrounds and seams belong to the [WordPress Rendering Standard](wiki-wordpress-rendering-standard.md).

Source slices must reconstruct the original without overlaps or gaps. This asset validation is distinct from browser rendering: see WordPress Rendering for the deliberate browser-only overlap. Keep corners fixed and extend the centered edge and center spans as specified in the [visual design standard](wiki-design-standard.md#13-approved-wordpress-toc-and-frame-rendering-requirements-december-15-2026). Do not modify source slices to implement this overlap. Check all four corners and exterior transparency on QA before publishing.

## Surgical edits and source integrity

Use ChatGPT for approved image work under the [repository strategy](github-and-source-control-strategy.md). For exact preservation use deterministic raster operations or a checked mask. Keep approved masters, native dimensions, and RGB and alpha outside the authorized edit; dimensions may change only when the requested task calls for it. Do not use a lossy derivative as a color authority. Check every output for dimensions, naming, alpha and scope; use the [Master Color Standard](wiki-color-standard.md) for the palette and alpha rules.

## Trading card asset inheritance — mandatory production gate

A master variation is the root of a fixed trading card design. Every class master must be derived directly from its approved master variation, and every individual card must be derived directly from the approved master for its class. Full-card generation is prohibited except when explicitly designing a new master variation. Never substitute a visually similar reconstruction for the actual parent file.

- Class masters: change only class lettering within the existing plaque. Preserve diamonds, plaque geometry and all other pixels.
- Individual cards: change only title lettering, central item illustration and description lettering. Class lettering is inherited without modification.
- Retrieve the actual approved parent before production; if unavailable, stop. Use image generation only for standalone item illustrations, not card assembly. Assemble derivatives using deterministic raster compositing within explicitly defined edit masks. Follow the Master Color Standard for illustration tones and accents.
- Record parent identity and hash, editable masks, dimensions and alpha. Compare the completed derivative with the parent pixel by pixel; require zero RGB or alpha differences outside authorized masks. Inspect the actual result for typography, illustration fit and color compliance. Reject failures before presenting an approval candidate or publishing.
- Preserve the original parent and preserve approved lossless PNG derivatives under the image preservation rules above. Do not treat an unapproved proof as a master.

### Trading card illustration compositing — Master Variation #1

The approved Pendant of Ingwë is the visual reference for solid illustration rendering and natural occlusion behind the title scroll. The item layer must be composited at 100% opacity throughout its solid silhouette, including chains, links and fittings. Transparency is permitted only outside the silhouette, in genuine openings between components, and for natural edge antialiasing. Do not apply artificial feathering, opacity gradients, ghosting or fades to the item itself. Render shading in the illustration's RGB tones rather than by reducing item opacity.

Where an item extends behind the title scroll, use a precise occlusion mask that preserves the original scroll pixels and all other fixed artwork. Preserve original parchment pixels wherever the illustration is absent. Before review, inspect the source illustration alpha and the compositing mask for unintended partial opacity in solid regions, inspect the visible edges and scroll intersection at native resolution, and verify zero changed pixels outside authorized edit masks. Reject faded or abruptly dissolved chains and other item components. This scoped compositing requirement does not change the general Wiki alpha policy or the trading card color exceptions.

### Trading card class-specific geometry — Master Variation #1

Each class must have an approved illustration placement specification before individual card production. Inherit the variation canvas, protected artwork, typography and color rules; do not apply another class's illustration geometry by default. Define class-specific subject bounds, anchor points, orientation, clearance and occlusion masks as applicable. Generate standalone artwork, scale proportionally, and validate placement on the actual class master before assembly. Reject artwork that cannot fit without distortion or unauthorized overlap.

#### Amulet class

Approved placement guide, December 24, 2026. Coordinates are in pixels from the upper-left of the 1070 × 1470 master. Horizontal centerline X=535; left and right chain entry X=220 and X=850 (630 px separation); maximum pendant width and height 560 px each; pendant lower limit Y=1050; approximate clearance above class plaque 65 px. The Pendant of Ingwë is the visual reference. Chain entry points apply to chained amulets; do not invent chains for items whose approved design lacks one. Chain entry Y=370 for both anchors. Use the approved mask registered below; the placement guide alone is not a pixel mask. Other classes require their own approved geometry. The variation-level title and description lettering masks are registered below; other class-specific illustration geometry remains subject to approval. Use the approved Master Variation #1 [title and description typography](wiki-design-standard.md#trading-card-typography--master-variation-1).

### Trading card production asset retrieval

Before individual card production retrieve the approved root master, class master, class illustration/occlusion mask, class geometry and variation typography and color specifications. Record exact available asset locations, dimensions and SHA-256 hashes for each raster asset. Stop production if an asset is missing, hash differs, or required specification is unapproved. Never regenerate or approximate a registered mask.

Amulet mask: [wiki-trading-card-master-variation1-amulet-mask.png](../Images/wiki-trading-card-master-variation1-amulet-mask.png), 1070 × 1470, 8-bit grayscale, binary values 0 (protected) and 255 (editable), 582602 editable pixels, 990298 protected pixels. SHA-256: b47c1314ab89eda03966b2c8d034d623138c649e51f53f04773d5d580f26ee37. Approved for archival December 24, 2026; manually traced contour requires native-resolution edge inspection in the first assembly test. The mask is a control asset, not a display illustration. Root PNG identity and approved production lettering masks are registered below; separate archival arrangements for the root and class master are reserved for Marc. Title and description typography are approved in the Visual Design Standard. Do not treat outstanding requirements as passed.

### ZIP-based production retrieval and root registration — December 24, 2026

Use the Project ZIP archive as the binary retrieval mechanism when direct image uploads are transcoded or repository binary transfer is unavailable. GitHub remains the authoritative registration and standards record; separate image archival arrangements are reserved for Marc. Verify ZIP integrity, exact member name, PNG format, dimensions and SHA-256 before use. Never substitute a direct-upload WebP or silently reconstruct a missing asset. Stop on mismatch.

Approved root: Project archive `wiki-trading-card-master-variation1.zip`, member `wiki-trading-card-master-variation1.png`, RGB, 1070 × 1470, 3562718 bytes, SHA-256 `170dffc1c8c7bfcb98975a25e3908cbb06f7f5c01fad0cf6cfa71f43b483b62d`. Approved at native resolution; no resampling or regeneration. This registered PNG supersedes the historical WebP as production pixel authority. Lossless WebP round-trip tested with zero decoded RGBA differences and VP8L encoding. Separate archival arrangements are reserved for Marc.

Class lettering control: for this root, approved binary mask rectangle X=[388,681), Y=[1143,1188), zero-based half-open coordinates, 13185 editable pixels. Preserve diamonds and plaque outlines. The rectangle is a maximum edit boundary, not permission to replace background texture; change lettering pixels only. Mask approved December 24, 2026. Retrieve from Project archive `wiki-trading-card-master-variation1.zip`, member `wiki-trading-card-master-variation1-class-lettering-mask.png`, 1070 × 1470, 8-bit grayscale, binary 0 (protected) and 255 (editable), 1713 bytes, SHA-256 `1c96c0c1ec6acb483b8f42140d209989764991e3969742e7f002ffb5ade913c2`. ZIP integrity, root hash, mask geometry and binary values verified. Class master approval and pixel-scope validation are recorded below; separate archival arrangements are reserved for Marc. Individual-card rendering must follow the approved typography and production lettering masks; class-master approval does not waive the production gate.

Approved Amulet Class Master — December 24, 2026: Project archive `wiki-trading-card-master-variation1.zip`, exact member `wiki-trading-card-master-variation1-amulet-proof.png` (historical filename retained for retrieval; approved status supersedes proof designation), RGB, 1070 × 1470, 3197395 bytes, SHA-256 `cfd63e8d9cfd4b24159294af84627a9664be63b538758cf218832051dd8c8bff`. Parent is the registered root PNG above. ZIP integrity and member hashes verified; 3972 changed pixels, zero outside the registered lettering mask. Use this class master for future amulet cards; do not use the former WebP class master. Separate archival arrangements are reserved for Marc. Title and description typography are approved in the Visual Design Standard; use the approved production lettering masks registered below. The three existing card references (Amulet of Adornment, Pendant of Ingwë, Amulet of Devotion) are to be reproduced with one jewel accent hue each under the existing Master Color Standard; preserve their historical references until replacements are approved.

### Approved title and description lettering masks — Master Variation #1

Approved December 24, 2026 following the Amulet of ESP lettering dry-run and explicit approval of both editable regions. The two masks are variation-level production control assets in the native 1070 × 1470 coordinate system; 8-bit grayscale, binary 0 (protected), 255 (editable). They do not authorize changing the fixed scroll, plaque, parchment outside actual glyph coverage, or illustration pixels. Generate lettering using the exact approved Visual Design Standard recipes. Require zero changed pixels outside the corresponding mask; reject overflow rather than silently adjusting typography.

| Mask | Registered repository file | Editable pixels | Protected pixels | SHA-256 |
| --- | --- | ---: | ---: | --- |
| Title | [wiki-trading-card-master-variation1-title-lettering-mask.png](../Images/wiki-trading-card-master-variation1-title-lettering-mask.png) | 52855 | 1520045 | `b142e40fbf33d1b5a084b611fa2a989e67c1e9438730c90b3848249bf8e2b924` |
| Description | [wiki-trading-card-master-variation1-description-lettering-mask.png](../Images/wiki-trading-card-master-variation1-description-lettering-mask.png) | 100362 | 1472538 | `88e1fb632eaea150a8895427b4507071f428dde06e784dcd4754562d490639c3` |

The review used the approved RGB Amulet class master, the 76 px title and 33 px three-line description. Both masks have zero overlap with each other and the registered Amulet illustration mask, and the dry-run has zero pixel changes outside their union. The review overlay is approval evidence only, not a production asset. This approval does not establish alternative text fitting, new class geometry, or approval of the final ESP card. Retrieve and hash-check these exact lossless control assets before assembly.
