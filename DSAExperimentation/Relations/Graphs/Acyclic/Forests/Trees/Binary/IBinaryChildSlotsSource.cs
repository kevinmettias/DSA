namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// How a successor value reaches a vertex's slots: a binary node's slot view is made per vertex
// (BinaryTreeSlots over one BinaryTreeNode), and a struct witness cannot construct a generic TSlots
// from a vertex by itself. A source is a value, usually holding nothing, whose one member makes that
// view, so SlotTreeSuccessors stays a constrained direct call with no delegate (§2's static dispatch).
//
// A source promises access to two positional slots, not that the reached vertices form a tree: it
// does not promise acyclicity or unique ancestry. A cyclic graph with two outgoing positions per
// vertex can satisfy this interface, so any recursive fold or reduce over a source trusts the
// caller's tree precondition; a validated tree capability (IBinaryTree or ITreeTopology) is the
// separate mathematical guarantee where it is available.
/// <summary>Makes the slot view of a vertex; promises slot access, not a tree guarantee.</summary>
/// <typeparam name="TVertex">The node type whose slots these are.</typeparam>
/// <typeparam name="TSlots">The slot witness made for one vertex.</typeparam>
public interface IBinaryChildSlotsSource<TVertex, TSlots>
    where TVertex : notnull
    where TSlots : struct, IBinaryChildSlots<TVertex>
{
    /// <summary>Returns the slot view of one vertex.</summary>
    /// <param name="vertex">The vertex whose slots to view.</param>
    /// <returns>The vertex's slots.</returns>
    TSlots SlotsOf(TVertex vertex);
}
