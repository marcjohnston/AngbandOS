# Web Client Regression Checklist

Run these scenarios using a disposable local or QA account and fixture games you can safely delete. Record the code and configuration version, expected behavior, actual result, and evidence. An old slide is a proposed test, not proof that the test passed.

## Create, save, and resume

Create a test game, reach a known state, and save through the normal UI. Confirm the saved entry, reopen it, take a turn, then save again. Verify that the reopened game contains the change and there is no unintended old copy. Compare the actual labels in the tested UI before documenting instructions.

## Unexpected exit and recovery

Try leaving a new game and an existing game partway through as separate tests. Check what the tested build retains or makes recoverable; do not infer all crashes or connection losses are safe. For a supported recovery fixture, verify that recovery creates a new save rather than overwriting a game. Compare the reconstructed state after opening it.

## Watch and replay are different tests

For Live Watch, use a second authorized test session and confirm that display updates follow the player, input stays with the player session, and the spectator view handles the end of the game. In a stored replay, verify the sequence and end state and confirm that the viewer does not create or overwrite a save. The archived Watch slide repeated a new-game save case, so it does not verify spectator behavior.

## Delete safely and record the evidence

Delete only a designated fixture through the normal UI and verify that another fixture survives. Record what happens to associated history or recovery data rather than assuming every related record is deleted. Keep manual browser scenarios apart from REST request fixtures and do not label this source-checked checklist as an executed browser suite.

## Sources and verification

- SourceCommitSha: `c6924e3a2821fca2b2cac20170fc05bda714a844`.
- VerifiedCommitSha: `c6924e3a2821fca2b2cac20170fc05bda714a844`. Source review; no new runtime test.
- [Wiki QA draft](https://angbandos.skarstech.com/wiki-qa/?page_id=4620&preview=true).
- [Web Front-End Test Cases.pptx](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/Documents/Web%20Front-End%20Test%20Cases.pptx)
- [Object Property Design and Binding.pptx](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/Documents/Object%20Property%20Design%20and%20Binding.pptx)
- [home.component.html](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Web/ClientApp/src/app/home/home.component.html)
- [watch.component.ts](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Web/ClientApp/src/app/watch/watch.component.ts)
- [SpectatorHub.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Web/Hubs/SpectatorHub/SpectatorHub.cs)
- [PlayNewGameRunContext.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Web/Hubs/GameHostHub/PlayNewGameRunContext.cs)
- [PlayExistingGameRunContext.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Web/Hubs/GameHostHub/PlayExistingGameRunContext.cs)
- [ReplayGameRunContext.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Web/Hubs/GameHostHub/ReplayGameRunContext.cs)
- [SqlWebPersistentStorage.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.SqlPersistentStorage/SqlWebPersistentStorage.cs)
