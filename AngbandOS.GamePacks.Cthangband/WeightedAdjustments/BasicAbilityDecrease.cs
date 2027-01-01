using System.Collections.Generic;

namespace AngbandOS.GamePacks.Cthangband;

public class BasicAbilityDecrease : WeightedAdjustmentGameConfiguration
{
    public override (int MinimumValue, int MinimumSeverity, int Weight, int MinimumAdjustment, int MaximumAdjustment)[] AdjustmentWeights { get; } = Build();

    private static (int MinimumValue, int MinimumSeverity, int Weight, int MinimumAdjustment, int MaximumAdjustment)[] Build()
    {
        var rows = new List<(int MinimumValue, int MinimumSeverity, int Weight, int MinimumAdjustment, int MaximumAdjustment)>();
        rows.Add((30, 0, 1, -10, -10));
        rows.Add((30, 21, 1, -20, -20));
        rows.Add((30, 51, 1, -30, -30));
        rows.Add((30, 91, 1, -40, -40));

        // Compile the percentage rule into weighted outcomes. Consecutive
        // severity levels with the same distribution share one set of rows.
        int previousDie = 0;
        for (int score = 181; score <= 280; score++)
        {
            int die = ((score - 180) / 2 + 1) / 2 + 1;
            // Once even the largest loss cannot cross 180, equal dice
            // have identical distributions for every supported severity.
            int maximumLoss = System.Math.Max(50, 2 * die);
            if (previousDie == die && score - 1 - maximumLoss >= 180)
                continue;
            previousDie = die;
            var previous = new int[die];
            var changes = new int[die];
            for (int severity = 0; severity <= 100; severity++)
            {
                bool changed = severity == 0;
                for (int i = 0; i < die; i++)
                {
                    int loss = System.Math.Max((i + 1 + die) * severity / 100, severity / 2);
                    int result = score - loss;
                    if (result < 180)
                        result = severity <= 20 ? 180 : 170;
                    changes[i] = result - score;
                    changed |= changes[i] != previous[i];
                }
                if (!changed)
                    continue;

                // Equal consecutive faces contribute their combined weight.
                for (int start = 0; start < die;)
                {
                    int end = start + 1;
                    while (end < die && changes[end] == changes[start])
                        end++;
                    rows.Add((score, severity, end - start, changes[start], changes[start]));
                    start = end;
                }
                (previous, changes) = (changes, previous);
            }
        }
        return rows.ToArray();
    }
}
