using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Rings;

public sealed partial class EulerTotientTests
{
    [Fact]
    public void Of_CountsTheCoprimeResidues() =>
        Assert.All(Enumerable.Range(1, 400), value => Assert.Equal(
            Enumerable.Range(1, value).Count(candidate => GreatestCommonDivisor.Of(candidate, value) == 1), EulerTotient.Of(value)));

    [Fact]
    public void Of_NothingPositive_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => EulerTotient.Of(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => EulerTotient.Of(-4));
    }
}
