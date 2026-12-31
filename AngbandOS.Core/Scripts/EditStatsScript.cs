// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.Scripts;

internal class EditStatsScript : Script, IScript, ICastSpellScript
{
    private EditStatsScript(Game game) : base(game) { }

    public void ExecuteCastSpellScript(Spell spell)
    {
        ExecuteScript();
    }

    /// <summary>
    /// Returns information about the script, or blank if there is no detailed information.  Returns blank, by default.
    /// </summary>
    public string LearnedDetails => "";

    /// <summary>
    /// Allows the wizard to edit all of the player stats.
    /// </summary>
    /// <returns></returns>
    public void ExecuteScript()
    {
        // Keep the historical editor input and recorded keystrokes in classic score units.
        int minimum = AbilityScoreRules.ToClassic(Game.AbilityScores.Minimum);
        int maximum = AbilityScoreRules.ToClassic(Game.AbilityScores.MaximumInnate);
        foreach (Ability ability in Game.SingletonRepository.Get<Ability>())
        {
            if (Game.RenderPromptAndGetRecordedInteger($"{ability.Name} ({minimum}-{maximum}): ",
                AbilityScoreRules.ToClassic(ability.InnateMax), maximum.ToString().Length, out int? abilityValue)
                && abilityValue.HasValue)
            {
                int input = Math.Clamp(abilityValue.Value, minimum, maximum);
                ability.Innate = Game.AbilityScores.ClampInnate(AbilityScoreRules.FromClassic(input));
                ability.InnateMax = ability.Innate;
            }
        }
        if (Game.RenderPromptAndGetRecordedInteger("Gold: ", Game.Gold.Value, out int? goldValue))
        {
            if (goldValue < 0)
            {
                goldValue = 0;
            }
            Game.Gold.SetValue(goldValue.Value);
        }
        if (Game.RenderPromptAndGetRecordedInteger("Mana: ", Game.Mana.Value, out int? manaValue))
        {
            if (manaValue < 0)
            {
                manaValue = 0;
            }
            Game.Mana.SetValue(manaValue.Value);
        }
        if (Game.RenderPromptAndGetRecordedInteger("Experience: ", Game.MaxExperienceGained.Value, out int? experienceValue))
        {
            if (experienceValue < 0)
            {
                experienceValue = 0;
            }
            Game.MaxExperienceGained.SetValue(experienceValue.Value);
        }

        Game.CheckExperience();
        Game.RunScript(nameof(RedrawScript));
    }
}
