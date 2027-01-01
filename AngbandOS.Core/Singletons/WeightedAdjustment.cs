namespace AngbandOS.Core;

/// <summary>Select a signed change using inclusive value and severity minima.</summary>
internal sealed class WeightedAdjustment : IGetKey, IToJson
{
    private readonly Game _game;
    private readonly WeightedAdjustmentGameConfiguration _definition;
    private readonly int[] _values;
    private readonly (int[] Severities, WeightedRandom<(int Min, int Max)>[] Choices)[] _bands;

    public WeightedAdjustment(Game game, WeightedAdjustmentGameConfiguration config)
    {
        _game = game;
        var rows = config.AdjustmentWeights;
        if (rows is not { Length: > 0 })
            throw new ArgumentException($"No adjustment weights for '{config.GetKey}'.");

        _definition = new WeightedAdjustmentGameConfiguration
        {
            Key = config.GetKey,
            AdjustmentWeights = rows.ToArray()
        };

        var bands = _definition.AdjustmentWeights.GroupBy(row => row.MinimumValue).OrderBy(group => group.Key).ToArray();
        _values = bands.Select(group => group.Key).ToArray();
        _bands = bands.Select(band =>
        {
            var levels = band.GroupBy(row => row.MinimumSeverity).OrderBy(group => group.Key).ToArray();
            var choices = levels.Select(level =>
            {
                var options = new WeightedRandom<(int Min, int Max)>(game);
                foreach (var row in level)
                {
                    long width = (long)row.MaximumAdjustment - row.MinimumAdjustment + 1;
                    if (width < 1 || width > int.MaxValue || row.Weight <= 0 || row.Weight > int.MaxValue - options.SumCount)
                        throw new ArgumentException($"Invalid range or weight in '{config.GetKey}' at value {band.Key}, severity {level.Key}.");
                    options.Add(row.Weight, (row.MinimumAdjustment, row.MaximumAdjustment));
                }
                return options;
            }).ToArray();
            return (levels.Select(level => level.Key).ToArray(), choices);
        }).ToArray();
    }

    public string GetKey => _definition.GetKey;

    // Extend the first row below its minimum, just like AdjustmentTable.
    private static int Find(int[] minima, int input)
    {
        int index = Array.BinarySearch(minima, input);
        return index >= 0 ? index : Math.Max(0, ~index - 1);
    }

    public int GetAdjustment(int value, int severity = 0)
    {
        var band = _bands[Find(_values, value)];
        var options = band.Choices[Find(band.Severities, severity)];
        var range = options.ChooseUnlessUnitWeight();
        return range.Min == range.Max ? range.Min : range.Min + _game.RandomLessThan(range.Max - range.Min + 1);
    }

    public string ToJson() => JsonSerializer.Serialize(_definition, Game.GetJsonSerializerOptions());
    public void Bind() { }
    public void InitializationComplete() { }
    public GameStateBag? SaveGame(SaveGameState saveGameState) => null;
    public void RestoreGame(RestoreGameState restoreGameState) { }
}
