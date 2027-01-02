namespace AngbandOS.GamePacks.Cthangband;

/// <summary>Selects the Strength bonus or penalty to attack damage, in points.</summary>
public class StrDamageBonusAdjustmentTable : AdjustmentTableGameConfiguration
{
    /// <inheritdoc/>
    public override (int MinimumValue, int MinimumSeverity, int Weight, int MinimumAdjustment, int MaximumAdjustment)[] AdjustmentWeights { get; set; } = new (int, int, int, int, int)[]
    {
        (30, 0, 1, -2, -2),
        (41, 0, 1, -1, -1),
        (61, 0, 1, 0, 0),
        (151, 0, 1, 1, 1),
        (161, 0, 1, 2, 2),
        (200, 0, 1, 3, 3),
        (250, 0, 1, 4, 4),
        (260, 0, 1, 5, 5),
        (280, 0, 1, 6, 6),
        (290, 0, 1, 7, 7),
        (300, 0, 1, 8, 8),
        (310, 0, 1, 9, 9),
        (320, 0, 1, 10, 10),
        (330, 0, 1, 11, 11),
        (340, 0, 1, 12, 12),
        (350, 0, 1, 13, 13),
        (360, 0, 1, 14, 14),
        (370, 0, 1, 15, 15),
        (380, 0, 1, 16, 16),
        (390, 0, 1, 18, 18),
        (400, 0, 1, 20, 20),
    };
}
