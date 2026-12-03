namespace AngbandOS.GamePacks.Cthangband;

public class DoesNotHaveConfusionResistanceConditional : ConditionalGameConfiguration
{
    public override (string conditionalName, bool valueConditionalMustBe, int termIndex)[] EnabledNames => new (string, bool, int)[] 
    { 
        (nameof(BoolValuesEnum.HasConfusionResistanceBoolFunction), false, 0) 
    };
}
