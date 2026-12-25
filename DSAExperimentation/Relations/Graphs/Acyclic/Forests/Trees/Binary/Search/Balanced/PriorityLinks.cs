namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

// How a treap links its nodes, whatever else they carry. A node below one with a larger priority is rotated above it, and a
// removed node gives its place to its two subtrees merged by priority. Every node that a step moves is refreshed after its
// children were. Only the side that changed is looked at, so the other child is never read.
/// <summary>The insertions and removals of a treap.</summary>
/// <typeparam name="TNode">The node class.</typeparam>
/// <typeparam name="TValue">The value type.</typeparam>
/// <typeparam name="TKind">How a node is made and what it keeps about its subtree.</typeparam>
/// <param name="comparer">The order the tree keeps.</param>
/// <param name="random">The stream a new node's priority is drawn from.</param>
internal readonly struct PriorityLinks<TNode, TValue, TKind>(IComparer<TValue> comparer, Random random)
    where TNode : PriorityNode<TNode, TValue>
    where TKind : struct, ISearchNodeKind<TNode, TValue>
{
    public TNode Inserted(TNode? node, TValue value, out bool added)
    {
        added = node is null;

        if (node is null)
        {
            var leaf = TKind.Leaf(value);
            leaf.Priority = random.Next();
            return leaf;
        }

        var order = comparer.Compare(value, node.Value);

        if (order < 0)
        {
            node.Left = Inserted(node.Left, value, out added);
            return added ? AfterLeft(node) : node;
        }

        if (order > 0)
        {
            node.Right = Inserted(node.Right, value, out added);
            return added ? AfterRight(node) : node;
        }

        return node;
    }

    public TNode? Removed(TNode? node, TValue value, out bool removed)
    {
        removed = false;

        if (node is null)
        {
            return null;
        }

        var order = comparer.Compare(value, node.Value);

        if (order == 0)
        {
            removed = true;
            return Merged(node.Left, node.Right);
        }

        if (order < 0)
        {
            node.Left = Removed(node.Left, value, out removed);
        }
        else
        {
            node.Right = Removed(node.Right, value, out removed);
        }

        if (removed)
        {
            TKind.Refresh(node);
        }

        return node;
    }

    // The subtree's root after its left side took a node in.
    public static TNode AfterLeft(TNode node)
    {
        TKind.Refresh(node);
        return node.Left!.Priority < node.Priority ? Raised(BinaryTreeRotations.RotateRight(node), node) : node;
    }

    // The subtree's root after its right side took a node in.
    public static TNode AfterRight(TNode node)
    {
        TKind.Refresh(node);
        return node.Right!.Priority < node.Priority ? Raised(BinaryTreeRotations.RotateLeft(node), node) : node;
    }

    private static TNode Raised(TNode raised, TNode lowered)
    {
        TKind.Refresh(lowered);
        TKind.Refresh(raised);
        return raised;
    }

    // Joins two subtrees of which every left value precedes every right one: the root with the smaller priority stands above,
    // and the other subtree merges into the side it belongs on.
    private static TNode? Merged(TNode? left, TNode? right)
    {
        if (left is null || right is null)
        {
            return left ?? right;
        }

        if (left.Priority < right.Priority)
        {
            left.Right = Merged(left.Right, right);
            TKind.Refresh(left);
            return left;
        }

        right.Left = Merged(left, right.Left);
        TKind.Refresh(right);
        return right;
    }
}
