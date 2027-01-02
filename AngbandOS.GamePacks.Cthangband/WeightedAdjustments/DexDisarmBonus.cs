namespace AngbandOS.GamePacks.Cthangband;

public class DexDisarmBonus : WeightedAdjustmentGameConfiguration
{
    public override (int MinimumValue, int MinimumSeverity, int Weight, int MinimumAdjustment, int MaximumAdjustment)[] AdjustmentWeights { get; set; } = new (int, int, int, int, int)[]
    {
        (30, 0, 1, 0, 0),
        (121, 0, 1, 1, 1),
        (151, 0, 1, 2, 2),
        (171, 0, 1, 4, 4),
        (220, 0, 1, 5, 5),
        (250, 0, 1, 6, 6),
        (270, 0, 1, 7, 7),
        (280, 0, 1, 8, 8),
        (330, 0, 1, 9, 9),
        (380, 0, 1, 10, 10),
    };
}
