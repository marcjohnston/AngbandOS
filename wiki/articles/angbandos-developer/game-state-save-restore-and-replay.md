# Game State, Save, Restore, and Replay

A save is a snapshot to resume. A replay starts from initial state and applies recorded inputs in order with replay seed checks. Live Watch follows an already-running session. Treat these as separate paths when designing or testing a change.

## Write state deliberately

Named values, collections, shared references, and derived objects need different representations. A dictionary state bag carries named entries; a reference bag carries identity, and a derived-object bag carries information needed to resolve the derived type. Shared objects must stay shared after restore, and temporary state does not automatically belong in the save.

Follow the current neighboring type’s explicit save and restore code rather than using old examples as a blanket rule. Keep established field keys stable, differentiate optional and required entries, and do not use an unrelated value as a fallback for a malformed record.

## Restore in stages

The restore context carries both a map of object identifiers to hydrated instances and a map to saved records. Subcontexts share those maps. If multiple paths refer to the same object, the result should point to one restored instance, not separate objects that happen to match in value. Configuration definitions load and bind through their own repository path; individual monsters and items represent saved runtime state.

Check a simple value, a known shared reference, an object whose derived type matters, and a missing or invalid key. The deck’s older signatures describe concepts, not the current API.

## Verify a same-build round trip

In a disposable local or QA game, save at a known location, restore in a fresh game server, compare durable player and world fields, and check a shared reference by identity. Advance one turn and verify a second save. For replay, compare recorded input and seed checkpoints and confirm that viewing does not overwrite the save. Recovery is separate and should yield a new save. A same-build fixture is not evidence that saves or replays work across different engine or configuration versions.

## Sources and verification

- SourceCommitSha: `c6924e3a2821fca2b2cac20170fc05bda714a844`.
- VerifiedCommitSha: `c6924e3a2821fca2b2cac20170fc05bda714a844`. Source review; no new runtime test.
- [Wiki QA draft](https://angbandos.skarstech.com/wiki-qa/?page_id=4618&preview=true).
- [Serialization and Deserialization with the Game State Bag.pptx](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/Documents/Serialization%20and%20Deserialization%20with%20the%20Game%20State%20Bag.pptx)
- [Object Property Design and Binding.pptx](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/Documents/Object%20Property%20Design%20and%20Binding.pptx)
- [SaveGameState.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Core/GameStateBag/SaveGameState.cs)
- [RestoreGameState.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Core/GameStateBag/RestoreGameState.cs)
- [DictionaryGameStateBag.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Core/GameStateBag/DictionaryGameStateBag.cs)
- [ReferenceGameStateBag.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Core/GameStateBag/ReferenceGameStateBag.cs)
- [DerivedObjectGameStateBag.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Core/GameStateBag/DerivedObjectGameStateBag.cs)
- [SingletonRepository.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Core/SingletonRepository.cs)
- [ReplayGameRunContext.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Web/Hubs/GameHostHub/ReplayGameRunContext.cs)
- [implementation-verification-39.md](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/wiki/research/reports/implementation-verification-39.md)
