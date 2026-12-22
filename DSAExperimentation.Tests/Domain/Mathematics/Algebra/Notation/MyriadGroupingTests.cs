using DSAExperimentation.Domain.Mathematics.Algebra.Notation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Notation;

public sealed partial class MyriadGroupingTests
{
    [Fact]
    public void Groups_AreFourThenFour()
    {
        Assert.Equal(4, MyriadGrouping.FirstGroupDigits);
        Assert.Equal(4, MyriadGrouping.LaterGroupDigits);
    }
}
