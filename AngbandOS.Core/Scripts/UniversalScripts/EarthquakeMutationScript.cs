namespace AngbandOS.Core.Scripts;
internal class EarthquakeMutationScript : ActiveMutationScript
{
    private EarthquakeMutationScript(Game game) : base(game) { }
    public override string Name => "earthquake";
    public override void ExecuteScript()
    {
        if (!Game.IsQuest(Game.CurrentDepth.Value) && Game.CurrentDepth.Value != 0)
        {
            Game.Earthquake(Game.MapY.Value, Game.MapX.Value, 10);
        }
    }
}