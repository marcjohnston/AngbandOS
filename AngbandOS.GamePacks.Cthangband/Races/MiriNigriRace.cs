// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.GamePacks.Cthangband;

public class MiriNigriRace : RaceGameConfiguration
{
    public override (int, string)[]? ExperienceLevelAndEnhancementBindingTuples => new (int, string)[] { 
        (1, nameof(MiriNigriRaceItemEnhancement)) 
    };
    public override string Title => "Miri Nigri";
    public override int BasePerception => 5;
    public override int MeleeToHit => 12;
    public override int RangedToHit => 5;
    public override int HitDieBonus => 11;
    public override int ExperienceFactor => 140;
    public override int BaseAge => 14;
    public override int AgeRange => 6;
    public override int InfraVision => 0;
    public override string[] RandomSelectionAvailableCharacterClassesBindingKeys => new string[] { nameof(CharacterClassesEnum.WarriorCharacterClass), nameof(CharacterClassesEnum.MageCharacterClass), nameof(CharacterClassesEnum.PriestCharacterClass), nameof(CharacterClassesEnum.RogueCharacterClass), nameof(CharacterClassesEnum.WarriorMageCharacterClass), nameof(CharacterClassesEnum.FanaticCharacterClass), nameof(CharacterClassesEnum.MonkCharacterClass), nameof(CharacterClassesEnum.MindcrafterCharacterClass), nameof(CharacterClassesEnum.HighMageCharacterClass), nameof(CharacterClassesEnum.DruidCharacterClass), nameof(CharacterClassesEnum.CultistCharacterClass), nameof(CharacterClassesEnum.ChosenOneCharacterClass), nameof(CharacterClassesEnum.MysticCharacterClass) };
    public override string Description => "Miri-Nigri are squat, toad-like chaos beasts. Their\nclose ties to chaos render them resistant to sound and\nimmune to confusion. However, their chaotic nature also\nmakes them prone to random mutation. Also, the outer gods\npay special attention to miri-nigri servants and they\nare more likely to interfere with them for good or ill.";

    /// <summary>
    /// Miri-Nigri 129->130->131->132->133->End
    /// </summary>
    public override int Chart => 129;
    public override string GenerateNameSyllableSetBindingKey => nameof(CthuloidSyllableSet);
    public override bool AutomaticallyGainsFirstLevelMutationAtBirth => true;
}
