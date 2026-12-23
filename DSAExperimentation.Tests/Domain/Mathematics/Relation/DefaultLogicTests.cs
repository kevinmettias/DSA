using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

public sealed class DefaultLogicTests
{
    [Fact]
    public void DefaultLogic_ExtendsByBlockedFixedPoint()
    {

        var defaults = new[] { new DefaultRule("bird", "penguin", "flies") };
        Assert.Contains("flies", DefaultLogic.Extension(["bird"], defaults));
        Assert.DoesNotContain("flies", DefaultLogic.Extension(["bird", "penguin"], defaults));
    }
}
