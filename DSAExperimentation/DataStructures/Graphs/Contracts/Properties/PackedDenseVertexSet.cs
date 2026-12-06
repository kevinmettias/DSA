using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.DataStructures.Graphs.Contracts.Properties;

// The packed representation of a dense vertex set: one bit per vertex in 64-bit words, where
// DenseVertexSet spends a whole bool (a byte) per vertex - an eighth of the memory, and eight times as
// many vertices per cache line, which is what a visited set over a large universe touches. The review's
// storage track names packed representations beside array-of-structs and struct-of-arrays; this is the
// same contract over a different layout, so an algorithm switches representation by naming a different
// type argument. Clear wipes the words, O(n / 64). Copies share the words; the default value holds none.
/// <summary>A dense vertex set packed one bit per vertex into 64-bit words.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TVertices">The dense universe that numbers the vertices.</typeparam>
public readonly struct PackedDenseVertexSet<TVertex, TVertices> : IVertexSet<TVertex>
    where TVertex : notnull
    where TVertices : struct, IDenseVertices<TVertex>
{
    private const int WordShift = 6;
    private const int BitMask = 63;

    private readonly TVertices _vertices;
    private readonly ulong[] _words;

    /// <summary>Creates an empty set over a dense universe.</summary>
    /// <param name="vertices">The universe whose indices number the set's bits.</param>
    public PackedDenseVertexSet(TVertices vertices)
    {
        _vertices = vertices;
        _words = new ulong[(vertices.Count + BitMask) >> WordShift];
    }

    /// <summary>Decides whether a vertex is in the set.</summary>
    /// <param name="vertex">The vertex to look for, a member of the universe.</param>
    /// <returns>true when the vertex is in the set; otherwise false.</returns>
    public bool Contains(TVertex vertex)
    {
        var index = _vertices.IndexOf(vertex);
        return (_words[index >> WordShift] & Bit(index)) != 0;
    }

    /// <summary>Adds a vertex to the set.</summary>
    /// <param name="vertex">The vertex to add, a member of the universe.</param>
    /// <returns>true when the vertex was added; false when it was already in the set.</returns>
    public bool Add(TVertex vertex)
    {
        var index = _vertices.IndexOf(vertex);
        ref var word = ref _words[index >> WordShift];
        var bit = Bit(index);

        if ((word & bit) != 0)
        {
            return false;
        }

        word |= bit;
        return true;
    }

    /// <summary>Removes a vertex from the set.</summary>
    /// <param name="vertex">The vertex to remove, a member of the universe.</param>
    /// <returns>true when the vertex was removed; false when it was not in the set.</returns>
    public bool Remove(TVertex vertex)
    {
        var index = _vertices.IndexOf(vertex);
        ref var word = ref _words[index >> WordShift];
        var bit = Bit(index);

        if ((word & bit) == 0)
        {
            return false;
        }

        word &= ~bit;
        return true;
    }

    /// <summary>Empties the set by wiping its words, O(n / 64) over the universe.</summary>
    public void Clear() => Array.Clear(_words);

    private static ulong Bit(int index) => 1UL << (index & BitMask);
}
