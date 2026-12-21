# Angband Catalog Trading Card Standard

**Decided:** Catalog trading cards publish as images. Fixed-artifact motion uses animated WebP. The existing Ingwë block is transitional. **Still in review:** final frame proportions, asset masters, animation tuning, class color assignments, and QA rollout. This does not change the global Wiki palette.

## Purpose

A trading card gives readers an at-a-glance view of a Catalog record. The structured article remains the complete, source-verified reference. The card and article should draw their values from the same Catalog record rather than maintaining separate facts.

## Shared components

1. **Neutral texture:** One genuinely grayscale paper-grain master. It contains no hue, title, typography, frame, badge, or illustration. The same master is reused for every hue; do not generate a new background per item. Preserve the lossless PNG master and follow the wiki asset naming standard.
2. **Hue:** Apply the tint separately to the card substrate, not to the illustration or text. Current candidates are antique gold, forest green, slate blue, oxblood, and dusk plum. They are preview options, not class assignments or an extension of the site palette. Final color values, contrast pairs, and any meaning assigned to colors are pending review.
3. **Layout:** Use one rounded 5:7 card frame. Place the art in a distinct upper window, then the item name, source-backed item classification, and selected key details. Use consistent margins and ornaments, and omit number badges or counters entirely, including in the top-right corner. Longer content belongs in the full article, not in smaller, unreadable type.
4. **Art and content:** Keep illustration, texture, tint, frame, and text separately replaceable. Use the existing Wiki illustration guidelines for card art. Keep card text editable in the recipe and render it into the image. Provide useful alt text and put the equivalent facts in the WordPress Catalog Detail tables as selectable text. No fact should be conveyed by decoration, hue, or motion alone.

## Review gate

Compare the neutral swatch and candidate hues using the same Pendant of Ingwë artwork and layout. Check that the title and key facts remain readable on a phone, that classification stays explicit in text, and that the old card remains unchanged until a replacement is approved. Approve final hue values, the master asset and its resolution, the layout, and the WordPress implementation separately.

## Fantasy palette candidates

Comparison set for review. The names are drawn from or adapted from the [native Angband 4.2.6 flavor records](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/flavor.txt). The hex values are design choices, not upstream game colors. Neither the original swatches nor the fantasy options are assigned to item classes.

| Fantasy tint | Proposed hex | Native flavor inspiration |
| --- | --- | --- |
| Rune-Engraved Gold | `#D8B16B` | [Rod: Engraved Gold](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/flavor.txt#L283) |
| Mistletoe Jade | `#829B77` | [Staff: Mistletoe](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/flavor.txt#L180) |
| Mithril Blue | `#8FA9BF` | [Amulet: Mithril](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/flavor.txt#L122) |
| Bloodstone | `#A65350` | [Ring: Bloodstone](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/flavor.txt#L37) |
| Vespertine Plum | `#956982` | [Potion: Vespertine](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/flavor.txt#L362) |
| Dragon Tooth | `#EEE1BD` | [Amulet: Dragon Tooth](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/flavor.txt#L120) |
| Spellbound Amber | `#E0A33F` | [Ring: Amber](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/flavor.txt#L69) |
| Rune-Etched Copper | `#B7734D` | [Wand: Runed; Wand: Copper](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/flavor.txt#L240) |
| Ember Carnelian | `#C66B46` | [Ring: Carnelian](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/flavor.txt#L39) |
| Rhodonite Rose | `#CF8F9F` | [Ring: Rhodonite](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/flavor.txt#L57) |
| Amethyst Ink | `#65456F` | [Ring: Amethyst](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/flavor.txt#L33) |
| Shimmering Lavender | `#AB92C9` | [Potion: Shimmering; Potion: Lavender](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/flavor.txt#L395) |
| Lapis Lazuli | `#40598F` | [Ring: Lapis Lazuli](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/flavor.txt#L48) |
| Cerulean Mist | `#A4CCD9` | [Potion: Cerulean; Potion: Misty](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/flavor.txt#L345) |
| Malachite Rune | `#3E7A60` | [Ring: Malachite](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/flavor.txt#L49) |
| Tidal Aquamarine | `#79BBBE` | [Ring: Aquamarine](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/flavor.txt#L34) |
| Wyrmlight Chartreuse | `#A7B65F` | [Potion: Chartreuse](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/flavor.txt#L350) |
| Obsidian | `#4A4654` | [Ring: Obsidian](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/flavor.txt#L67) |

## Relic Frame concept (not installed)

Borrow the Wiki’s engraved twin rails, interlaced corners, and diamond divider. Give the card its own silhouette with larger elven leaf knots in the upper corners, a shallow pointed arch over the artwork, and quieter lower corner knots. Keep the rails slim, the tint separate, and the grayscale paper and art reusable. Use the fantasy palette as the direction for this prototype, without assigning colors to item classes. In the detail-first revision, use a roughly 45% arched art window and a 55% information panel in the current candidate; the earlier one-third art window was too small. Fit the illustration without distortion; give the title, traits, and activation enough room for legibility at compact size rather than shrinking the type to fit. Test contrast and the legibility of the ornament on the compact article card. The existing site frames and synced trading-card pattern remain unchanged by this mock.

## Reproducible card images

Publish a static WebP for every card and a separate animated WebP for fixed-artifact foil effects. Keep the lossless PNG master and approved, separately replaceable art, grayscale paper, frame, and foil-mask inputs on dev. WordPress derivatives and generative prompts are not masters. Do not regenerate an existing illustration merely to rebuild a card; rendering from the pinned input files must suffice.

Use one versioned Markdown recipe per canonical Catalog identity under [wiki/catalog/cards](../wiki/catalog/cards/), starting with [Pendant of Ingwë](../wiki/catalog/cards/pendant-of-ingwe.md). The fenced YAML is structured render input; prose records decisions and approvals. Record these things for each production-ready card:

- Native source pin and exact records, canonical item identity and article URL, visible copy, accessibility alt text, card/recipe revision, and draft/approved state. Keep sources and copy aligned with the article.
- Master pixel dimensions (5:7), artwork window and crop, panel geometry, frame and text positions, font files or versioned font identifiers and hashes, type sizes, spacing and line breaks. The 50/50 mock is the current visual candidate; approve the exact pixels separately. No numeric corner badges.
- Repository-relative layer paths, content hashes, order, sRGB palette tokens, alpha, and compositing rules. Store a locked renderer, its build command, encoder versions and settings, and expected output hashes.
- For motion, also record the mask, sweep path and angle, range/opacity and blend, frame count, per-frame timing, loop count, and static start/end frame. Preserve lossless PNG frames or deterministic inputs plus the exact command to rebuild them. A generation seed alone does not reproduce art.

For the foil, use a restrained refracted-light pass over the illustration and engraving, not over the lettering. Avoid flashing and an indefinite loop. Provide a still fallback and honor reduced-motion preferences by serving the still image. Verify the actual file served by WordPress still has every animation frame: optimization, alternate sizes, or thumbnails may flatten it. Use the still version for thumbnails. Test small-display legibility, contrast, alpha, and equivalent article text. Never treat a review mock as a production master.

Use the Wiki asset namespace for PNG masters and the same basename for static WebP; append -foil.webp to the motion derivative. Do not remove the existing Ingwë block until the finished image, static fallback, and versioned recipe have been checked on QA. Do not install a new card or promote QA as part of documenting this change.

Implementation reference: [Google's WebP frame-sequence encoder](https://developers.google.com/speed/webp/docs/img2webp).
