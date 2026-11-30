// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core;

/// <summary>
/// A single grid tile in either the dungeon, town, or wilderness.  Grid tiles are also containers for items; as they can have one or more items on the tile.
/// </summary>
internal class GridTile : IItemContainer, ISaveGameState
{
    private Game Game { get; }
    private TrapsDetectedProperty _trapsDetectedProperty { get; }

    /// <summary>
    /// The type of feature in this grid tile
    /// </summary>
    private Tile _backgroundFeature { get; set; }

    /// <summary>
    /// The type of feature in this grid tile
    /// </summary>
    private Tile _featureType { get; set; }

    public Tile FeatureType => _featureType;
    public Tile BackgroundFeature => _backgroundFeature;

    public GridTile(Game game)
    {
        Game = game;
        _trapsDetectedProperty = (TrapsDetectedProperty)Game.SingletonRepository.Get<ChangeTracker>(nameof(TrapsDetectedProperty));
        _backgroundFeature = Game.SingletonRepository.Get<Tile>(nameof(NothingTile));
        _featureType = _backgroundFeature;
    }
    public GameStateBag? SaveGame(SaveGameState saveGameState)
    {
        return new DictionaryGameStateBag(
            ("bools", saveGameState.CreateGameStateBag(EasyVisibility, InRoom, InVault, IsVisible, PlayerLit, PlayerMemorized, SelfLit, TempFlag)),
            (nameof(_trapsDetected), saveGameState.CreateGameStateBag(_trapsDetected)),
            (nameof(Items), saveGameState.CreateDerivedGameStateBag(Items, typeof(Item))),
            (nameof(Monster), saveGameState.CreateDerivedGameStateBag(Monster, typeof(Monster))),
            (nameof(ScentAge), saveGameState.CreateGameStateBag(ScentAge)),
            (nameof(ScentStrength), saveGameState.CreateGameStateBag(ScentStrength)),
            (nameof(_backgroundFeature), saveGameState.CreateDerivedGameStateBag(_backgroundFeature, typeof(Tile))),
            (nameof(_featureType), saveGameState.CreateDerivedGameStateBag(_featureType, typeof(Tile)))
        );
    }

    public GridTile(Game game, RestoreGameState restoreGameState) : this(game)
    {
        (EasyVisibility, InRoom, InVault, IsVisible, PlayerLit, PlayerMemorized, SelfLit, TempFlag) = restoreGameState.GetByKey(nameof(TempFlag)).Get8Bools();
        _trapsDetected = restoreGameState.GetByKey(nameof(_trapsDetected)).GetBool();
        Items = restoreGameState.GetByKey(nameof(Items)).GetDerivedReferences<Item>(_restoreGameState => new Item(game, _restoreGameState)).ToList();
        Monster = restoreGameState.GetByKey(nameof(Monster)).GetDerivedReferenceOrDefault<Monster>(_restoreGameState => new Monster(Game, _restoreGameState));
        ScentAge = restoreGameState.GetByKey(nameof(ScentAge)).GetInt();
        ScentStrength = restoreGameState.GetByKey(nameof(ScentStrength)).GetInt();
        _backgroundFeature = restoreGameState.GetByKey(nameof(_backgroundFeature)).GetDerivedReference<Tile>();
        _featureType = restoreGameState.GetByKey(nameof(_featureType)).GetDerivedReference<Tile>();
    }

    #region State Data
    /// <summary>
    /// Used within the view code to mark tiles that are "easily" visible
    /// </summary>
    public bool EasyVisibility;

    /// <summary>
    /// Set if the grid tile is part of a room
    /// </summary>
    public bool InRoom;

    /// <summary>
    /// Set if the grid tile is part of a vault
    /// </summary>
    public bool InVault;

    /// <summary>
    /// Set if the grid tile is visible to the player
    /// </summary>
    public bool IsVisible;

    /// <summary>
    /// Set if the grid tile is currently lit by the player's light source
    /// </summary>
    public bool PlayerLit;

    /// <summary>
    /// Set if the player should remember the grid's contents
    /// </summary>
    public bool PlayerMemorized;

    /// <summary>
    /// Set if the grid tile is lit independently of the player's light source
    /// </summary>
    public bool SelfLit;

    /// <summary>
    /// Used within the view and light code to mark tiles that might need a redraw
    /// </summary>
    public bool TempFlag;

    private bool _trapsDetected;

    /// <summary>
    /// The index of the first item that is in this grid tile
    /// </summary>
    public List<Item> Items = new List<Item>(); // TODO: Publically, this needs to be an array

    /// <summary>
    /// The monster that is in this grid tile or null if there is none.
    /// </summary>
    public Monster? Monster;

    /// <summary>
    /// The time since the player's scent in the tile was calculated
    /// </summary>
    public int ScentAge;

    /// <summary>
    /// The strength of the player's scent in this tile
    /// </summary>
    public int ScentStrength;

    #endregion

    private TrapsDetectedProperty TrapsDetectedProperty { get; }

    /// <summary>
    /// Set if the grid tile has had a Detect Traps used on it
    /// </summary>
    public bool TrapsDetected
    {
        get
        {
            return _trapsDetected;
        }
        set
        {
            _trapsDetected = value;
            _trapsDetectedProperty.SetChangedFlag();
        }
    }
    public string DescribeItemLocation(Item oPtr) => $"On the ground:";

    public string Label(Item oPtr) => ""; // TODO: Items on the floor cannot be selected yet.

    public string TakeOffMessage(Item oPtr) => ""; // TODO: Grid tiles do not support removal messages yet.

    /// <summary>
    /// Modifies the quantity of an item.  No player stats are modified.
    /// </summary>
    /// <param name="oPtr"></param>
    /// <param name="num"></param>
    public void ModifyItemStackCount(Item oPtr, int num)
    {
        oPtr.ModifyStackCount(num);
    }

    /// <summary>
    /// Renders a description of the item.  For a non-inventory slot, the description is rendered as the player viewing the item.
    /// </summary>
    /// <param name="item"></param>
    public string DescribeContainer(Item oPtr)
    {
        string oName = oPtr.GetFullDescription(true);
        return $"You see {oName}.";
    }

    /// <summary>
    /// Checks the quantity of an item and removes it, when the quantity is zero. 
    /// </summary>
    /// <param name="oPtr"></param>
    public void ItemOptimize(Item oPtr)
    {
        if (oPtr.StackCount != 0)
        {
            return;
        }
        Items.Remove(oPtr);
    }

    //public void AddItem(Item oPtr)
    //{
    //    Items.Add(oPtr);
    //}

    //public void RemoveItem(Item oPtr)
    //{
    //    Items.Remove(oPtr);
    //}

    public void ProcessWorld()
    {
        foreach (Item oPtr in Items)
        {
            oPtr.GridProcessWorld(this);
        }
    }

    /// <summary>
    /// Returns false, because the item container doesn't belong to the players inventory.
    /// </summary>
    public bool IsWielded => false;
    public bool IsWieldedAsEquipment => false;

    public void RevertToBackground()
    {
        _featureType = _backgroundFeature;
    }

    public void SetBackgroundFeature(Tile tile)
    {
        _backgroundFeature = tile;
    }

    public void SetFeature(Tile tile)
    {
        _featureType = tile;
    }

    public override string ToString()
    {
        if (_featureType == null)
        {
            return "Null Feature";
        }
        else
        {
            return _featureType.Description;
        }
    }
}