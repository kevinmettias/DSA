using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Operations.Semirings.Rings.Polynomials;

namespace DSAExperimentation.Tests.Operations.Semirings.Rings.Polynomials;

public sealed class MonomialTests
{
    private static readonly Monomial[] All =
        [.. from x in Enumerable.Range(0, 3) from y in Enumerable.Range(0, 3) from z in Enumerable.Range(0, 3) select new Monomial(x, y, z)];

    [Fact]
    public void Exponents_EndWithTheLastVariableThatOccurs()
    {
        Assert.Equal(new Monomial(2, 0, 1), new Monomial(2, 0, 1, 0, 0));
        Assert.Equal(new Monomial(2, 0, 1).GetHashCode(), new Monomial(2, 0, 1, 0, 0).GetHashCode());
        Assert.Equal(default, new Monomial(0, 0));
        Assert.NotEqual(new Monomial(0, 1), new Monomial(1));
        Assert.Equal([2, 0, 1], new Monomial(2, 0, 1, 0).Exponents);
        Assert.Equal((2, 0, 1, 0), (new Monomial(2, 0, 1)[0], new Monomial(2, 0, 1)[1], new Monomial(2, 0, 1)[2], new Monomial(2, 0, 1)[7]));
        Assert.Equal(new Monomial(0, 0, 1), Monomial.Variable(2));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Monomial(1, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Monomial.Variable(-1));
        Assert.Equal(("1", "x0^2·x2"), (Monomial.Identity.ToString(), new Monomial(2, 0, 1).ToString()));
    }

    [Fact]
    public void Products_FormACommutativeMonoid()
    {
        Assert.Equal(new Monomial(3, 1, 0, 2), Monomial.Combine(new(1, 1), new(2, 0, 0, 2)));
        Assert.All(All, value => Assert.Equal(value, Monomial.Combine(value, Monomial.Identity)));

        foreach (var (left, right) in Pairs(All))
        {
            var product = Monomial.Combine(left, right);
            Assert.Equal(product, Monomial.Combine(right, left));
            Assert.Equal(left.Degree + right.Degree, product.Degree);
            Assert.Equal(left, product.Over(right));
            Assert.Equal(Monomial.Combine(product, new(0, 1)), Monomial.Combine(left, Monomial.Combine(right, new(0, 1))));
        }
    }

    [Fact]
    public void Divides_IsBeingAProductWithSomething()
    {
        foreach (var (left, right) in Pairs(All))
        {
            Assert.Equal(All.Any(factor => Monomial.Combine(left, factor).Equals(right)), left.Divides(right));

            var common = Monomial.LeastCommonMultiple(left, right);
            Assert.All(All, multiple => Assert.Equal(left.Divides(multiple) && right.Divides(multiple), common.Divides(multiple)));
        }
    }

    // A value for each variable gives a map from the monomials that keeps products.
    [Fact]
    public void ValueAt_KeepsProducts()
    {
        long[] point = [2, -3, 5];
        Assert.Equal(1, Value(Monomial.Identity));
        Assert.Equal(4 * 5, Value(new(2, 0, 1)));
        Assert.All(Pairs(All), pair => Assert.Equal(Value(pair.Left) * Value(pair.Right), Value(Monomial.Combine(pair.Left, pair.Right))));
        Assert.Throws<ArgumentOutOfRangeException>(() => Value(new(0, 0, 0, 1)));

        long Value(Monomial monomial) => monomial.ValueAt<long, Multiplication<long>>([.. point]);
    }

    [Fact]
    public void Orders_BeginWithOneAndAreKeptByProducts()
    {
        AssertOrder<LexicographicMonomials>();
        AssertOrder<GradedLexicographicMonomials>();

        Assert.True(LexicographicMonomials.LessThanOrEqual(new(0, 5), new(1)));
        Assert.False(GradedLexicographicMonomials.LessThanOrEqual(new(0, 5), new(1)));
        Assert.True(GradedLexicographicMonomials.LessThanOrEqual(new(0, 2), new(1, 1)));
    }

    private static void AssertOrder<TOrder>()
        where TOrder : struct, IMonomialOrder
    {
        Assert.All(All, value => Assert.True(TOrder.LessThanOrEqual(Monomial.Identity, value)));

        foreach (var (left, right) in Pairs(All))
        {
            var isBelow = TOrder.LessThanOrEqual(left, right);
            Assert.Equal(left.Equals(right), isBelow && TOrder.LessThanOrEqual(right, left));
            Assert.True(isBelow || TOrder.LessThanOrEqual(right, left));
            Assert.All(All, factor => Assert.Equal(isBelow, TOrder.LessThanOrEqual(Monomial.Combine(left, factor), Monomial.Combine(right, factor))));
            Assert.All(All, third => Assert.True(!isBelow || !TOrder.LessThanOrEqual(right, third) || TOrder.LessThanOrEqual(left, third)));
        }
    }

    private static IEnumerable<(Monomial Left, Monomial Right)> Pairs(Monomial[] values) =>
        values.SelectMany(_ => values, (left, right) => (left, right));
}
