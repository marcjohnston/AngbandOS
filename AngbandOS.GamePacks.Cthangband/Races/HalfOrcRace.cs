// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.GamePacks.Cthangband;

public class HalfOrcRace : RaceGameConfiguration
{
    public override (int, string)[]? ExperienceLevelAndEnhancementBindingTuples => new (int, string)[] { 
        (1, nameof(HalfOrcRaceItemEnhancement)) 
    };
    public override string Title => "Half Orc";
    public override int BasePerception => 7;
    public override int MeleeToHit => 12;
    public override int RangedToHit => -5;
    public override int HitDieBonus => 10;
    public override int ExperienceFactor => 110;
    public override int BaseAge => 11;
    public override int AgeRange => 4;
    public override int InfraVision => 3;
    public override string[] RandomSelectionAvailableCharacterClassesBindingKeys => new string[] { nameof(CharacterClassesEnum.WarriorCharacterClass), nameof(CharacterClassesEnum.PriestCharacterClass), nameof(CharacterClassesEnum.RogueCharacterClass), nameof(CharacterClassesEnum.FanaticCharacterClass), nameof(CharacterClassesEnum.MonkCharacterClass), nameof(CharacterClassesEnum.DruidCharacterClass), nameof(CharacterClassesEnum.MysticCharacterClass) };
    public override string Description => "Half-Orcs are stronger than humans, and less dimwitted\ntheir orcish parentage would lead you to assume.\nHalf-Orcs are born of darkness and are resistant to that\nform of attack. They are also able to learn to shrug off\nmagical fear (at lvl 5).";

    /// <summary>
    /// Half-Orc 19->20->2->3->50->51->52->53->End
    /// </summary>
    public override int Chart => 19;

    public override string? RacialPowerScriptBindingKey => nameof(RacialPowerScriptsEnum.UseRacialPowerScript);
    public override string GenerateNameSyllableSetBindingKey => nameof(OrcishSyllableSet);

     public override (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedOnAbilityBindingKey, string SelfKnowledgeMessage)[]? RacialPowerDescriptionBindings => new (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedAbilityBindingKey, string SelfKnowledgeMessage)[]
    {
        (3, "remove fear", "5", null, nameof(AbilitiesEnum.WisdomAbility), "You can remove fear")
    };
}
