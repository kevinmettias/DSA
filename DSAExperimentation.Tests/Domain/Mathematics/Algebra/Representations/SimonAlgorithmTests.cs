using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

// Simon's subroutine outcome distribution obeys the y·s = 0 constraint.
public sealed class SimonAlgorithmTests
{
    [Fact]
    public void SimonDistribution_HasSupportInTheOrthogonalComplementOfThePeriod()
    {
        int[] functionValues = [0, 1, 0, 1];
        var probabilities = SimonAlgorithm.OutcomeDistribution(2, functionValues);
        var period = 2;

        Assert.Equal(1.0, probabilities.Sum(), 12);
        for (var y = 0; y < probabilities.Length; y++)
        {
            if ((System.Numerics.BitOperations.PopCount((uint)(y & period)) & 1) == 1)
            {
                Assert.Equal(0.0, probabilities[y], 12);
            }
        }

        Assert.Equal(0.5, probabilities[0], 12);
        Assert.Equal(0.5, probabilities[1], 12);
    }
}
