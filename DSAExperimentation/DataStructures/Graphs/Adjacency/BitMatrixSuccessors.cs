namespace DSAExperimentation.DataStructures.Graphs.Adjacency;

// Successors as a dense bit matrix (program S; the dense arm of the unweighted representations): one bit per ordered
// vertex pair, a row of 64-bit words per vertex, so an edge test is one read - but a vertex's successors are found by
// counting and selecting set bits across its whole row, O(V / 64) a vertex however few edges it has. It can hold no
// parallel edge and returns targets in ascending order.
/// <summary>Successors kept as a bit matrix, a row of words per vertex.</summary>
/// <param name="words">The rows, end to end.</param>
/// <param name="wordsPerRow">The number of words in each row.</param>
public readonly struct BitMatrixSuccessors(ulong[] words, int wordsPerRow) : ISuccessors<int, BitRowChildren>
{
    /// <inheritdoc/>
    public BitRowChildren Successors(int vertex) => new(words, vertex * wordsPerRow, wordsPerRow);

    /// <summary>Builds the matrix of a vertex count and a directed edge list, a repeated edge setting its bit once.</summary>
    /// <param name="vertexCount">The number of vertices, numbered from zero.</param>
    /// <param name="edges">Each edge's source and target.</param>
    /// <returns>The successors over one bit per vertex pair.</returns>
    public static BitMatrixSuccessors Of(int vertexCount, IReadOnlyList<(int From, int To)> edges)
    {
        ArgumentNullException.ThrowIfNull(edges);
        var wordsPerRow = (vertexCount + BitMatrixConstants.BitsPerWord - 1) / BitMatrixConstants.BitsPerWord;

        return new BitMatrixSuccessors(SetBits(vertexCount, wordsPerRow, edges), wordsPerRow);
    }

    // The matrix's words with one bit set for each edge.
    private static ulong[] SetBits(int vertexCount, int wordsPerRow, IReadOnlyList<(int From, int To)> edges)
    {
        var words = new ulong[vertexCount * wordsPerRow];

        foreach (var (from, to) in edges)
        {
            words[(from * wordsPerRow) + (to / BitMatrixConstants.BitsPerWord)] |= 1UL << (to % BitMatrixConstants.BitsPerWord);
        }

        return words;
    }
}
