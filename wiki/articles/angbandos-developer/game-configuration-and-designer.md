# Game Configuration and the Designer

The editor consumes configuration values and metadata describing those values. The values specify a game design; metadata tells the editor which control to display, what a property means, and which collections or keys it can reference. The tree and detail panel select both together.

## Add or change a property

Use the collection annotation for a top-level collection and the property annotation for other fields. Give the complete C# type where the generator requires it, including tuple shape, arrays, and nullability. A tuple annotation refers to a literal tuple member name. A foreign key points to a specific collection and selects a stable key, not a display label. Keep labels for nullable states on nullable fields.

Check the corresponding configuration record and runtime binding. Test the default, a supplied alternative, and omission where permitted. If an editor label is accurate but the engine ignores the value, record that limitation instead of inferring behavior from the label.

## Regenerate metadata, not game values

The scaffolder begins with GameConfiguration, walks annotated settable properties and collections, validates foreign collections, and emits metadata classes. Generated fields should come from the annotations rather than hand edits. Use only the designated generated-output folder; the generation path can delete and recreate that folder. Check the diff and keep it away from source and live data.

## Inventory vocabulary

Equipment holds worn or wielded items; Backpack holds carried, unequipped items. A container is a logical location and a slot is an individual position in it. Digging, Melee, and Ranged can be understood as wielding roles. The early slide examples of extra equipment positions describe a vocabulary, not a claim that every proposed slot shipped. Carried ammunition is not evidence of a dedicated quiver.

## Values, functions, and change tracking

Typed values and calculated functions are separate. A derived function uses its inputs to compute a result; the relevant change tracker determines when an update is surfaced. Test a changed dependency and the resulting notification independently. Do not assume that every calculation is cached or that every update is rebroadcast.

## Sources and verification

- SourceCommitSha: `c6924e3a2821fca2b2cac20170fc05bda714a844`.
- VerifiedCommitSha: `c6924e3a2821fca2b2cac20170fc05bda714a844`. Source review; no new runtime test.
- [Wiki QA draft](https://angbandos.skarstech.com/wiki-qa/?page_id=4619&preview=true).
- [Game Designer.pptx](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/Documents/Game%20Designer.pptx)
- [Scaffolding.pptx](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/Documents/Scaffolding.pptx)
- [Inventory Container Terminology.pptx](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/Documents/Inventory%20Container%20Terminology.pptx)
- [Values, Functions and Change Tracking.pptx](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/Documents/Values,%20Functions%20and%20Change%20Tracking.pptx)
- [Object Property Design and Binding.pptx](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/Documents/Object%20Property%20Design%20and%20Binding.pptx)
- [ConfigurationPropertyAttribute.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Core.Interface.Configuration.Annotations/ConfigurationPropertyAttribute.cs)
- [ConfigurationTupleItemAttribute.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Core.Interface.Configuration.Annotations/ConfigurationTupleItemAttribute.cs)
- [Program.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Core.Interface.Metadata.Scaffolding/Program.cs)
- [game-designer.component.ts](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Web/ClientApp/src/app/game-designer/game-designer.component.ts)
- [InventoryContainer.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Core/Singletons/InventoryContainer.cs)
- [EquipmentInventoryContainer.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Core/Singletons/EquipmentInventoryContainer.cs)
- [PackInventoryContainer.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Core/Singletons/PackInventoryContainer.cs)
- [IIntValue.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Core/IntFields/IIntValue.cs)
- [IBoolValue.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Core/BoolFields/IBoolValue.cs)
- [IDateAndTimeValue.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Core/DateTimeFields/IDateAndTimeValue.cs)
- [TrackedMonsterChangeTracker.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Core/ChangeTrackers/TrackedMonsterChangeTracker.cs)
