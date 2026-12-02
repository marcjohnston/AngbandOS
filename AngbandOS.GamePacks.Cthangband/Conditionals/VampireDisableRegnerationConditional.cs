namespace AngbandOS.GamePacks.Cthangband;

public class VampireDisableRegnerationConditional : ConditionalGameConfiguration
{
    public override (string conditionalName, bool valueConditionalMustBe, int termIndex)[] EnabledNames => new (string, bool, int)[]
    {
        (nameof(BoolValuesEnum.IsAboveGroundBoolFunction), true, 0), // Must be above ground and
        (nameof(BoolValuesEnum.IsDaytimeBoolFunction), true, 0), // It is daytime and
        (nameof(BoolValuesEnum.CurrentGridTileIsSelfLitBoolFunction), true, 0), // The current grid tile is self-lit and
        (nameof(BoolValuesEnum.HasLightResistanceBoolField), false, 0), // Doesn't have light resistance and
        (nameof(BoolValuesEnum.InvulnerabilityTimer), false, 0), // Doesn't have invulnerability; 
        // OR
        (nameof(BoolValuesEnum.IsCarryingItemThatProvidesSunlightBoolFunction), true, 1), // There is an item being carried that provides sunlight and
        (nameof(BoolValuesEnum.HasLightResistanceBoolField), false, 1), // Doesn't have light resistance and
        (nameof(BoolValuesEnum.InvulnerabilityTimer), false, 1), // Doesn't have invulnerability.
    };
}