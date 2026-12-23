using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class SuperdenseCodingTests
{
[Fact]
    public void SuperdenseCoding_RoundTripsTwoBits()
    {
        for (var first = 0; first < 2; first++)
        {
            for (var second = 0; second < 2; second++)
            {
                Assert.Equal((first, second), SuperdenseCoding.RoundTrip(first, second));
            }
        }
    }
}
