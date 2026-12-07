// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.GamePacks.Cthangband;

public class ZombieRace : RaceGameConfiguration
{
    public override (int, string)[]? ExperienceLevelAndEnhancementBindingTuples => new (int, string)[] { 
        (1, nameof(ZombieRaceItemEnhancement)),
        (5, nameof(ZombieRaceLevel5ItemEnhancement))
    };
    public override string Title => "Zombie";
    public override int BasePerception => 5;
    public override int MeleeToHit => 15;
    public override int RangedToHit => 0;
    public override int HitDieBonus => 13;
    public override int ExperienceFactor => 135;
    public override int BaseAge => 100;
    public override int AgeRange => 30;
    public override int InfraVision => 2;
    public override string[] RandomSelectionAvailableCharacterClassesBindingKeys => new string[] { nameof(CharacterClassesEnum.WarriorCharacterClass) };
    public override string Description => "Zombies are undead creatures. Their decayed flesh resists\nnether and poison, and having their life force drained.\nZombies digest food slowly, and can see invisible monsters.\nThey can learn to restore their life force (at lvl 30).";

    /// <summary>
    /// Zombie 107->108->62->63->64->65->66->End
    /// </summary>
    public override int Chart => 107;

    public override string? RacialPowerScriptBindingKey => nameof(RacialPowerScriptsEnum.UseRacialPowerScript);
    public override string GenerateNameSyllableSetBindingKey => nameof(HumanSyllableSet);
    public override (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedOnAbilityBindingKey, string SelfKnowledgeMessage)[]? RacialPowerDescriptionBindings => new (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedAbilityBindingKey, string SelfKnowledgeMessage)[]
    {
        (30, "restore life", "30", null, nameof(AbilitiesEnum.WisdomAbility), "You can restore lost life forces")
    };
    public override bool RestsTillDuskInsteadOfDawn => true;
    public override (string? ItemFactoryBindingKey, string SustenanceScriptsBindingKey)[] SustenanceScriptsBindings => new (string?, string)[]
    {
        (null, nameof(ZombieSustenanceScript)),
    };
    public override int? ImmuneToBleedingAtLevel => 12;

    public override string ChanceOfSanityBlastImmunityExpressionText => "X+25";
}
