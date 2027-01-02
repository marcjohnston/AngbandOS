namespace AngbandOS.GamePacks.Cthangband;

/// <summary>Selects the Constitution adjustment to maximum hit points, in half hit points per character level. Multiply the value by the level and divide by two, rounding toward zero.</summary>
public class ConHealthBonusAdjustmentTable : AdjustmentTableGameConfiguration
{
    /// <inheritdoc/>
    public override (int MinimumValue, int MinimumSeverity, int Weight, int MinimumAdjustment, int MaximumAdjustment)[] AdjustmentWeights { get; set; } = new (int, int, int, int, int)[]
    {
        (30, 0, 1, -5, -5),
        (31, 0, 1, -3, -3),
        (41, 0, 1, -2, -2),
        (51, 0, 1, -1, -1),
        (61, 0, 1, 0, 0),
        (141, 0, 1, 1, 1),
        (161, 0, 1, 2, 2),
        (171, 0, 1, 3, 3),
        (190, 0, 1, 4, 4),
        (230, 0, 1, 5, 5),
        (240, 0, 1, 6, 6),
        (250, 0, 1, 7, 7),
        (260, 0, 1, 8, 8),
        (270, 0, 1, 9, 9),
        (280, 0, 1, 10, 10),
        (290, 0, 1, 11, 11),
        (300, 0, 1, 12, 12),
        (310, 0, 1, 13, 13),
        (320, 0, 1, 14, 14),
        (330, 0, 1, 15, 15),
        (340, 0, 1, 16, 16),
        (350, 0, 1, 18, 18),
        (360, 0, 1, 20, 20),
        (370, 0, 1, 22, 22),
        (380, 0, 1, 25, 25),
        (390, 0, 1, 26, 26),
        (400, 0, 1, 27, 27),
    };
}
