namespace AngbandOS.GamePacks.Cthangband;

/// <summary>Selects the Strength bonus or penalty to hit. It combines with the Dexterity bonus to hit.</summary>
public class StrAttackBonusAdjustmentTable : AdjustmentTableGameConfiguration
{
    /// <inheritdoc/>
    public override (int MinimumValue, int MinimumSeverity, int Weight, int MinimumAdjustment, int MaximumAdjustment)[] AdjustmentWeights { get; set; } = new (int, int, int, int, int)[]
    {
        (30, 0, 1, -3, -3),
        (31, 0, 1, -2, -2),
        (41, 0, 1, -1, -1),
        (61, 0, 1, 0, 0),
        (171, 0, 1, 1, 1),
        (250, 0, 1, 2, 2),
        (260, 0, 1, 3, 3),
        (270, 0, 1, 4, 4),
        (280, 0, 1, 5, 5),
        (290, 0, 1, 6, 6),
        (300, 0, 1, 7, 7),
        (310, 0, 1, 8, 8),
        (320, 0, 1, 9, 9),
        (330, 0, 1, 10, 10),
        (340, 0, 1, 11, 11),
        (350, 0, 1, 12, 12),
        (360, 0, 1, 13, 13),
        (370, 0, 1, 14, 14),
        (380, 0, 1, 15, 15),
        (400, 0, 1, 16, 16),
    };
}
