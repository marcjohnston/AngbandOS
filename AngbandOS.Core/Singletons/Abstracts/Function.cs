
// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core;

internal abstract class Function : IChangeTracker, ISaveGameState, IGetKey
{
    protected Game Game { get; }

    protected Function(Game game)
    {
        Game = game;
    }

    public virtual GameStateBag? SaveGame(SaveGameState saveGameState) => null;

    public virtual void RestoreGame(RestoreGameState restoreGameState) { }

    /// <summary>
    /// Returns true, if there are no dependencies or if any the change tracking on any dependency is flagged as changed.
    /// </summary>
    public bool IsChanged => Dependencies == null ? true : Dependencies.Any(_dependency => _dependency.IsChanged);

    /// <summary>
    /// Returns the names of the change trackers used to detect when the value changed; or null, to indicate that the value is always changed.
    /// </summary>
    protected virtual string[]? DependencyNames => null;

    protected IChangeTracker[]? Dependencies { get; private set; }

    /// <summary>
    /// Does nothing, because functions are not sinks for tracking.
    /// </summary>
    public void ClearChangedFlag() { }

    public void InitializationComplete() { }

    public string Key => GetType().Name;

    public string GetKey => Key;

    public void Bind()
    {
        Dependencies = Game.SingletonRepository.GetNullable<IChangeTracker>(DependencyNames);
    }
}
