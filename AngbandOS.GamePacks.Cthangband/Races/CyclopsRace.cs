// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.GamePacks.Cthangband;

public class CyclopsRace : RaceGameConfiguration
{
    public override (int, string)[]? ExperienceLevelAndEnhancementBindingTuples => new (int, string)[] { 
        (1, nameof(CyclopsRaceItemEnhancement)) 
    };
    public override string Title => "Cyclops";
    public override int BasePerception => 5;
    public override int MeleeToHit => 20;
    public override int RangedToHit => 12;
    public override int HitDieBonus => 13;
    public override int ExperienceFactor => 130;
    public override int BaseAge => 50;
    public override int AgeRange => 24;
    public override int InfraVision => 1;
    public override string[] RandomSelectionAvailableCharacterClassesBindingKeys => new string[] { nameof(CharacterClassesEnum.WarriorCharacterClass), nameof(CharacterClassesEnum.PriestCharacterClass) };
    public override string Description => "Cyclopes are one eyed giants, often seen as freaks by the\nother races. They can learn to throw boulders (at lvl 20)\nand although they have weak eyesight their hearing is very\nkeen and hard to damage, so they are resistant to sound\nbased attacks.";

    /// <summary>
    /// Cyclops 77->109->110->111->112->End
    /// </summary>
    public override int Chart => 77;

    public override string? RacialPowerScriptBindingKey => nameof(RacialPowerScriptsEnum.UseRacialPowerScript);
    public override string GenerateNameSyllableSetBindingKey => nameof(DwarvenSyllableSet);
    public override (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedOnAbilityBindingKey, string SelfKnowledgeMessage)[]? RacialPowerDescriptionBindings => new (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedAbilityBindingKey, string SelfKnowledgeMessage)[]
    {
        (20, "throw boulder", "15", ("dam", "3*X"), nameof(AbilitiesEnum.StrengthAbility), "You can throw a boulder")
    };
}
