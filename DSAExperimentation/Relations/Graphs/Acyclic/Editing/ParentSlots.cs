namespace DSAExperimentation.Relations.Graphs.Acyclic.Editing;

/// <summary>The parents of a vertex, one for each slot the vertex stands in, in no particular order.</summary>
/// <param name="slots">The parents and the slots.</param>
public readonly struct ParentSlots(List<(int Vertex, int Slot)> slots) : IChildren<int>
{
    /// <inheritdoc/>
    public int Count => slots.Count;

    /// <inheritdoc/>
    public int Get(int index) => slots[index].Vertex;

    /// <summary>Returns a parent with the slot of its row.</summary>
    /// <param name="index">Which one, from 0 to <see cref="Count"/> - 1.</param>
    /// <returns>The parent and the slot in which it holds the vertex.</returns>
    public (int Vertex, int Slot) At(int index) => slots[index];
}
