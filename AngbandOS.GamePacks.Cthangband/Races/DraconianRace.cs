// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.GamePacks.Cthangband;

public class DraconianRace : RaceGameConfiguration
{
    public override (int, string)[]? ExperienceLevelAndEnhancementBindingTuples => new (int, string)[] { 
        (1, nameof(DraconianRaceItemEnhancement)),
        (5, nameof(DraconianRaceLevel5ItemEnhancement)),
        (10, nameof(DraconianRaceLevel10ItemEnhancement)),
        (15, nameof(DraconianRaceLevel15ItemEnhancement)),
        (20, nameof(DraconianRaceLevel20ItemEnhancement)),
        (35, nameof(DraconianRaceLevel35ItemEnhancement))
    };
    public override string Title => "Draconian";
    public override int BasePerception => 10;
    public override int MeleeToHit => 5;
    public override int RangedToHit => 5;
    public override int HitDieBonus => 11;
    public override int ExperienceFactor => 250;
    public override int BaseAge => 75;
    public override int AgeRange => 33;
    public override int InfraVision => 2;
    public override string[] RandomSelectionAvailableCharacterClassesBindingKeys => new string[] { nameof(CharacterClassesEnum.WarriorCharacterClass), nameof(CharacterClassesEnum.MageCharacterClass), nameof(CharacterClassesEnum.PriestCharacterClass), nameof(CharacterClassesEnum.RangerCharacterClass), nameof(CharacterClassesEnum.WarriorMageCharacterClass), nameof(CharacterClassesEnum.MonkCharacterClass), nameof(CharacterClassesEnum.MindcrafterCharacterClass), nameof(CharacterClassesEnum.HighMageCharacterClass), nameof(CharacterClassesEnum.DruidCharacterClass), nameof(CharacterClassesEnum.CultistCharacterClass), nameof(CharacterClassesEnum.ChosenOneCharacterClass), nameof(CharacterClassesEnum.MysticCharacterClass) };
    public override string Description => "Draconians are related to dragons and this shows both in\ntheir physical superiority and their legendary arrogance.\nAs well as having a breath weapon, their wings let them\navoid falling damage, and they can learn to resist fire\n(at lvl 5), cold (at lvl 10), acid (at lvl 15), lightning\n(at lvl 20), and poison (at lvl 35).";

    /// <summary>
    /// Draconian 89->90->91->End
    /// </summary>
    public override int Chart => 89;

    public override string? RacialPowerScriptBindingKey => nameof(RacialPowerScriptsEnum.DraconianRacialPowerScript);
    public override string GenerateNameSyllableSetBindingKey => nameof(GnomishSyllableSet);
    public override (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedOnAbilityBindingKey, string SelfKnowledgeMessage)[]? RacialPowerDescriptionBindings => new (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedAbilityBindingKey, string SelfKnowledgeMessage)[]
    {
        (20, "breath weapon", "2 * X", ("dam", "2 * X"), nameof(AbilitiesEnum.ConstitutionAbility), "You can breathe.")
    };
}
