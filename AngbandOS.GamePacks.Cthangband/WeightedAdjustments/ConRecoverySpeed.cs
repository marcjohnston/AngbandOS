namespace AngbandOS.GamePacks.Cthangband;

public class ConRecoverySpeed : WeightedAdjustmentGameConfiguration
{
    public override (int MinimumValue, int MinimumSeverity, int Weight, int MinimumAdjustment, int MaximumAdjustment)[] AdjustmentWeights { get; set; } = new (int, int, int, int, int)[]
    {
        (30, 0, 1, 0, 0),
        (131, 0, 1, 1, 1),
        (171, 0, 1, 2, 2),
        (230, 0, 1, 3, 3),
        (280, 0, 1, 4, 4),
        (300, 0, 1, 5, 5),
        (310, 0, 1, 6, 6),
        (330, 0, 1, 7, 7),
        (350, 0, 1, 8, 8),
        (380, 0, 1, 9, 9),
    };
}
