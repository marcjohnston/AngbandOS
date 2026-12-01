// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.GamePacks.Cthangband;

public class GameTimeOfDayTimeWidget : TimeWidgetGameConfiguration
{
    public override int X => 4;
    public override int Y => 8;
    public override int? Width => 8;
    public override ColorEnum Color => ColorEnum.BrightGreen;
    public override JustificationsEnum JustificationEnumValue => JustificationsEnum.RightJustification;
    public override string DateAndTimeValueName => nameof(DateTimeFieldsEnum.CurrentGameDateTimeField);
    public override string[]? ChangeTrackerNames => new string[] { nameof(DateTimeFieldsEnum.CurrentGameDateTimeField) };
}
