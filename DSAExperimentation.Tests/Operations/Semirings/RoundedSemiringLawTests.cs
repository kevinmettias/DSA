using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Tests.Operations.Fixtures;
using DSAExperimentation.Values.Numbers;
using DSAExperimentation.Values.Numbers.ComplexNumbers;
using DSAExperimentation.Values.Numbers.DualNumbers;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Tests.Operations.Semirings;

// The laws of the semirings that round, on numbers that break the exact ones. Each witness is held to what it states:
// one operation is off by at most its own roundoff times the size of its result, and two in a row by γ of two, whichever
// way they are grouped. The exact result comes from the same operation on fractions. SemiringLawTests holds the same
// witnesses to the exact laws on the few numbers where nothing is rounded.
public sealed partial class RoundedSemiringLawTests
{
    private const int PairCount = 20_000;
    private const int Seed = 2026;

    private static readonly double[] Decimals = [0.1, 0.2, 0.3, 0.7, 1.1];

    [Fact]
    public void FloatingPlusTimes_BreaksEachExactLaw_AndHoldsTheRoundedOnes()
    {
        var model = Reals((left, right) => left + right, (left, right) => left * right, (left, right) => left + right, (left, right) => left * right);

        var broken = AssertRoundedLaws<FloatingPlusTimes<double>, double, Rational>(Decimals, model);
        AssertRoundoffs<FloatingPlusTimes<double>, double, Rational>(Draw, model);

        Assert.True(broken is { Sums: > 0, Products: > 0, Distributions: > 0 }, broken.ToString());
    }

    // Choosing the smaller and adding: the size of a choice is the larger one, and the size of an extension a sum.
    [Fact]
    public void FloatingMinPlus_BreaksTheExactLawOfExtending_AndHoldsTheRoundedOnes()
    {
        var model = Reals((left, right) => left < right ? left : right, (left, right) => left + right, Math.Max, (left, right) => left + right);

        var broken = AssertRoundedLaws<FloatingMinPlus<double>, double, Rational>([.. Decimals, -100, -0.4], model);
        AssertRoundoffs<FloatingMinPlus<double>, double, Rational>(Draw, model);

        Assert.True(broken is { Sums: 0, Products: > 0, Distributions: 0 }, broken.ToString());
    }

    [Fact]
    public void MaxTimes_BreaksTheExactLawOfExtending_AndHoldsTheRoundedOnes()
    {
        var model = Reals((left, right) => left > right ? left : right, (left, right) => left * right, Math.Max, (left, right) => left * right);

        var broken = AssertRoundedLaws<MaxTimes<double>, double, Rational>([0.1, 0.2, 0.3, 0.7, 0.9], model);
        AssertRoundoffs<MaxTimes<double>, double, Rational>(random => random.NextDouble(), model);

        Assert.True(broken is { Sums: 0, Products: > 0, Distributions: 0 }, broken.ToString());
    }

    // The size is the modulus. A product rounds more than a sum does, and more than once the unit of roundoff.
    [Fact]
    public void Complex_BreaksEachExactLaw_AndHoldsTheRoundedOnes()
    {
        Model<Complex, (Rational Real, Rational Imaginary)> model = new(
            value => (ExactNumbers.Of(value.Real), ExactNumbers.Of(value.Imaginary)),
            (left, right) => (left.Real + right.Real, left.Imaginary + right.Imaginary),
            (left, right) => ((left.Real * right.Real) - (left.Imaginary * right.Imaginary), (left.Real * right.Imaginary) + (left.Imaginary * right.Real)),
            (left, right) => double.Hypot(ExactNumbers.Distance(left.Real, right.Real), ExactNumbers.Distance(left.Imaginary, right.Imaginary)),
            value => double.Hypot(value.Real, value.Imaginary),
            (left, right) => left + right,
            (left, right) => left * right);
        Complex[] values = [new(0.1, 0.2), new(0.3, -0.7), new(-1.1, 0.1), new(0.7, 0.3), new(0.2, 1.1)];

        var broken = AssertRoundedLaws<Complex, Complex, (Rational, Rational)>(values, model);
        AssertRoundoffs<Complex, Complex, (Rational, Rational)>(random => new(Draw(random), Draw(random)), model);

        Assert.True(broken is { Sums: > 0, Products: > 0, Distributions: > 0 }, broken.ToString());
    }

    // The size of a + bε is |a| + |b|. The coefficient of ε in a product is rounded twice.
    [Fact]
    public void DualNumber_BreaksEachExactLaw_AndHoldsTheRoundedOnes()
    {
        Model<DualNumber<RealNumber>, (Rational Real, Rational Infinitesimal)> model = new(
            value => (ExactNumbers.Of(value.Real), ExactNumbers.Of(value.Infinitesimal)),
            (left, right) => (left.Real + right.Real, left.Infinitesimal + right.Infinitesimal),
            (left, right) => (left.Real * right.Real, (left.Real * right.Infinitesimal) + (left.Infinitesimal * right.Real)),
            (left, right) => ExactNumbers.Distance(left.Real, right.Real) + ExactNumbers.Distance(left.Infinitesimal, right.Infinitesimal),
            value => Math.Abs(value.Real) + Math.Abs(value.Infinitesimal),
            (left, right) => left + right,
            (left, right) => left * right);
        DualNumber<RealNumber>[] values = [new(0.1, 0.2), new(0.3, -0.7), new(-1.1, 0.1), new(0.7, 0.3), new(0.2, 1.1)];

        var broken = AssertRoundedLaws<DualNumber<RealNumber>, DualNumber<RealNumber>, (Rational, Rational)>(values, model);
        AssertRoundoffs<DualNumber<RealNumber>, DualNumber<RealNumber>, (Rational, Rational)>(random => new(Draw(random), Draw(random)), model);

        Assert.True(broken is { Sums: > 0, Products: > 0, Distributions: > 0 }, broken.ToString());
    }

    // Each witness's own numbers, so that none can be right by being far too large.
    [Fact]
    public void Roundoffs_OfEveryRoundingWitness_AreTheStatedOnes()
    {
        var unit = Math.ScaleB(1, -53);
        var floatUnit = Math.ScaleB(1, -24);

        Assert.Equal((unit, unit), RoundoffsOf<FloatingPlusTimes<double>, double>());
        Assert.Equal((floatUnit, floatUnit), RoundoffsOf<FloatingPlusTimes<float>, float>());
        Assert.Equal((0, unit), RoundoffsOf<FloatingMinPlus<double>, double>());
        Assert.Equal((0, unit), RoundoffsOf<MaxTimes<double>, double>());
        Assert.Equal((unit, Math.Sqrt(5) * unit), RoundoffsOf<Complex, Complex>());
        Assert.Equal((unit, unit), RoundoffsOf<RealNumber, RealNumber>());
        Assert.Equal((unit, 2 * unit), RoundoffsOf<DualNumber<RealNumber>, DualNumber<RealNumber>>());
        Assert.Equal((unit, 3 * unit), RoundoffsOf<DualNumber<DualNumber<RealNumber>>, DualNumber<DualNumber<RealNumber>>>());
        Assert.Equal((0, 0), RoundoffsOf<PlusTimes<int>, int>());
        Assert.Equal((0, 0), RoundoffsOf<RingSemiring<Rational, Rational>, Rational>());
    }

    private static (double Add, double Multiply) RoundoffsOf<TSemiring, Element>()
        where TSemiring : struct, IRoundedSemiring<Element> => (TSemiring.AddRoundoff, TSemiring.MultiplyRoundoff);

    // Either sign, and sizes from a millionth to a million, so that one part of a pair often outweighs the other.
    private static double Draw(Random random) => (random.NextDouble() - 0.5) * Math.ScaleB(1, random.Next(-20, 21));

    private static Model<double, Rational> Reals(
        Func<Rational, Rational, Rational> add, Func<Rational, Rational, Rational> multiply, Func<double, double, double> sizeOfAdd, Func<double, double, double> sizeOfMultiply) =>
        new(ExactNumbers.Of, add, multiply, ExactNumbers.Distance, Math.Abs, sizeOfAdd, sizeOfMultiply);

    // One operation on random pairs, which find the worst case of a product with several roundings where a few chosen
    // numbers would not.
    private static void AssertRoundoffs<TSemiring, Element, TExact>(Func<Random, Element> draw, Model<Element, TExact> model)
        where TSemiring : struct, IRoundedSemiring<Element>
    {
        var random = new Random(Seed);

        for (var pair = 0; pair < PairCount; pair++)
        {
            var (left, right) = (draw(random), draw(random));
            var (exactLeft, exactRight) = (model.Exactly(left), model.Exactly(right));
            var (sizeLeft, sizeRight) = (model.Size(left), model.Size(right));

            AssertWithin(TSemiring.Add(left, right), model.Add(exactLeft, exactRight), TSemiring.AddRoundoff * model.SizeOfAdd(sizeLeft, sizeRight), model);
            AssertWithin(TSemiring.Multiply(left, right), model.Multiply(exactLeft, exactRight), TSemiring.MultiplyRoundoff * model.SizeOfMultiply(sizeLeft, sizeRight), model);
        }
    }

    // Every triple, both ways round each law, against the exact result. Returns how often the exact law fails.
    private static Broken AssertRoundedLaws<TSemiring, Element, TExact>(Element[] values, Model<Element, TExact> model)
        where TSemiring : struct, IRoundedSemiring<Element>
    {
        var sums = RoundingError.Accumulated(TSemiring.AddRoundoff, 2);
        var products = RoundingError.Accumulated(TSemiring.MultiplyRoundoff, 2);
        var both = RoundingError.Accumulated(Math.Max(TSemiring.AddRoundoff, TSemiring.MultiplyRoundoff), 2);
        var broken = default(Broken);

        foreach (var a in values)
        {
            Assert.Equal(a, TSemiring.Add(a, TSemiring.Zero));
            Assert.Equal(a, TSemiring.Multiply(a, TSemiring.One));
            Assert.Equal(a, TSemiring.Multiply(TSemiring.One, a));
            Assert.Equal(TSemiring.Zero, TSemiring.Multiply(a, TSemiring.Zero));

            foreach (var b in values)
            {
                Assert.Equal(TSemiring.Add(a, b), TSemiring.Add(b, a));

                foreach (var c in values)
                {
                    var (x, y, z) = (model.Exactly(a), model.Exactly(b), model.Exactly(c));
                    var (p, q, r) = (model.Size(a), model.Size(b), model.Size(c));

                    broken.Sums += Check(
                        TSemiring.Add(TSemiring.Add(a, b), c), TSemiring.Add(a, TSemiring.Add(b, c)),
                        model.Add(model.Add(x, y), z), sums * model.SizeOfAdd(model.SizeOfAdd(p, q), r));
                    broken.Products += Check(
                        TSemiring.Multiply(TSemiring.Multiply(a, b), c), TSemiring.Multiply(a, TSemiring.Multiply(b, c)),
                        model.Multiply(model.Multiply(x, y), z), products * model.SizeOfMultiply(model.SizeOfMultiply(p, q), r));
                    broken.Distributions += Check(
                        TSemiring.Multiply(a, TSemiring.Add(b, c)), TSemiring.Add(TSemiring.Multiply(a, b), TSemiring.Multiply(a, c)),
                        model.Multiply(x, model.Add(y, z)), both * model.SizeOfAdd(model.SizeOfMultiply(p, q), model.SizeOfMultiply(p, r)));
                    broken.Distributions += Check(
                        TSemiring.Multiply(TSemiring.Add(a, b), c), TSemiring.Add(TSemiring.Multiply(a, c), TSemiring.Multiply(b, c)),
                        model.Multiply(model.Add(x, y), z), both * model.SizeOfAdd(model.SizeOfMultiply(p, r), model.SizeOfMultiply(q, r)));
                }
            }
        }

        return broken;

        int Check(Element one, Element other, TExact exact, double allowed)
        {
            AssertWithin(one, exact, allowed, model);
            AssertWithin(other, exact, allowed, model);

            return EqualityComparer<Element>.Default.Equals(one, other) ? 0 : 1;
        }
    }

    private static void AssertWithin<Element, TExact>(Element found, TExact exact, double allowed, Model<Element, TExact> model) =>
        Assert.InRange(model.Distance(model.Exactly(found), exact), 0, allowed);

    // The exact semiring behind a rounded one, and the size each of its operations gives a result.
    private sealed record Model<Element, TExact>(
        Func<Element, TExact> Exactly,
        Func<TExact, TExact, TExact> Add,
        Func<TExact, TExact, TExact> Multiply,
        Func<TExact, TExact, double> Distance,
        Func<Element, double> Size,
        Func<double, double, double> SizeOfAdd,
        Func<double, double, double> SizeOfMultiply);

    private record struct Broken(int Sums, int Products, int Distributions);
}
