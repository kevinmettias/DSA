namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// Writing a slot is its own promise: a reader constrained on IBinaryChildSlots never depends on the
// structure being writable, and a builder that rewires a tree names this contract to say it needs
// that. Mutation is not folded into the read contract, the same separation ISuccessors keeps from
// any store's mutability.
/// <summary>A child-slot view whose slots may be written.</summary>
/// <typeparam name="TVertex">The node type whose slots these are.</typeparam>
public interface IMutableBinaryChildSlots<TVertex> : IBinaryChildSlots<TVertex>
    where TVertex : notnull
{
    /// <summary>Puts a child in a slot, or empties the slot with null.</summary>
    /// <param name="slot">The slot, 0 or 1.</param>
    /// <param name="child">The child to put there, or null to empty it.</param>
    void SetChildIn(int slot, TVertex? child);
}
