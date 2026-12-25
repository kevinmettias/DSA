using System.Collections.Immutable;
using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

// RewriteSystem applies whatever rules it is given. This one is for the formulas of one kind of numbers, and refuses a rule
// whose law those numbers do not keep, or keep less exactly than the caller accepts.
/// <summary>Rewrites formulas by laws that one kind of numbers keeps.</summary>
/// <typeparam name="TArithmetic">The operations on the numbers.</typeparam>
/// <typeparam name="Element">The type of the numbers.</typeparam>
public sealed class ArithmeticRewriter<TArithmetic, Element>
    where TArithmetic : struct, ILawfulArithmetic<Element>
{
    private readonly RewriteSystem<ArithmeticExpression, int> _system;

    /// <summary>Takes the rules to rewrite by.</summary>
    /// <param name="rules">The rules.</param>
    /// <param name="acceptedError">
    /// The largest error of a law to accept, as ILawfulArithmetic states it. It is for one use of one rule, relative to the
    /// size of the part that is rewritten. The errors of several steps add up, and below a divisor that nearly vanishes any
    /// of them can grow.
    /// </param>
    /// <exception cref="ArgumentException">The numbers do not keep the law of a rule, or not within the accepted error.</exception>
    public ArithmeticRewriter(IReadOnlyList<ArithmeticRule> rules, double acceptedError = 0)
    {
        ArgumentNullException.ThrowIfNull(rules);
        foreach (var rule in rules)
        {
            var error = TArithmetic.ErrorOf(rule.Law);
            if (error is not { } stated)
            {
                throw new ArgumentException($"{rule.Law} does not hold for {typeof(Element).Name} here, and {rule} rests on it.", nameof(rules));
            }

            if (stated > acceptedError)
            {
                throw new ArgumentException($"{rule.Law} holds for {typeof(Element).Name} only up to {stated}, and {acceptedError} is accepted.", nameof(rules));
            }
        }

        _system = new([.. rules]);
    }

    /// <summary>Finds the cheapest formula that the rules lead to.</summary>
    /// <param name="expression">The formula to start from.</param>
    /// <param name="cost">What a formula costs.</param>
    /// <param name="maximumFormulas">The most formulas to compare.</param>
    /// <returns>The cheapest one, and of equally cheap ones the one with the fewest steps.</returns>
    public ChosenFormula Cheapest(ArithmeticExpression expression, IFormulaCost cost, int maximumFormulas = 10_000)
    {
        ArgumentNullException.ThrowIfNull(expression);
        ArgumentNullException.ThrowIfNull(cost);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maximumFormulas);

        var compared = 0;
        var isComplete = true;
        RewrittenTerm<ArithmeticExpression>? best = null;
        var least = double.PositiveInfinity;
        foreach (var reached in _system.Reachable(expression))
        {
            if (compared++ == maximumFormulas)
            {
                isComplete = false;
                break;
            }

            var own = cost.Of(reached.Term);
            if (best is null || own < least)
            {
                (best, least) = (reached, own);
            }
        }

        return new(best!.Term, least, cost.Measurement, StepsTo(best), isComplete);
    }

    private static ImmutableArray<ArithmeticRule> StepsTo(RewrittenTerm<ArithmeticExpression> reached)
    {
        var steps = new Stack<ArithmeticRule>();
        for (var step = reached; step is { Rule: ArithmeticRule rule, From: { } before }; step = before)
        {
            steps.Push(rule);
        }

        return [.. steps];
    }
}
