# AngbandOS Wiki WordPress Rendering Standard

This standard owns implementation and visual regression checks for WordPress. For the design intent see [Visual Design](wiki-design-standard.md); for page types and editorial requirements see [Publishing Architecture](wiki-content-and-publishing-architecture.md); for navigation hierarchy see [the TOC](wiki-table-of-contents-standard.md). Apply changes only to the requested site and approved scope. WordPress edits and promotion are separate from standards approval.

## Efficient article discovery

Article discovery must return only the metadata necessary to uniquely identify the target article. Use the following lookup order, stopping when the article is uniquely identified on the authorized target site:

1. Reuse a known WordPress page ID from the current conversation or verified context.
2. Consult the existing article ledger when readily accessible.
3. Use WordPress metadata-only search, requesting IDs, titles and URLs; include publication status or hierarchy only when needed to resolve ambiguity.
4. If a full-content search is necessary, filter the tool response programmatically before exposing it to the model. Do not return unrelated article bodies.

Retrieve only the identified article and the fields necessary for the authorized work. Retrieve full raw article content only when necessary; perform deterministic processing and comparisons programmatically where possible, returning only relevant excerpts and validation results. Verify the target identity and preserve existing approval and publication status. Do not introduce a separate index, plugin or database solely for article discovery.

## Shared templates, navigation and component boundaries

- Use shared header, footer, titled article template and template parts where specified. Preserve the approved parchment background in shared surfaces, including footer. Retain breadcrumbs, title, content, optional local headings and related navigation as applicable. Check both landing pages and child or dynamically rendered pages when a shared template changes.
- **Site footer:** The shared `angbandos-wiki-footer` part adapts the [AngbandOS web footer copyright line](https://github.com/marcjohnston/AngbandOS/blob/278fa121dce4ad557b4522e0d5b8c35b2dd274a3/AngbandOS.Web/ClientApp/src/app/footer/footer.component.html). Keep the parchment and use a wrapping, accessible footer navigation for Wiki Home, Play AngbandOS, Downloads, Forums, Source on GitHub, and Contact Us. Play AngbandOS opens the game in a new tab. Keep 2022 as the copyright start year and let the footer display the current year at render time; without JavaScript, show the start year alone. Do not copy the web client's build number into the Wiki footer; the Wiki and game can be deployed independently. Keep per-article Views and date or version metadata in the separate article metadata part.
- Header buttons, in order: **Home**, **Downloads**, **Forums**, **Play Now**, **About Us**. Contact Us remains a page reached from About Us, not a sixth active header button. The artwork may be retained.
- Use approved precomposed normal and hover images, bottom-left masthead positioning above the frame, actionable links with accessible names, and keyboard-visible focus. The [button artwork standard](wiki-button-image-generation-standard.md) owns image assembly and typography. Keep the approved Downloads and Play Now destinations from [Publishing Architecture](wiki-content-and-publishing-architecture.md); verify the applicable QA or production URL and linked page, not just markup.
- Check Wiki search remains in its own frame above Leaderboard. Preserve left TOC, center body, and applicable right-pane cards. Preserve the approved responsive appearance; a layout change needs a separate request.
- Preserve the approved 231 × 303 px frame-six card and 133 px top image when using that card design. The image may fit the window non-proportionally, aligns to its upper edges, and remains underneath the transparent frame. Keep card title, body and button bottom-aligned. Other article screenshots follow their own aspect-ratio requirements.

### Reusable Gutenberg blocks

Use the shared Wiki palette and PNG artwork. Make these blocks available across Wiki sections. Authors can omit or repeat them as needed.

| Block | Treatment |
| --- | --- |
| Adventurer's Tip | Unframed, left-aligned text tip; see the approved tip formatting below |
| Warning | Pencil-drawn skull beside a common mistake or danger |
| Note | Quill and parchment for supporting context |
| Example | Open book for a worked example |
| Keyboard Command | Individually framed keycaps |
| Screenshot | Framed gameplay image with caption |
| Illustration | Borderless sepia pencil drawing |
| What's Next | Short instructional transition; the shared navigation part provides chapter links |

### Right pane

- **On This Page** links to headings generated from the article body.
- **Getting Started with Angband** lists the lessons and screen reference in approved TOC order and highlights the current Page.
- **Related Articles** optionally links to relevant articles in other Wiki sections. Hide the panel when empty.

## Text wrap around floated illustrations

Use **text wrap around a floated image** when a small illustration or control screenshot directly explains nearby prose. In WordPress, place the image and its related paragraphs in one group. Put the image before the text in source order and float it to one side so the lines flow alongside it and resume their full width beneath it. This is not an inline image. Right is the default for small examples; use left if it makes the reading sequence or composition clearer.

- Keep the float within the related paragraph group; clear it before the next heading or unrelated block. In the Shared Titled Article template, use the `angbandos-wrap-block` group and `angbandos-float-right` or `angbandos-float-left` on the Image block. Keep an obvious gap beside the image and leave enough width for comfortable reading.
- On narrow screens, stop floating and stack the image and text in reading order. Keep the image at its intended size where possible, never stretched or wider than the column.
- Use a standalone figure for a wide or detailed screenshot, diagram, table, or large illustration that would leave a narrow strip of text. Preserve the approved image treatment, captions and alternative text. A screenshot of a button is an image, not an interactive button.
- Before release, check that text actually wraps beside the image on desktop, the image stacks on a narrow viewport, and the float does not affect the next heading. Quick Start’s Play New Game example is the reference implementation.

## Approved WordPress TOC and frame rendering

These requirements supersede earlier conflicting interaction or frame styling guidance. Preserve them during content-only changes, template revisions and stylesheet refactoring.

### TOC interaction and geometry

- Section headings use background highlighting only on hover. No hover underline, persistent selection box, selection background or mouse-focus outline. Expanded and collapsed headings use identical styling except for the disclosure arrow. Preserve keyboard-visible focus indicators and semantic navigation state.
- Article links within the TOC retain hover highlighting without underlining.
- Preserve existing horizontal section dividers exactly, including their color, thickness, length and positioning. Do not introduce vertical borders. The approved QA implementation retains the existing divider declaration `1px solid #817A71` and hover background `#D6CBBE`. These are existing implementation values to preserve, not additions to the master artwork palette; do not silently recolor them.
- Use 5px top and bottom padding on each top-level TOC summary and 5px top and bottom padding on its enclosing details element. This provides equal internal highlight padding and equal unhighlighted spacing above and below collapsed headings, without changing the original total vertical spacing. Scope these rules to the TOC.
- In the shared Wiki Table of Contents part (`wiki-shared-toc`), use `.15em` of space before the first row and between rows within each section and nested Catalog class. This matches the Amulets-to-Table of Contents gap (2.4 CSS px at a 16px list font). Do not stack a second gap after a nested list; keep the existing bottom spacing and divider geometry between top-level Wiki sections.
- The TOC grows naturally when sections expand: height auto, no maximum height, visible overflow, no internal scrollbar. The enclosing decorative frame must grow with its content; text must never extend across the bottom frame.

### Full-width title flourish

- The shared **Wiki Title Flourish** part is used by Titled Article, Variant Article, and Catalog Detail between title and excerpt. Its three lossless, alpha-preserving PNGs live under `Images/Wiki/Frames`. The 528 × 26 source is split left 207 px, center 154 px, and right 167 px; joining them at native size reproduces the original pixels.
- Keep the 154 × 26 center unwarped and centered. Only the plain outer rules may change width; their 26 px height is constant. The flourish fills the space beside a floated featured image and the full article header width when no image floats. Do not stretch the whole ornament, change the breadcrumb ornaments, or replace the original source PNG.

### Heavy and light frame rendering

- All decorative frame containers must have transparent backgrounds so the underlying page parchment texture shows through exterior transparent pixels. Do not add solid or translucent parchment fills to the container. Preserve intentional artwork backgrounds and interactive hover fills.
- The heavy nine-slice frame uses a 1px overlap at each adjoining edge to eliminate visible seams caused by independent browser scaling/positioning. Keep corner dimensions and positions fixed; extend horizontal and vertical edge spans by 2px total, centered, and extend the center slice by 2px in both dimensions. Preserve the existing corner-first background layer order and nonrepeating slices.
- QA CSS reference: `--w:calc(100% - 2 * var(--c) + 2px)` and `--h:calc(100% - 2 * var(--c) + 2px)`. Preserve asset-specific corner sizes (42px for the main heavy frame, 28px for the TOC and narrow-screen heavy frames) and existing content padding.
- The overlap is a rendering correction only; do not change, regenerate, or overlap the source PNG slices themselves. See the [asset namespace standard](wiki-asset-namespace-standard.md).

### Regression checks before publishing

- On QA, hover, click, expand and collapse TOC headings; check keyboard focus separately. Verify balanced spacing, unchanged dividers and no persistent mouse selection decoration or underline.
- Expand a long TOC section and confirm the frame follows the content without clipping or internal scrolling.
- Inspect all four corners and edges of each heavy frame at multiple viewport widths and browser zoom levels for white seams or dark overlap artifacts.
- Inspect the exterior of heavy and light frames for uninterrupted underlying parchment texture; confirm that no container background masks transparent asset pixels.
- Verify existing images, links, masthead, buttons, cards, colors and layout remain unchanged outside the authorized scope. Read back saved CSS and distinguish that check from actual browser visual verification. Do not promote QA changes to production without user authorization.

- For permalink changes, follow the [bookmark SLA by environment](wiki-content-and-publishing-architecture.md#bookmark-sla-by-environment). On QA, verify that the sidebar, Table of Contents, breadcrumbs, and affected links go directly to the new URLs; old non-production bookmarks are not an acceptance test. Apply the same direct-link checks when URLs in a production chapter-based section change; old chapter-section bookmarks are not an acceptance test. For an approved production migration in a non-chapter Wiki section, verify that the old public URL returns a 301 and lands on the intended new public article without an avoidable redirect chain.

## Additional acceptance tests

| Change | Check on the affected templates |
| --- | --- |
| Template parts | Check representative landing, article, Downloads and Forums list/detail states. Confirm shared parts, correct links and no missing content or unwanted fallback template. |
| Responsive styling | Check desktop and narrow widths, keyboard reachability, theme headings, readable contrast and scrollable long code blocks. |
| Article components | Verify intentional illustration vs screenshot treatment, alt text, heading anchors, and Previous/Next eligibility. |
| Deployment | Read back changes and state separately what was observed in a browser. Document untested states; never claim that QA or production was updated if only the files changed. |

## Conditional article heading

- Use the shared **Wiki Article Heading** template part (`wiki-article-heading`) in Titled Article. It owns the featured image, native post title, Wiki Title Flourish and excerpt. The former Blank Article layout is provided by Titled Article with the heading disabled; do not create a separate blank template or hardcode article exceptions.
- Use Advanced Custom Fields (ACF) for article metadata and Block Visibility for server-side conditional block rendering. The page Boolean `show_article_heading` defaults to true and is exposed through the REST API. Set it false to omit the heading part without changing the native title or article body.
- QA configuration captured from the Gutenberg editor (ACF 6.8.13.1, Block Visibility 3.8.2): the True condition uses the ACF field key, current-post context and `notEmpty` operator. Verify the field key and plugin compatibility separately in each environment before deployment.

```json
{"blockVisibility":{"controlSets":[{"id":1,"enable":true,"controls":{"acf":{"ruleSets":[{"enable":true,"rules":[{"field":"field_6b2ac9d6f155f","subField":"post","operator":"notEmpty"}]}]}}}]}}
```

- Preserve existing heading styling and text wrapping, including the template-part wrapper in the affected direct-child selectors. Verify both Boolean states, default behavior on existing pages, native title metadata, breadcrumbs, and desktop/mobile appearance before retiring any superseded template.

## Shared article breadcrumbs

- **Presentation owner:** the **Wiki Breadcrumb** template part (`wiki-breadcrumb`). Include it once in Titled Article, Variant Article and Catalog Detail. Maintain type, weight, spacing, separator shape and both end ornaments in this part only, not in copies of template CSS. The decorative article-title divider is separate and must not change with breadcrumb work.
- **Trail owner:** the article's **Wiki Breadcrumb** synced pattern and its `Breadcrumb Trail` override. Keep the verified order from section through any category or chapter to the current article. Link parent crumbs, keep the current page as plain text, and preserve chapter numbers and special cross-listing placement. Do not infer the trail from page hierarchy or hard-code decorative separator graphics in article bodies.
- In titled article headers, the visual and reading order is breadcrumb, title, decorative divider, then excerpt. The shared part moves the existing trail above the title without rewriting its text or links; Titled Article with its heading disabled retains the trail's authored position. With JavaScript disabled, the original trail remains readable at its authored position. The authored ` › ` is the readable fallback without JavaScript or the decorative CSS. No plugin or article-body migration is required for this implementation. Do not decorate text inside links or add a separator before the first or after the last crumb.
- Use the [approved breadcrumb artwork direction](wiki-design-standard.md#breadcrumb-ornaments). Verify a section index, a numbered chapter, a variant and a nested Catalog trail; compare desktop and narrow layouts, link destinations, sidebar state and text fallback. Preserve template/editor HTML and authoring accessibility.

## Fixed-artifact TOC markers

- In the Angband Catalog branch of the shared `wiki-shared-toc` part, mark a verified fixed artifact link row with `aw-fixed-artifact`. The shared CSS renders the faceted jewel in place of the hollow bullet. Its inset span is ornamental and hidden from assistive technology; the link's accessible label adds “fixed artifact.” If clip-path is unavailable the ordinary bullet remains. Forced-colors mode retains the diamond silhouette without relying on green.
- **Fixed-artifact hover:** In `wiki-shared-toc`, use softened sage (`#B5BEAB`) behind marked fixed-artifact links only. Keep their ordinary dark link color on hover, without an underline. In forced-colors mode use the browser’s system highlight and highlight text. Ordinary links and section headings retain their standard shading.
- **Marker alignment:** The faceted diamond stays in the same hanging column as the ordinary hollow bullets and aligns with the first line of the row. Move the outer and inner facets as a unit. At the reference 16px font, the current shared part uses inline start offsets of `-1.16em` for the outline and `-1.08em` for the inset. Use the original green (`#53634D`) only within the inset.
- Classify from pinned native Angband fixed artifact source, never its displayed name, rarity, ego enhancement or generated powers. Use the marker for any cross-index link to the same verified item; a cross-index is not a second article. Leave ordinary items and category/TOC links unchanged. See [marker design](wiki-design-standard.md#fixed-artifact-table-of-contents-marker) and the [palette exception](wiki-color-standard.md#fixed-artifact-toc-marker-exception).

## Shared article metadata

- Use the shared **Wiki Article Metadata** template part (`wiki-article-metadata`) for the divider and metadata row: Views at the left and article dates or applicable version metadata at the right. **Welcome to AngbandOS** uses the same row on the Wiki homepage. Retain existing non-home utility page exclusions, the views counter, and source badges. Follow [Article Versioning](wiki-article-versioning.md#date-based-metadata-all-other-wiki-sections) for authoritative date sources, formatting, draft behavior and the prohibition on fabricated or hardcoded fallback dates. Suppress legacy article-body date notes on date-based articles; do not add date blocks to individual articles. Allow the metadata row to wrap on narrow screens. Verify published and draft previews separately, including browser-local date conversion and preservation of commit-based metadata. Missing draft dates are acceptable under the versioning standard.

## Catalog Detail tables

- **Property / Details** is the default presentation for native Angband Catalog facts. Use an editable Gutenberg Table with the two visible header cells `Property` and `Details`, and the shared class `angbandos-catalog-directives`. Group fields under meaningful article headings such as Item details, When worn, or When activated. Provide the full item reference in these tables; a trading card is optional and only summarizes it.
- Apply the format to individual Catalog records and to substantive class/category facts on overview articles. Browsing links, multi-record comparison rosters, and source lists can retain their best format. Do not stuff a whole roster into one cell, duplicate canonical item pages, or invent properties for absent or internal-only records.
- Trace every fact to the pinned vanilla Angband source. Use player-facing labels, readable units, and clearly distinguish fixed values, rolled values, defaults, and derived behavior. Keep exact source identities and directives in the research tracker. Verify the table headers and existing breadcrumbs in rendered QA pages. A category facts table does not certify the completeness of each record.

## Shared sidebar: FAQ and Latest News

- FAQ shows 5–10 curated question links in editorial order. Link to stable question anchors on the FAQ page; keep answers on that page. Do not use sticky posts for FAQ.
- Latest News lists up to three published posts from the site’s **News** category, newest by publication date, with no sticky priority. Use the target site's own News term ID when migrating. Show an empty state until the first real announcement is published. Do not include general documentation posts, drafts, or sample announcements in the live list.
The sidebar links to the complete FAQ at `/faq/` and to a paginated news archive at `/latest-news/`. The full archive uses the same News category filter and date order as the sidebar.

### Contact Us form

On Wiki QA, the Contact Us page uses Contact Form 7 form `675`. The page-scoped `body.page-id-689 #aw .wpcf7` rules keep the fields in a single column inside the article, independent of the masthead search layout. Use the equivalent page ID when promoting. Keep labels above their controls, give controls visible keyboard focus, and let the message field resize vertically without expanding into the sidebar. This is presentation only; preserve the form, validation, mail recipients and delivery settings.

```css
/* Wiki QA Contact Us: separate this form from the masthead search layout. */
body.page-id-689 #aw .wpcf7 {inline-size:100%;max-inline-size:42rem;margin:0 0 1.5rem}
body.page-id-689 #aw .wpcf7 form.wpcf7-form {display:grid;grid-area:auto;justify-self:stretch;align-self:auto;gap:.9rem;inline-size:100%;min-inline-size:0;margin:0;z-index:auto}
body.page-id-689 #aw .wpcf7 form.wpcf7-form > p {min-inline-size:0;margin:0;padding:0}
body.page-id-689 #aw .wpcf7 label {display:block;color:#40372D;font-weight:600}
body.page-id-689 #aw .wpcf7 .wpcf7-form-control-wrap {display:block;margin-block-start:.25rem}
body.page-id-689 #aw .wpcf7 :is(input[type=text],input[type=email],textarea) {display:block;box-sizing:border-box;inline-size:100%;max-inline-size:100%;min-inline-size:0;min-block-size:2.75rem;padding:.55rem .7rem;border:1px solid #797065;border-radius:.2rem;background:#FDF3E8;color:#40372D;font:inherit;font-weight:400}
body.page-id-689 #aw .wpcf7 textarea {min-block-size:8rem;block-size:9rem;resize:vertical}
body.page-id-689 #aw .wpcf7 input[type=submit] {min-block-size:2.75rem;padding:.45rem 1.15rem;border:1px solid #595045;border-radius:.2rem;background:#E9DED3;color:#000;font:inherit;font-weight:600;cursor:pointer}
body.page-id-689 #aw .wpcf7 input[type=submit]:hover {background:#A2978C}
body.page-id-689 #aw .wpcf7 :is(input,textarea):focus-visible {outline:2px solid #40372D;outline-offset:2px}
body.page-id-689 #aw .wpcf7 .wpcf7-response-output {margin:0;overflow-wrap:anywhere}
```

## Callout formatting

<a id="text-tip-formatting"></a>

Approved 2026-12-27. Use `angbandos-text-tip` asides with 8% black background overlay, no border, 8px vertical and 12px horizontal padding, 24px side margins and 1em external vertical margins. Text is left-aligned, 16px italic in normal body color, line-height 1.15, zero paragraph margins. AngbandOS, Design Opportunity and Defect use their approved rounded-square sepia @OS, hammer and skull warning PNG icons respectively, 24 × 24px inline, 8px right margin, zero vertical margins, `vertical-align:-4px` and a relative `top:-1px` optical adjustment; preserve bottom alignment to the first text line and at least 1px clearance above the next line without increasing line height or paragraph margins, accessible alt text, no visible title or line break; text wraps naturally across the full paragraph width. Tip retains its textual label until its icon is approved. Scope styling to callouts only. Keep tables belonging to a callout inside that same shaded aside, following its icon-led paragraph without a separate passage heading. Use a single continuous table with one header row; do not split records into arbitrary groups or hide them in disclosure controls. Use compact cell spacing (1px vertical padding, zero margins, line-height 1.15), visible 1px cell borders with collapsed borders, and allow horizontal overflow within the callout on narrow screens. Reference: QA Digging and Mining page 1988; hammer media ID 10113, site icon ID 9182; Defect skull media ID 10135 (`wiki-defect-skull.png`), verified on QA Movement page 1868. The icon alignment is controlled centrally by WordPress global CSS: `#aw .angbandos-text-tip p > img:first-child {vertical-align:-4px!important;margin:0 8px 0 0!important;position:relative!important;top:-1px!important;}`. This overrides legacy inline alignment without article rewrites. Other callout styling remains as specified. Desktop QA Digging and Mining verified 2026-12-28: icon bottom and first text line bottom both 23px, clearance to subsequent line 1.39px, line-height and paragraph geometry unchanged.

## Technical Sources spacing

Approved 2026-12-28: the shared Titled Article footer owns the order **Previous/Next → Sources → Related Articles → References → breadcrumb helper → Article Metadata**. Each of Sources, Related Articles and References is an independent shared template part. Hide the whole part, including heading and spacing, when its current-post field is empty; no hardcoded footer headings, lists or per-article presentation overrides in migrated article bodies. The navigation part has no heading of its own and renders only available links.

- **Wiki Article Sources** (`wiki-article-sources`): optional Page WYSIWYG ACF field `article_sources`, one linked source per paragraph with no inline style attributes or heading. QA key `field_6b329985739db`. Render as compact consecutive lines, zero paragraph margins/padding, 1.15 line-height. The final source, always last, is the entire underlined linked commit evidence sentence required by the [Game Reference standard](wiki-game-reference-standard.md#references-related-articles-and-preservation), in a paragraph with class `angbandos-source-evidence`; only this paragraph receives 0.575em top padding. No reader-facing verification/deployment disclaimers.
- **Wiki Related Articles** (`wiki-related-articles`): optional Page WYSIWYG ACF field `article_related_articles`, QA key `field_6b329990739dc`; one wrapping paragraph of verified internal links separated by ` · `, no list bullets, headings, or explanatory prose; 1.15 line-height and zero paragraph margins/padding.
- Both fields are REST/Abilities accessible, optional, and empty by default. Use Block Visibility with current-post nonempty ACF rules (verify keys per environment). A restricted shortcode `[angbandos_article_field name="article_sources"]` or `[angbandos_article_field name="article_related_articles"]` renders only these two names on the queried Page, sanitized with `wp_kses_post`. No hardcoded post IDs. Keep the H2, field rendering, and scoped CSS in the template part.
- **Wiki Article Navigation** (`wiki-article-navigation`): `[angbandos_article_navigation]` derives Previous/Next from the single shared `wiki-shared-toc` part, in its section order. Resolve canonical or preview links to Page IDs, deduplicate, include the section's TOC landing article first in the same reading sequence and exclude cross-section links. Use the current Page's root and immediate same-section neighbors in the complete planned TOC, regardless of editorial approval or publication status; do not cross section boundaries or skip unapproved neighbors. The section TOC article has Next to the first content article and no Previous. The first content article has Previous to the section TOC; only the final article has no Next. On QA, omit a direction only at a true section boundary or if the intended page is missing, private, password-protected, or trashed; omit an empty navigation entirely. Published targets use canonical links. For ordinary unpublished planned articles (draft, pending, or scheduled), render the QA page-ID preview link even for signed-out QA requests, assuming the article will later be approved; WordPress still controls access to preview content. On non-QA sites preserve normal editor-only access to unpublished preview links. Publication automatically replaces the preview URL with the canonical permalink. Automatic proof must verify the full TOC neighbors, not the approved subset, and never publish a draft to make a navigation link work. Render navigation immediately after article content, before Sources, as full-clickable parchment panels with directional arrows, bold underlined article titles, a thin border and visible keyboard focus. Previous is left-aligned in the left column, Next right-aligned in the right column; stack in one column at 700px or less. Use #E9DED3 panel background, #A2978C border, #40372D text, #D2C7BC hover and #595045 focus outline. Suppress shared navigation only as a temporary duplicate-prevention safeguard when an unmigrated article contains a legacy `angbandos-chapter-nav` block. Remove all such blocks from every approved article before declaring the migration complete; preserve any distinct guide link or instructional prose. Future styling, placement and TOC-order changes must flow through the shared part and shortcode, not article-body edits. Verify each migrated article, not just a sample.
- Migration: inventory eligible approved revisions, preserve complete raw body and existing reference field as the recovery baseline, parse exactly the footer blocks and copy content into fields; verify fields, link order, body outside removed footer, and unchanged publication state. When migrating related-list HTML, extract the existing links without losing substantive prose. If parsing is ambiguous, hold that article for proof rather than guessing. Shared presentation must be verified before deleting original body footer segments; verify again after save. Articles not already approved may be migrated at automatic proof; do not publish drafts to test them. Maintain approval history and record a separate presentation-migration fingerprint for the new body and footer fields.
- Validate source line geometry and evidence link, related dot separators, references and navigation on actual desktop/mobile renders, including empty components and first/last article. Movement is the reference layout. The implementation source for the two new shortcodes is `wiki/maintenance/article-footer-shortcodes.php`; new parts are installed on QA, not production.


## Shared article typography spacing

Approved 2026-12-21 on Wiki QA. Ordinary article paragraphs use the site-wide paragraph spacing and line height, including Getting Started and the homepage; do not introduce section-specific overrides. Ordinary topic headings (h2) use 1em above and .25em below, with zero top margin on an immediately following paragraph. Preserve intentional specialized component spacing. The shared Wiki Title Flourish uses 2px top and 10px bottom margins; preserve its 26px artwork height. Keep these rules shared rather than page-specific. Verify desktop and mobile rendering before production promotion.

## Desktop featured image sizing

Approved 2026-12-21 on Wiki QA. In the Shared Titled Article template, use 44% of available article width for the homepage featured image and 32% for other articles on desktop. Neither has a fixed maximum width; preserve image aspect ratio and proportional scaling. Mobile sizing is governed separately and is unchanged by this approval.

## Mobile featured image sizing

Approved 2026-12-21 on Wiki QA. At viewport widths of 700px or less, use 100% of available article width for the homepage featured image and 65% for other articles. Neither has a fixed maximum width. Preserve aspect ratio, center images above the title and disable floating. Preserve the separately approved desktop sizing.

## Featured illustration captions

Approved 2026-12-29. In the shared Wiki Article Heading template part, render the native featured attachment's nonempty Caption field as a semantic `figcaption` inside the featured image figure, below the image. Use the opt-in `aw-featured-caption-enabled` class on the shared featured-image block and the reusable render filter archived in [featured-image-captions.php](../wiki/maintenance/featured-image-captions.php). Do not hardcode page IDs, image IDs or caption wording. Do not render an empty caption or reserve blank caption space. Preserve the figure's approved desktop float and mobile centering. The caption is centered, italic Palatino Linotype at 13px, color `#595045`, with 3px separation above it. The [Illustration Standard](wiki-illustration-standard.md#featured-illustration-captions) owns caption content and editorial acceptance.

## Shared article width and margins

Approved 2026-12-21 on Wiki QA. Use the homepage's shared article content width and horizontal margins for all articles using the Shared Titled Article template, on desktop and mobile. Do not impose section-specific content width restrictions, centering or horizontal margin overrides on ordinary article headers or bodies, including Getting Started. Preserve intentional component-specific spacing and the separately approved featured image proportions. The QA template readback for this approval is `b89c146f7a124ea5d5d71bfe3437e5f4cc84a1a3`.


## Inline article hyperlinks

Approved 2026-12-21. Underline ordinary inline text hyperlinks in Wiki article content in their normal and hover states so readers can identify them without hovering. Retain the existing hover background highlighting and keyboard-visible focus treatment. Apply this consistently through shared article styling on desktop and mobile; do not introduce per-article styling exceptions. This rule does not change TOC navigation, header buttons, or other dedicated navigation components, which retain their separately approved styling.

## Shared article references

Approved compact reference spacing 2026-12-28: zero vertical list-item margins and padding, zero paragraph vertical margins and 1.15 line-height for list items and nested paragraphs. Preserve numbering, font size and horizontal spacing.

Approved 2026-12-22 for Wiki QA. The [Research Standards](wiki-research-standards.md#references-and-bibliography) own citation eligibility, attribution, registry and bibliography requirements; this section owns presentation and WordPress storage.

- Use **Wiki Article References** (`wiki-article-references`) in Titled Article after Previous/Next, Sources and Related Articles and before breadcrumb and metadata parts. The part owns the References H2 and list presentation. Keep technical Sources and Related Articles separate.
- In the AngbandOS Wiki ACF field group, use optional WYSIWYG field `article_references` on Pages, empty by default, REST access enabled and Allow Access to Value in Editor UI enabled. Store ordered-list HTML only, preserving order, inline formatting, links and citation anchor IDs; omit the heading and Gutenberg serialization comments.
- Use Block Visibility on the template-part block with current-post context and nonempty condition. QA field key `field_6b2ae1a10aa2e`; verify per environment.

```json
{"blockVisibility":{"controlSets":[{"id":1,"enable":true,"controls":{"acf":{"ruleSets":[{"enable":true,"rules":[{"field":"field_6b2ae1a10aa2e","subField":"post","operator":"notEmpty"}]}]}}}]}}
```

- Render with native ACF shortcode `[acf field="article_references"]` in a Shortcode block. Never hardcode a post ID. Enable ACF Settings > Features > API & Scripts > Shortcode. On QA the active Code Snippets PHP snippet allows execution outside article content in block themes:

```php
add_filter('acf/shortcode/allow_in_block_themes_outside_content', '__return_true');
```

- Run the snippet on the site front end. Native shortcode access is site-wide, not a field-specific allowlist. QA and production each had one registered administrator when checked on 2026-12-22; anonymous forum submission and shortcode processing were not audited. Reassess before enabling untrusted authoring, registration or shortcode-capable submissions and before production deployment. Do not assume production has QA settings.
- Approved density: three CSS multicolumn tracks above 700px, one at 700px or below. Fill vertically in reading order, column-first, not a row-major grid: a wrapped entry must not create blank rows in neighboring columns. Use native ordered-list items and prevent a reference from splitting between columns. Short lists can occupy fewer than three tracks; preserve ordinary article typography, existing Palatino numerals, underlined links, hover and focus behavior, continuous numbering and intact list entries. Current scoped QA CSS:

```css
#aw .aw-article-references ol{display:block;column-count:3;column-gap:2em;padding-inline-start:1.5em;margin-block-start:0!important}
#aw .aw-article-references li{display:list-item;min-width:0;break-inside:avoid;overflow-wrap:anywhere;margin-block:0!important;padding-block:0!important;line-height:1.15!important}
#aw .aw-article-references li p{margin-block:0!important;line-height:1.15!important}
@media(max-width:700px){#aw .aw-article-references ol{column-count:1}}
```

- Migration: copy the current eligible References list into the field, read back and compare HTML, order, links and anchor IDs; verify rendering before removing the original heading/list. Avoid duplicate anchor IDs in the final article. Preserve unrelated content, publication state and concurrent editorial work. Check populated and empty fields, desktop and mobile layout, numbering, citation navigation and link styling. Do not publish drafts merely to test them.
- QA evidence, 2026-12-28: Chronology page 1648 renders 182 numbered references using vertical desktop columns. The shared footer migration was read back on 13 explicitly approved articles and checked in the authenticated desktop browser, including first and last article boundaries. The mobile screenshot service rate-limited the follow-up capture; the installed 700px responsive rule is present but a fresh visual mobile check remains outstanding. No production deployment is implied.

## WordPress-hosted interactive gallery book

Approved 2026-12-27. The working HTML, CSS and JavaScript of the **Art of AngbandOS** gallery book are owned by the WordPress article's existing sandboxed Custom HTML block; GitHub stores the governing Wiki standards, not duplicate WordPress-hosted demo implementations. Read the current editable article before changing the demo, preserve its surrounding blocks and publication status, and verify the saved block and actual rendered behavior. This storage rule concerns all WordPress-hosted interactive demo implementations, not the AngbandOS application source, unique artwork masters, asset-generation tooling, required runtime dependencies or licensing records. Do not create a repository HTML copy as a preservation step. Remove obsolete duplicate demo HTML and local-only test fixtures once the corresponding WordPress implementation and its dependencies have been verified. Preserve uniquely useful model and illustration source assets and their provenance; do not delete live dependencies. Retrieve only the applicable standard and current WordPress block for routine changes.

- Provide physical paper formats grouped by US, international and finished book trim sizes. Default to 12 × 16 inches, 300 DPI and plain white (#FFFFFF). Use exact millimeter dimensions for ISO sizes; display the rounded target raster dimensions in pixels. PDF page dimensions use 72 points per inch. The page surface and any future PDF overlay use the selected physical aspect ratio; fit artwork proportionally without distortion. The preview frame remains fixed when changing paper size or zoom; normalize the displayed geometry, and do not allocate full-resolution raster canvases merely to show blank paper. DPI changes the target artwork resolution, not the displayed geometry.
- The front and back covers have independent thickness settings, default 5px each. Page thickness and number of pages remain independent. The leather binding/spine occupies the left (bound) edge of the closed book, spans the full closed cover-and-leaf stack depth, and has the same board thickness as the front cover, including subsequent setting changes. The spine folds beneath the hinge on opening; keep normal page turning and full-axis rotation available. Preserve cover artwork and existing zoom/axis controls.
- The right fore edge and top and bottom edges of the paper block are gilded. The left binding is leather, not gold. Page faces remain the selected paper color, including plain white; do not tint the face gold. Render stationary left and right text blocks as solid closed surfaces with continuous gilded fore, top and bottom edges rather than coplanar independently rasterized leaves. Only the actively turning leaf needs separate visible paper geometry and its own gold edges. Prevent white gaps and z-fighting at every rotation and zoom; preserve logical page identity and page artwork overlay geometry. Keep the existing edge overhang and cover separation.
- Use orthographic projection for the gallery book so physically smaller paper cannot appear magnified beyond its cover simply because it is closer to the viewer. Zoom must scale the entire model uniformly on all three axes, including cover, spine and leaf thickness. Isolate and clip the outer viewport without flattening the inner 3D scene, and keep the viewing frame fixed across rotation and zoom. Never render from inside an opaque solid or allow the model to overpaint controls or surrounding Wiki content. For other Wiki 3D demonstrations, use an appropriate physically coherent projection, a camera/framing strategy with safe near/far planes and zoom bounds, watertight solids, stable depth ordering, and independent frame clipping. Rendering quality must be assessed at oblique and extreme angles and zoom, not just front-on.
- Drag action defaults to Turn pages: drag a leaf horizontally across the hinge to control its angle; release past halfway to complete, otherwise return to its original side. Rotate book is the only other drag mode; unlock the desired axes to enable rotation in that mode. Axis locks do not change the selected drag action. A vertical drag rotates around X; horizontal drag around Y or Z. Retain click/tap, Previous/Next, Close and keyboard arrow turns, axis locks, and unrestricted rotations. Cancel an interrupted drag without changing the page.
- Accept using an actual browser: test 100 pages at 2px leaf thickness, confirm the exposed pages are smaller than both covers in the orthographic head-on spread; inspect both fore-edge and spine-side views, front-cover/spine thickness coupling, opening, partial and complete manual turns, X/Y/Z rotation, paper-size/DPI/color independence, and maximum zoom with fixed isolated viewport. Check mobile and desktop layouts; distinguish untested states from verified behavior. PDF loading/rendering is not yet implemented; do not represent the prepared overlay geometry as a working PDF feature.


## Wiki search results

Approved for implementation 2026-12-28. Keep the existing customized Search Results template and shared Wiki header, TOC, sidebar, title flourish and footer. Use the inherited WordPress query and native pagination, title, featured-image and excerpt blocks. The public main Wiki search includes published, non-password-protected pages and posts; exclude plugin products, forum records, attachments and other non-article types without changing their publication status. Preserve WordPress relevance ordering. For each result, show a linked title, existing excerpt, existing featured image if present, dynamic modified date and available actual Post Views Counter count. Omit absent images; do not generate replacements. Use the approved palette, underlined titles, compact spacing, thin graphite separators, and readable responsive typography. Show the submitted search term and native result range/total, and allow another search in the results panel. Highlight terms in existing title and excerpt text only; do not rewrite article content or generate contextual excerpts.

- The result's section label is not the authored breadcrumb trail. Resolve hierarchical Pages using native `get_post_ancestors()` and the published top-level ancestor title; omit the label for a root Page. Resolve Posts from their assigned native categories (including FAQ and News), omitting an absent classification. No category assignment to Pages, duplicate taxonomy, permalink parsing, TOC processing, hardcoded section names or article IDs. Use the native per-request object cache rather than a separate cache or index.
- The narrowly scoped Code Snippets helper is archived at `wiki/maintenance/search-presentation.php`. On QA it is snippet 7, “AngbandOS Wiki – Search presentation”. Use the search template's `aw-search-title` and `aw-search-excerpt` classes to scope render filters; `angbandos_search_summary` reads the inherited main query, and `angbandos_search_empty_art` resolves the configured existing animated and still media attachments through WordPress. Keep the existing animation, still toggle and reduced-motion fallback; resolve attachment URLs dynamically, not absolute environment URLs. The attachment IDs are media references in the template, not section/article mappings; verify in a non-cloned environment. Do not add a fabricated search-page update date.
- Render the search page’s own footer after the result list and pagination (including zero results) using the existing article metadata geometry and responsive date formatting. `angbandos_search_footer` obtains the published and modified dates from the native published `wp_template` record; omit unavailable dates. Search-page views are not tracked by the existing counter, so show `Views: not recorded`; do not fabricate counts. Preserve individual result metadata and the shared article footer implementation. Avoid a duplicate separator at the last result.
- Defer section filtering, custom ranking/title weighting, contextual excerpt generation, sort choices, ACF indexing, terminology synonyms, typo tolerance, autocomplete and a dedicated index. No new plugin, custom plugin, database table, or external service.
- Verify the actual result layout on desktop and mobile, native counts and pagination, page ancestry and post category labels, missing thumbnails, exact-link destinations, highlighted matches, and zero results with the original artwork. Do not modify article records or promote production. QA desktop verified: search `AngbandOS` returns 70 eligible results (page 1 shows 1–10; page 2 shows 11–20), and `archivist` shows a News post; no-result artwork URLs resolved from media. No claim of full catalog coverage or measured query performance.
