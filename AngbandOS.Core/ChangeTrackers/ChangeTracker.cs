// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.Properties;

/// <summary>
/// Represents a base class for any value that participates in change tracking.  Various types of value data types are built using derived classes; <see cref="IntValue"/>.
/// </summary>
/// <remarks>
/// This object has dual restore options.
/// </remarks>
internal abstract class ChangeTracker : IChangeTracker, IGetKey, ISaveGameState
{
    protected Game Game { get; }
    protected ChangeTracker(Game game)
    {
        Game = game;
    }
    protected ChangeTracker(Game game, RestoreGameState restoreGameState) : this(game)
    {
        IsChanged = restoreGameState.GetByKey(nameof(IsChanged)).GetBool();
    }

    public virtual GameStateBag? SaveGame(SaveGameState saveGameState)
    {
        return new DictionaryGameStateBag(
            (nameof(IsChanged), saveGameState.CreateGameStateBag(IsChanged))
        );
    }

    /// <summary>
    /// Sets the change flag to true to indicate that the value has changed.  This should only be performed by derived classes when the internal value changes.
    /// </summary>
    public void SetChangedFlag()
    {
        IsChanged = true;
    }

    /// <summary>
    /// Removes the change flag to indicate that the change has been processed.  This method is public because the consuming application needs to process the change.
    /// </summary>
    public void ClearChangedFlag()
    {
        IsChanged = false;
    }

    /// <summary>
    /// Returns true, when the value has changed.  Use the <see cref="ClearChangedFlag"/> to reset the flag.
    /// </summary>
    public bool IsChanged { get; private set; }

    public virtual string Key => GetType().Name;

    public string GetKey => Key;

    public override string ToString()
    {
        throw new Exception($"ToString override missing for {GetType().Name}.");
    }

    public virtual void Bind() { }
    public virtual void RestoreGame(RestoreGameState restoreGameState) 
    { 
        IsChanged = restoreGameState.GetByKey(nameof(IsChanged)).GetBool();
    }
    public virtual void InitializationComplete() { }

    protected void SetValueWithChangeDetection(bool areEqual, Action assignValue)
    {
        // TODO: Currently there is no detection that the value is actually changing.  This allows us to use the Gold = Gold to set the flag for FlaggedActions compatability
        // Allow derived classes to perform additional after set functionality.
        OnBeforeSet();

        assignValue();

        // Call the set method for the base Property class.
        if (!areEqual)
        {
            SetChangedFlag();
        }

        // Call the set method for the base Property class.
        SetChangedFlag();

        // Allow derived classes to perform additional after set functionality.
        OnAfterSet();
    }

    protected virtual void OnBeforeSet() { }
    protected virtual void OnAfterSet() { }
}
