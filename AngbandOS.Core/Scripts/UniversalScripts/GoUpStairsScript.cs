// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.Scripts;

internal class GoUpStairsScript : UniversalScript
{
    private GoUpStairsScript(Game game) : base(game) { }

    /// <summary>
    /// Executes the go up stairs script.
    /// </summary>
    /// <returns></returns>
    public override void ExecuteScript()
    {
        // We need to actually be on an up staircase
        GridTile tile = Game.Grid[Game.MapY.Value][Game.MapX.Value];
        if (!tile.FeatureType.IsUpStaircase)
        {
            Game.MsgPrint("I see no up staircase here.");
            Game.EnergyUse = 0;
            return;
        }
        // Use no energy, so monsters in the new level don't get to go first
        Game.EnergyUse = 0;
        // If we're outside then we must be entering a tower
        if (Game.CurrentDepth.GetIntValue == 0)
        {
            Game.CurDungeon = Game.Wilderness[Game.WildernessY][Game.WildernessX].Dungeon;
            Game.MsgPrint($"You enter {Game.CurDungeon.Name}");
        }
        else
        {
            Game.MsgPrint("You enter a maze of up staircases.");
        }
        Game.MsgPrint(string.Empty);
        Game.HandleStuff();
        Game.UpdateScreen();
        // In a tower, going up increases our level number
        if (Game.CurDungeon.Tower)
        {
            int stairLength = Game.DieRoll(5);
            if (stairLength > Game.CurrentDepth.GetIntValue)
            {
                stairLength = 1;
            }
            // Make sure we don't go past a quest level
            for (int i = 0; i < stairLength; i++)
            {
                Game.CurrentDepth.AddValue(1);
                if (Game.IsQuest(Game.CurrentDepth.GetIntValue))
                {
                    break;
                }
            }
            // Make sure we don't go deeper than the dungeon depth
            if (Game.CurrentDepth.GetIntValue > Game.CurDungeon.MaxLevel)
            {
                Game.CurrentDepth.SetValue(Game.CurDungeon.MaxLevel);
            }
        }
        else
        {
            // We're not in a tower, so going up decreases our level number
            int j = Game.DieRoll(Game.OneInChanceUpStairsReturnsToTownLevel);
            if (j > Game.CurrentDepth.GetIntValue)
            {
                j = 1;
            }
            Game.CurrentDepth.SetValue(-j);
            if (Game.CurrentDepth.GetIntValue < 0)
            {
                Game.CurrentDepth.SetValue(0);
            }
            if (Game.CurrentDepth.GetIntValue == 0)
            {
                Game.WildernessX = Game.CurDungeon.X;
                Game.WildernessY = Game.CurDungeon.Y;
                Game.CameFrom = LevelStartEnum.StartStairs;
            }
        }
        Game.NewLevelFlag = true;
        Game.CreateDownStair = true;
    }
}
