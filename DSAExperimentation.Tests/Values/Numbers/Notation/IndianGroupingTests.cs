using DSAExperimentation.Values.Numbers.Notation;

namespace DSAExperimentation.Tests.Values.Numbers.Notation;

public sealed partial class IndianGroupingTests
{
    [Fact]
    public void Groups_AreThreeThenTwo()
    {
        Assert.Equal(3, IndianGrouping.FirstGroupDigits);
        Assert.Equal(2, IndianGrouping.LaterGroupDigits);
    }
}
