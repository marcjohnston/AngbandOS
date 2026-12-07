// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.GamePacks.Cthangband;

public class VampireRace : RaceGameConfiguration
{
    public override (int, string)[]? ExperienceLevelAndEnhancementBindingTuples => new (int, string)[] { 
        (1, nameof(VampireRaceItemEnhancement)) 
    };
    public override string Title => "Vampire";
    public override int BasePerception => 8;
    public override int MeleeToHit => 5;
    public override int RangedToHit => 0;
    public override int HitDieBonus => 11;
    public override int ExperienceFactor => 200;
    public override int BaseAge => 100;
    public override int AgeRange => 30;
    public override int InfraVision => 5;
    public override string[] RandomSelectionAvailableCharacterClassesBindingKeys => new string[] { nameof(CharacterClassesEnum.WarriorCharacterClass), nameof(CharacterClassesEnum.MageCharacterClass), nameof(CharacterClassesEnum.PriestCharacterClass), nameof(CharacterClassesEnum.RogueCharacterClass), nameof(CharacterClassesEnum.RangerCharacterClass), nameof(CharacterClassesEnum.PaladinCharacterClass), nameof(CharacterClassesEnum.WarriorMageCharacterClass), nameof(CharacterClassesEnum.FanaticCharacterClass), nameof(CharacterClassesEnum.MonkCharacterClass), nameof(CharacterClassesEnum.MindcrafterCharacterClass), nameof(CharacterClassesEnum.HighMageCharacterClass), nameof(CharacterClassesEnum.DruidCharacterClass), nameof(CharacterClassesEnum.CultistCharacterClass), nameof(CharacterClassesEnum.ChannelerCharacterClass), nameof(CharacterClassesEnum.ChosenOneCharacterClass), nameof(CharacterClassesEnum.MysticCharacterClass) };
    public override string Description => "Vampires are powerful undead. They resist darkness, nether,\ncold, poison, and having their life force drained. Vampires\nproduce their own ethereal light in the dark, but are hurt\nby direct sunlight. They can learn to drain the life force\nfrom their foes (at lvl 2).";

    /// <summary>
    /// Vampire 113->114->115->116->117->End
    /// </summary>
    public override int Chart => 113;

    public override string? RacialPowerScriptBindingKey => nameof(RacialPowerScriptsEnum.UseRacialPowerScript);
    public override string GenerateNameSyllableSetBindingKey => nameof(HumanSyllableSet);
    public override (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedOnAbilityBindingKey, string SelfKnowledgeMessage)[]? RacialPowerDescriptionBindings => new (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedAbilityBindingKey, string SelfKnowledgeMessage)[]
    {
        (2, "drain life", "1 + (X / 3)", ("dam", "X + (X / 10)d(X / 10)"), nameof(AbilitiesEnum.WisdomAbility), "You can steal life from a foe")
    };
    public override bool RestsTillDuskInsteadOfDawn => true;

    public override bool IsBurnedBySunlight => true;

    public override bool IsDamagedByDarkness => false;

    public override (string? ItemFactoryBindingKey, string SustenanceScriptsBindingKey)[] SustenanceScriptsBindings => new (string?, string)[]
    {
        (null, nameof(VampireSustenanceScript)),
    };
    public override bool OutfitsWithScrollsOfLight => true;
    public override string ChanceOfSanityBlastImmunityExpressionText => "X+25";

    /// <summary>
    /// Vampire races that are not invulnerable, do not have resistance to light and are on the town level or higher during the daytime will take a hit when the grid tile is
    /// self-lit.
    /// </summary>
    public override string? TurnCompletedScriptBindingKey => nameof(SystemScriptsEnum.VampireTurnCompletedScript);
    public override string? DisableRegenerationConditionalBindingKey => nameof(VampireDisableRegnerationConditional);
}
