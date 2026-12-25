using DSAExperimentation.Transformations.LinearMaps.Unitary;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Unitary;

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
