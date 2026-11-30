// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.Scripts;

internal class CreateStairsScript : Script, IScript, ICastSpellScript
{
    private CreateStairsScript(Game game) : base(game) { }

    public void ExecuteCastSpellScript(Spell spell)
    {
        ExecuteScript();
    }

    /// <summary>
    /// Executes the script.
    /// </summary>
    /// <returns></returns>
    public void ExecuteScript()
    {
        if (!Game.CaveValidBold(Game.MapY.Value, Game.MapX.Value))
        {
            Game.MsgPrint("The object resists the spell.");
            return;
        }
        Game.DeleteObject(Game.MapY.Value, Game.MapX.Value);
        if (Game.CurrentDepth.GetIntValue <= 0)
        {
            Game.CaveSetFeat(Game.MapY.Value, Game.MapX.Value, Game.DownStaircaseTile);
        }
        else if (Game.IsQuest(Game.CurrentDepth.GetIntValue) || Game.CurrentDepth.GetIntValue >= Game.CurDungeon.MaxLevel)
        {
            Game.CaveSetFeat(Game.MapY.Value, Game.MapX.Value, Game.CurDungeon.Tower ? Game.DownStaircaseTile : Game.UpStaircaseTile);
        }
        else if (Game.RandomLessThan(100) < 50)
        {
            Game.CaveSetFeat(Game.MapY.Value, Game.MapX.Value, Game.DownStaircaseTile);
        }
        else
        {
            Game.CaveSetFeat(Game.MapY.Value, Game.MapX.Value, Game.UpStaircaseTile);
        }
    }
    public string LearnedDetails => "";
}
