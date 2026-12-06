using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.Algorithms.Graphs.Traversal.TopDown;

namespace DSAExperimentation.Algorithms.Graphs.Dags.Trees.Paths;

// A canonical proof for ITopDownHooks: every root-to-leaf path is naturally
// top-down (a path is exactly "the state a node inherited from its parent, plus
// itself") and awkward bottom-up - a Fold's Combine only ever sees a node together
// with its children's *finished* results, with no way to hand each child a copy of
// "the path so far" before that child even starts.
//
// The output list travels as part of TState itself (never copied, same reference at
// every node) rather than through a static mutable field - the same "state carries a
// reference to shared context" pattern GridNode uses for its Grid.
/// <summary>Every root-to-leaf path of a tree, each an array of the nodes from the root down.</summary>
public static class AllRootToLeafPaths
{
    /// <summary>Lists every root-to-leaf path, walking children in the order TOrder gives them.</summary>
    /// <param name="root">The tree's root, or null for an empty tree.</param>
    /// <returns>
    /// One array of its own per leaf, root first, in the order a depth-first walk reaches the leaves; empty
    /// when root is null.
    /// </returns>
    public static List<TNode[]> Find<TNode, TTopology, TChildren, TOrder, TOrderedChildren>(TNode? root)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
    {
        var output = new List<TNode[]>();

        TopDownTraversal.Walk<
            TNode, TTopology, TChildren, TOrder, TOrderedChildren,
            CollectPathsHooks<TNode>, (TNode[] Path, List<TNode[]> Output)>(
            root, (Path: root is null ? EmptyPath<TNode>() : SingletonPath(root), Output: output));

        return output;
    }

    // In the topology's own child order.
    /// <summary>Lists every root-to-leaf path, walking children in the topology's own order.</summary>
    /// <param name="root">The tree's root, or null for an empty tree.</param>
    /// <returns>
    /// One array of its own per leaf, root first, in the order a depth-first walk reaches the leaves; empty
    /// when root is null.
    /// </returns>
    public static List<TNode[]> Find<TNode, TTopology, TChildren>(TNode? root)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        => Find<TNode, TTopology, TChildren, NaturalChildOrder<TNode, TChildren>, TChildren>(root);

    // The value-vertex overloads: the topology arrives as a value over a notnull vertex.
    /// <summary>Lists every root-to-leaf path of a tree held as a topology value, walking children in TOrder's order.</summary>
    /// <param name="successors">The tree's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The root vertex, which is always visited.</param>
    /// <returns>
    /// One array of its own per leaf, root first, in the order a depth-first walk reaches the leaves.
    /// </returns>
    public static List<TVertex[]> Find<TSuccessors, TVertex, TChildren, TOrder, TOrderedChildren>(
        TSuccessors successors, TVertex root)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
    {
        var output = new List<TVertex[]>();

        TopDownTraversal.Walk<
            TSuccessors, TVertex, TChildren, TOrder, TOrderedChildren,
            CollectPathsHooks<TVertex>, (TVertex[] Path, List<TVertex[]> Output)>(
            successors, root, (Path: SingletonPath(root), Output: output));

        return output;
    }

    // In the topology's own child order.
    /// <summary>Lists every root-to-leaf path of a tree held as a topology value, walking children in the topology's own order.</summary>
    /// <param name="successors">The tree's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The root vertex, which is always visited.</param>
    /// <returns>
    /// One array of its own per leaf, root first, in the order a depth-first walk reaches the leaves.
    /// </returns>
    public static List<TVertex[]> Find<TSuccessors, TVertex, TChildren>(TSuccessors successors, TVertex root)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        => Find<TSuccessors, TVertex, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren>(successors, root);

    private static TNode[] SingletonPath<TNode>(TNode root)
        where TNode : notnull
        => [root];

    private static TNode[] EmptyPath<TNode>()
        where TNode : notnull
        => [];

    private readonly struct CollectPathsHooks<TNode> : ITopDownHooks<TNode, (TNode[] Path, List<TNode[]> Output)>
        where TNode : notnull
    {
        public static void Visit(TNode node, (TNode[] Path, List<TNode[]> Output) state, int depth, NodePosition position)
        {
            if (position == NodePosition.Leaf)
            {
                state.Output.Add(state.Path);
            }
        }

        public static (TNode[] Path, List<TNode[]> Output) Descend(
            TNode parent, (TNode[] Path, List<TNode[]> Output) parentState, TNode child)
        {
            var path = new TNode[parentState.Path.Length + 1];
            Array.Copy(parentState.Path, path, parentState.Path.Length);
            path[^1] = child;

            return (path, parentState.Output);
        }
    }
}
