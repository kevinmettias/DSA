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
}
