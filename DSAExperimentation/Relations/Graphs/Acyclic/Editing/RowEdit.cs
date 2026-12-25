namespace DSAExperimentation.Relations.Graphs.Acyclic.Editing;

/// <summary>A run of a vertex's children to be replaced by another run.</summary>
/// <param name="Vertex">The vertex whose children change.</param>
/// <param name="Start">The slot of the first child to go, or the slot to insert at.</param>
/// <param name="RemovedCount">How many children go.</param>
/// <param name="Added">The children that come in their place, in order.</param>
public readonly record struct RowEdit(int Vertex, int Start, int RemovedCount, IReadOnlyList<int> Added)
{
    /// <summary>Puts another child in one slot.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <param name="slot">The slot.</param>
    /// <param name="child">The child.</param>
    /// <returns>The edit.</returns>
    public static RowEdit Set(int vertex, int slot, int child) => new(vertex, slot, 1, [child]);

    /// <summary>Puts a child in a new slot.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <param name="slot">The slot the child will have; the later ones move up.</param>
    /// <param name="child">The child.</param>
    /// <returns>The edit.</returns>
    public static RowEdit Insert(int vertex, int slot, int child) => new(vertex, slot, 0, [child]);

    /// <summary>Takes one slot away.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <param name="slot">The slot; the later ones move down.</param>
    /// <returns>The edit.</returns>
    public static RowEdit Remove(int vertex, int slot) => new(vertex, slot, 1, []);
}
