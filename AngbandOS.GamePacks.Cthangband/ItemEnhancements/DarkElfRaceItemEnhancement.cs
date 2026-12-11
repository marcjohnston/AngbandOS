namespace AngbandOS.GamePacks.Cthangband;
public class DarkElfRaceItemEnhancement : ItemEnhancementGameConfiguration
{
    public override (string AttributeName, string BooleanExpression)[]? BitwiseOrAttributeAndExpressionBindings => new (string AttributeName, string BooleanExpression)[]
    {
        (nameof(ResDarkAttribute), "true")
    };

    public override (string AttributeName, string Expression)[]? SummationAttributeAndExpressionBindings => new (string AttributeName, string Expression)[]
    {
        (nameof(BonusCharismaAttribute), "1"),
        (nameof(BonusConstitutionAttribute), "-2"),
        (nameof(BonusWisdomAttribute), "2"),
        (nameof(BonusIntelligenceAttribute), "3"),
        (nameof(BonusDexterityAttribute), "2"),
        (nameof(ValueAttribute), "5250"),
        (nameof(InfraVisionAttribute), "5"),
        (nameof(DisarmTrapsAttribute), "5"),
        (nameof(SavingThrowAttribute), "20"),
        (nameof(StealthAttribute), "3"),
        (nameof(SearchAttribute), "40"),
        (nameof(BonusStrengthAttribute), "-1"),
        (nameof(UseDeviceAttribute), "15"),
        (nameof(PerceptionAttribute), "24"),
        (nameof(RangedToHitAttribute), "10"),
    };
}
