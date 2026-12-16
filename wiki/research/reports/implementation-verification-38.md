# Phase 1I implementation verification 38: current AngbandOS binary save format

Pinned AngbandOS source: `be3546f6617cae9e893ebe386947e7779d7cb9ed`. See the [binary runtime results](angbandos-binary-save-verification.json) and [article verification ledger](implementation-verification-ledger.json).

**What the default path does.** `GameServer.SaveGame` and `LoadExistingGame` use `BinaryGameSerializer`. `GridTile` creates a sequential dictionary with its eight packed flags at ordinal zero. That writer emits tag 9 and no text labels; its reader reconstructs numeric labels, and `RestoreGameState` asks for the first value by ordinal. The writer label is `bools` and the reader requests `TempFlag`, but this mismatch does not itself make the default sequential path fail.

**Actual isolated runtime.** The pinned C# binary serializer and dictionary/value implementations, compiled locally with .NET 6, round-tripped every possible eight-bit payload (256/256), a neighboring integer, and the ordinal keys. One explicit named tag 10 negative control accepted the stored name and rejected the mismatched name. No account, production save, endpoint, or game code was touched.

**Actual tile round trip.** A separate test built the unmodified AngbandOS core and used the serializer selected by an initialized GameServer. With the tile's existing background object registered in the fixture's identity map, an actual GridTile restored all eight flags (10100101) and both neighboring integer fields (93 and 41). The named-mode control rejected TempFlag in the real tile constructor.

**Limit.** These are component tests, not a complete active-character save. An attempt to save before play had zero initialized map rows and hit a null string; it is not evidence about player saves. Keep the article partial until the full current save/restore result is evaluated. Do not infer compatibility with older formats or the deployed Web persistence setup.
