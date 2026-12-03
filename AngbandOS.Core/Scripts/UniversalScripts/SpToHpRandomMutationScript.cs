namespace AngbandOS.Core.Scripts;
internal class SpToHpRandomMutationScript : UniversalScript
{
    private SpToHpRandomMutationScript(Game game) : base(game) { }

    public override void ExecuteScript()
    {
        if (base.Game.DieRoll(2000) != 1)
        {
            return;
        }
        int wounds = Game.MaxHealth.Value - Game.Health.Value;
        if (wounds <= 0)
        {
            return;
        }
        int healing = Game.Mana.Value;
        if (healing > wounds)
        {
            healing = wounds;
        }
        Game.RestoreHealth(healing);
        Game.Mana.AddValue(-healing);
    }
}