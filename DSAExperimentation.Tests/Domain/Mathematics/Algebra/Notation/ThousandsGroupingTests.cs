using DSAExperimentation.Domain.Mathematics.Algebra.Notation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Notation;

public sealed partial class ThousandsGroupingTests
{
    [Fact]
    public void Groups_AreThreeThenThree()
    {
        Assert.Equal(3, ThousandsGrouping.FirstGroupDigits);
        Assert.Equal(3, ThousandsGrouping.LaterGroupDigits);
    }
}
