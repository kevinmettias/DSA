using DSAExperimentation.Tests.Transformations.LinearMaps.ChainComplexes.Fixtures;
using DSAExperimentation.Transformations.LinearMaps.Elimination;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Elimination;

// Systems over composite moduli, worked by hand: 2x = 2 modulo 4 holds for x = 1 and 3, 2x = 1 modulo 4
// for none, 4x = 2 modulo 6 for x = 2 and 5, and x + y = 0 modulo 6 for six pairs; and the caller's
// matrix is left as it was.
public sealed partial class ResidueRingLinearSystemTests
{
    [Fact]
    public void CountSolutions_TwoXIsTwoModuloFour_IsTwo() =>
        Assert.Equal(2, (int)ResidueRingLinearSystem<ModuloFour>.CountSolutions([[2]], [2]));

    [Fact]
    public void TrySolveLeastSum_TwoXIsTwoModuloFour_IsOne()
    {
        Assert.True(ResidueRingLinearSystem<ModuloFour>.TrySolveLeastSum([[2]], [2], out var least));
        Assert.Equal([1L], least);
    }

    [Fact]
    public void TrySolve_TwoXIsOneModuloFour_IsUnsolvable()
    {
        Assert.False(ResidueRingLinearSystem<ModuloFour>.TrySolve([[2]], [1], out var solution));
        Assert.Empty(solution);
    }

    [Fact]
    public void TrySolveLeastSum_FourXIsTwoModuloSix_IsTwo()
    {
        Assert.True(ResidueRingLinearSystem<ModuloSix>.TrySolveLeastSum([[4]], [2], out var least));
        Assert.Equal([2L], least);
    }

    // -2 is 2 modulo 4, so -2x = -6 is 2x = 2.
    [Fact]
    public void CountSolutions_NegativeEntries_ReadModuloTheModulus() =>
        Assert.Equal(2, (int)ResidueRingLinearSystem<ModuloFour>.CountSolutions([[-2]], [-6]));

    [Fact]
    public void CountSolutions_OneEquationInTwoUnknownsModuloSix_IsSix() =>
        Assert.Equal(6, (int)ResidueRingLinearSystem<ModuloSix>.CountSolutions([[1, 1]], [0]));

    [Fact]
    public void Methods_LeaveTheCallersMatrixAsItWas()
    {
        long[][] matrix = [[2, 4], [6, 3]];
        long[] target = [2, 3];

        ResidueRingLinearSystem<ModuloTwelve>.TrySolve(matrix, target, out _);
        ResidueRingLinearSystem<ModuloTwelve>.TrySolveLeastSum(matrix, target, out _);
        ResidueRingLinearSystem<ModuloTwelve>.CountSolutions(matrix, target);

        long[][] unchanged = [[2, 4], [6, 3]];

        Assert.Equal(unchanged, matrix);
        Assert.Equal([2, 3], target);
    }
}
