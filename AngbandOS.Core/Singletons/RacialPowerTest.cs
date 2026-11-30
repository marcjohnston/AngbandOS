// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core;

/// <summary>
/// Check if racial power works based on the minimum level, cost, ability and difficulty.  If the racial power works, it runs an associated script.
/// </summary>
internal sealed class RacialPowerTest : IGetKey, IBoolValue, IToJson, ISaveGameState
{
    private Game Game { get; }
    public RacialPowerTest(Game game, RacialPowerTestGameConfiguration gameConfiguration)
    {
        Game = game;
        Key = gameConfiguration.GetKey;
        MinLevel = gameConfiguration.MinLevel;
        CostExpression = gameConfiguration.CostExpression;
        UseAbilityBindingKey = gameConfiguration.UseAbilityBindingKey;
        Difficulty = gameConfiguration.Difficulty;
    }

    public GameStateBag? SaveGame(SaveGameState saveGameState) => null;

    public string Key { get; }
    public string GetKey => Key;

    public void Bind()
    {
        UseAbility = Game.SingletonRepository.Get<Ability>(UseAbilityBindingKey);
        Cost = Game.ParseNumericExpression(CostExpression);
    }
    public void RestoreGame(RestoreGameState restoreGameState) { }
    public void InitializationComplete() { }

    public string ToJson()
    {
        RacialPowerTestGameConfiguration gameConfiguration = new()
        {
            Key = Key,
            MinLevel = MinLevel,
            CostExpression = CostExpression,
            UseAbilityBindingKey = UseAbilityBindingKey,
            Difficulty = Difficulty
        };
        return JsonSerializer.Serialize(gameConfiguration, Game.GetJsonSerializerOptions());
    }

    /// <summary>
    /// Represents the ability for which the difficulty test is performed against.  The innate rating for the ability is used.
    /// </summary>
    public Ability UseAbility { get; private set; }
    public IScript Script { get; private set; }
    public int MinLevel { get; }
    public string CostExpression { get; }
    public Expression Cost { get; private set; }
    public string UseAbilityBindingKey { get; }

    /// <summary>
    /// Represents the difficulty rating for which the random test is performed using and against the <see cref="UseAbility"/> ability innate rating.
    /// </summary>
    public int Difficulty { get; }

    public bool GetBoolValue
    {
        get
        {
            IntegerExpression costIntegerExpression = Game.ComputeIntegerExpression(Cost);
            return Game.CheckIfRacialPowerWorks(MinLevel, costIntegerExpression.Value, UseAbility, Difficulty);
        }
    }
}
