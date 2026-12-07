// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.GamePacks.Cthangband;

public class HobbitRace : RaceGameConfiguration
{
    public override (int, string)[]? ExperienceLevelAndEnhancementBindingTuples => new (int, string)[] { 
        (1, nameof(HobbitRaceItemEnhancement)) 
    };
    public override string Title => "Hobbit";
    public override int BasePerception => 15;
    public override int MeleeToHit => -10;
    public override int RangedToHit => 20;
    public override int HitDieBonus => 7;
    public override int ExperienceFactor => 110;
    public override int BaseAge => 21;
    public override int AgeRange => 12;
    public override int InfraVision => 4;
    public override string[] RandomSelectionAvailableCharacterClassesBindingKeys => new string[] { nameof(CharacterClassesEnum.WarriorCharacterClass), nameof(CharacterClassesEnum.MageCharacterClass), nameof(CharacterClassesEnum.RogueCharacterClass), nameof(CharacterClassesEnum.HighMageCharacterClass), nameof(CharacterClassesEnum.DruidCharacterClass), nameof(CharacterClassesEnum.CultistCharacterClass), nameof(CharacterClassesEnum.ChannelerCharacterClass), nameof(CharacterClassesEnum.MysticCharacterClass) };
    public override string Description => "Hobbits are small and surprisingly dextrous given their\npropensity for plumpness. They make excellent burglars\nand are adept at spell casting too. Hobbits can't have\ntheir dexterity reduced, and they can learn to put together\nnourishing meals from the barest scraps (at lvl 15).";

    /// <summary>
    /// Hobbit 10->11->3->50->51->52->53->End
    /// </summary>
    public override int Chart => 10;

    public override string? RacialPowerScriptBindingKey => nameof(RacialPowerScriptsEnum.UseRacialPowerScript);
    public override string GenerateNameSyllableSetBindingKey => nameof(HobbitSyllableSet);
    public override (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedOnAbilityBindingKey, string SelfKnowledgeMessage)[]? RacialPowerDescriptionBindings => new (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedAbilityBindingKey, string SelfKnowledgeMessage)[]
    {
        (15, "create food", "10", null, nameof(AbilitiesEnum.IntelligenceAbility), "You can produce food")
    };
}
