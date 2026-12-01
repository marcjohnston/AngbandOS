
// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.Functions;

/// <summary>
/// 
/// </summary>
/// <remarks>
/// Dependecies would be on dawn, dusk and current date time.  This will occur every turn so we are not specifying the dependencies.
/// </remarks>
internal class IsDaytimeBoolFunction : BoolFunction
{
    private IsDaytimeBoolFunction(Game game) : base(game) { } // This object is a singleton.
    public override bool GetBoolValue => (Game.CurrentGameDateTime.Value >= Game.DawnDateTime.Value) && (Game.CurrentGameDateTime.Value <= Game.DuskDateTime.Value);
}
