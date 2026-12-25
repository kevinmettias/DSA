namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;

// Materializes LeetCode's parent-array encoding of a rooted tree: parent[i] is the
// id of i's parent, with a negative entry marking the root.
/// <summary>Builds <see cref="RootedTreeNode"/> trees from LeetCode's parent-array encoding.</summary>
public static class ParentArrayTree
{
    // The root's entry in a parent array. Build accepts any negative entry; this is the one the
    // library's own writers of the encoding (EdgeListTree, PreOrderTour) put there.
    /// <summary>The entry a parent array holds for the root, which has no parent.</summary>
    public const int NoParent = -1;

    private const string NoRootMessage = "A parent array needs exactly one negative entry for the root.";

    private const string SecondRootMessage = "A parent array needs exactly one negative entry for the root, and this one has a second.";

    private const string OutOfRangeParentMessage = "Every non-negative parent id must be an entry of the array.";

    private const string CyclicParentMessage = "A parent array's parent links must reach the root; this one closes a cycle.";

    /// <summary>Creates one node per entry of a parent array and links each node under its parent.</summary>
    /// <param name="parent">Each node's parent id, indexed by node id, with a negative entry for the root.</param>
    /// <returns>Every node, indexed by id, with each node's children listed in increasing id order.</returns>
    /// <exception cref="ArgumentException">
    /// The array has no root or more than one, a parent id is outside it, or a node's parent links close a cycle.
    /// </exception>
    public static RootedTreeNode[] Build(int[] parent)
    {
        ArgumentNullException.ThrowIfNull(parent);

        var (fault, root) = ParentArrayValidation.Check(parent);

        if (fault != ParentArrayFault.None)
        {
            throw new ArgumentException(MessageFor(fault), nameof(parent));
        }

        var nodes = new RootedTreeNode[parent.Length];

        for (var i = 0; i < parent.Length; i++)
        {
            nodes[i] = new RootedTreeNode(i);
        }

        for (var i = 0; i < parent.Length; i++)
        {
            if (parent[i] >= 0)
            {
                nodes[parent[i]].Children.Add(nodes[i]);
            }
        }

        return nodes;
    }

    // The array is a rooted tree exactly when it has one root, every parent id is in range, and
    // every node's parent links reach that root; ParentArrayValidation states and checks the rule
    // once for this builder and the tree-tier successor witness.
    private static string MessageFor(ParentArrayFault fault) => fault switch
    {
        ParentArrayFault.NoRoot => NoRootMessage,
        ParentArrayFault.SecondRoot => SecondRootMessage,
        ParentArrayFault.OutOfRange => OutOfRangeParentMessage,
        ParentArrayFault.Unreachable => CyclicParentMessage,
        _ => throw new ArgumentOutOfRangeException(nameof(fault), fault, "No parent-array fault to report."),
    };

    // A straight chain - node i's parent is i - 1 - the deepest tree a given node
    // count admits, and the input shape that makes any per-node cost proportional
    // to subtree size show up as genuine O(n^2) work.
    /// <summary>Builds a chain where node i's parent is node i - 1, the deepest tree of that size.</summary>
    /// <param name="nodeCount">How many nodes the chain holds, at least 1.</param>
    /// <returns>The chain's root, node 0.</returns>
    public static RootedTreeNode Chain(int nodeCount)
    {
        var nodes = Build(ChainParents(nodeCount));

        return nodes[0];
    }

    private static int[] ChainParents(int nodeCount)
    {
        var parent = new int[nodeCount];
        parent[0] = NoParent;

        for (var i = 1; i < nodeCount; i++)
        {
            parent[i] = i - 1;
        }

        return parent;
    }
}
