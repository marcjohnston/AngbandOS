namespace AngbandOS.GamePacks.Cthangband;

/// <summary>
/// Represents the ability to perceive hidden traps and door and is a rating.  A rating above 50 will always perform a search.  The search
/// step is always energy consuming.  A rating less than 50 will search 1 in 50 - rating times.
/// </summary>
public class PerceptionAttribute : SummationAttributeGameConfiguration
{
}