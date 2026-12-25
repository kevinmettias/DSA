using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Values.Numbers.ComplexNumbers;

namespace DSAExperimentation.Transformations.LinearMaps;

// A complex number a + bi acts on pairs of reals as the matrix (a −b; b a), so a complex matrix of m by n is a real one of
// 2m by 2n. The real parts of the vectors come first here and the imaginary parts after them, which gives the blocks
// (A −B; B A). Everything that is linear carries over: solutions are solutions, products are products, and the rank is
// exactly twice the complex one.
/// <summary>A complex matrix as the real matrix it acts by on real and imaginary parts, computed when it is read.</summary>
/// <typeparam name="TMatrix">The complex matrix.</typeparam>
/// <param name="matrix">The complex matrix.</param>
public readonly struct RealForm<TMatrix>(TMatrix matrix) : IWeightMatrix<double>
    where TMatrix : struct, IWeightMatrix<Complex>
{
    /// <inheritdoc/>
    public int SourceCount => 2 * matrix.SourceCount;

    /// <inheritdoc/>
    public int TargetCount => 2 * matrix.TargetCount;

    /// <inheritdoc/>
    public double Weight(int from, int to)
    {
        var entry = matrix.Weight(from % matrix.SourceCount, to % matrix.TargetCount);

        return (from < matrix.SourceCount, to < matrix.TargetCount) switch
        {
            (true, false) => -entry.Imaginary,
            (false, true) => entry.Imaginary,
            _ => entry.Real,
        };
    }
}
