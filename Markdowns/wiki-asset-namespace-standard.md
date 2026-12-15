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

## 6. Validation

Before publishing an asset, verify its lowercase filename, `wiki-` prefix, hyphen separators and correct extension. For nine-slice sets, verify that all nine uniquely named components exist and can reconstruct the original image without gaps, overlaps or pixel changes.

Existing references must be updated alongside any asset renaming. Do not rename deployed assets independently of their references.

## 7. Precomposed buttons

Follow the [button image generation standard](wiki-button-image-generation-standard.md) for construction, typography, transparency, states and validation. The [color standard](wiki-color-standard.md) is the sole palette authority. Fixed-label masters use `wiki-v2-button-<label>.png` and `wiki-v2-button-<label>-hover.png`, with corresponding final WebP derivatives.

## 8. Decorative frame transparency and rendering

Preserve exterior transparency in heavy and light frame masters and every derived slice. Verify alpha in the source PNG and final published derivative. Do not replace transparent exterior pixels with parchment-colored pixels, and do not use solid or translucent CSS container backgrounds behind decorative frames.

Source slices must reconstruct the original without overlaps or gaps. This asset validation is distinct from browser rendering: the approved heavy-frame CSS deliberately overlaps adjacent rendered slices by 1px to eliminate seams. Keep corners fixed and extend the centered edge and center spans as specified in the [visual design standard](wiki-design-standard.md#13-approved-wordpress-toc-and-frame-rendering-requirements-december-15-2026). Do not modify source slices to implement this overlap. Check all four corners and exterior transparency on QA before publishing.
