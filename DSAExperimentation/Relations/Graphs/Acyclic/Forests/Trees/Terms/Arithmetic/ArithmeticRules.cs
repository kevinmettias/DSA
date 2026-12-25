using System.Collections.Immutable;
using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

/// <summary>The rules that the laws of arithmetic give, and those of them that one kind of numbers keeps.</summary>
public static class ArithmeticRules
{
    private static readonly ArithmeticExpression A = new ArithmeticExpression.Variable(0);
    private static readonly ArithmeticExpression B = new ArithmeticExpression.Variable(1);
    private static readonly ArithmeticExpression C = new ArithmeticExpression.Variable(2);
    private static readonly ArithmeticExpression Zero = new ArithmeticExpression.Constant(0);
    private static readonly ArithmeticExpression One = new ArithmeticExpression.Constant(1);

    // No rule makes a formula grow without end: nothing turns a into a + 0, or 2 into 1 + 1.
    /// <summary>Every rule, whichever numbers keep its law.</summary>
    public static ImmutableArray<ArithmeticRule> All { get; } =
    [
        new(A + B, B + A, ArithmeticLaw.SumsCommute),
        new(A * B, B * A, ArithmeticLaw.ProductsCommute),
        .. BothWays(A + B + C, A + (B + C), ArithmeticLaw.SumsRegroup),
        .. BothWays(A + B - C, A + (B - C), ArithmeticLaw.SumsRegroup),
        .. BothWays(A - B + C, A - (B - C), ArithmeticLaw.SumsRegroup),
        .. BothWays(A - B - C, A - (B + C), ArithmeticLaw.SumsRegroup),
        .. BothWays(A * B * C, A * (B * C), ArithmeticLaw.ProductsRegroup),
        .. BothWays((A * B) + (A * C), A * (B + C), ArithmeticLaw.ProductsDistribute),
        .. BothWays((A * B) - (A * C), A * (B - C), ArithmeticLaw.ProductsDistribute),
        new(A + A, A * new ArithmeticExpression.Constant(2), ArithmeticLaw.ProductsDistribute),
        new(A + Zero, A, ArithmeticLaw.NeutralElements),
        new(A - Zero, A, ArithmeticLaw.NeutralElements),
        new(A * One, A, ArithmeticLaw.NeutralElements),
        new(A / One, A, ArithmeticLaw.NeutralElements),
        new(A * Zero, Zero, ArithmeticLaw.ZeroAnnihilates),
        new(A - A, Zero, ArithmeticLaw.EqualPartsCancel),
        new(A / A, One, ArithmeticLaw.EqualPartsCancel),
        new(A * B / B, A, ArithmeticLaw.QuotientUndoesProduct),
        new(A / B * B, A, ArithmeticLaw.QuotientIsExact),
        .. BothWays(A * (B / C), A * B / C, ArithmeticLaw.QuotientIsExact),
        .. BothWays((A / C) + (B / C), (A + B) / C, ArithmeticLaw.QuotientIsExact),
        .. BothWays((A / C) - (B / C), (A - B) / C, ArithmeticLaw.QuotientIsExact),
    ];

    /// <summary>The rules whose law one kind of numbers keeps.</summary>
    /// <typeparam name="TArithmetic">The operations on the numbers.</typeparam>
    /// <typeparam name="Element">The type of the numbers.</typeparam>
    /// <param name="acceptedError">The largest error of a law to accept, as ILawfulArithmetic states it. 0 accepts exact laws only.</param>
    /// <returns>The rules, in their order in <see cref="All"/>.</returns>
    public static ImmutableArray<ArithmeticRule> KeptBy<TArithmetic, Element>(double acceptedError = 0)
        where TArithmetic : struct, ILawfulArithmetic<Element> =>
        [.. All.Where(rule => TArithmetic.ErrorOf(rule.Law) <= acceptedError)];

    private static ArithmeticRule[] BothWays(ArithmeticExpression left, ArithmeticExpression right, ArithmeticLaw law) =>
        [new(left, right, law), new(right, left, law)];
}
