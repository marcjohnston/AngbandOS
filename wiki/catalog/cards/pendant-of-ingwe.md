# Pendant of Ingwë — card recipe

Prototype handoff, not production art. The color and 50/50 layout below refer to the current mock. Required production layers, font, renderer, and motion details are not yet locked. Do not delete the existing QA block based on this recipe alone.

[Trading Card Standard](../../../Markdowns/wiki-catalog-trading-card-standard.md) · [Artifact record](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/artifact.txt#L2279-L2291) · [Activation record](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/activation.txt#L790-L798)

```yaml
schema_version: 1
card_revision: 0
release_status: prototype
catalog_identity: vanilla-4.2.6/fixed-artifact/amulet/pendant-of-ingwe
catalog_qa_page_id: 2121
native_source:
  repository: angband/angband
  commit: f3082213b73f3e463e3d0d60bff4b00462beae6e
  artifact: lib/gamedata/artifact.txt#L2279-L2291
  activation: lib/gamedata/activation.txt#L790-L798
visible_copy:
  title: 'Pendant of Ingwë'
  category: 'Fixed artifact · Amulet'
  stat_lines:
    - '+3 Intelligence · +3 Wisdom'
    - '+4 Infravision'
  activation: 'Dispel Evil'
  resistances: 'Resists acid, cold, and lightning'
alt: 'Pendant of Ingwë trading card. Full properties and activation details are in the article.'
design:
  frame_candidate: relic-frame
  ratio: '5:7'
  art_to_panel_candidate: '50:50'
  master_canvas_px: null
  layout_coordinates_px: null
  artwork_crop_px: null
  corner_radius_px: null
  tint_candidate: Malachite Rune
  tint_srgb_candidate: '#3E7A60'
  ink_srgb: null
  type_recipe: null
layers_in_order:
  grayscale_paper: {path: null, sha256: null}
  substrate_tint: {blend_mode: null}
  pendant_art: {path: null, sha256: null}
  engraved_frame: {path: null, sha256: null}
  text: {font_path: null, sha256: null}
  foil: {mask_path: null, sha256: null}
motion:
  applies_to: artwork-and-or-engraving-only
  published_format: animated-webp
  timing_ms: null
  frames: null
  loop_count: null
  sweep_geometry_and_opacity: null
  fallback: static-webp
  reduced_motion: static-webp
build:
  renderer: null
  dependencies_lock: null
  command: null
  webp_encoder_version_and_flags: null
outputs:
  master: {name: wiki-catalog-card-pendant-of-ingwe.png, sha256: null}
  static: {name: wiki-catalog-card-pendant-of-ingwe.webp, sha256: null}
  foil: {name: wiki-catalog-card-pendant-of-ingwe-foil.webp, sha256: null}
qa: {replacement_verified: false, motion_verified: false, promotion: null}
```

The card summarizes the item. Other worn protections, exact recharge and activation behavior, weight, and native generation settings remain in the full Catalog Detail tables.
