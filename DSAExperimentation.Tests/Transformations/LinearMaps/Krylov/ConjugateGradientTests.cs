using DSAExperimentation.Transformations.LinearMaps;
using DSAExperimentation.Transformations.LinearMaps.Factorizations;
using DSAExperimentation.Transformations.LinearMaps.Krylov;
using static DSAExperimentation.Tests.Transformations.LinearMaps.MatrixSamples;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Krylov;

public sealed class ConjugateGradientTests
{
    // A string under an even load hangs in a parabola: i(n + 1 - i)/2 at point i. The load is even about the middle,
    // which leaves half of the eigenvectors out and ends the method in half as many steps.
    [Fact]
    public void Solve_FindsTheParabolaInHalfAsManySteps()
    {
        const int Size = 100;
        var solution = ConjugateGradient.Solve(new DenseMap(SecondDifference(Size)), Enumerable.Repeat(1.0, Size).ToArray());

        Assert.True(solution.HasConverged);
        Assert.InRange(solution.Steps, 1, Size / 2);
        Assert.All(solution.Values.Select((value, index) => value / ((index + 1) * (Size - index) / 2.0)), ratio => Assert.Equal(1, ratio, 8));
    }

    [Fact]
    public void Solve_EndsInAsManyStepsAsThereAreEigenvalues()
    {
        // 5 along one direction and 3 along all others.
        const int Size = 30;
        var matrix = Tabulate(Size, Size, (row, column) => (row == column ? 3 : 0) + (2.0 / Size));
        var solution = ConjugateGradient.Solve(new DenseMap(matrix), Enumerable.Range(0, Size).Select(index => (double)index).ToArray());

        Assert.True(solution.HasConverged);
        Assert.InRange(solution.Steps, 1, 3);
    }

    // The unknowns in units from 1 to 1000 make the condition a million times what it need be.
    [Fact]
    public void Solve_WithTheDiagonalUndoesTheUnits()
    {
        const int Size = 40;
        var units = Enumerable.Range(0, Size).Select(index => Math.Pow(1000, index / (Size - 1.0))).ToArray();
        var matrix = Tabulate(Size, Size, (row, column) => units[row] * units[column] * SecondDifference(Size)[row, column]);
        var right = units;
        var diagonal = Enumerable.Range(0, Size).Select(index => matrix[index, index]).ToArray();
        var plain = ConjugateGradient.Solve(new DenseMap(matrix), right);
        var helped = ConjugateGradient.Solve(new DenseMap(matrix), new DiagonalSolver(diagonal), right);

        Assert.True(helped.HasConverged);
        Assert.InRange(helped.Steps, 1, Size);
        Assert.True(plain.Steps > 2 * helped.Steps, $"{plain.Steps} and {helped.Steps}");
    }

    [Fact]
    public void Solve_WithTheMatrixItselfForAPreconditionerTakesOneStep()
    {
        var matrix = SecondDifference(20);
        Assert.True(CholeskyFactorization.TryFactor(matrix, out var exact));
        var solution = ConjugateGradient.Solve(new DenseMap(matrix), exact, Enumerable.Range(1, 20).Select(index => Math.Sqrt(index)).ToArray());

        Assert.True(solution.HasConverged);
        Assert.Equal(1, solution.Steps);
    }

    [Fact]
    public void Solve_SaysWhenItWasStoppedTooSoon()
    {
        var solution = ConjugateGradient.Solve(new DenseMap(SecondDifference(50)), Enumerable.Repeat(1.0, 50).ToArray(), mostSteps: 5);

        Assert.False(solution.HasConverged);
        Assert.Equal(5, solution.Steps);
        Assert.True(solution.Residual > 0.1);
    }

    [Fact]
    public void Solve_OfNothingIsNothing()
    {
        var solution = ConjugateGradient.Solve(new DenseMap(SecondDifference(3)), new double[3]);

        Assert.True(solution.HasConverged);
        Assert.Equal([0.0, 0.0, 0.0], solution.Values);
    }

    [Fact]
    public void Solve_RefusesAMapThatIsNotPositive()
    {
        var saddle = new DenseMap(new double[,] { { 1, 0 }, { 0, -1 } });

        Assert.Throws<InvalidOperationException>(() => ConjugateGradient.Solve(saddle, [0.0, 1.0]));
        Assert.Throws<ArgumentException>(() => ConjugateGradient.Solve(saddle, [1.0]));
    }
}
