// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.GamePacks.Cthangband;

public class DwarfRace : RaceGameConfiguration
{
    public override (int, string)[]? ExperienceLevelAndEnhancementBindingTuples => new (int, string)[] { 
        (1, nameof(DwarfRaceItemEnhancement)) 
    };
    public override string Title => "Dwarf";
    public override int BasePerception => 10;
    public override int MeleeToHit => 15;
    public override int RangedToHit => 0;
    public override int HitDieBonus => 11;
    public override int ExperienceFactor => 125;
    public override int BaseAge => 35;
    public override int AgeRange => 15;
    public override int InfraVision => 5;
    public override string[] RandomSelectionAvailableCharacterClassesBindingKeys => new string[] { nameof(CharacterClassesEnum.WarriorCharacterClass), nameof(CharacterClassesEnum.PriestCharacterClass), nameof(CharacterClassesEnum.DruidCharacterClass), nameof(CharacterClassesEnum.ChosenOneCharacterClass) };
    public override string Description => "Dwarves are short and stocky, and although not noted for\ntheir intelligence or subtlety they are generally very\npious. They are also rather resistant to spells. As natural\nminers, used to feeling their way around in the dark,\ndwarves are immune to all forms of blindness and can learn\nto detect secret doors and traps (at lvl 5).";

    /// <summary>
    /// Dwarf 16->17->18->57->58->59->60->61->End
    /// </summary>
    public override int Chart => 16;
    public override string? RacialPowerScriptBindingKey => nameof(RacialPowerScriptsEnum.UseRacialPowerScript);
    public override string GenerateNameSyllableSetBindingKey => nameof(DwarvenSyllableSet);
    public override (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedOnAbilityBindingKey, string SelfKnowledgeMessage)[]? RacialPowerDescriptionBindings => new (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedAbilityBindingKey, string SelfKnowledgeMessage)[]
    {
        (5, "detect doors+traps", "5", null, nameof(AbilitiesEnum.WisdomAbility), "You can find traps, doors and stairs")
    };
}
