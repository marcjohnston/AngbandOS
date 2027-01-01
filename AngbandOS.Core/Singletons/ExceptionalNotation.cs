// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core;

/// <summary>Formats a scaled integer without changing the value or imposing a field width.</summary>
internal sealed class ExceptionalNotation : IGetKey, IToJson
{
    private readonly ExceptionalNotationGameConfiguration _definition;

    public ExceptionalNotation(Game game, ExceptionalNotationGameConfiguration config)
    {
        if (config.Threshold < 0 || config.MinimumSuffixDigits < 0 ||
            config.MaximumSuffix < 0 || config.Separator is null || config.OverflowNotation is null)
            throw new ArgumentException($"Invalid exceptional notation settings for '{config.GetKey}'.");

        _definition = new ExceptionalNotationGameConfiguration
        {
            Key = config.GetKey,
            Threshold = config.Threshold,
            Separator = config.Separator,
            MinimumSuffixDigits = config.MinimumSuffixDigits,
            MaximumSuffix = config.MaximumSuffix,
            ShowSuffixAtThreshold = config.ShowSuffixAtThreshold,
            OverflowNotation = config.OverflowNotation,
        };
    }

    public string GetKey => _definition.GetKey;

    /// <param name="value">The stored integer to display.</param>
    /// <param name="scale">Number of stored units per whole point.</param>
    public string Format(int value, int scale)
    {
        if (scale <= 0)
            throw new ArgumentOutOfRangeException(nameof(scale), "Scale must be positive.");

        long threshold = (long)_definition.Threshold * scale;
        long suffix = value - threshold;
        if (_definition.Separator.Length == 0)
        {
            // Compact display uses the last whole score followed by a plus on overflow.
            return suffix > _definition.MaximumSuffix
                ? Whole(threshold + _definition.MaximumSuffix, scale) + "+"
                : Whole(value, scale);
        }

        if (suffix < 0 || (suffix == 0 && !_definition.ShowSuffixAtThreshold))
            return Whole(value, scale);
        if (suffix > _definition.MaximumSuffix)
            return _definition.OverflowNotation;

        string digits = suffix.ToString().PadLeft(_definition.MinimumSuffixDigits, '0');
        return $"{_definition.Threshold}{_definition.Separator}{digits}";
    }

    private static string Whole(long value, int scale)
    {
        // C# truncates negative quotients toward zero, which already rounds them upward.
        long score = value / scale;
        if (value % scale > 0)
            score++;
        return score.ToString();
    }

    public string ToJson() => JsonSerializer.Serialize(_definition, Game.GetJsonSerializerOptions());
    public void Bind() { }
    public void InitializationComplete() { }
    public GameStateBag? SaveGame(SaveGameState saveGameState) => null;
    public void RestoreGame(RestoreGameState restoreGameState) { }
}
