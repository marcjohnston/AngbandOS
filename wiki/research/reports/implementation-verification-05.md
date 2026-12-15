# Phase 1I: AngbandOS Web scope and remaining browser topics

The approved TOC is now eight sections. This pass synchronizes the original 112 research IDs to the new terminology without expanding implementation verification to history or variants. AngbandOS Web is browser-only; Angband Catalog is active and native-only. Candidate mapping counts and the earlier Excel snapshot did not change.

Static inspection of AngbandOS at `e2561327f32da7812f68aa7d0bd98072c6c999db`. A checked code path is not a live browser test.

## Colors

The canvas converts engine foreground and background color enums to its own RGB palette. The traced play preferences expose fonts and macro slots, not a palette editor. Do not adapt native Angband's palette-editing instructions without a corresponding Web control.

Evidence: [RGB palette](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Web/ClientApp/src/app/modules/colors-map/colors-map.module.ts#L1-L39), [foreground/background rendering](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Web/ClientApp/src/app/modules/html-console/html-console.module.ts#L224-L234), [Web preferences fields](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Web/ClientApp/src/app/play/play.component.ts#L227-L252).

Next: Check browser contrast and any other player-facing Web color controls before documenting palette edits.

## Customization

The Web dialog offers font fields and 12 macros. Retrieved font values are stored in the preference object, but canvas construction and resize each apply a fresh default configuration; no call applying the saved font values was found in this component. Do not promise a working in-game font selector without reproducing it.

Evidence: [preferences form inputs](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Web/ClientApp/src/app/play/play.component.ts#L227-L252), [setUserPreferences](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Web/ClientApp/src/app/play/play.component.ts#L269-L308), [canvas creation](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Web/ClientApp/src/app/play/play.component.ts#L465-L473), [canvas reset](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Web/ClientApp/src/app/play/play.component.ts#L543-L551), [default configuration](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Web/ClientApp/src/app/modules/html-console/console-configuration.ts#L1-L10).

Next: Try settings and reload in Web; distinguish controls that save from settings that change appearance.

## Subwindows

Show Messages opens a separate browser window for the current connection. The menu displays Inventory, Character, Monster Knowledge and Statistics buttons without click bindings in this template. Native Angband subwindow layout instructions are not applicable to this Web screen.

Evidence: [Web menu](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Web/ClientApp/src/app/play/play.component.html#L20-L34), [openMessagesWindow](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Web/ClientApp/src/app/play/play.component.ts#L460-L463), [messages window component](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Web/ClientApp/src/app/messages-window/messages-window.component.ts#L135-L160).

Next: Open Messages in a live Web session; check popup blocking and message pagination. Do not list unbound buttons as working features.

## Targeting

Browser key handling forwards ordinary characters and converts directional keys. At the aim prompt, * opens the selector, 5 reuses an existing valid target, and Escape can cancel. In the selector, t chooses an eligible monster and l chooses a location. Monster targeting requires visibility and a projectable path and is blocked while hallucinating. No visible play-canvas pointer-targeting binding was found.

Evidence: [browser input translation](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Web/ClientApp/src/app/play/play.component.ts#L72-L132), [play canvas markup](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Web/ClientApp/src/app/play/play.component.html#L19-L34), [GetDirectionWithAim](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L11533-L11592), [TargetSet](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L11595-L11691), [Targetable](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L11796-L11814).

Next: Run Web checks for focus, cancel/reselect, target movement and display hints; keep projectile eligibility mechanics in the separate Game Reference article.

## Visuals

The play renderer paints text glyphs and separate background colors. The Web console configuration declares 80 columns and 45 rows for the full console, not the dungeon map dimensions. Renderer measures glyphs and chooses a fitting size. The hub SetBackground handler is empty here; do not present desktop backgrounds or upstream tiles as working Web options.

Evidence: [console hub drawing](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Web/ClientApp/src/app/play/play.component.ts#L315-L329), [Web console dimensions](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Web/ClientApp/src/app/modules/html-console/console-configuration.ts#L1-L10), [fit canvas to container](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Web/ClientApp/src/app/modules/html-console/html-console.module.ts#L123-L171), [glyph rendering](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Web/ClientApp/src/app/modules/html-console/html-console.module.ts#L201-L234).

Next: Verify responsive behavior and what visual settings the Web player can actually change. Do not substitute Game Designer color controls for player preferences.

All nine AngbandOS Web destinations now have at least one checked claim. Across the ledger, 30 of 112 destinations have evidence; the findings do not make those articles publication-ready. No game code, WordPress, TOC, workbook or mapping edge changed.
