namespace AngbandOS.GamePacks.Cthangband;

public class FanaticCharacterClassItemEnhancement : ItemEnhancementGameConfiguration
{
    public override (string AttributeName, string BooleanExpression)[]? BitwiseOrAttributeAndExpressionBindings => new (string AttributeName, string BooleanExpression)[]
    {
        (nameof(ReceivesLevelRewardsAttribute), "true")
    };

    public override (string AttributeName, string Expression)[]? SummationAttributeAndExpressionBindings => new (string AttributeName, string Expression)[]
    {
        (nameof(BonusCharismaAttribute), "-2"),
        (nameof(BonusConstitutionAttribute), "2"),
        (nameof(BonusWisdomAttribute), "0"),
        (nameof(BonusIntelligenceAttribute), "1"),
        (nameof(BonusDexterityAttribute), "1"),
        (nameof(BonusStrengthAttribute), "2"),
        (nameof(ValueAttribute), "6300"),
        (nameof(DisarmTrapsAttribute), "20"),
        (nameof(SavingThrowAttribute), "30"),
        (nameof(SavingThrowBonusPerLevelAttribute), "10"),
        (nameof(UseDeviceAttribute), "24"),
        (nameof(UseDeviceBonusPerLevelAttribute), "11"),
        (nameof(SearchAttribute), "14"),
        (nameof(StealthAttribute), "2"),
        (nameof(PerceptionAttribute), "24"),
        (nameof(RangedToHitAttribute), "40"),
        (nameof(RangedToHitBonusPerLevelAttribute), "30"),
    };
}
