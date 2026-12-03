namespace AngbandOS.Core.Scripts;
internal class HpToSpRandomMutationScript : UniversalScript
{
    private HpToSpRandomMutationScript(Game game) : base(game) { }

    public override void ExecuteScript()
    {
        if (Game.HasAntiMagic || base.Game.DieRoll(4000) != 1)
        {
            return;
        }
        int wounds = Game.MaxMana.Value - Game.Mana.Value;
        if (wounds <= 0)
        {
            return;
        }
        int healing = Game.Health.Value;
        if (healing > wounds)
        {
            healing = wounds;
        }
        Game.Mana.AddValue(healing);
        Game.TakeHit(healing, "blood rushing to the head");
    }
}