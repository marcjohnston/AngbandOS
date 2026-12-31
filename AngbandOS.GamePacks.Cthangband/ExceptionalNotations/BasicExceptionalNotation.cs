// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.GamePacks.Cthangband;

public class BasicExceptionalNotation : ExceptionalNotationGameConfiguration
{
    public override int Threshold => 18;
    public override string Separator => "/";
    public override int MinimumSuffixDigits => 2;
    public override int MaximumSuffix => 220;
    public override bool ShowSuffixAtThreshold => false;
    public override string OverflowNotation => "18/***";
    public override int Scale => 10;
}
