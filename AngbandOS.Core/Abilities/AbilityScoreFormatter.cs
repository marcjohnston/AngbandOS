// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core;

/// <summary>Format linear scores directly. Display precision never changes the stored score.</summary>
internal sealed class AbilityScoreFormatter
{
    private readonly int _threshold;
    private readonly string _separator;
    private readonly int _digits;
    private readonly int _maximumSuffix;
    private readonly bool _showZero;
    private readonly string _overflow;

    public AbilityScoreFormatter(GameConfiguration config)
    {
        _threshold = config.ExceptionalNotationThreshold;
        _separator = config.ExceptionalNotationSeparator ?? "";
        _digits = config.ExceptionalNotationMinimumDigits;
        _maximumSuffix = config.ExceptionalNotationMaximumSuffix;
        _showZero = config.ExceptionalNotationAtThreshold;
        _overflow = config.ExceptionalNotationOverflow ?? "";
        if (_threshold < 0 || _threshold > int.MaxValue / AbilityScoreRules.Step ||
            _digits < 0 || _digits > 6 || _maximumSuffix < 0 || _overflow.Length > 6 ||
            (_separator.Length > 0 && _threshold.ToString().Length + _separator.Length +
                Math.Max(_digits, _maximumSuffix.ToString().Length) > 6))
            throw new ArgumentException("Invalid exceptional notation settings for the six-column score field.");
    }

    public string Format(int score)
    {
        int suffix = score - _threshold * AbilityScoreRules.Step;
        if (_separator.Length == 0)
        {
            // Preserve the original compact display (19 through 40+ with the default limits).
            int whole = AbilityScoreRules.RoundUp(score);
            if (suffix > _maximumSuffix)
                return (AbilityScoreRules.RoundUp((long)_threshold * AbilityScoreRules.Step + _maximumSuffix) + "+").PadLeft(6);
            return whole.ToString().PadLeft(6);
        }
        if (suffix < 0 || (suffix == 0 && !_showZero))
            return AbilityScoreRules.RoundUp(score).ToString().PadLeft(6);
        if (suffix > _maximumSuffix)
            return _overflow.PadLeft(6);

        return $"{_threshold}{_separator}{suffix.ToString().PadLeft(_digits, '0')}".PadLeft(6);
    }
}
