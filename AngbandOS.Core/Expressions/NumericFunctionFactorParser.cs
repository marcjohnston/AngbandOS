namespace AngbandOS.Core.Expressions;

/// <summary>
/// Parses CEIL(value), MIN(left, right) and MAX(left, right) using the game's
/// existing precedence rules for each argument. A comma ends the first argument.
/// </summary>
internal sealed class NumericFunctionFactorParser : FactorParser
{
    /// <summary>Leaves the caller's position unchanged when no function matches.</summary>
    public override Expression? TryParse(ExpressionParser parser, string text, ref int characterIndex)
    {
        int index = characterIndex;
        while (index < text.Length && char.IsLetter(text[index]))
            index++;

        string name = text[characterIndex..index].ToUpperInvariant();
        if (name is not ("CEIL" or "MIN" or "MAX"))
            return null;

        void Require(char delimiter)
        {
            parser.IgnoreWhitespace(text, ref index);
            if (index >= text.Length || text[index] != delimiter)
                throw new FormatException($"Expected '{delimiter}' in {name} at position {index}.");
            index++;
        }

        Expression Argument()
        {
            parser.IgnoreWhitespace(text, ref index);
            if (index >= text.Length || text[index] is ',' or ')')
                throw new FormatException($"Missing argument in {name} at position {index}.");
            return parser.ParseExpression(text, ref index);
        }

        Require('(');
        Expression first = Argument();
        Expression? second = null;
        if (name != "CEIL")
        {
            Require(',');
            second = Argument();
        }
        Require(')');
        characterIndex = index;
        return new NumericFunctionExpression(name, first, second);
    }
}
