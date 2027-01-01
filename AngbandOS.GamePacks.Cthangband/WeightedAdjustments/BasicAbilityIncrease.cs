using System.Collections.Generic;

namespace AngbandOS.GamePacks.Cthangband;

public class BasicAbilityIncrease : WeightedAdjustmentGameConfiguration
{
    public override (int MinimumValue, int MinimumSeverity, int Weight, int MinimumAdjustment, int MaximumAdjustment)[] AdjustmentWeights { get; } = Build();

    private static (int MinimumValue, int MinimumSeverity, int Weight, int MinimumAdjustment, int MaximumAdjustment)[] Build()
    {
        var rows = new List<(int MinimumValue, int MinimumSeverity, int Weight, int MinimumAdjustment, int MaximumAdjustment)>();
        // A normal gain rolls once on a 75/25 split. Each point past 18
        // in a crossing roll contributes one suffix unit instead of ten.
        rows.Add((30, 0, 75, 10, 10));
        rows.Add((30, 0, 25, 20, 20));
        for (int score = 161; score < 180; score++)
        {
            int first = System.Math.Min(10, 180 - score);
            int second = 180 + (score - 160) / 10 - score;
            rows.Add((score, 0, 75, first, first));
            rows.Add((score, 0, 25, second, second));
        }

        // One uniform interval per die size. At 277 both faces stop at 279.
        int previousDie = 0;
        for (int score = 180; score < 277; score++)
        {
            int die = ((280 - score) / 2 + 3) / 2;
            if (die != previousDie)
                rows.Add((score, 0, 1, 1 + die / 2, die + die / 2));
            previousDie = die;
        }
        rows.Add((277, 0, 2, 2, 2));
        rows.Add((278, 0, 1, 1, 1));
        return rows.ToArray();
    }
}
