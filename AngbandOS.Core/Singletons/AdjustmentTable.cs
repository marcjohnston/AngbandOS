namespace AngbandOS.Core;

/// <summary>Returns a signed adjustment from the applicable value and severity group.</summary>
internal sealed class AdjustmentTable : IGetKey, IToJson
{
    private readonly Game _game;
    private readonly AdjustmentTableGameConfiguration _definition;
    private int[] _values = Array.Empty<int>();
    private (int[] Severities, Choice[] Choices)[] _bands = Array.Empty<(int[], Choice[])>();

    /// <summary>Stores one fixed interval or a weighted choice among distinct intervals.</summary>
    private readonly record struct Choice(
        (int Min, int Max) Range,
        WeightedRandom<(int Min, int Max)>? Alternatives);

    /// <summary>Copies the gamepack rows so binding does not modify the supplied configuration.</summary>
    public AdjustmentTable(Game game, AdjustmentTableGameConfiguration config)
    {
        _game = game;
        _definition = new AdjustmentTableGameConfiguration
        {
            Key = config.GetKey,
            AdjustmentWeights = config.AdjustmentWeights?.ToArray() ?? throw new ArgumentException($"Missing adjustment weights for '{config.GetKey}'.")
        };
    }

    /// <summary>Key used by ability bindings and gameplay lookups.</summary>
    public string GetKey => _definition.GetKey;

    /// <summary>Checks ranges and weights, then indexes the inclusive minima for each value and severity.</summary>
    /// <exception cref="ArgumentException">The table is empty or a weight, total or interval is invalid.</exception>
    public void Bind()
    {
        if (_definition.AdjustmentWeights.Length == 0)
            throw new ArgumentException($"No adjustment weights for '{GetKey}'.");

        var bands = _definition.AdjustmentWeights.GroupBy(row => row.MinimumValue).OrderBy(group => group.Key).ToArray();
        _values = bands.Select(group => group.Key).ToArray();
        _bands = bands.Select(band =>
        {
            var levels = band.GroupBy(row => row.MinimumSeverity).OrderBy(group => group.Key).ToArray();
            var choices = levels.Select(level =>
            {
                var first = level.First();
                var range = (Min: first.MinimumAdjustment, Max: first.MaximumAdjustment);
                int total = 0;
                bool identical = true;
                foreach (var row in level)
                {
                    long width = (long)row.MaximumAdjustment - row.MinimumAdjustment + 1;
                    if (width < 1 || width > int.MaxValue || row.Weight <= 0 || row.Weight > int.MaxValue - total)
                        throw new ArgumentException($"Invalid range or weight in '{GetKey}' at value {band.Key}, severity {level.Key}.");
                    total += row.Weight;
                    identical &= range == (row.MinimumAdjustment, row.MaximumAdjustment);
                }

                // A single interval needs no selection roll, regardless of its weight.
                if (identical)
                    return new Choice(range, null);

                var alternatives = new WeightedRandom<(int Min, int Max)>(_game);
                foreach (var row in level)
                    alternatives.Add(row.Weight, (row.MinimumAdjustment, row.MaximumAdjustment));
                return new Choice(range, alternatives);
            }).ToArray();
            return (levels.Select(level => level.Key).ToArray(), choices);
        }).ToArray();
    }

    /// <summary>Finds the greatest minimum at or below the input, falling back to the first group below its minimum.</summary>
    private static int Find(int[] minima, int input)
    {
        int index = Array.BinarySearch(minima, input);
        return index >= 0 ? index : Math.Max(0, ~index - 1);
    }

    /// <summary>Samples the selected group. A fixed result consumes no random numbers.</summary>
    /// <param name="value">Input in the table's units. Ability tables use linear tenths.</param>
    /// <param name="severity">Secondary threshold within the selected value group, normally zero except for drains.</param>
    /// <returns>The selected gameplay value or signed score change, including either endpoint.</returns>
    public int GetAdjustment(int value, int severity = 0)
    {
        var band = _bands[Find(_values, value)];
        var choice = band.Choices[Find(band.Severities, severity)];
        var range = choice.Alternatives?.Choose() ?? choice.Range;
        return range.Min == range.Max ? range.Min : range.Min + _game.RandomLessThan(range.Max - range.Min + 1);
    }

    /// <summary>Serializes only the definition. The lookup indexes are rebuilt at bind time.</summary>
    public string ToJson() => JsonSerializer.Serialize(_definition, Game.GetJsonSerializerOptions());
    public void InitializationComplete() { }
    public GameStateBag? SaveGame(SaveGameState saveGameState) => null;
    public void RestoreGame(RestoreGameState restoreGameState) { }
}
