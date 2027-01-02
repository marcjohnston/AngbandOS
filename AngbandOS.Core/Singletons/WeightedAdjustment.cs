namespace AngbandOS.Core;

/// <summary>Returns a signed adjustment from the applicable value and severity group.</summary>
internal sealed class WeightedAdjustment : IGetKey, IToJson
{
    private readonly Game _game;
    private readonly WeightedAdjustmentGameConfiguration _definition;
    private int[] _values = Array.Empty<int>();
    private (int[] Severities, Choice[] Choices)[] _bands = Array.Empty<(int[], Choice[])>();

    private readonly record struct Choice(
        (int Min, int Max) Range,
        WeightedRandom<(int Min, int Max)>? Alternatives);

    public WeightedAdjustment(Game game, WeightedAdjustmentGameConfiguration config)
    {
        _game = game;
        _definition = new WeightedAdjustmentGameConfiguration
        {
            Key = config.GetKey,
            AdjustmentWeights = config.AdjustmentWeights?.ToArray() ?? throw new ArgumentException($"Missing adjustment weights for '{config.GetKey}'.")
        };
    }

    public string GetKey => _definition.GetKey;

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

    // Use the first group below the lowest minimum and the last group above the highest.
    private static int Find(int[] minima, int input)
    {
        int index = Array.BinarySearch(minima, input);
        return index >= 0 ? index : Math.Max(0, ~index - 1);
    }

    public int GetAdjustment(int value, int severity = 0)
    {
        var band = _bands[Find(_values, value)];
        var choice = band.Choices[Find(band.Severities, severity)];
        var range = choice.Alternatives?.Choose() ?? choice.Range;
        return range.Min == range.Max ? range.Min : range.Min + _game.RandomLessThan(range.Max - range.Min + 1);
    }

    public string ToJson() => JsonSerializer.Serialize(_definition, Game.GetJsonSerializerOptions());
    public void InitializationComplete() { }
    public GameStateBag? SaveGame(SaveGameState saveGameState) => null;
    public void RestoreGame(RestoreGameState restoreGameState) { }
}
