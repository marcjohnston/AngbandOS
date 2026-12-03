namespace AngbandOS.GamePacks.Cthangband;

public class DoesNotHaveFreeActionConditional : ConditionalGameConfiguration
{
    public override (string conditionalName, bool valueConditionalMustBe, int termIndex)[] EnabledNames => new (string, bool, int)[] 
    { 
        (nameof(BoolValuesEnum.HasFreeActionBoolFunction), false, 0) 
    };
}
