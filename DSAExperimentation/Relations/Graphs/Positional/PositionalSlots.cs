using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Relations.Graphs.Positional;

// A positional-graph vertex read as a binary node (program S): slot 0 is the child labelled position 0, slot 1
// the child labelled position 1, found by scanning the vertex's labelled edges - the general machinery a
// configuration keeps when it binds the graph's arity to two. -1 where no edge has the position.
/// <summary>One positional-graph vertex's children at positions 0 and 1, as binary slots.</summary>
/// <param name="graph">The graph.</param>
/// <param name="vertex">The vertex.</param>
public readonly struct PositionalSlots(PositionalGraph graph, int vertex) : IBinaryChildSlots<int>
{
    /// <inheritdoc/>
    public bool HasChildIn(int slot) => ChildIn(slot) >= 0;

    /// <inheritdoc/>
    public int ChildIn(int slot)
    {
        if (slot is not (BinaryChildSlot.Left or BinaryChildSlot.Right))
        {
            throw new ArgumentOutOfRangeException(nameof(slot), slot, BinaryChildSlotConstants.OutsideTwoSlotsMessage);
        }

        for (var index = 0; index < graph.OutDegreeOf(vertex); index++)
        {
            if (graph.PositionOf(vertex, index) == slot)
            {
                return graph.TargetOf(vertex, index);
            }
        }

        return -1;
    }
}
