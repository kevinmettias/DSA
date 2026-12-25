using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

// A rule is checked when it is made: its two sides are proved to be one fraction, and the right side to have a value
// wherever the left side has one. Any formulas may take the places of the inputs, so that is a proof for every use of it.
//
// That it follows from the law it names is the word of whoever writes the rule. Fractions keep every law, so they cannot
// tell a regrouping that calls itself a commutation. The tests hold the rules of ArithmeticRules to their laws, over
// numbers that keep some laws and break others.
/// <summary>A rule for rewriting formulas, with the law it rests on.</summary>
public sealed record ArithmeticRule : RewriteRule<ArithmeticExpression>
{
    /// <summary>Makes a rule and checks it.</summary>
    /// <param name="left">The formula that is rewritten. Its inputs stand for any formulas.</param>
    /// <param name="right">What takes its place.</param>
    /// <param name="law">The law that makes the two equal.</param>
    /// <exception cref="ArgumentException">The two sides are not equal over fractions, or the right side divides by something new.</exception>
    public ArithmeticRule(ArithmeticExpression left, ArithmeticExpression right, ArithmeticLaw law)
        : base(left, right)
    {
        if (!ArithmeticIdentity.Holds(left, right))
        {
            throw new ArgumentException($"{left} is not {right} over fractions, or the second divides by something the first does not.");
        }

        Law = law;
    }

    /// <summary>The law that makes the two sides equal.</summary>
    public ArithmeticLaw Law { get; }
}
