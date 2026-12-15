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
- `wiki-v2-button1.webp`
- `wiki-v2-button1-top-left.png`

## 4. Nine-slice image assets

A nine-slice image consists of nine separate raster assets. Each slice must retain the complete source asset basename and append exactly one of the following positional suffixes before the file extension.

| Row | Left | Center | Right |
| --- | --- | --- | --- |
| Top | `-top-left` | `-top-center` | `-top-right` |
| Middle | `-middle-left` | `-middle-center` | `-middle-right` |
| Bottom | `-bottom-left` | `-bottom-center` | `-bottom-right` |

### Example

Source: `wiki-v2-button1.webp`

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

- Use lossless PNG for nine-slice components.
- Preserve original pixels, colors, backgrounds and transparency when slicing.
- Do not regenerate or resample an image merely to slice it.
- Do not use SVG for Wiki image assets.
- Slice dimensions are asset-specific and are not encoded in filenames.

## 6. Validation

Before publishing an asset, verify its lowercase filename, `wiki-` prefix, hyphen separators and correct extension. For nine-slice sets, verify that all nine uniquely named components exist and can reconstruct the original image without gaps, overlaps or pixel changes.

Existing references must be updated alongside any asset renaming. Do not rename deployed assets independently of their references.

## 7. Precomposed button masters and exterior transparency

- Unless a mockup is explicitly requested, modify existing approved artwork surgically; do not regenerate it.
- Assemble the original nine slices into a single raster button at its intended final dimensions, preserving the frame and parchment texture and eliminating visible slice seams. Render the label directly at final size using Palatino Linotype, without stretching the lettering.
- Produce separate normal and hover states. Preserve identical dimensions, frame geometry, label placement and exterior transparency in both states. Use approved palette colors for hover shading.
- Remove pixels outside the frame using approximately half the brown intensity as a visual cutoff. This is an approximate, asset-specific threshold, not a fixed RGB or alpha value. Restrict removal to the exterior; preserve the interior parchment and frame detail. Retain the natural irregular hand-drawn outline rather than forcing a perfectly rectangular silhouette. Inspect the result against the Wiki background and apply the same exterior alpha mask to both states.
- Save the approved normal and hover assets as lossless RGBA PNG masters. Derive deployment WebP files from these masters, preserving dimensions and transparency; never replace the masters with WebP derivatives.
- Use the complete precomposed images for fixed-label buttons rather than reconstructing them with runtime nine-slice rendering. Preserve the accessible link name, destination and keyboard focus behavior.
- The Home button establishes the reference naming pattern: `wiki-v2-button-home.png` and `wiki-v2-button-home-hover.png`, with corresponding `.webp` deployment derivatives.
- Validate both states for legible text, visible hover contrast, matching alpha masks, intact frame details and absence of rectangular exterior remnants or slice artifacts.
