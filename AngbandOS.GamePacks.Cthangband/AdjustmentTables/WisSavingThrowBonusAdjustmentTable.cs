namespace AngbandOS.GamePacks.Cthangband;

/// <summary>Selects the Wisdom bonus added to the saving throw skill used to resist hostile effects.</summary>
public class WisSavingThrowBonusAdjustmentTable : AdjustmentTableGameConfiguration
{
    /// <inheritdoc/>
    public override (int MinimumValue, int MinimumSeverity, int Weight, int MinimumAdjustment, int MaximumAdjustment)[] AdjustmentWeights { get; set; } = new (int, int, int, int, int)[]
    {
        (30, 0, 1, 0, 0),
        (71, 0, 1, 1, 1),
        (141, 0, 1, 2, 2),
        (171, 0, 1, 3, 3),
        (230, 0, 1, 4, 4),
        (250, 0, 1, 5, 5),
        (270, 0, 1, 6, 6),
        (280, 0, 1, 7, 7),
        (290, 0, 1, 8, 8),
        (300, 0, 1, 9, 9),
        (310, 0, 1, 10, 10),
        (320, 0, 1, 11, 11),
        (330, 0, 1, 12, 12),
        (340, 0, 1, 13, 13),
        (350, 0, 1, 14, 14),
        (360, 0, 1, 15, 15),
        (370, 0, 1, 16, 16),
        (380, 0, 1, 17, 17),
        (390, 0, 1, 18, 18),
        (400, 0, 1, 19, 19),
    };
}
