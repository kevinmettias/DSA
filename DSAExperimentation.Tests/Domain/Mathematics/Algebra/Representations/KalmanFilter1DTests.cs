using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class KalmanFilter1DTests
{
    [Fact]
    public void KalmanFilter1D_PredictsAndUpdatesItsBelief()
    {
        var filter = new KalmanFilter1D(0, 1, 0.01, 0.1);
        filter.Predict();
        Assert.Equal(1.01, filter.Variance, 12);

        var gain = filter.Update(1.0);
        Assert.Equal(1.01 / 1.11, gain, 12);
        Assert.Equal(1.01 / 1.11, filter.Estimate, 12);
        Assert.Equal(0.101 / 1.11, filter.Variance, 12);

        var steady = new KalmanFilter1D(0, 1, 0.01, 0.1);
        for (var step = 0; step < 100; step++)
        {
            steady.Predict();
            steady.Update(5.0);
        }

        Assert.True(steady.Estimate > 4.5);
        Assert.True(steady.Variance < 0.05);
    }
}
