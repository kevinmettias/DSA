using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

public sealed class ArithmeticIdentityTests
{
    private static readonly ArithmeticExpression X = ArithmeticFormulas.X;
    private static readonly ArithmeticExpression Y = ArithmeticFormulas.Y;

    // The divisor y·y is 0 only where y is, and the answer for it is false all the same: a divisor that is not one of the
    // first formula's own is refused without a proof that it is harmless.
    public static TheoryData<ArithmeticExpression, ArithmeticExpression, bool> Pairs => new()
    {
        { (X + Y) * (X - Y), (X * X) - (Y * Y), true },
        { ((X * X) - (Y * Y)) / (X - Y), X + Y, true },
        { X / Y / Y, X / (Y * Y), false },
        { X - X, Number(1), false },
        { X - X, Number(0), true },
        { X * X, X, false },
        { X / Number(2), Number(2) / X, false },
        { X / Number(2), (X + X) / Number(4), true },
        { Number(1) / (X * (X - Number(1))), Number(1) / (X * (X - Number(1))), true },
    };

    [Theory]
    [MemberData(nameof(Pairs))]
    public void Holds_ForAPair_SaysWhetherTheSecondCanStandForTheFirst(ArithmeticExpression left, ArithmeticExpression right, bool expected) =>
        Assert.Equal(expected, ArithmeticIdentity.Holds(left, right));

    // The two have one value wherever both have one. The second has none where y is 0, and the first has.
    [Fact]
    public void Holds_WhenTheSecondDividesBySomethingNew_IsFalse()
    {
        Assert.True(ArithmeticIdentity.Holds(X * Y / Y, X));
        Assert.False(ArithmeticIdentity.Holds(X, X * Y / Y));
        Assert.False(ArithmeticIdentity.Holds(X, X / Number(0)));
    }

    // 0 divided by 0 has no value anywhere, and multiplied out it passes for every fraction at once.
    [Fact]
    public void Holds_WhenTheFirstHasNoValue_IsFalse() =>
        Assert.False(ArithmeticIdentity.Holds((X - X) / (Y - Y), Number(5)));

    // x(x − 1)(x − 2)… is 0 at as many points as it has factors. A grid with one point fewer than it needs says it is 0.
    [Fact]
    public void Holds_AFormulaThatIsZeroAtManyPoints_IsNotTakenForZero()
    {
        var product = X;
        for (var factor = 1; factor <= 12; factor++)
        {
            product *= X - Number(factor);
            Assert.False(ArithmeticIdentity.Holds(product, Number(0)));
        }
    }

    [Fact]
    public void Holds_AProofOfTooManyPoints_IsRefused()
    {
        var sum = Enumerable.Range(0, 40).Aggregate(X, (total, input) => total + new ArithmeticExpression.Variable(input));

        Assert.Throws<ArgumentException>(() => ArithmeticIdentity.Holds(sum, sum));
    }

    private static ArithmeticExpression Number(long value) => ArithmeticFormulas.Number(value);
}
