// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core;

internal class LocationTarget : Target
{
    private readonly GridCoordinate _location;
    public override GridCoordinate? GetTargetLocation() => _location;

    public override string SelectionMessage => "Location Targeted.";

    public override GameStateBag? SaveGame(SaveGameState saveGameState)
    {
        return new DictionaryGameStateBag(base.SaveGame(saveGameState),
            (nameof(_location), saveGameState.CreateDerivedGameStateBag(_location)));
    }

    public LocationTarget(Game game, GridCoordinate location) : base(game)
    {
        _location = location;
    }

    public LocationTarget(Game game, RestoreGameState restoreGameState) : base(game, restoreGameState)
    {
        _location = restoreGameState.GetByKey(nameof(_location)).GetDerivedReference<GridCoordinate>(restoreGameState => new GridCoordinate(game, restoreGameState));
    }
}