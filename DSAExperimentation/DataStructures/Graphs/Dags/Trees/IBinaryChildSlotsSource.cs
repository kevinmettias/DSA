namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees;

// How a successor value reaches a vertex's slots: a binary node's slot view is made per vertex
// (BinaryTreeSlots over one BinaryTreeNode), and a struct witness cannot construct a generic TSlots
// from a vertex by itself. A source is a value, usually holding nothing, whose one member makes that
// view, so SlotTreeSuccessors stays a constrained direct call with no delegate (§2's static dispatch).
/// <summary>Makes the slot view of a vertex.</summary>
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
