namespace AngbandOS.Core.Scripts;
internal class EarthquakeMutationScript : ActiveMutationScript
{
    private EarthquakeMutationScript(Game game) : base(game) { }
    public override string Name => "earthquake";
    public override void ExecuteScript()
    {
        if (!Game.IsQuest(Game.CurrentDepth.GetIntValue) && Game.CurrentDepth.GetIntValue != 0)
        {
            Game.Earthquake(Game.MapY.Value, Game.MapX.Value, 10);
        }
    }
}