using DSAExperimentation.Values.Numbers.Notation;

namespace DSAExperimentation.Tests.Values.Numbers.Notation;

public sealed partial class MyriadGroupingTests
{
    [Fact]
    public void Groups_AreFourThenFour()
    {
        Assert.Equal(4, MyriadGrouping.FirstGroupDigits);
        Assert.Equal(4, MyriadGrouping.LaterGroupDigits);
    }
}
