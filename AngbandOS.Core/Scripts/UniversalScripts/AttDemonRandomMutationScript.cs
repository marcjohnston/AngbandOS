namespace AngbandOS.Core.Scripts;
internal class AttDemonRandomMutationScript : UniversalScript
{
    private AttDemonRandomMutationScript(Game game) : base(game) { }
    public override void ExecuteScript()
    {
        if (Game.HasAntiMagic || base.Game.DieRoll(6666) != 666)
        {
            return;
        }
        bool dSummon;
        if (base.Game.DieRoll(6) == 1)
        {
            dSummon = Game.SummonSpecific(Game.MapY.Value, Game.MapX.Value, Game.Difficulty, Game.SingletonRepository.Get<MonsterRaceFilter>(nameof(DemonMonsterRaceFilter)), true, true);
        }
        else
        {
            dSummon = Game.SummonSpecific(Game.MapY.Value, Game.MapX.Value, Game.Difficulty, Game.SingletonRepository.Get<MonsterRaceFilter>(nameof(DemonMonsterRaceFilter)), true, false);
        }
        if (!dSummon)
        {
            return;
        }
        Game.MsgPrint("You have attracted a demon!");
        Game.Disturb(false);
    }
}