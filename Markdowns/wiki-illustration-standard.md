# AngbandOS Wiki — Illustration Standard

**Version:** 1.1  
**Scope:** Original Wiki illustrations, including Catalog item art. Not gameplay screenshots, trading cards, decorative UI assets, or the separate Game Site.

## Linework and composition

Use Leonardo da Vinci–inspired pencil-and-charcoal line art: a hard-pencil look, short crisp strokes, and dark contrast from closely spaced hatching and crosshatching. The approved lantern study is the reference for line quality, not for composition. Draw clean, readable contours, including around openings. Do not leave errant construction strokes or outlying hatching, diffuse charcoal smudges, thick digital fills, or glossy rendering. Use a cast shadow only when the subject needs one, and keep it distinct from the silhouette. Technical illustrations should prioritize clarity. Choose a subject that explains the page instead of competing with its text.

Each illustration should have its own drawing by default. Approved reuse is limited to the shared Table of Contents illustration on pages labeled **Table of Contents**, and the **Blue Dragon Scale Mail / Multi-Hued Dragon Scale Mail** pair, which may share this particular underlying armor drawing. The recolor does not authorize reusing other illustrations.

## Named-color interpretation

The [Master Color Standard](wiki-color-standard.md#named-color-exception-for-catalog-item-illustrations) owns the palette and which exception words are permitted. The exception is **one word**, not necessarily one hue: **Multi-Hued** counts as a single hyphenated word. Do not infer an exception from lore or mechanics.

1. Identify exactly what the color word modifies. Measure **the scales**, not the whole suit, for dragon scale mail, and **the tail**, not the whole lizard, for a blue-tailed lizard. Do not tint unrelated materials. On scale mail the neckline, straps, hardware, arm openings, stitching, lacing, and hem stay sepia.
2. **Target approximately 90% of the named region**, counting the permitted hues together. This is a target, not a demand to tint every pixel or a pass merely because a hue exceeds 50%. Keep the pencil texture, dark edges, and some neutral highlight and overlap detail. In the Blue Scale Mail study, the near-90% proof was the preferred direction over the restrained majority proof. Its sampled scale area was 87.1% blue; its sample chest scale was 93.5%. Those measurements describe the proof, not requirements for each individual scale.
3. **Multi-Hued means the colors mingle within each scale.** The approved interpretation blends recognizable russet, old gold, leaf green, slate blue, and violet on each individual scale, like color play in an opal. Feather the pigments organically so there are no distinct internal borders. Vary where the colors appear so the scales do not look stamped with the same rainbow. Do not assign one color per scale, arrange hard bands or patches, or blend the pigments until they collapse into one muddy color. Soften the color transitions only: the outlines, hatch marks, edges of neighboring scales, and sepia details remain sharp. This is narrowly scoped to the approved Multi-Hued treatment, not a general exception for heavily blended shading or gradients elsewhere.

## Featured illustration captions

- Give each new featured illustration a concise caption identifying what the drawing represents and, when useful, its connection to the article. Prefer one short sentence; do not restate the article title or introduce unsupported mechanics.
- Store the caption as editable text in the native WordPress media Caption field, separate from the PNG and the accessibility alt text. Do not rasterize lettering into the artwork or add an article-specific caption block. Reused illustrations share the same media caption.
- Use the shared heading template for presentation under the image. Follow the [WordPress Rendering Standard](wiki-wordpress-rendering-standard.md#featured-illustration-captions); an empty caption must remain invisible without a placeholder or extra space. Add captions to existing illustrations as they are reviewed; do not regenerate approved art to add a caption.
- Include the caption in the illustration acceptance check at article size on desktop and mobile.

## Production brief and acceptance

- Specify the subject, viewpoint, crop, intended display size, key details, and any approved drawing to preserve. For a recolor, name the region being changed and the parts that must stay untouched.
- Request a full-resolution transparent PNG for borderless illustrations. Do not bake in paper or a matte. Exterior space and openings must show the page parchment underneath. Keep intentional fine edge alpha and avoid stray colored or opaque fringes. A full-background image needs an explicit brief.
- At full size, inspect the silhouette, holes, hatch marks, color placement, and alpha. At intended article size over **actual Wiki parchment**, hide the title and see whether the named color reads first in the correct part. For Multi-Hued, inspect an individual scale as well as the whole item: the individual hues should remain recognizable inside that scale without hard borders. A figure near 90% does not rescue a visually incorrect treatment.
- For a numeric check, mask the named region, or label an approximate mask as a representative sample. Count pixels matching the permitted hues over counted visible pixels in that region. Exclude transparency and unrelated material. Record the mask or sample locations, hue-classification method, and coverage; use the same method when comparing revisions. Keep exact palette and alpha validation as separate checks under the Master Color Standard.
- Use the [Asset Namespace Standard](wiki-asset-namespace-standard.md) for naming, preservation, and repository handoff. Keep the PNG master lossless and full resolution; change its display size in the layout, not the master. If a first pass fails, correct the brief or reference and check again before batch commit or installation. An approved art direction is not evidence that a file passed production checks.

See the [Visual Design Standard](wiki-design-standard.md) for where illustrations fit in the Wiki layout.
