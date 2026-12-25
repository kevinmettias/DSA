using DSAExperimentation.Values.Numbers.Integers;
using DSAExperimentation.Values.Numbers.Integers.PrimeNumbers;

namespace DSAExperimentation.Tests.Values.Numbers.Integers.PrimeNumbers;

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
