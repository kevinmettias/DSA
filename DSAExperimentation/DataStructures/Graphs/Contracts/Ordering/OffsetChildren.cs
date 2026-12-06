namespace DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;

// The one children view every array-and-index witness returns: a slice of the flat int table the
// witness built once at construction, so a Successors call allocates nothing and reads nothing but
// the slice. An index under a topology that carries its storage is a vertex identity distinct from
// that storage (ARCHITECTURE 21.9), so the table is the structure's own child relation rather than a
// copy of a node object.
/// <summary>A vertex's children as a slice of a flat table, read in place.</summary>
/// <param name="children">The flat table the slice is read from.</param>
/// <param name="offset">Where the vertex's children begin in the table.</param>
/// <param name="count">How many children the vertex has.</param>
public readonly struct OffsetChildren(int[] children, int offset, int count) : IChildren<int>
{
    /// <inheritdoc/>
    public int Count => count;

    /// <inheritdoc/>
    public int Get(int index)
    {
        if (index < 0 || index >= count)
        {
            throw new IndexOutOfRangeException();
        }

        return children[offset + index];
    }
}
