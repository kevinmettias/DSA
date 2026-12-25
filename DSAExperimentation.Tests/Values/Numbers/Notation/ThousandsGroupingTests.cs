using DSAExperimentation.Values.Numbers.Notation;

namespace DSAExperimentation.Tests.Values.Numbers.Notation;

public sealed partial class ThousandsGroupingTests
{
    [Fact]
    public void Groups_AreThreeThenThree()
    {
        Assert.Equal(3, ThousandsGrouping.FirstGroupDigits);
        Assert.Equal(3, ThousandsGrouping.LaterGroupDigits);
    }
}
