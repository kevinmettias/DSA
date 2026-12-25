using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Sequences.Arrays;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;

// The heap array's dense universe: every slot below Count is a vertex, and a slot's index is its own
// identity, which is the bijection IDenseVertices states. Count is read live so the universe follows
// the array it was made over. Internal, like the storage it reads.
/// <summary>The slots a heap array currently holds, as a dense vertex universe.</summary>
/// <typeparam name="Element">The heap array's element type.</typeparam>
internal readonly struct HeapArrayVertices<Element> : IDenseVertices<int>
{
    private readonly HeapArray<Element> _storage;

    /// <inheritdoc/>
    public int Count => _storage.Count;

    /// <summary>Witnesses the slots of a heap array.</summary>
    /// <param name="storage">The heap array whose slots are the universe.</param>
    public HeapArrayVertices(HeapArray<Element> storage) => _storage = storage;

    /// <inheritdoc/>
    public int VertexAt(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, _storage.Count);

        return index;
    }

    /// <inheritdoc/>
    public int IndexOf(int vertex) => vertex;
}
