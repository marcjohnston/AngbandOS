// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.GamePacks.Cthangband;

public class ElfRace : RaceGameConfiguration
{
    public override (int, string)[]? ExperienceLevelAndEnhancementBindingTuples => new (int, string)[] { 
        (1, nameof(ElfRaceItemEnhancement)) 
    };
    public override string Title => "Elf";
    public override int BasePerception => 12;
    public override int MeleeToHit => -5;
    public override int RangedToHit => 15;
    public override int HitDieBonus => 8;
    public override int ExperienceFactor => 120;
    public override int BaseAge => 75;
    public override int AgeRange => 75;
    public override int InfraVision => 3;
    public override string[] RandomSelectionAvailableCharacterClassesBindingKeys => new string[] { nameof(CharacterClassesEnum.WarriorCharacterClass), nameof(CharacterClassesEnum.MageCharacterClass), nameof(CharacterClassesEnum.PriestCharacterClass), nameof(CharacterClassesEnum.RogueCharacterClass), nameof(CharacterClassesEnum.RangerCharacterClass), nameof(CharacterClassesEnum.WarriorMageCharacterClass), nameof(CharacterClassesEnum.MonkCharacterClass), nameof(CharacterClassesEnum.MindcrafterCharacterClass), nameof(CharacterClassesEnum.HighMageCharacterClass), nameof(CharacterClassesEnum.DruidCharacterClass), nameof(CharacterClassesEnum.CultistCharacterClass), nameof(CharacterClassesEnum.ChannelerCharacterClass), nameof(CharacterClassesEnum.ChosenOneCharacterClass), nameof(CharacterClassesEnum.MysticCharacterClass) };
    public override string Description => "Elves are creatures of the woods, and cultivate a symbiotic\nrelationship with trees. While not the sturdiest of races,\nthey are dextrous and have excellent mental faculties.\nBecause they are partially photosynthetic, elves are able\nto resist light based attacks.";

    /// <summary>
    /// Elf 7->8->9->54->55->56->End 
    /// </summary>
    public override int Chart => 7;
    public override string GenerateNameSyllableSetBindingKey => nameof(ElvishSyllableSet);
}
