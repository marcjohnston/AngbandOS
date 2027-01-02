namespace AngbandOS.Core.Expressions;

/// <summary>
/// Evaluates a numeric function without changing how division works elsewhere.
/// CEIL rounds toward positive infinity. MIN and MAX preserve integer results
/// when both arguments are integers.
/// </summary>
internal sealed class NumericFunctionExpression : Expression
{
    private readonly string _name;
    private readonly Expression _first;
    private readonly Expression? _second;

    /// <summary>The parser supplies one argument for CEIL and two for MIN or MAX.</summary>
    internal NumericFunctionExpression(string name, Expression first, Expression? second)
    {
        _name = name;
        _first = first;
        _second = second;
    }

    /// <inheritdoc/>
    public override string Text => _second is null ? $"{_name}({_first})" : $"{_name}({_first},{_second})";

    /// <inheritdoc/>
    public override Type[] ResultTypes => _second is null ||
        (!_first.ResultTypes.Contains(typeof(DecimalExpression)) && !_second.ResultTypes.Contains(typeof(DecimalExpression)))
        ? new[] { typeof(IntegerExpression) }
        : new[] { typeof(IntegerExpression), typeof(DecimalExpression) };

    /// <summary>Evaluates each argument exactly once, in source order.</summary>
    public override Expression Compute(Dictionary<string, object> providers) =>
        Evaluate(_first.Compute(providers), _second?.Compute(providers));

    /// <summary>Fold constants only when every argument has a known numeric value.</summary>
    public override Expression Minimize(Dictionary<string, object> providers, MinimizeOptions? options = null)
    {
        // Rounding an intermediate quotient down would change CEIL's result.
        if (_name == "CEIL" && options?.FloorDecimalDivisionResults == true)
        {
            options = options.Clone();
            options.FloorDecimalDivisionResults = false;
        }
        Expression first = _first.Minimize(providers, options);
        Expression? second = _second?.Minimize(providers, options);
        return first is (IntegerExpression or DecimalExpression) && second is (null or IntegerExpression or DecimalExpression)
            ? Evaluate(first, second)
            : new NumericFunctionExpression(_name, first, second);
    }

    /// <summary>Preserves decimal operands until the configured rounding operation.</summary>
    private Expression Evaluate(Expression first, Expression? second)
    {
        static double Number(Expression value) => value switch
        {
            IntegerExpression integer => integer.Value,
            DecimalExpression fraction => fraction.Value,
            _ => throw new ArgumentException("A numeric argument is required.")
        };

        double left = Number(first);
        if (_name == "CEIL")
            return new IntegerExpression(checked((int)Math.Ceiling(left)));

        double right = Number(second!);
        double result = _name == "MIN" ? Math.Min(left, right) : Math.Max(left, right);
        return first is IntegerExpression && second is IntegerExpression
            ? new IntegerExpression((int)result)
            : new DecimalExpression(result);
    }
}
