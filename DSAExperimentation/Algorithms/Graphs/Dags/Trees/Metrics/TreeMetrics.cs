using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Folding;
using DSAExperimentation.Algorithms.Graphs.Folding;

namespace DSAExperimentation.Algorithms.Graphs.Dags.Trees.Metrics;

/// <summary>A tree's size, height and diameter, each computed in one fold.</summary>
public static class TreeMetrics
{
    /// <summary>Counts a tree's nodes, folding in <c>TOrder</c>'s child order.</summary>
    /// <param name="root">The root of the tree, or null for an empty tree.</param>
    /// <returns>The number of nodes, 0 for a null root.</returns>
    public static int Size<TNode, TTopology, TChildren, TOrder, TOrderedChildren>(TNode? root)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        => TreeFold.Fold<TNode, TTopology, TChildren, TOrder, TOrderedChildren, SizeAlgebra<TNode>, int>(root);

    // In the topology's own child order.
    /// <summary>Counts a tree's nodes, folding in the topology's own child order.</summary>
    /// <param name="root">The root of the tree, or null for an empty tree.</param>
    /// <returns>The number of nodes, 0 for a null root.</returns>
    public static int Size<TNode, TTopology, TChildren>(TNode? root)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        => Size<TNode, TTopology, TChildren, NaturalChildOrder<TNode, TChildren>, TChildren>(root);

    /// <summary>Measures a tree's height in nodes, folding in <c>TOrder</c>'s child order.</summary>
    /// <param name="root">The root of the tree, or null for an empty tree.</param>
    /// <returns>The number of nodes on the longest path down from the root, 0 for a null root.</returns>
    public static int Height<TNode, TTopology, TChildren, TOrder, TOrderedChildren>(TNode? root)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        => TreeFold.Fold<TNode, TTopology, TChildren, TOrder, TOrderedChildren, HeightAlgebra<TNode>, int>(root);

    // In the topology's own child order.
    /// <summary>Measures a tree's height in nodes, folding in the topology's own child order.</summary>
    /// <param name="root">The root of the tree, or null for an empty tree.</param>
    /// <returns>The number of nodes on the longest path down from the root, 0 for a null root.</returns>
    public static int Height<TNode, TTopology, TChildren>(TNode? root)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        => Height<TNode, TTopology, TChildren, NaturalChildOrder<TNode, TChildren>, TChildren>(root);

    /// <summary>Measures a tree's diameter in edges, folding in <c>TOrder</c>'s child order.</summary>
    /// <param name="root">The root of the tree, or null for an empty tree.</param>
    /// <returns>The number of edges on the longest path between two nodes, 0 for a null root.</returns>
    public static int Diameter<TNode, TTopology, TChildren, TOrder, TOrderedChildren>(TNode? root)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        => TreeFold.Fold<
            TNode, TTopology, TChildren, TOrder, TOrderedChildren,
            DiameterAlgebra<TNode>, HeightDiameterState>(root).Diameter;

    // In the topology's own child order.
    /// <summary>Measures a tree's diameter in edges, folding in the topology's own child order.</summary>
    /// <param name="root">The root of the tree, or null for an empty tree.</param>
    /// <returns>The number of edges on the longest path between two nodes, 0 for a null root.</returns>
    public static int Diameter<TNode, TTopology, TChildren>(TNode? root)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        => Diameter<TNode, TTopology, TChildren, NaturalChildOrder<TNode, TChildren>, TChildren>(root);

    // One traversal for both, via ZipFoldAlgebra, instead of calling Height and
    // Size separately.
    /// <summary>Finds a tree's height and size together, folding in <c>TOrder</c>'s child order.</summary>
    /// <param name="root">The root of the tree, or null for an empty tree.</param>
    /// <returns>The height in nodes and the number of nodes, both 0 for a null root.</returns>
    public static (int Height, int Size) HeightAndSize<TNode, TTopology, TChildren, TOrder, TOrderedChildren>(
        TNode? root)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        => TreeFold.Fold<
            TNode,
            TTopology,
            TChildren,
            TOrder,
            TOrderedChildren,
            ZipFoldAlgebra<TNode, int, int, HeightAlgebra<TNode>, SizeAlgebra<TNode>>,
            (int, int)>(root);

    // In the topology's own child order.
    /// <summary>Finds a tree's height and size together, folding in the topology's own child order.</summary>
    /// <param name="root">The root of the tree, or null for an empty tree.</param>
    /// <returns>The height in nodes and the number of nodes, both 0 for a null root.</returns>
    public static (int Height, int Size) HeightAndSize<TNode, TTopology, TChildren>(TNode? root)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        => HeightAndSize<TNode, TTopology, TChildren, NaturalChildOrder<TNode, TChildren>, TChildren>(root);

    // The value-vertex overloads: the topology arrives as a value over a notnull vertex.
    /// <summary>Counts a tree held as a topology value, folding in <c>TOrder</c>'s child order.</summary>
    /// <param name="successors">The tree's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The root vertex, which is always visited.</param>
    /// <returns>The number of vertices.</returns>
    public static int Size<TSuccessors, TVertex, TChildren, TOrder, TOrderedChildren>(
        TSuccessors successors, TVertex root)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        => TreeFold.Fold<TSuccessors, TVertex, TChildren, TOrder, TOrderedChildren, SizeAlgebra<TVertex>, int>(
            successors, root, default);

    // In the topology's own child order.
    /// <summary>Counts a tree held as a topology value, folding in the topology's own child order.</summary>
    /// <param name="successors">The tree's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The root vertex, which is always visited.</param>
    /// <returns>The number of vertices.</returns>
    public static int Size<TSuccessors, TVertex, TChildren>(TSuccessors successors, TVertex root)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        => Size<TSuccessors, TVertex, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren>(successors, root);

    /// <summary>Measures a tree held as a topology value's height in vertices, folding in <c>TOrder</c>'s child order.</summary>
    /// <param name="successors">The tree's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The root vertex, which is always visited.</param>
    /// <returns>The number of vertices on the longest path down from the root.</returns>
    public static int Height<TSuccessors, TVertex, TChildren, TOrder, TOrderedChildren>(
        TSuccessors successors, TVertex root)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        => TreeFold.Fold<TSuccessors, TVertex, TChildren, TOrder, TOrderedChildren, HeightAlgebra<TVertex>, int>(
            successors, root, default);

    // In the topology's own child order.
    /// <summary>Measures a tree held as a topology value's height in vertices, folding in the topology's own child order.</summary>
    /// <param name="successors">The tree's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The root vertex, which is always visited.</param>
    /// <returns>The number of vertices on the longest path down from the root.</returns>
    public static int Height<TSuccessors, TVertex, TChildren>(TSuccessors successors, TVertex root)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        => Height<TSuccessors, TVertex, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren>(successors, root);

    /// <summary>Measures a tree held as a topology value's diameter in edges, folding in <c>TOrder</c>'s child order.</summary>
    /// <param name="successors">The tree's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The root vertex, which is always visited.</param>
    /// <returns>The number of edges on the longest path between two vertices.</returns>
    public static int Diameter<TSuccessors, TVertex, TChildren, TOrder, TOrderedChildren>(
        TSuccessors successors, TVertex root)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        => TreeFold.Fold<
            TSuccessors, TVertex, TChildren, TOrder, TOrderedChildren,
            DiameterAlgebra<TVertex>, HeightDiameterState>(successors, root, default).Diameter;

    // In the topology's own child order.
    /// <summary>Measures a tree held as a topology value's diameter in edges, folding in the topology's own child order.</summary>
    /// <param name="successors">The tree's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The root vertex, which is always visited.</param>
    /// <returns>The number of edges on the longest path between two vertices.</returns>
    public static int Diameter<TSuccessors, TVertex, TChildren>(TSuccessors successors, TVertex root)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        => Diameter<TSuccessors, TVertex, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren>(successors, root);

    /// <summary>Finds a tree held as a topology value's height and size together, folding in <c>TOrder</c>'s child order.</summary>
    /// <param name="successors">The tree's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The root vertex, which is always visited.</param>
    /// <returns>The height in vertices and the number of vertices.</returns>
    public static (int Height, int Size) HeightAndSize<TSuccessors, TVertex, TChildren, TOrder, TOrderedChildren>(
        TSuccessors successors, TVertex root)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        => TreeFold.Fold<
            TSuccessors, TVertex, TChildren, TOrder, TOrderedChildren,
            ZipFoldAlgebra<TVertex, int, int, HeightAlgebra<TVertex>, SizeAlgebra<TVertex>>,
            (int, int)>(successors, root, default);

    // In the topology's own child order.
    /// <summary>Finds a tree held as a topology value's height and size together, folding in the topology's own child order.</summary>
    /// <param name="successors">The tree's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The root vertex, which is always visited.</param>
    /// <returns>The height in vertices and the number of vertices.</returns>
    public static (int Height, int Size) HeightAndSize<TSuccessors, TVertex, TChildren>(
        TSuccessors successors, TVertex root)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        => HeightAndSize<TSuccessors, TVertex, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren>(
            successors, root);
}
