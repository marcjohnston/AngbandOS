// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core;

internal class InnateTotals : IGetKey, ISaveGameState, IToJson
{
    private Game Game { get; }
    public InnateTotals(Game game, InnateTotalsGameConfiguration gameConfiguration)
    {
        Game = game;   
        Key = gameConfiguration.GetKey;
        CharacterClassBindingKey = gameConfiguration.CharacterClassBindingKey;
        RaceBindingKey = gameConfiguration.RaceBindingKey;
        MaxInnates = gameConfiguration.MaxInnates;
    }
    public string Key { get; }
    public string GetKey => Key;
    public CharacterClass? CharacterClass { get; private set; }
    public Race? Race { get; private set; }
    public string? CharacterClassBindingKey { get; }
    public string? RaceBindingKey { get; }
    public int[] MaxInnates { get; }
    /// <summary>Number of specified keys. Each class or race restriction contributes one.</summary>
    public int Rank { get; private set; }

    /// <summary>Resolves configuration references before validation on both new and restored games.</summary>
    public void Bind()
    {
        CharacterClass = Game.SingletonRepository.GetNullable<CharacterClass>(CharacterClassBindingKey);
        Race = Game.SingletonRepository.GetNullable<Race>(RaceBindingKey);
        Rank = (CharacterClass is null ? 0 : 1) + (Race is null ? 0 : 1);
    }

    /// <summary>All values come from the gamepack, so there is no per-game state to restore.</summary>
    public void RestoreGame(RestoreGameState restoreGameState) { }
    public void InitializationComplete() { }

    public GameStateBag? SaveGame(SaveGameState saveGameState) => null;

    /// <summary>Exports this starting score definition for a gamepack file.</summary>
    /// <remarks>The configuration derives its composite key from the two binding keys.
    /// Null keys preserve wildcard matches. The score array retains its configured order.</remarks>
    public string ToJson()
    {
        InnateTotalsGameConfiguration definition = new()
        {
            CharacterClassBindingKey = CharacterClassBindingKey,
            RaceBindingKey = RaceBindingKey,
            MaxInnates = MaxInnates
        };
        return JsonSerializer.Serialize(definition, Game.GetJsonSerializerOptions());
    }
}
