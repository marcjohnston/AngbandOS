# Phase 1I: AngbandOS commands, keymaps, macros and preferences

Static inspection of AngbandOS at `729b0429381acff6dfbaa34eff3832a423e2e1b1`. These results are for AngbandOS UI, not native Angband instructions.

## Commands

Core dispatch matches an enabled configured command’s key to its script. The command-list script displays hard-coded labels, so treat those labels as separate from active bindings until checked. The command reader handles repeat counts before dispatch.

Evidence: [ProcessCommand](https://github.com/marcjohnston/AngbandOS/blob/729b0429381acff6dfbaa34eff3832a423e2e1b1/AngbandOS.Core/Game.cs#L7714-L7744), [repeat input](https://github.com/marcjohnston/AngbandOS/blob/729b0429381acff6dfbaa34eff3832a423e2e1b1/AngbandOS.Core/Game.cs#L10260-L10307), [built-in command list](https://github.com/marcjohnston/AngbandOS/blob/729b0429381acff6dfbaa34eff3832a423e2e1b1/AngbandOS.Core/Scripts/UniversalScripts/ListCommandsScript.cs#L24-L89).

Still to verify: Reconcile displayed versus configured binding tables and check commands by client before publishing a list.

## Keymaps

The current command reader selects original keymap mode; initialization maps the nine numbered directions or wait to built-in actions. The mapping array is serialized with game state. No user-editable general keymap was found in the traced paths. The backslash prompt still reaches the mapping lookup, so do not apply upstream’s bypass instructions here.

Evidence: [original mode and expansion](https://github.com/marcjohnston/AngbandOS/blob/729b0429381acff6dfbaa34eff3832a423e2e1b1/AngbandOS.Core/Game.cs#L10240-L10319), [MapMovementKeys](https://github.com/marcjohnston/AngbandOS/blob/729b0429381acff6dfbaa34eff3832a423e2e1b1/AngbandOS.Core/Game.cs#L10418-L10438), [keymap save](https://github.com/marcjohnston/AngbandOS/blob/729b0429381acff6dfbaa34eff3832a423e2e1b1/AngbandOS.Core/Game.cs#L268-L275), [keymap restore](https://github.com/marcjohnston/AngbandOS/blob/729b0429381acff6dfbaa34eff3832a423e2e1b1/AngbandOS.Core/Game.cs#L545-L553).

Still to verify: Check all settings and command paths for general editing or alternate modes, then reproduce key handling in supported clients.

## Macros

The Web client has 12 editable macro strings, exposed through buttons and Alt+F1 through Alt+F12 when the browser delivers the keystroke. The client translates recognized hex escapes and sends the sequence to a server path that enqueues each character. This is separate from the core keymap table; evidence supports keeping Macros separate for documented Web use.

Evidence: [macro controls](https://github.com/marcjohnston/AngbandOS/blob/729b0429381acff6dfbaa34eff3832a423e2e1b1/AngbandOS.Web/ClientApp/src/app/play/play.component.html#L3-L17), [keydown and macroClicked](https://github.com/marcjohnston/AngbandOS/blob/729b0429381acff6dfbaa34eff3832a423e2e1b1/AngbandOS.Web/ClientApp/src/app/play/play.component.ts#L134-L224), [KeyPressed](https://github.com/marcjohnston/AngbandOS/blob/729b0429381acff6dfbaa34eff3832a423e2e1b1/AngbandOS.Web/Hubs/GameHostHub/GameHost.cs#L295-L308), [Avalonia keyboard translation](https://github.com/marcjohnston/AngbandOS/blob/729b0429381acff6dfbaa34eff3832a423e2e1b1/AngbandOS.Avalonia/MainWindow.axaml.cs#L147-L172), [WPF keyboard translation](https://github.com/marcjohnston/AngbandOS/blob/729b0429381acff6dfbaa34eff3832a423e2e1b1/AngbandOS.WpfNet6/MainWindow.xaml.cs#L360-L465).

Still to verify: Confirm the browser/OS shortcut conflicts, button availability, persistence and behavior in a live game, and separately check desktop clients. Do not promise Web macros on desktop.

## User Preferences

The Web preferences dialog reads and writes font name, font size, and 12 macro definitions using the authenticated account’s preferences endpoint. Server actions use persistent storage under the signed-in user ID. The traced fields do not include a general keymap editor.

Evidence: [preferences dialog](https://github.com/marcjohnston/AngbandOS/blob/729b0429381acff6dfbaa34eff3832a423e2e1b1/AngbandOS.Web/ClientApp/src/app/play/play.component.ts#L227-L258), [Web preferences requests](https://github.com/marcjohnston/AngbandOS/blob/729b0429381acff6dfbaa34eff3832a423e2e1b1/AngbandOS.Web/ClientApp/src/app/play/play.component.ts#L555-L591), [read account preferences](https://github.com/marcjohnston/AngbandOS/blob/729b0429381acff6dfbaa34eff3832a423e2e1b1/AngbandOS.Web/Controllers/Accounts.cs#L515-L549), [save account preferences](https://github.com/marcjohnston/AngbandOS/blob/729b0429381acff6dfbaa34eff3832a423e2e1b1/AngbandOS.Web/Controllers/Accounts.cs#L560-L610).

Still to verify: Test saving and reloading in an authenticated browser. Inventory desktop preferences and distinguish font changes from tile visuals and palette editing.

The ledger now contains evidence for 25 of 112 original destinations. WIKI-RQ-004 now has concrete implementation evidence of a separate Web macro feature; no TOC change is warranted on the assumption that macros are absent. This finding does not verify every client. No source changes or publication.
