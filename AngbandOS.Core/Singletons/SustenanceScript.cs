// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core;

internal class SustenanceScript : IScriptItem, IGetKey, ISaveGameState, IToJson
{
    private Game Game { get; }
    public SustenanceScript(Game game, SustenanceScriptGameConfiguration gameConfiguration)
    {
        Game = game;
        Key = gameConfiguration.GetKey;
        NutritionalValuePercentage = gameConfiguration.NutritionalValuePercentage;
        Message = gameConfiguration.Message;
        AlertMessage = gameConfiguration.AlertMessage;
        PreserveAfterConsumptionMessage = gameConfiguration.PreserveAfterConsumptionMessage;
    }
    public string Key { get; }

    public string GetKey => Key;

    public virtual int NutritionalValuePercentage { get; set; } = 100;

    public virtual string? Message { get; set; } = null;

    public virtual string? AlertMessage { get; set; } = null;
    public virtual string? PreserveAfterConsumptionMessage { get; set; } = null;

    public void ExecuteScriptItem(Item item)
    {
        if (NutritionalValuePercentage > 0)
        {
            Game.SetFood(Game.Food.Value + (item.NutritionalValue * (NutritionalValuePercentage / 100)));
        }
        if (Message is not null)
        {
            Game.MsgPrint(Message);
        }
        if (AlertMessage is not null && Game.Food.Value < Constants.PyFoodAlert)
        {
            Game.MsgPrint(AlertMessage);
        }
        if (PreserveAfterConsumptionMessage is not null)
        {
            // Spawn a new food item on the floor to make up for the one that will be destroyed
            Item floorItem = item.TakeFromStack(1);
            Game.MsgPrint(PreserveAfterConsumptionMessage);
            Game.DropNear(floorItem, null, Game.MapY.Value, Game.MapX.Value);
        }
    }

    public GameStateBag? SaveGame(SaveGameState saveGameState) => null;

    public void Bind() { }

    public void RestoreGame(RestoreGameState restoreGameState) { }

    public void InitializationComplete() { }

    public string ToJson()
    {
        SustenanceScriptGameConfiguration gameConfiguration = new()
        {
            Key = Key,
            NutritionalValuePercentage = NutritionalValuePercentage,
            Message = Message,
            AlertMessage = AlertMessage,
            PreserveAfterConsumptionMessage = PreserveAfterConsumptionMessage
        };
        return JsonSerializer.Serialize(gameConfiguration, Game.GetJsonSerializerOptions());
    }
}

