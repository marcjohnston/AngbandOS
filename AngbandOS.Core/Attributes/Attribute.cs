// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core;

internal abstract class Attribute : IGetKey, IUniqueSequentialIndex, ISaveGameState
{
    protected Attribute(Game game, bool includeWhenItemUnknown) // This object is a singleton
    {
        Game = game;
        IncludeWhenItemUnknown = includeWhenItemUnknown;
    }

    /// <summary>
    /// Returns the unique index of the attribute.  This property implements the IIndexedSingletons.
    /// </summary>
    public int Index { get; set; } = -1; // Preset for overwrite detection.

    public abstract string Key { get; }

    /// <summary>
    /// Returns true when this attribute is included in the known equipment attribute set even if its item is unknown.
    /// </summary>
    public bool IncludeWhenItemUnknown { get; private set; } = true;

    public string GetKey => Key;

    protected Game Game { get; }

    public abstract EffectiveAttributeValue CreateEffectiveAttributeValue();

    public void Bind() { }

    public void RestoreGame(RestoreGameState restoreGameState)
    {
        Index = restoreGameState.GetByKey(nameof(Index)).GetInt();
    }
    public void InitializationComplete() { }

    public virtual GameStateBag? SaveGame(SaveGameState saveGameState)
    {
        return new DictionaryGameStateBag(
            (nameof(Index), new IntValueGameStateBag(Index))
        );
    }

    public override string ToString()
    {
        return $"Key: {Key} Index: {Index}";
    }
}
