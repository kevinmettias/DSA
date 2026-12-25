using System.Numerics;
using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Operations.Semirings.Rings.Fields;
using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

using BigFraction = Fraction<CheckedInteger<BigInteger>, BigInteger>;
using Doubles = FloatingPlusTimes<double>;
using Fractions = FieldArithmetic<Fraction<CheckedInteger<BigInteger>, BigInteger>, Fraction<CheckedInteger<BigInteger>, BigInteger>>;
using Integers = IntegerArithmetic<CheckedInteger<BigInteger>, BigInteger>;

// Fractions keep every law, so they cannot tell whether a rule names the right one. Words that go around, integers that
// drop a remainder and doubles that round each break some, and there a rule under a false name is caught.
public sealed class ArithmeticRulesTests
{
    private static readonly ArithmeticExpression X = ArithmeticFormulas.X;

    public static TheoryData<int> Rules => new(Enumerable.Range(0, ArithmeticRules.All.Length));

    [Fact]
    public void KeptBy_DifferentNumbers_AreDifferentRules()
    {
        Assert.Equal(ArithmeticRules.All.AsEnumerable(), ArithmeticRules.KeptBy<Fractions, BigFraction>());
        Assert.Equal([ArithmeticLaw.QuotientIsExact], LawsBrokenBy<Integers, BigInteger>(0));
        Assert.Equal([ArithmeticLaw.QuotientUndoesProduct, ArithmeticLaw.QuotientIsExact], LawsBrokenBy<WrappedInteger<ThreeBits>, long>(0));
        Assert.Equal(
            [
                ArithmeticLaw.SumsRegroup, ArithmeticLaw.ProductsRegroup, ArithmeticLaw.ProductsDistribute,
                ArithmeticLaw.QuotientUndoesProduct, ArithmeticLaw.QuotientIsExact,
            ],
            LawsBrokenBy<Doubles, double>(0));
        Assert.Empty(LawsBrokenBy<Doubles, double>(1e-15));
    }

    // x − x → 1 is the planted one. The others are false in ways of their own: a slip of a sign, a quotient turned over, and
    // a divisor that comes from nowhere.
    [Fact]
    public void Constructor_AFalseRule_IsRefused()
    {
        var y = ArithmeticFormulas.Y;

        Assert.Throws<ArgumentException>(() => new ArithmeticRule(X - X, ArithmeticFormulas.Number(1), ArithmeticLaw.EqualPartsCancel));
        Assert.Throws<ArgumentException>(() => new ArithmeticRule(X - y, y - X, ArithmeticLaw.SumsCommute));
        Assert.Throws<ArgumentException>(() => new ArithmeticRule(X / y, y / X, ArithmeticLaw.ProductsCommute));
        Assert.Throws<ArgumentException>(() => new ArithmeticRule(X, X * y / y, ArithmeticLaw.QuotientUndoesProduct));
    }

    // Every rule at every three words of three bits. A law the words keep gives equal sides. A rule on a law they do not
    // keep has a place where its sides differ, so no law is given up for nothing.
    [Theory]
    [MemberData(nameof(Rules))]
    public void All_OverWordsThatGoAround_AreRightExactlyWhereTheirLawIsKept(int index)
    {
        var rule = ArithmeticRules.All[index];
        long[] words = [-4, -3, -2, -1, 0, 1, 2, 3];
        var points = from a in words from b in words from c in words select new[] { a, b, c };

        Assert.Equal(
            WrappedInteger<ThreeBits>.ErrorOf(rule.Law) == 0,
            points.All(point => Sides<WrappedInteger<ThreeBits>, long>(rule, point) is not { } sides || sides.Left == sides.Right));
    }

    [Theory]
    [MemberData(nameof(Rules))]
    public void All_OverIntegers_AreRightExactlyWhereTheirLawIsKept(int index)
    {
        var rule = ArithmeticRules.All[index];
        BigInteger[] numbers = [-7, -3, -2, -1, 0, 1, 2, 5, 8];
        var points = from a in numbers from b in numbers from c in numbers select new[] { a, b, c };

        Assert.Equal(
            Integers.ErrorOf(rule.Law) == 0,
            points.All(point => Sides<Integers, BigInteger>(rule, point) is not { } sides || sides.Left == sides.Right));
    }

    // The two sides are compared with the size of the result, where nothing cancels. A law said to be exact has to be, and
    // one with an error has to stay within it, also where the sum itself almost vanishes.
    [Theory]
    [MemberData(nameof(Rules))]
    public void All_OverDoubles_StayWithinTheErrorOfTheirLaw(int index)
    {
        var rule = ArithmeticRules.All[index];
        var random = new Random(20261225);
        var error = Doubles.ErrorOf(rule.Law)!.Value;

        for (var draw = 0; draw < 20_000; draw++)
        {
            var (a, b, c) = (Draw(random), Draw(random), Draw(random));
            if (draw % 2 == 0)
            {
                b = -a * (1 + (random.Next(-4, 5) * 2e-16));
            }

            var (left, right) = Sides<Doubles, double>(rule, [a, b, c])!.Value;
            var size = Math.Max(rule.Left.Fold(new Size([a, b, c])), rule.Right.Fold(new Size([a, b, c])));
            Assert.InRange(Math.Abs(left - right), 0, error * size);
        }
    }

    // The errors are there for a reason: 0.1 + 0.2 + 0.3 depends on where the parentheses are.
    [Fact]
    public void ErrorOf_RegroupingDoubles_IsNotZeroBecauseTheSidesDiffer()
    {
        var rule = ArithmeticRules.All.First(rule => rule.Law == ArithmeticLaw.SumsRegroup);
        var (left, right) = Sides<Doubles, double>(rule, [0.1, 0.2, 0.3])!.Value;

        Assert.NotEqual(left, right);
        Assert.True(Doubles.ErrorOf(ArithmeticLaw.SumsRegroup) > 0);
    }

    // The laws that a semiring promises are kept by whatever claims to be one, if only up to rounding.
    [Fact]
    public void ErrorOf_TheLawsOfASemiring_IsAlwaysStated()
    {
        ArithmeticLaw[] laws =
        [
            ArithmeticLaw.SumsCommute, ArithmeticLaw.SumsRegroup, ArithmeticLaw.ProductsRegroup, ArithmeticLaw.ProductsDistribute,
            ArithmeticLaw.NeutralElements, ArithmeticLaw.ZeroAnnihilates,
        ];
        double?[] errors =
        [
            .. laws.Select(Fractions.ErrorOf), .. laws.Select(Integers.ErrorOf), .. laws.Select(WrappedInteger<ThreeBits>.ErrorOf),
            .. laws.Select(Doubles.ErrorOf),
        ];

        Assert.All(errors, error => Assert.InRange(error!.Value, 0, 1e-15));
    }

    private static IEnumerable<ArithmeticLaw> LawsBrokenBy<TArithmetic, Element>(double acceptedError)
        where TArithmetic : struct, ILawfulArithmetic<Element> => ArithmeticRules.All
            .Except(ArithmeticRules.KeptBy<TArithmetic, Element>(acceptedError)).Select(rule => rule.Law).Distinct().Order();

    private static (Element Left, Element Right)? Sides<TArithmetic, Element>(ArithmeticRule rule, Element[] point)
        where TArithmetic : struct, ILawfulArithmetic<Element>
    {
        var reading = new Evaluation<TArithmetic, Element>(point);
        try
        {
            return (rule.Left.Fold(reading), rule.Right.Fold(reading));
        }
        catch (DivideByZeroException)
        {
            return null;
        }
    }

    // Numbers of either sign, spread over sizes from a thousandth to a thousand.
    private static double Draw(Random random) =>
        (random.Next(2) == 0 ? -1 : 1) * (1 + random.NextDouble()) * Math.Pow(2, random.Next(-10, 10));

    // What a formula would come to if every number in it were positive and every difference a sum.
    private sealed class Size(double[] inputs) : ArithmeticExpression.IReading<double>
    {
        public double Variable(int index) => Math.Abs(inputs[index]);

        public double Constant(long value) => Math.Abs((double)value);

        public double Sum(double left, double right) => left + right;

        public double Difference(double left, double right) => left + right;

        public double Product(double left, double right) => left * right;

        public double Quotient(double left, double right) => left / right;
    }

    private readonly struct ThreeBits : IWordWidth
    {
        public static int Bits => 3;
    }
}
