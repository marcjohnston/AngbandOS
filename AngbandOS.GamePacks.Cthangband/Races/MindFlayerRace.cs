// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.GamePacks.Cthangband;

public class MindFlayerRace : RaceGameConfiguration
{
    public override (int, string)[]? ExperienceLevelAndEnhancementBindingTuples => new (int, string)[] { 
        (1, nameof(MindFlayerRaceItemEnhancement)),
        (15, nameof(MindFlayerRaceLevel15ItemEnhancement)),
        (30, nameof(MindFlayerRaceLevel30ItemEnhancement))
    };
    public override string Title => "Mind Flayer";
    public override int BasePerception => 12;
    public override int MeleeToHit => -10;
    public override int RangedToHit => -5;
    public override int HitDieBonus => 9;
    public override int ExperienceFactor => 140;
    public override int BaseAge => 100;
    public override int AgeRange => 25;
    public override int InfraVision => 4;
    public override string[] RandomSelectionAvailableCharacterClassesBindingKeys => new string[] { nameof(CharacterClassesEnum.MageCharacterClass), nameof(CharacterClassesEnum.PriestCharacterClass), nameof(CharacterClassesEnum.WarriorMageCharacterClass), nameof(CharacterClassesEnum.MonkCharacterClass), nameof(CharacterClassesEnum.MindcrafterCharacterClass), nameof(CharacterClassesEnum.HighMageCharacterClass), nameof(CharacterClassesEnum.CultistCharacterClass), nameof(CharacterClassesEnum.ChosenOneCharacterClass), nameof(CharacterClassesEnum.MysticCharacterClass) };
    public override string Description => "Mind-Flayers are slimy humanoids with squid-like tentacles\naround their mouths. They are all psychic, and neither\ntheir intelligence nor their wisdom can be reduced. They\ncan learn to see invisible (at lvl 15), blast people's\nminds (at lvl 15), and gain telepathy (at lvl 30).";

    /// <summary>
    /// Mind-Flayer 93->93->End
    /// </summary>
    public override int Chart => 92;

    public override string? RacialPowerScriptBindingKey => nameof(RacialPowerScriptsEnum.UseRacialPowerScript);
    public override string GenerateNameSyllableSetBindingKey => nameof(CthuloidSyllableSet);
    public override string ChanceOfSanityBlastImmunityExpressionText => "100";
    public override (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedOnAbilityBindingKey, string SelfKnowledgeMessage)[]? RacialPowerDescriptionBindings => new (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedAbilityBindingKey, string SelfKnowledgeMessage)[]
    {
        (15, "mind blast", "12", ("dam", "X"), nameof(AbilitiesEnum.IntelligenceAbility), "You can mind blast your enemies"),
    };
}
