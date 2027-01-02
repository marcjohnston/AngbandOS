namespace AngbandOS.GamePacks.Cthangband;

/// <summary>Selects the mana allowance in half mana points per spellcasting level. Multiply the value by the number of spellcasting levels and divide by two, dropping any fraction.</summary>
public class ManaBonusAdjustmentTable : AdjustmentTableGameConfiguration
{
    /// <inheritdoc/>
    public override (int MinimumValue, int MinimumSeverity, int Weight, int MinimumAdjustment, int MaximumAdjustment)[] AdjustmentWeights { get; set; } = new (int, int, int, int, int)[]
    {
        (30, 0, 1, 0, 0),
        (71, 0, 1, 1, 1),
        (81, 0, 1, 2, 2),
        (171, 0, 1, 3, 3),
        (230, 0, 1, 4, 4),
        (250, 0, 1, 5, 5),
        (260, 0, 1, 6, 6),
        (270, 0, 1, 7, 7),
        (280, 0, 1, 8, 8),
        (290, 0, 1, 9, 9),
        (300, 0, 1, 10, 10),
        (310, 0, 1, 11, 11),
        (320, 0, 1, 12, 12),
        (330, 0, 1, 13, 13),
        (340, 0, 1, 14, 14),
        (350, 0, 1, 15, 15),
        (360, 0, 1, 16, 16),
        (380, 0, 1, 17, 17),
        (400, 0, 1, 18, 18),
    };
}
