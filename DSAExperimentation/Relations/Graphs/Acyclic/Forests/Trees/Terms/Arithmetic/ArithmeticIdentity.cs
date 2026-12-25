using System.Numerics;
using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

// Two formulas are each one polynomial over another, p/q and r/s, and they are the same fraction exactly when p·s − r·q is
// the zero polynomial. A polynomial of degree at most d in each of its inputs is zero when it is zero wherever each input
// is one of d + 1 numbers. So the formulas are evaluated on that grid, over fractions that are not reduced and never
// divide, and agreeing there is a proof and not a sample.
//
// Where a formula divides by 0 it has no value, and p/q does not show it. The second formula may therefore divide only by
// what the first one divides by as well, or by an integer other than 0: then it has a value wherever the first one has.
/// <summary>Decides whether one formula can stand for another over fractions.</summary>
public static class ArithmeticIdentity
{
    private const int MostPoints = 1_000_000;

    /// <summary>Whether the second formula has the first one's value wherever the first one has a value.</summary>
    /// <param name="left">The first formula. It must have a value somewhere.</param>
    /// <param name="right">The second formula.</param>
    /// <returns>True when it is proved, and false when the values differ or a new divisor was brought in.</returns>
    /// <exception cref="ArgumentException">The formulas have so many inputs, or so high a degree, that the proof is too long.</exception>
    public static bool Holds(ArithmeticExpression left, ArithmeticExpression right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        var known = DivisorsOf(left).ToHashSet();
        if (DivisorsOf(right).Any(divisor => !known.Contains(divisor) && divisor is not ArithmeticExpression.Constant { Value: not 0 }))
        {
            return false;
        }

        var (first, second) = (left.Fold(default(Degree)), right.Fold(default(Degree)));
        var degree = Math.Max(first.Over + second.Under, second.Over + first.Under);
        var choices = Math.Max(degree, first.Under + second.Under) + 1;
        int[] inputs = [.. left.FreeNames().Union(right.FreeNames())];
        if (Math.Pow(choices, inputs.Length) > MostPoints)
        {
            throw new ArgumentException($"The proof needs more than {MostPoints} points.");
        }

        var point = new Unreduced[inputs.DefaultIfEmpty(-1).Max() + 1];

        // The same argument finds a point where both have a value, if there is one: the product of what they divide by is a
        // polynomial too, and the grid is large enough for its degree.
        var hasValue = false;
        for (var number = 0; number < (int)Math.Pow(choices, inputs.Length); number++)
        {
            var rest = number;
            foreach (var input in inputs)
            {
                (rest, var choice) = Math.DivRem(rest, choices);
                point[input] = Unreduced.FromInteger(choice);
            }

            var reading = new Evaluation<Unreduced, Unreduced>(point);
            var (one, other) = (left.Fold(reading), right.Fold(reading));
            if (one.Over * other.Under != other.Over * one.Under)
            {
                return false;
            }

            hasValue |= !one.Under.IsZero && !other.Under.IsZero;
        }

        return hasValue;
    }

    private static IEnumerable<ArithmeticExpression> DivisorsOf(ArithmeticExpression expression) => TermPosition<ArithmeticExpression>
        .In(expression).Select(position => position.Node).OfType<ArithmeticExpression.Quotient>().Select(quotient => quotient.Right);

    // The degrees of the two polynomials at most, in all the inputs together and so in each.
    private readonly record struct Degree(int Over, int Under) : ArithmeticExpression.IReading<Degree>
    {
        public Degree Variable(int index) => new(1, 0);

        public Degree Constant(long value) => new(0, 0);

        public Degree Sum(Degree left, Degree right) =>
            new(Math.Max(left.Over + right.Under, right.Over + left.Under), left.Under + right.Under);

        public Degree Difference(Degree left, Degree right) => Sum(left, right);

        public Degree Product(Degree left, Degree right) => new(left.Over + right.Over, left.Under + right.Under);

        public Degree Quotient(Degree left, Degree right) => new(left.Over + right.Under, left.Under + right.Over);
    }

    // Two integers, one over the other, just as the operations leave them.
    private readonly record struct Unreduced(BigInteger Over, BigInteger Under) : IArithmetic<Unreduced>
    {
        public static Unreduced Zero => new(BigInteger.Zero, BigInteger.One);

        public static Unreduced One => new(BigInteger.One, BigInteger.One);

        public static Unreduced FromInteger(long value) => new(value, BigInteger.One);

        public static Unreduced Add(Unreduced left, Unreduced right) =>
            new((left.Over * right.Under) + (right.Over * left.Under), left.Under * right.Under);

        public static Unreduced Subtract(Unreduced left, Unreduced right) =>
            new((left.Over * right.Under) - (right.Over * left.Under), left.Under * right.Under);

        public static Unreduced Multiply(Unreduced left, Unreduced right) => new(left.Over * right.Over, left.Under * right.Under);

        public static Unreduced Divide(Unreduced dividend, Unreduced divisor) =>
            new(dividend.Over * divisor.Under, dividend.Under * divisor.Over);
    }
}
