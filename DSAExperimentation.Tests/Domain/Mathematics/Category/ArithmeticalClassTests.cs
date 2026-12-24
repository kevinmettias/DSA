using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class ArithmeticalClassTests
{
    [Fact]
    public void ArithmeticalHierarchy_OrdersTheKnownInclusions()
    {
        Assert.True(ArithmeticalClass.LessThanOrEqual(ArithmeticalClass.Decidable, ArithmeticalClass.Halting));
        Assert.True(ArithmeticalClass.LessThanOrEqual(ArithmeticalClass.Halting, new ArithmeticalClass(ArithmeticalKind.Delta, 2)));
        Assert.False(ArithmeticalClass.LessThanOrEqual(ArithmeticalClass.Halting, new ArithmeticalClass(ArithmeticalKind.Pi, 1)));
        Assert.True(ArithmeticalClass.LessThanOrEqual(ArithmeticalClass.Halting, new ArithmeticalClass(ArithmeticalKind.Pi, 2)));
    }

    // With no quantifier the three kinds are the same class, and Delta-1 is that class again (Post).
    [Fact]
    public void ArithmeticalHierarchy_HasOneDecidableClass()
    {
        ArithmeticalClass[] decidable =
        [
            ArithmeticalClass.Decidable, default,
            new(ArithmeticalKind.Sigma, 0), new(ArithmeticalKind.Pi, 0), new(ArithmeticalKind.Delta, 0), new(ArithmeticalKind.Delta, 1),
        ];

        Assert.All(decidable, left => Assert.All(decidable, right =>
        {
            Assert.True(ArithmeticalClass.LessThanOrEqual(left, right));
            Assert.Equal(left, right);
        }));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ArithmeticalClass(ArithmeticalKind.Sigma, -1));
    }
}
