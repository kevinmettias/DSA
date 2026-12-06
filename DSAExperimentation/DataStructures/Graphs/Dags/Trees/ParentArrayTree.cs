namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees;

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

    private const byte Unvisited = 0;

    private const byte OnPath = 1;

    private const byte ReachesRoot = 2;

    /// <summary>Creates one node per entry of a parent array and links each node under its parent.</summary>
    /// <param name="parent">Each node's parent id, indexed by node id, with a negative entry for the root.</param>
    /// <returns>Every node, indexed by id, with each node's children listed in increasing id order.</returns>
    /// <exception cref="ArgumentException">
    /// The array has no root or more than one, a parent id is outside it, or a node's parent links close a cycle.
    /// </exception>
    public static RootedTreeNode[] Build(int[] parent)
    {
        var root = Validate(parent);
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
    // every node's parent links reach that root. The reachability pass is linear: each node is
    // walked once and then remembered as reaching the root, and a node met again while still on
    // the current walk closes a cycle.
    private static int Validate(int[] parent)
    {
        var root = -1;

        for (var i = 0; i < parent.Length; i++)
        {
            if (parent[i] < 0)
            {
                if (root >= 0)
                {
                    throw new ArgumentException(SecondRootMessage, nameof(parent));
                }

                root = i;
            }
            else if (parent[i] >= parent.Length)
            {
                throw new ArgumentException(OutOfRangeParentMessage, nameof(parent));
            }
        }

        if (root < 0)
        {
            throw new ArgumentException(NoRootMessage, nameof(parent));
        }

        var state = new byte[parent.Length];

        for (var i = 0; i < parent.Length; i++)
        {
            if (state[i] == ReachesRoot)
            {
                continue;
            }

            var path = new List<int>();
            var current = i;

            while (state[current] == Unvisited)
            {
                state[current] = OnPath;
                path.Add(current);

                if (current == root)
                {
                    break;
                }

                current = parent[current];
            }

            if (current != root && state[current] == OnPath)
            {
                throw new ArgumentException(CyclicParentMessage, nameof(parent));
            }

            foreach (var node in path)
            {
                state[node] = ReachesRoot;
            }
        }

        return root;
    }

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
