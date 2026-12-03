namespace AngbandOS.GamePacks.Cthangband;
public class TrackedMonsterHealthIsDeadConditional : ConditionalGameConfiguration
{
    public override (string, bool, int)[] EnabledNames => new (string, bool, int)[]
    {
        (nameof(BoolValuesEnum.TrackedMonsterIsDeadBoolFunction), true, 0)
    };
}