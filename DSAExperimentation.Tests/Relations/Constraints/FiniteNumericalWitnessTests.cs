using DSAExperimentation.Relations.Constraints;
using DSAExperimentation.Transformations.LinearMaps.Elimination;

namespace DSAExperimentation.Tests.Relations.Constraints;

public sealed class FiniteNumericalWitnessTests
{
    [Fact]
    public void SemidefiniteProgramming_ChecksPsdAndSolvesTraceOneProgram()
    {
        Assert.True(SemidefiniteProgramming.IsPositiveSemidefinite([[2, 1], [1, 2]]));
        Assert.True(SemidefiniteProgramming.IsPositiveSemidefinite([[1, 0, 0], [0, 0, 0], [0, 0, 1]]));
        Assert.False(SemidefiniteProgramming.IsPositiveSemidefinite([[1, 2], [2, 1]]));
        Assert.False(SemidefiniteProgramming.IsPositiveSemidefinite([[0, 1], [1, 0]]));

        Assert.Equal(3, SemidefiniteProgramming.MaxLinearTraceOne([[3, 0], [0, 1]]), 12);
        Assert.Equal(2, SemidefiniteProgramming.MaxLinearTraceOne([[1, 1], [1, 1]]), 12);
        Assert.Equal(-1, SemidefiniteProgramming.MaxLinearTraceOne([[-1, 0], [0, -2]]), 12);
        Assert.Equal(3, SemidefiniteProgramming.MaxLinearTraceOne([[1, 0, 0], [0, 3, 0], [0, 0, 2]]), 8);
        Assert.Equal(2, SemidefiniteProgramming.MaxLinearTraceOne([[1, 1, 0], [1, 1, 0], [0, 0, 0]]), 8);
    }

    [Fact]
    public void FiniteElement1D_SolvesDirichletPoissonProblem()
    {
        var solution = FiniteElement1D.SolvePoisson(8, source: 1.0);
        var exactMidpoint = 0.5 * 0.5 * 0.5 * (1.0 - 0.5) / 0.5; // u(0.5) = x(1-x)/2 = 0.125
        Assert.Equal(0, solution[0], 12);
        Assert.Equal(0, solution[^1], 12);
        Assert.Equal(0.125, solution[4], 2);
        Assert.True(Math.Abs(solution[4] - exactMidpoint) < 0.01);
    }

    // The negated all-ones matrix has eigenvalues -4, 0, 0, 0, and the identity has 1 four times.
    [Fact]
    public void MaxLinearTraceOne_IsAccurateForRepeatedEigenvalues()
    {
        double[][] negatedOnes = [.. Enumerable.Repeat(0, 4).Select(_ => new double[] { -1, -1, -1, -1 })];
        double[][] identity = [[1, 0, 0, 0], [0, 1, 0, 0], [0, 0, 1, 0], [0, 0, 0, 1]];

        Assert.Equal(0, SemidefiniteProgramming.MaxLinearTraceOne(negatedOnes), 12);
        Assert.Equal(1, SemidefiniteProgramming.MaxLinearTraceOne(identity), 12);
    }
}
