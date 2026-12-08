namespace DSAExperimentation.Algorithms.Graphs.Reducing;

// One frame of an explicit depth-first walk (C2): the node, its depth from the root, and the cursor
// holding the walk's place in the node's children (C1). A caller supplies a buffer of these as the walk's
// stack; after a run that stopped for want of frames, the frames left in it are the open path.
/// <summary>A frame of an explicit depth-first walk: a node, its depth, and the place reached in its children.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TCursor">The frame cursor strategy.</typeparam>
/// <param name="Node">The node the frame walks.</param>
/// <param name="Depth">The node's edge count from the walk's root.</param>
/// <param name="Cursor">The place reached in the node's children.</param>
public readonly record struct WalkFrame<TVertex, TCursor>(TVertex Node, int Depth, TCursor Cursor)
    where TCursor : struct;
