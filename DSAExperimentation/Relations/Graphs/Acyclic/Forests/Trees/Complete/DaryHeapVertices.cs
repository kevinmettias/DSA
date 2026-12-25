using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Sequences.Arrays;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;

// The d-ary heap's dense universe (AR2.1): every position below the count is a vertex, and a position's
// index is its own identity, the bijection IDenseVertices states. Count is read live, as
// DaryHeapSuccessors reads it, with the same lifetime: right after a mutation, not during one. Internal,
// like the storage it reads.
/// <summary>The positions a d-ary heap currently holds, as a dense vertex universe.</summary>
/// <typeparam name="Element">The heap's element type.</typeparam>
/// <typeparam name="TStorage">The heap's buffer.</typeparam>
/// <param name="storage">The heap's buffer, whose count is the universe's size.</param>
internal readonly struct DaryHeapVertices<Element, TStorage>(TStorage storage) : IDenseVertices<int>
    where TStorage : struct, IIndexedBuffer<Element>
{
    /// <inheritdoc/>
    public int Count => storage.Count;

    /// <inheritdoc/>
    public int VertexAt(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, storage.Count);

        return index;
    }

    /// <inheritdoc/>
    public int IndexOf(int vertex) => vertex;
}
