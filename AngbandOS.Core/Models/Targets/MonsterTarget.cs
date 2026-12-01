// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core;

internal class MonsterTarget : Target
{
    private readonly Monster _monster;
    public override GameStateBag? SaveGame(SaveGameState saveGameState)
    {
        return new DictionaryGameStateBag(base.SaveGame(saveGameState),
            (nameof(_monster), saveGameState.CreateDerivedGameStateBag(_monster, typeof(Monster))));
    }
    public override GridCoordinate? GetTargetLocation()
    {
        // Ensure we can still target the monster.
        if (!Game.Targetable(_monster))
        {
            return null;
        }

        // Return the coordinates for the monster.
        return new GridCoordinate(_monster.MapX, _monster.MapY);
    }

    public override Monster? TargetedMonster => _monster;


    public override string SelectionMessage => "Target Selected.";

    public MonsterTarget(Game game, Monster monster) : base(game)
    {
        _monster = monster;
    }

    public MonsterTarget(Game game, RestoreGameState restoreGameState) : base(game, restoreGameState)
    {
        _monster = restoreGameState.GetByKey(nameof(_monster)).GetDerivedReference<Monster>(_restoreGameState => new Monster(game, _restoreGameState)); // The monster might be dead.
    }
}
