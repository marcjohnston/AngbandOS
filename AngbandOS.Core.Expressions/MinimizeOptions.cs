namespace AngbandOS.Core.Expressions;

public class MinimizeOptions
{
    public bool FloorDecimalDivisionResults = false;
    public bool DivideOnlyIfIntegerResult = true;
    public bool ExcludeSingleDie = true;
    public MinimizeOptions Clone()
    {
        return new MinimizeOptions()
        {
            FloorDecimalDivisionResults = this.FloorDecimalDivisionResults,
            DivideOnlyIfIntegerResult = this.DivideOnlyIfIntegerResult,
            ExcludeSingleDie = this.ExcludeSingleDie
        };
    }
}