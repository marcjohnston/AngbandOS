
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
/// The self lit property of the grid tile has no change detection, so we will omit dependencies.
/// </remarks>
internal class CurrentGridTileIsSelfLitBoolFunction : BoolFunction
{
    private CurrentGridTileIsSelfLitBoolFunction(Game game) : base(game) { } // This object is a singleton.
    public override bool GetBoolValue => Game.Grid[Game.MapY.Value][Game.MapX.Value].SelfLit;
}