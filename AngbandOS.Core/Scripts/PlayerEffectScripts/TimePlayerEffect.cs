// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.PlayerEffects;

internal class TimePlayerEffect : PlayerEffectUniversalScript
{
    private TimePlayerEffect(Game game) : base(game) { }
    public override string? BlindPreMessage => "You are hit by a blast from the past!";

    // Time drains whole points below 18 and individual units above it.
    // When the loss crosses 180, spend each remaining point as ten units.
    private int TimeDrain(int score)
    {
        const int step = global::AngbandOS.Core.Game.AbilityScoreStep;
        if (score <= 180)
            return Game.ClampInnateAbilityScore(((score + step - 1) / step) * 3 / 4 * step);

        int excess = score - 180;
        long loss = (18L + excess + 3) / 4;
        return Game.ClampInnateAbilityScore(loss <= excess ? score - loss : 180 - (loss - excess) * step);
    }

    public override IdentifiedResultEnum Apply(Monster mPtr, int dam)
    {
        string act = null;
        string killer = mPtr.IndefiniteVisibleName;
        if (Game.HasTimeResistance)
        {
            dam *= 4;
            dam /= Game.DieRoll(6) + 6;
            Game.MsgPrint("You feel as if time is passing you by.");
        }
        else
        {
            switch (Game.DieRoll(10))
            {
                case 1:
                case 2:
                case 3:
                case 4:
                case 5:
                    {
                        Game.MsgPrint("You feel life has clocked back.");
                        Game.LoseExperience(100 + (Game.ExperiencePoints.Value / 100 * Constants.MonDrainLife));
                        break;
                    }
                case 6:
                case 7:
                case 8:
                case 9:
                    {
                        WeightedRandom<Ability> abilitiesWeightedRandom = Game.SingletonRepository.ToWeightedRandom<Ability>();
                        Ability k = abilitiesWeightedRandom.Choose();
                        act = k.Act;
                        Game.MsgPrint($"You're not as {act} as you used to be...");
                        k.Innate = TimeDrain(k.Innate);
                        Game.SingletonRepository.Get<FlaggedAction>(nameof(UpdateBonusesFlaggedAction)).Set();
                        break;
                    }
                case 10:
                    {
                        Game.MsgPrint("You're not as powerful as you used to be...");
                        foreach (Ability ability in Game.SingletonRepository.Get<Ability>())
                        {
                            ability.Innate = TimeDrain(ability.Innate);
                        }
                        Game.SingletonRepository.Get<FlaggedAction>(nameof(UpdateBonusesFlaggedAction)).Set();
                        break;
                    }
            }
        }
        Game.TakeHit(dam, killer);
        return IdentifiedResultEnum.True;
    }
}
