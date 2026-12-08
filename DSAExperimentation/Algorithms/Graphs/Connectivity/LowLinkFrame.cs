namespace DSAExperimentation.Algorithms.Graphs.Connectivity;

// One execution frame of the bounded bridges search (C2): what each recursive call of the recursive form
// keeps in its locals - the node, its parent if it has one, whether the one legitimate parent edge has
// been skipped yet, the DFS-tree children a root has had - and the frame cursor in the node's children
// (C1). A caller supplies a buffer of these as the search's stack.
/// <summary>A frame of the bounded bridges and articulation points search.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TCursor">The frame cursor strategy.</typeparam>
/// <param name="Node">The node the frame walks.</param>
/// <param name="Parent">The node's DFS parent; meaningful only when <paramref name="HasParent"/>.</param>
/// <param name="HasParent">Whether the node has a parent, false for a component's root.</param>
/// <param name="SkippedParentEdge">Whether the edge back to the parent has been skipped once; a second is a parallel edge.</param>
/// <param name="TreeChildren">How many DFS-tree children the node has had, which decides a root's articulation.</param>
/// <param name="Cursor">The place reached in the node's children.</param>
public readonly record struct LowLinkFrame<TVertex, TCursor>(
    TVertex Node, TVertex Parent, bool HasParent, bool SkippedParentEdge, int TreeChildren, TCursor Cursor)
    where TCursor : struct;
