using DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Harmonic;

public sealed class BasisPursuitTests
{
    [Fact]
    public void BasisPursuit_RecoversASparseMinimumL1Solution()
    {
        var recovered = BasisPursuit.Solve(
            [
                [1, 0, 0],
                [0, 1, 1],
            ],
            [2, 0]);

        Assert.Equal(2, recovered[0], 9);
        Assert.Equal(0, recovered[1], 9);
        Assert.Equal(0, recovered[2], 9);

        var underdetermined = BasisPursuit.Solve(
            [
                [1, 0, 1, 0],
                [0, 1, 0, 1],
            ],
            [1, 0]);
        Assert.Equal(1, underdetermined.Sum(Math.Abs), 9);
        Assert.Equal(1, underdetermined[0] + underdetermined[2], 9);
        Assert.Equal(0, underdetermined[1] + underdetermined[3], 9);
    }

    // The second measurement repeats the first at another scale, which adds no constraint and must not hide the solutions.
    [Fact]
    public void BasisPursuit_RepeatedMeasurement_SolvesTheIndependentOnes()
    {
        var recovered = BasisPursuit.Solve([[1, 2, 4], [0.1, 0.2, 0.4]], [8, 0.8]);

        Assert.Equal([0, 0, 2], recovered.Select(value => Math.Round(value, 9)));
        Assert.Equal([0, 0, 0], BasisPursuit.Solve([[0, 0, 0]], [0]));
        Assert.Throws<InvalidOperationException>(() => BasisPursuit.Solve([[1, 2, 4], [0.1, 0.2, 0.4]], [8, 0.9]));
    }
}
