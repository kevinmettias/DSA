using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs;

namespace DSAExperimentation.Transformations.LinearMaps;

// Applying it is one weighted step read backwards over the matrix as a relation from its rows to its
// columns, in the semiring of ordinary sums and products (WeightedStep, Program Y proof B). The step's
// workspace form writes into the caller's span, so an iterative method that applies the map a thousand
// times allocates nothing for it.
/// <summary>A matrix with every entry written out, as a map.</summary>
/// <param name="matrix">The entries, which are read as they are at each application.</param>
public readonly struct DenseMap(double[,] matrix) : ILinearMap
{
    /// <inheritdoc/>
    public int Rows => matrix.GetLength(0);

    /// <inheritdoc/>
    public int Columns => matrix.GetLength(1);

    /// <inheritdoc/>
    public void Apply(ReadOnlySpan<double> vector, Span<double> image)
    {
        MapShape.Require(Rows, Columns, vector, image);
        WeightedStep<AgainstEdges>.Into<
            FloatingPlusTimes<double>,
            double,
            MatrixRow<ArrayWeights<double>, double>,
            DenseWeights<ArrayWeights<double>, double>>(new(new(matrix)), vector, image);
    }
}
