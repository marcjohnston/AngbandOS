// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.GamePacks.Cthangband;

public class HalfTrollRace : RaceGameConfiguration
{
    public override (int, string)[]? ExperienceLevelAndEnhancementBindingTuples => new (int, string)[] { 
        (1, nameof(HalfTrollRaceItemEnhancement)),
        (15, nameof(HalfTrollRaceLevel15ItemEnhancement))
    };
    public override string Title => "Half Troll";
    public override int BasePerception => 5;
    public override int MeleeToHit => 20;
    public override int RangedToHit => -10;
    public override int HitDieBonus => 12;
    public override int ExperienceFactor => 137;
    public override int BaseAge => 20;
    public override int AgeRange => 10;
    public override int InfraVision => 3;
    public override string[] RandomSelectionAvailableCharacterClassesBindingKeys => new string[] { nameof(CharacterClassesEnum.WarriorCharacterClass), nameof(CharacterClassesEnum.PriestCharacterClass), nameof(CharacterClassesEnum.DruidCharacterClass) };
    public override string Description => "Half-Trolls make up for their stupidity by being almost\npure muscle, as strong as creatures much larger than they.\nThey can't have their strength reduced, and as they grow\nstronger they can go into a berserk rage (at lvl 10),\nregenerate wounds (at lvl 15), and survive on less food\n(at lvl 15).";

    /// <summary>
    /// Half-Troll 22->23->62->63->64->65->66->End
    /// </summary>
    public override int Chart => 22;

    public override string? RacialPowerScriptBindingKey => nameof(RacialPowerScriptsEnum.UseRacialPowerScript);
    public override string GenerateNameSyllableSetBindingKey => nameof(OrcishSyllableSet);

    public override (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedOnAbilityBindingKey, string SelfKnowledgeMessage)[]? RacialPowerDescriptionBindings => new (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedAbilityBindingKey, string SelfKnowledgeMessage)[]
    {
        (10, "berserk", "12", null, nameof(AbilitiesEnum.WisdomAbility), "You enter berserk fury")
    };
}
