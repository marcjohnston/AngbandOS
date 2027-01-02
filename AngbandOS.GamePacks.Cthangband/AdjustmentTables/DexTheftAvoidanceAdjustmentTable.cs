namespace AngbandOS.GamePacks.Cthangband;

/// <summary>Selects the Dexterity contribution to the chance of preventing theft, in percentage points. Add the character level to get the chance unless paralyzed.</summary>
public class DexTheftAvoidanceAdjustmentTable : AdjustmentTableGameConfiguration
{
    /// <inheritdoc/>
    public override (int MinimumValue, int MinimumSeverity, int Weight, int MinimumAdjustment, int MaximumAdjustment)[] AdjustmentWeights { get; set; } = new (int, int, int, int, int)[]
    {
        (30, 0, 1, 0, 0),
        (31, 0, 1, 1, 1),
        (41, 0, 1, 2, 2),
        (51, 0, 1, 3, 3),
        (61, 0, 1, 4, 4),
        (71, 0, 1, 5, 5),
        (91, 0, 1, 6, 6),
        (111, 0, 1, 7, 7),
        (131, 0, 1, 8, 8),
        (151, 0, 1, 9, 9),
        (171, 0, 1, 10, 10),
        (200, 0, 1, 15, 15),
        (220, 0, 1, 20, 20),
        (230, 0, 1, 25, 25),
        (240, 0, 1, 30, 30),
        (250, 0, 1, 35, 35),
        (260, 0, 1, 40, 40),
        (270, 0, 1, 45, 45),
        (280, 0, 1, 50, 50),
        (290, 0, 1, 60, 60),
        (300, 0, 1, 70, 70),
        (310, 0, 1, 80, 80),
        (320, 0, 1, 90, 90),
        (330, 0, 1, 100, 100),
    };
}
