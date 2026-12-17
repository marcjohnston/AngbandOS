# Sums of Products

## What is a sum of products?

A sum of products is a way to write several groups of factors. What counts as a sum or a product depends on whether you are working with true-or-false conditions or with numbers. AngbandOS uses the Boolean form to decide whether a configurable condition is met.

## Boolean: all within a group, any across groups

In Boolean logic, a product means AND, and a sum means OR. For example, a hypothetical door opens if (you have a key AND the lock works) OR (someone inside releases it). The door rule has two groups. Every check in one group must match, but only one group needs to match. A check can also require a false result: NOT locked is one condition, not a separate alternative.

Any rule with a finite set of Boolean inputs can be written this way. Take each row of its truth table where the output is true, turn that row into a group of AND conditions, and join the groups with OR. A rule that is never true has no matching groups. This guarantees a representation, not a short one: a truth table can grow quickly as inputs are added.

## How AngbandOS uses it

AngbandOS conditionals group checks by a term identifier. Each check says whether its result must be true or false. The engine combines checks in the same group with AND and accepts the condition when at least one group passes. It has a common evaluator that conditional scripts and widgets can use to choose between their true and false paths.

This structure makes a rule readable as a list of alternatives, each with its own requirements. A configuration can group and reuse named checks while the code that performs each check stays separate. That is a practical benefit of this structure, not a claim about an undocumented design decision. Not every game rule uses this form.

## Arithmetic: similar name, different rules

With numbers, a product is multiplication and a sum is addition. For example, x × (y + 2) expands to x × y + 2 × x. Polynomial expressions can be expanded this way. Boolean OR is not arithmetic addition: two true alternatives still give one true result.

Variable division and random draws are not ordinary polynomial operations. A larger expression may treat the result of one as a factor, but doing so does not turn the underlying operation into a polynomial. AngbandOS has a separate numeric expression evaluator, including dice rolls. Rewriting a random expression can change how often a draw is made, so ordinary algebraic expansion does not by itself preserve that behavior. The examples here explain the notation and are not AngbandOS balance formulas.

## References

- [Conditional evaluator: grouping, polarity, and any matching group](https://github.com/marcjohnston/AngbandOS/blob/783e3556f4f764870a3b7d973f79609563937b37/AngbandOS.Core/Singletons/Conditional.cs#L83-L106)
- [Conditional scripts and widgets](https://github.com/marcjohnston/AngbandOS/blob/783e3556f4f764870a3b7d973f79609563937b37/AngbandOS.Core/Singletons/ConditionalScript.cs#L71-L103)
- [Widget selection](https://github.com/marcjohnston/AngbandOS/blob/783e3556f4f764870a3b7d973f79609563937b37/AngbandOS.Core/Singletons/ConditionalWidget.cs#L83-L102)
- [Game expression language](https://github.com/marcjohnston/AngbandOS/blob/783e3556f4f764870a3b7d973f79609563937b37/AngbandOS.Core/Expressions/GameExpressionParseLanguage.cs#L19-L48)
- [Dice-roll evaluation](https://github.com/marcjohnston/AngbandOS/blob/783e3556f4f764870a3b7d973f79609563937b37/AngbandOS.Core/Expressions/DiceRollInfixExpression.cs#L25-L65)
- [Boolean truth tables and normal forms (Cornell University)](https://www.cs.cornell.edu/courses/cs3410/2025fa/lectures/06_laeufer.pdf#page=63)
- [Polynomial multiplication (OpenStax)](https://openstax.org/books/college-algebra/pages/1-4-polynomials)

## Verification

- Source revision: `783e3556f4f764870a3b7d973f79609563937b37`
- Verified revision: `783e3556f4f764870a3b7d973f79609563937b37`
- Verified December 17, 2026 by source inspection. No runtime test or publication claim.
