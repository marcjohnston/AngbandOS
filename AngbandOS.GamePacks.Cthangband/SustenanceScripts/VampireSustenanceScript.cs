// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”

namespace AngbandOS.GamePacks.Cthangband;

public class VampireSustenanceScript : SustenanceScriptGameConfiguration
{
    public override int NutritionalValuePercentage => 10;
    public override string? Message => "Mere victuals hold scant sustenance for a being such as yourself.";
    public override string? AlertMessage => "Your hunger can only be satisfied with fresh blood!";
}
