// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.Scripts;

internal class RestInRoomScript : Script, IScript, ICastSpellScript
{
    private RestInRoomScript(Game game) : base(game) { }

    public void ExecuteCastSpellScript(Spell spell)
    {
        ExecuteScript();
    }

    /// <summary>
    /// Returns information about the script, or blank if there is no detailed information.  Returns blank, by default.
    /// </summary>
    public string LearnedDetails => "";

    /// <summary>
    /// Executes the rest in a room script.
    /// </summary>
    /// <returns></returns>
    public void ExecuteScript()
    {
        bool toDusk = Game.Race.RestsTillDuskInsteadOfDawn;
        if (toDusk)
        {
            Game.ToNextDusk();
            Game.MsgPrint("You awake, ready for the night.");
            Game.MsgPrint("You eat a tasty supper.");
        }
        else
        {
            Game.ToNextDawn();
            Game.MsgPrint("You awake refreshed for the new day.");
            Game.MsgPrint("You eat a hearty breakfast.");
        }
    }
}
