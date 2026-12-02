namespace AngbandOS.Core.Scripts;
internal class EatRockMutationScript : ActiveMutationScript
{
    private EatRockMutationScript(Game game) : base(game) { }
    public override string Name => "eat rock";
    public override void ExecuteScript()
    {
        if (!Game.GetDirectionNoAim(out int dir))
        {
            return;
        }
        int y = Game.MapY.Value + Game.KeypadDirectionYOffset[dir];
        int x = Game.MapX.Value + Game.KeypadDirectionXOffset[dir];
        GridTile cPtr = Game.Grid[y][x];
        if (Game.GridPassable(y, x))
        {
            Game.MsgPrint("You bite into thin air!");
            return;
        }
        if (cPtr.FeatureType.IsPermanent)
        {
            Game.MsgPrint("Ouch!  This wall is harder than your teeth!");
            return;
        }
        if (cPtr.Monster is not null)
        {
            Game.MsgPrint("There's something in the way!");
            return;
        }
        if (cPtr.FeatureType.IsTree)
        {
            Game.MsgPrint("You don't like the woody taste!");
            return;
        }
        if (cPtr.FeatureType.IsVisibleDoor || cPtr.FeatureType.IsSecretDoor || cPtr.FeatureType.IsRubble)
        {
            Game.SetFood(Game.Food.Value + 3000);
        }
        else if (cPtr.FeatureType.IsVein)
        {
            Game.SetFood(Game.Food.Value + 5000);
        }
        else
        {
            Game.MsgPrint("This granite is very filling!");
            Game.SetFood(Game.Food.Value + 10000);
        }
        Game.RunIdentifiedScriptDirection(nameof(WallToMud1d30p20ProjectileScript), dir);
        int oy = Game.MapY.Value;
        int ox = Game.MapX.Value;
        Game.MapY.SetValue(y);
        Game.MapX.SetValue(x);
        Game.ConsoleView.RefreshMapLocation(Game.MapY.Value, Game.MapX.Value);
        Game.ConsoleView.RefreshMapLocation(oy, ox);
        Game.RecenterScreenAroundPlayer();
        Game.SingletonRepository.Get<FlaggedAction>(nameof(UpdateScentFlaggedAction)).Set();
        Game.SingletonRepository.Get<FlaggedAction>(nameof(UpdateLightFlaggedAction)).Set();
        Game.SingletonRepository.Get<FlaggedAction>(nameof(UpdateViewFlaggedAction)).Set();
        Game.SingletonRepository.Get<FlaggedAction>(nameof(UpdateDistancesFlaggedAction)).Set();
    }
}