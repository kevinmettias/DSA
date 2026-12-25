using DSAExperimentation.Tests.Transformations.LinearMaps.ChainComplexes.Fixtures;
using DSAExperimentation.Transformations.LinearMaps.Elimination;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Elimination;

// Small systems whose rank, solutions and null space are worked by hand, over several primes, and the
// caller's matrix left as it was.
public sealed partial class ModularLinearSystemTests
{
    [Fact]
    public void Rank_Identity_IsItsSize() =>
        Assert.Equal(3, ModularLinearSystem<ModuloSeven>.Rank([[1, 0, 0], [0, 1, 0], [0, 0, 1]]));

    [Fact]
    public void Rank_ZeroMatrix_IsZero() =>
        Assert.Equal(0, ModularLinearSystem<ModuloSeven>.Rank([[0, 0], [7, -14]]));

    [Fact]
    public void Rank_DependsOnTheModulus()
    {
        // The rows (1, 1) and (1, 3) are independent over the rationals, but 3 = 1 modulo 2.
        long[][] matrix = [[1, 1], [1, 3]];

        Assert.Equal(1, ModularLinearSystem<ModuloTwo>.Rank(matrix));
        Assert.Equal(2, ModularLinearSystem<ModuloSeven>.Rank(matrix));
    }

    [Fact]
    public void Rank_WideAndTallMatrices_CountIndependentRows()
    {
        Assert.Equal(2, ModularLinearSystem<ModuloThree>.Rank([[1, 2, 0, 1], [0, 1, 0, 2]]));
        Assert.Equal(1, ModularLinearSystem<ModuloThree>.Rank([[1, 2, 0, 1], [2, 1, 0, 2]]));
        Assert.Equal(2, ModularLinearSystem<ModuloThree>.Rank([[1, 0], [0, 1], [1, 1], [2, 2]]));
    }

    [Fact]
    public void TrySolve_InvertibleSystem_FindsTheOnlySolution()
    {
        // 2x + y = 3 and x + 3y = 4 modulo 7: x = 1, y = 1.
        Assert.True(ModularLinearSystem<ModuloSeven>.TrySolve([[2, 1], [1, 3]], [3, 4], out var solution));
        Assert.Equal([1, 1], solution);
    }

    [Fact]
    public void TrySolve_InconsistentSystem_ReturnsFalseAndAnEmptySolution()
    {
        // x + y = 0 and x + y = 1 modulo 2.
        Assert.False(ModularLinearSystem<ModuloTwo>.TrySolve([[1, 1], [1, 1]], [0, 1], out var solution));
        Assert.Empty(solution);
    }

    [Fact]
    public void TrySolve_FreeVariables_AreZero()
    {
        // x + 2z = 1 modulo 3: x is the pivot, y and z are free and set to 0, so x is 1.
        Assert.True(ModularLinearSystem<ModuloThree>.TrySolve([[1, 0, 2]], [1], out var solution));
        Assert.Equal([1, 0, 0], solution);
    }

    [Fact]
    public void TrySolve_NegativeEntries_AreReadAsResidues()
    {
        // -x = 2 modulo 7 is 6x = 2, so x = 5.
        Assert.True(ModularLinearSystem<ModuloSeven>.TrySolve([[-1]], [-5], out var solution));
        Assert.Equal([5], solution);
    }

    [Fact]
    public void TrySolve_NegativePivot_IsScaledByItsResiduesInverse()
    {
        // -2x = 3 modulo 7 is 5x = 3, so x = 2.
        Assert.True(ModularLinearSystem<ModuloSeven>.TrySolve([[-2]], [3], out var solution));
        Assert.Equal([2], solution);
    }

    [Fact]
    public void TrySolve_NegativeTarget_GivesAResidue()
    {
        // x = -3 modulo 7 is x = 4.
        Assert.True(ModularLinearSystem<ModuloSeven>.TrySolve([[1]], [-3], out var solution));
        Assert.Equal([4], solution);
    }

    [Fact]
    public void TrySolve_LargePrime_KeepsProductsInRange()
    {
        const long Prime = 1_000_000_007;

        // (p - 1) x = p - 2 is -x = -2, so x = 2, with every product near p squared.
        Assert.True(ModularLinearSystem<ModuloBillionSeven>.TrySolve([[Prime - 1]], [Prime - 2], out var solution));
        Assert.Equal([2], solution);
    }

    [Fact]
    public void NullSpace_SpansTheSolutionsOfTheHomogeneousSystem()
    {
        // x + y + z = 0 modulo 3: two free variables, y and z.
        var basis = ModularLinearSystem<ModuloThree>.NullSpace([[1, 1, 1]]);

        long[][] expected = [[2, 1, 0], [2, 0, 1]];

        Assert.Equal(expected, basis);
    }

    [Fact]
    public void NullSpace_InvertibleMatrix_IsEmpty() =>
        Assert.Empty(ModularLinearSystem<ModuloSeven>.NullSpace([[2, 1], [1, 3]]));

    [Fact]
    public void Methods_LeaveTheCallersMatrixAsItWas()
    {
        long[][] matrix = [[2, 1], [1, 3]];
        long[] target = [3, 4];

        ModularLinearSystem<ModuloSeven>.TrySolve(matrix, target, out _);
        ModularLinearSystem<ModuloSeven>.NullSpace(matrix);
        ModularLinearSystem<ModuloSeven>.Rank(matrix);

        long[][] unchanged = [[2, 1], [1, 3]];

        Assert.Equal(unchanged, matrix);
        Assert.Equal([3, 4], target);
    }

    [Fact]
    public void Rank_NoRows_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => ModularLinearSystem<ModuloSeven>.Rank([]));
}
