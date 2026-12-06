using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Semirings;

// The semiring laws a path closure relies on, checked exhaustively over small value sets that include
// each semiring's Zero: Add a commutative monoid, Multiply a monoid, distribution on both sides and Zero
// annihilating. Min-plus is held to them with its saturating Zero (int.MaxValue) among the values.
public sealed class SemiringLawTests
{
    private static readonly int[] IntValues = [-3, -1, 0, 1, 2, 5, int.MaxValue];
    private static readonly int[] CapacityValues = [int.MinValue, -2, 0, 1, 4, int.MaxValue];
    private static readonly bool[] BoolValues = [false, true];

    [Fact]
    public void MinPlus_SatisfiesTheSemiringLaws() => AssertLaws<MinPlus<int>, int>(IntValues);

    [Fact]
    public void MaxMin_SatisfiesTheSemiringLaws() => AssertLaws<MaxMin<int>, int>(CapacityValues);

    // Dyadic probabilities, so every product is exact and associativity holds bit for bit.
    [Fact]
    public void MaxTimes_SatisfiesTheSemiringLaws() => AssertLaws<MaxTimes<double>, double>([0, 0.25, 0.5, 0.75, 1]);

    [Fact]
    public void BooleanSemiring_SatisfiesTheSemiringLaws() => AssertLaws<BooleanSemiring, bool>(BoolValues);

    // Distance-then-hops pairs over the product's carrier: both components finite, or the pair Zero. A
    // pair with exactly one Zero component is not an element - Multiply collapses it and never makes one.
    [Fact]
    public void LexicographicMinPlusPair_SatisfiesTheSemiringLaws()
    {
        int[] finite = [0, 1, 3, 7];
        (int First, int Second)[] pairs =
            [.. finite.SelectMany(first => finite.Select(second => (first, second))), (int.MaxValue, int.MaxValue)];

        AssertLaws<LexicographicProduct<MinPlus<int>, MinPlus<int>, int, int>, (int First, int Second)>(pairs);
    }

    [Fact]
    public void MinPlus_Multiply_SaturatesInsteadOfOverflowing()
    {
        Assert.Equal(int.MaxValue, MinPlus<int>.Multiply(int.MaxValue - 1, 2));
        Assert.Equal(int.MaxValue, MinPlus<int>.Multiply(int.MinValue, -1));
        Assert.Equal(int.MaxValue, MinPlus<int>.Multiply(int.MaxValue, -5));
    }

    private static void AssertLaws<TSemiring, Element>(Element[] values)
        where TSemiring : struct, ISemiring<Element>
    {
        foreach (var a in values)
        {
            Assert.Equal(a, TSemiring.Add(a, TSemiring.Zero));
            Assert.Equal(a, TSemiring.Multiply(a, TSemiring.One));
            Assert.Equal(a, TSemiring.Multiply(TSemiring.One, a));
            Assert.Equal(TSemiring.Zero, TSemiring.Multiply(a, TSemiring.Zero));
            Assert.Equal(TSemiring.Zero, TSemiring.Multiply(TSemiring.Zero, a));

            foreach (var b in values)
            {
                Assert.Equal(TSemiring.Add(a, b), TSemiring.Add(b, a));

                foreach (var c in values)
                {
                    Assert.Equal(TSemiring.Add(TSemiring.Add(a, b), c), TSemiring.Add(a, TSemiring.Add(b, c)));
                    Assert.Equal(TSemiring.Multiply(TSemiring.Multiply(a, b), c), TSemiring.Multiply(a, TSemiring.Multiply(b, c)));
                    Assert.Equal(
                        TSemiring.Multiply(a, TSemiring.Add(b, c)),
                        TSemiring.Add(TSemiring.Multiply(a, b), TSemiring.Multiply(a, c)));
                    Assert.Equal(
                        TSemiring.Multiply(TSemiring.Add(a, b), c),
                        TSemiring.Add(TSemiring.Multiply(a, c), TSemiring.Multiply(b, c)));
                }
            }
        }
    }
}
