// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core;

/// <summary>Expand ordered lower bounds once, then read the adjustment by linear score.</summary>
internal sealed class AbilityAdjustmentTable
{
    private readonly int[] _values;
    private readonly int[]? _sparseMinima;

    public AbilityAdjustmentTable(int[][] ranges, string name)
    {
        if (ranges is null || ranges.Length == 0)
            throw new ArgumentException("At least one adjustment is required.", name);

        int previous = -1;
        foreach (int[] row in ranges)
        {
            if (row is null || row.Length != 2 || row[0] <= previous)
                throw new ArgumentException("Expected increasing [minimum, adjustment] pairs with nonnegative minima.", name);
            previous = row[0];
        }

        // Avoid allocating a huge direct lookup for a sparse, unusually large gamepack scale.
        if (previous > 65535)
        {
            _sparseMinima = ranges.Select(row => row[0]).ToArray();
            _values = ranges.Select(row => row[1]).ToArray();
            return;
        }

        _values = new int[previous + 1];
        for (int i = 0; i < ranges.Length; i++)
        {
            int start = i == 0 ? 0 : ranges[i][0];
            int end = i + 1 < ranges.Length ? ranges[i + 1][0] : _values.Length;
            Array.Fill(_values, ranges[i][1], start, end - start);
        }
    }

    public int this[int score]
    {
        get
        {
            if (_sparseMinima is null)
                return _values[Math.Clamp(score, 0, _values.Length - 1)];

            int index = Array.BinarySearch(_sparseMinima, score);
            return _values[index >= 0 ? index : Math.Max(0, ~index - 1)];
        }
    }
}
