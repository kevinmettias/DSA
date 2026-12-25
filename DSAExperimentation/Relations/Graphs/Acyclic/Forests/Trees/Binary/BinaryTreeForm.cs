namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// The neutral logical form of a binary tree (ARCHITECTURE §21.2, §21.9): each node a value and two
// slots, a slot either Absent or its child's node index, and nothing about how the tree will be
// represented. A case is read into one form once, and every representation the phase-3 experiments
// compare is built from it by an adapter outside the timed code, so the parser never chooses a
// representation. A node's identity is its index within its form, so no vertex type exists and two
// forms' indices are never compared.
//
// The constructor validates the tree promise once: every slot in range, no node reached twice,
// exactly one root and every node reached from it. Realization (ARCHITECTURE.md §21.7): validated,
// not construction-preserved and not trusted. The arrays are copied in and never written again, so
// the validation lasts for the form's lifetime, and a witness derived from the form that declares a
// tier carries that validated realization; it is not the arithmetic construction-preserved kind,
// where the representation cannot express the violation.
/// <summary>A binary tree as values and slot indices, validated once, from which every representation is built.</summary>
/// <typeparam name="TValue">The value each node holds.</typeparam>
public sealed class BinaryTreeForm<TValue>
{
    /// <summary>The slot value that marks an absent child.</summary>
    public const int Absent = -1;

    internal const string LengthMessage = "The values and the two slot arrays must hold one entry per node.";
    internal const string OutOfRangeMessage = "Every present slot must name a node, an index in [0, count).";
    internal const string ReachedTwiceMessage = "A node may be the child of one slot only; this one is reached twice.";
    internal const string RootCountMessage = "A tree needs exactly one node that no slot names, its root.";
    internal const string UnreachableMessage = "Every node must be reached from the root; a cycle never is.";

    private readonly TValue[] _values;

    private readonly int[] _left;

    private readonly int[] _right;

    /// <summary>The number of nodes.</summary>
    public int Count => _values.Length;

    /// <summary>The root's node index, the one node that no slot names.</summary>
    public int Root { get; }

    /// <summary>Validates and copies a binary tree given as parallel arrays indexed by node.</summary>
    /// <param name="values">Each node's value.</param>
    /// <param name="left">Each node's left slot: its left child's index, or <see cref="Absent"/>.</param>
    /// <param name="right">Each node's right slot: its right child's index, or <see cref="Absent"/>.</param>
    /// <exception cref="ArgumentException">
    /// The arrays differ in length, a slot names no node, a node is reached twice, there is no root or more
    /// than one, or a node is not reached from the root.
    /// </exception>
    public BinaryTreeForm(IReadOnlyList<TValue> values, IReadOnlyList<int> left, IReadOnlyList<int> right)
    {
        if (left.Count != values.Count || right.Count != values.Count)
        {
            throw new ArgumentException(LengthMessage, nameof(values));
        }

        _values = [.. values];
        _left = [.. left];
        _right = [.. right];
        Root = Validate(_left, _right);
    }

    /// <summary>Returns a node's value.</summary>
    /// <param name="node">The node's index.</param>
    /// <returns>The value the node holds.</returns>
    public TValue ValueAt(int node) => _values[node];

    /// <summary>Returns a node's left slot.</summary>
    /// <param name="node">The node's index.</param>
    /// <returns>The left child's index, or <see cref="Absent"/>.</returns>
    public int LeftSlotOf(int node) => _left[node];

    /// <summary>Returns a node's right slot.</summary>
    /// <param name="node">The node's index.</param>
    /// <returns>The right child's index, or <see cref="Absent"/>.</returns>
    public int RightSlotOf(int node) => _right[node];

    /// <summary>Builds the dedicated representation: one <see cref="BinaryTreeNode{TValue}"/> per node, wired by slot.</summary>
    /// <returns>The root of the built tree.</returns>
    public BinaryTreeNode<TValue> ToBinaryTreeNode()
    {
        var nodes = new BinaryTreeNode<TValue>[_values.Length];

        for (var node = 0; node < nodes.Length; node++)
        {
            nodes[node] = new BinaryTreeNode<TValue>(_values[node]);
        }

        for (var node = 0; node < nodes.Length; node++)
        {
            nodes[node].Left = NodeAt(nodes, _left[node]);
            nodes[node].Right = NodeAt(nodes, _right[node]);
        }

        return nodes[Root];
    }

    private static BinaryTreeNode<TValue>? NodeAt(BinaryTreeNode<TValue>[] nodes, int slot)
    {
        if (slot == Absent)
        {
            return null;
        }

        return nodes[slot];
    }

    // In-degree first, then the root, then reachability. With every node named by at most one slot
    // and exactly one root, the root's component holds no cycle, so the walk from it terminates and
    // counts each node it reaches once; a node it misses lies on a cycle or below one.
    private static int Validate(int[] left, int[] right)
    {
        var parents = new int[left.Length];

        CountParents(left, parents);
        CountParents(right, parents);

        var root = RootOf(parents);

        if (ReachedFrom(root, left, right) != left.Length)
        {
            throw new ArgumentException(UnreachableMessage, nameof(left));
        }

        return root;
    }

    private static void CountParents(int[] slots, int[] parents)
    {
        foreach (var slot in slots)
        {
            if (slot == Absent)
            {
                continue;
            }

            if (slot < 0 || slot >= parents.Length)
            {
                throw new ArgumentException(OutOfRangeMessage, nameof(slots));
            }

            parents[slot]++;

            if (parents[slot] > 1)
            {
                throw new ArgumentException(ReachedTwiceMessage, nameof(slots));
            }
        }
    }

    private static int RootOf(int[] parents)
    {
        var root = Absent;

        for (var node = 0; node < parents.Length; node++)
        {
            if (parents[node] != 0)
            {
                continue;
            }

            if (root != Absent)
            {
                throw new ArgumentException(RootCountMessage, nameof(parents));
            }

            root = node;
        }

        if (root == Absent)
        {
            throw new ArgumentException(RootCountMessage, nameof(parents));
        }

        return root;
    }

    // Each node has at most one parent, so each is pushed at most once and the stack never outgrows
    // the node count.
    private static int ReachedFrom(int root, int[] left, int[] right)
    {
        var pending = new int[left.Length];
        var top = 0;
        var reached = 0;
        pending[top++] = root;

        while (top > 0)
        {
            var node = pending[--top];
            reached++;

            if (left[node] != Absent)
            {
                pending[top++] = left[node];
            }

            if (right[node] != Absent)
            {
                pending[top++] = right[node];
            }
        }

        return reached;
    }
}
