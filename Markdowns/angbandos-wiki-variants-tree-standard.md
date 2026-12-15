# AngbandOS Wiki — Variants Tree Standard

**Version:** 1.0
**Status:** Approved
**Scope:** Angband Variants Encyclopedia genealogy artwork.

## Governing references

- [Master Color Standard](wiki-color-standard.md) takes precedence for colors and transparency.
- [Wiki Visual Design Standard](wiki-design-standard.md) governs general styling.
- [Angband Flavors](angband-flavors.md) governs historical research and canonical inventory.
- The Angband Variants Tree Infographic Mock.webp is the visual reference for decorative artwork, not an authority for dates, ancestry, routing or colors.

## Historical content

Include Rogue, Moria, UMoria and Angband as historical context, distinguishing inspiration from code inheritance. Include every qualifying variant, including discontinued and experimental variants. Maintain canonical names, initial public release dates, direct parents, fork versions, secondary influences, aliases, status and claim-level sources. Synchronize tree, listing and individual articles; order articles by initial release date. Represent vanilla milestones along the central trunk. Distinguish renames, rewrites, ports and patches from independent forks. Never invent dates or ancestry; unresolved candidates remain in the inventory pending verification. The 115 candidate inventory is provisional.

## Chronological layout

Vertical, oldest at top, newest at bottom. Prominent central Angband trunk, variant families on both sides. Full-width horizontal dotted markers for every year, stronger dotted decade markers, readable left-edge year labels. Uniform chronological scale including empty years; same-year nodes share a band with chronological ordering within it where needed. Expand canvas as needed; dimensions and aspect ratio are outputs, not constraints. No research notes, unresolved lists, statistics, unrelated illustrations or footers. Compact relationship legend permitted when needed.

## Decorative artwork

Grand upper-left fantasy title cartouche with ornamental flourishes, titled “The Angband Variants Tree”; optional mock subtitle “A Historical Genealogy of Angband and Its Descendants”. Use mock-derived engraved decorative cartouches with shaped ends and parchment interiors, not plain geometric boxes or unboxed text. Emphasize roots and major milestones. Palatino Linotype where available; disclose substitutes. Consistent padding, borders and ornaments; expand for long labels. Preserve approved decorative artwork surgically, extracting reusable assets where practical. Fully transparent background outside artwork; no surrounding frame, parchment sheet or gradient.

## Color standard

Master Color Standard v2.2 governs. Tree artwork uses the nine sepia swatches: #FDF3E8, #F6EBE0, #F2E7DC, #E9DED3, #D2C7BC, #A2978C, #797065, #595045, #40372D. True black is designated for button lettering, not required here. Use discrete pencil strokes, hatching and shading; no gradients, intermediate colors, blended shades or partial alpha. Suggested roles: light graphite annual markers, medium graphite decade markers, dark graphite connectors, deep graphite main trunk, deepest shadow labels. Transparent pixels exempt from RGB validation.

## Mandatory connector routing

- Exactly one connector per direct parent-child relationship; consolidate double, triple or multiple redundant paths into one centered connector and arrowhead. Preserve distinct relationships.
- Branches from the same parent share one precisely aligned horizontal trunk wherever possible, with vertical drops. Every trunk must trace to an identifiable parent; no floating trunks.
- Ancestry flows downward only. Horizontal segments may go left or right; no upward detours, loops or backward-in-time ancestry. Arrowheads point down into destination boxes. Resolve date conflicts in inventory.
- Connect at bottom-center of source and top-center of destination wherever possible. Orthogonal routing, consistent corner radii, line weights and arrowheads.
- Solid direct inheritance; dashed documented secondary influence. Dotted year markers are not connectors.
- Avoid crossings; unavoidable crossings use a gap or bridge to distinguish from actual junctions. Mark junctions consistently.
- Never route through labels, cartouches or ornaments. Keep unrelated lines and markers distinguishable.
- Every non-root node must have documented ancestry or distinguished historical influence. No disconnected nodes, unexplained arrows or fabricated links.

## Known mock defects and regression tests

| Defect | Correction |
|---|---|
| Double vertical connectors | Single centered path and arrowhead |
| Triple vertical connectors | Remove redundant paths |
| Offset horizontal branches | Align and share trunk for same parent |
| Upward detour into ToME | Verify parent and reroute downward |
| Orphan trunk above Gumband, DrAngband and JAngband | Verify each parent independently |
| Duplicate or incorrect years and variants | Reconcile canonical inventory |
| Unapproved colors and opaque background | Exact palette and binary transparency without damaging artwork |

Inspect the entire tree, not only reported examples.

## Rendering and maintenance

1. Validate canonical inventory and relationships.
2. Calculate chronological positions and allocate sufficient space.
3. Extract and preserve mock decorative assets.
4. Render labels and connectors deterministically; do not use AI-generated genealogy.
5. Local repairs remove only affected connector pixels, restore transparency or underlying approved artwork, and redraw paths; preserve markers and ornaments.
6. Quantize visible pixels to exact palette and binary alpha; avoid intermediate colors during resampling.
7. Export lossless PNG master. WebP only as final derivative from validated PNG; use lossless encoding where needed.
8. Independently validate master and derivative; retain inventory, renderer and validation results in source control.

## Publication acceptance

- [ ] All qualifying variants accounted for and synchronized.
- [ ] Dates and relationships supported by sources.
- [ ] No duplicate nodes or redundant connectors.
- [ ] No upward routes, orphan trunks, ambiguous junctions or misaligned branches.
- [ ] No overlaps, clipping, collisions or damaged ornaments.
- [ ] Annual dotted markers complete and aligned.
- [ ] Grand upper-left title and decorative cartouches match mock aesthetic.
- [ ] Every visible pixel matches approved palette; alpha only 0 or 255.
- [ ] Lossless PNG master and validated publishing derivative.
- [ ] Visual inspection at native resolution and Wiki display size.
- [ ] Deviations disclosed and approved before publication.

## WordPress presentation

Place in Encyclopedia introductory article with introduction and listing. Fit available width, preserve aspect ratio and transparency; support enlargement and navigation without cropping or fixed master dimensions. Do not alter unrelated Wiki layout or styling.

## Change control

Approved standards require explicit approval and version update. Master color standard takes precedence. A mock is not evidence of historical accuracy or compliance.
