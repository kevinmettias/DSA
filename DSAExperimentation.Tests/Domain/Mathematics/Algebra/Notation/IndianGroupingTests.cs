using DSAExperimentation.Domain.Mathematics.Algebra.Notation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Notation;

public sealed partial class IndianGroupingTests
{
    [Fact]
    public void Groups_AreThreeThenTwo()
    {
        Assert.Equal(3, IndianGrouping.FirstGroupDigits);
        Assert.Equal(2, IndianGrouping.LaterGroupDigits);
    }
}
