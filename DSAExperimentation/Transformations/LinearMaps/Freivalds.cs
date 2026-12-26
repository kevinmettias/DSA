using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs;

namespace DSAExperimentation.Transformations.LinearMaps;

/// <summary>Freivalds randomized matrix-product verification.</summary>
public static class Freivalds
{
    private const int Trials = 16;

    // Where the claim D = A·B − C is not 0 it has a row that is not, and a random vector of zeros and ones is orthogonal to
    // that row at most half the time. The vectors are independent, so all of them miss with probability 2^-16 at most.
    /// <summary>Verifies A·B = C by comparing both sides on random vectors of zeros and ones.</summary>
    /// <param name="first">The left matrix.</param>
    /// <param name="second">The right matrix, with a row for each column of the left one.</param>
    /// <param name="product">The claimed product.</param>
    /// <param name="seed">The deterministic seed.</param>
    /// <returns>False when the product is certainly wrong, and true when no vector tells the two sides apart.</returns>
    public static bool Verify(int[][] first, int[][] second, int[][] product, int seed)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        ArgumentNullException.ThrowIfNull(product);
        var columns = second.Length == 0 ? 0 : second[0].Length;

        if (first.Any(row => row.Length != second.Length)
            || second.Any(row => row.Length != columns)
            || product.Length != first.Length
            || product.Any(row => row.Length != columns))
        {
            throw new ArgumentException("The shapes of the matrices do not fit a product.", nameof(product));
        }

        var random = new Random(seed);

        for (var trial = 0; trial < Trials; trial++)
        {
            Int128[] vector = [.. Enumerable.Range(0, columns).Select(_ => (Int128)random.Next(2))];

            if (!Apply(first, Apply(second, vector)).SequenceEqual(Apply(product, vector)))
            {
                return false;
            }
        }

        return true;
    }

    // Mx, one weighted step read backwards over the matrix as a relation from its rows to its columns
    // (WeightedStep, Program Y proof B). A jagged array with no rows cannot say how wide it is, so the
    // width comes from the vector, and the entries are read as the wider number the sums are taken in.
    private static Int128[] Apply(int[][] matrix, Int128[] vector) =>
        WeightedStep<AgainstEdges>.OfEveryPair<PlusTimes<Int128>, Int128, WideWeights>(new(matrix, vector.Length), vector);

    // The rows of whole numbers as a table of weights in the wider type, read in place. JaggedWeights
    // reads rows of exactly the weights it answers with, which these are not: the whole point here is
    // that a 32-bit entry is read as the wider number, so that nothing overflows before the sum does.
    // How wide the table is comes from the caller, because a matrix with no rows cannot say it, and a
    // product of a matrix with no rows is the empty answer rather than a mistake.
    private readonly struct WideWeights(int[][] rows, int columns) : IWeightMatrix<Int128>
    {
        public int SourceCount => rows.Length;

        public int TargetCount => columns;

        public Int128 Weight(int from, int to) => rows[from][to];
    }
}
