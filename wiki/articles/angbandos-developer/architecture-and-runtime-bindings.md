# Architecture and Runtime Bindings

AngbandOS separates shared game rules from the hosts that display and run them. The engine constructs games, runs turns, restores saved state, and replays recorded inputs. Avalonia and the Web host are different ways into the same engine, not different copies of the rules.

## Where to make a change

Put game-independent mechanics in Core, describe configurable content in the configuration records, provide definitions in a GamePack, and leave input, rendering, and account integration to the host. The Web service holds active games; the browser uses different connections for commands, listings, watching, messages, and chat. A spectator follows a running session but does not become its player.

A compiled package can supply typed definitions. JSON carries configuration values and named references to behavior the engine already implements; it is not a way to ship arbitrary C# functions. The reviewed Web controller serializes a configuration with its property names and tuple fields preserved.

## Construct definitions, then bind references

A singleton here is a definition shared within a game repository, not a process-wide global shared by every player. The assembly route discovers system definitions; the configuration route constructs entries from typed records. Keys identify definitions within typed collections. These keys are not interchangeable with display labels.

Create and register definitions before resolving cross-references. A configuration-backed definition must provide the constructor expected by the repository, taking the game and its configuration record. If a reference fails, check the target collection, registered abstraction, exact key, and constructor before modifying the caller. Test initialization of the intended configuration, not just the declaration.

## An item and its definition have different lifetimes

An individual item has mutable state such as its effective attributes, stack count, inscription, and charges. The save code records that state and preserves its links to factory and artifact definitions. Do not assume all shared definitions are immutable: item factory state can include awareness and flavor, and a fixed artifact can have a count. By contrast, an item enhancement can build its attributes without persisting its own bag.

## What the original diagrams explain

The design diagrams distinguish new game, restore, stored replay, live watching, and input buffering. Treat them as maps of responsibilities, not as a current list of URLs, interfaces, or signatures. Use the runtime source for the exact construction and binding sequence.

## Sources and verification

- SourceCommitSha: `c6924e3a2821fca2b2cac20170fc05bda714a844`.
- VerifiedCommitSha: `c6924e3a2821fca2b2cac20170fc05bda714a844`. Source review; no new runtime test.
- [Wiki QA draft](https://angbandos.skarstech.com/wiki-qa/?page_id=4617&preview=true).
- [AngbandOS Project Structure.pptx](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/Documents/AngbandOS%20Project%20Structure.pptx)
- [Object Property Design and Binding.pptx](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/Documents/Object%20Property%20Design%20and%20Binding.pptx)
- [Singletons Design.pptx](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/Documents/Singletons%20Design.pptx)
- [GameServer.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Core/GameServer.cs)
- [SingletonRepository.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Core/SingletonRepository.cs)
- [Program.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Web/Program.cs)
- [GamesController.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Web/Controllers/GamesController.cs)
- [watch.component.ts](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Web/ClientApp/src/app/watch/watch.component.ts)
- [Item.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Core/Models/Item.cs)
- [ItemFactory.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Core/Singletons/ItemFactory.cs)
- [ItemEnhancement.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Core/Singletons/ItemEnhancement.cs)
- [FixedArtifact.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Core/Singletons/FixedArtifact.cs)
