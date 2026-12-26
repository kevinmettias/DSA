using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

namespace DSAExperimentation.Learning.Specializations;

// What may be left out of a formula, by what is known of the semiring it is read in. In a formula + is the semiring's Add
// and * its Multiply, 0 is "no way" and 1 "the empty way". Each set takes in the one before it. ArithmeticRules has the laws
// of numbers; the last two sets here are no laws of numbers, and hold for a maximum or a minimum.
/// <summary>The rules that make a formula shorter, and what they need.</summary>
/// <param name="Needs">What has to hold.</param>
/// <param name="Rules">What may be rewritten because of it.</param>
internal sealed record SemiringRules(string Needs, IReadOnlyList<RewriteRule<ArithmeticExpression>> Rules)
{
    private static readonly ArithmeticExpression A = new ArithmeticExpression.Variable(0);
    private static readonly ArithmeticExpression B = new ArithmeticExpression.Variable(1);
    private static readonly ArithmeticExpression Zero = FormulaArithmetic.Zero;
    private static readonly ArithmeticExpression One = FormulaArithmetic.One;

    private readonly RewriteSystem<ArithmeticExpression, int> _system = new(Rules);

    /// <summary>All that ISemiringOperations promises.</summary>
    public static SemiringRules Neutral { get; } = new(
        "adding 0 changes nothing, and neither does multiplying by 1",
        [new(A + Zero, A), new(Zero + A, A), new(A * One, A), new(One * A, A)]);

    /// <summary>With a zero that ends every path.</summary>
    public static SemiringRules Annihilating { get; } = new(
        "multiplying by 0 gives 0", [.. Neutral.Rules, new(A * Zero, Zero), new(Zero * A, Zero)]);

    /// <summary>A semiring.</summary>
    public static SemiringRules Semiring { get; } = new("multiplication distributes over addition", [.. Annihilating.Rules, new(A + (A * B), A * (One + B))]);

    /// <summary>A semiring whose Add chooses, as a maximum does.</summary>
    public static SemiringRules Choosing { get; } = new(
        "adding a value to itself gives that value",
        [.. Semiring.Rules, new(A + A, A), new(A + B + A, A + B), new(A + B + B, A + B), new(A + (A + B), A + B), new(A + (B + A), B + A)]);

    /// <summary>A choosing semiring over values that are all at least as good as the empty way.</summary>
    public static SemiringRules NothingBelowOne { get; } = new(
        "no weight is worse than the empty way", [.. Choosing.Rules, new(A + One, A), new(One + A, A)]);

    /// <summary>Leaves out what these rules allow.</summary>
    public ArithmeticExpression Shorten(ArithmeticExpression formula) => _system.NormalizeInnermost(formula);
}
