namespace AngbandOS.GamePacks.Cthangband;

public class DoesNotHaveBlindnessResistanceConditional : ConditionalGameConfiguration
{
    public override (string conditionalName, bool valueConditionalMustBe, int termIndex)[] EnabledNames => new (string, bool, int)[] 
    { 
        (nameof(BoolValuesEnum.HasBlindnessResistanceBoolFunction), false, 0) 
    };
}
