namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

// How a left-leaning red-black tree links its nodes, whatever else they carry. A right red link is leaned to the left, two
// red links in a row are rotated apart, and a node with two red children is split by flipping colors; the leans come before
// the split. A removal goes down with a red link in hand, so that the node it takes away hangs from one, and repairs the
// way back with the same three steps. Every node that a step moves is refreshed after its children were.
/// <summary>The insertions and removals of a left-leaning red-black tree.</summary>
/// <typeparam name="TNode">The node class.</typeparam>
/// <typeparam name="TValue">The value type.</typeparam>
/// <typeparam name="TKind">How a node is made and what it keeps about its subtree.</typeparam>
/// <param name="comparer">The order the tree keeps.</param>
internal readonly struct LeftLeaningLinks<TNode, TValue, TKind>(IComparer<TValue> comparer)
    where TNode : ColoredNode<TNode, TValue>
    where TKind : struct, ISearchNodeKind<TNode, TValue>
{
    // The tree with the value in it; the same tree when it already held one.
    public TNode Inserted(TNode? root, TValue value, out bool added)
    {
        var changed = InsertedBelow(root, value, out added);
        changed.IsRed = false;
        return changed;
    }

    // The tree without the value, which it must hold.
    public TNode? Removed(TNode root, TValue value)
    {
        var changed = RemovedBelow(root, value);

        if (changed is not null)
        {
            changed.IsRed = false;
        }

        return changed;
    }

    private TNode InsertedBelow(TNode? node, TValue value, out bool added)
    {
        added = node is null;

        if (node is null)
        {
            return TKind.Leaf(value);
        }

        var order = comparer.Compare(value, node.Value);

        if (order < 0)
        {
            node.Left = InsertedBelow(node.Left, value, out added);
        }
        else if (order > 0)
        {
            node.Right = InsertedBelow(node.Right, value, out added);
        }

        return added ? Repaired(node) : node;
    }

    private TNode? RemovedBelow(TNode node, TValue value)
    {
        if (comparer.Compare(value, node.Value) < 0)
        {
            node = WithRedToTheLeft(node);
            node.Left = RemovedBelow(node.Left!, value);
            return Repaired(node);
        }

        if (IsRed(node.Left))
        {
            node = RotatedRight(node);
        }

        // Without a red link to the left, a node that has no right child has no left one either.
        if (node.Right is null)
        {
            return null;
        }

        node = WithRedToTheRight(node);

        if (comparer.Compare(value, node.Value) == 0)
        {
            node.Value = SearchTreeExtremes.Leftmost(node.Right!)!.Value;
            node.Right = WithoutLeast(node.Right!);
        }
        else
        {
            node.Right = RemovedBelow(node.Right!, value);
        }

        return Repaired(node);
    }

    private static TNode? WithoutLeast(TNode node)
    {
        if (node.Left is null)
        {
            return null;
        }

        node = WithRedToTheLeft(node);
        node.Left = WithoutLeast(node.Left!);
        return Repaired(node);
    }

    private static TNode Repaired(TNode node)
    {
        if (IsRed(node.Right) && !IsRed(node.Left))
        {
            node = RotatedLeft(node);
        }

        if (IsRed(node.Left) && IsRed(node.Left!.Left))
        {
            node = RotatedRight(node);
        }

        if (IsRed(node.Left) && IsRed(node.Right))
        {
            FlipColors(node);
        }

        TKind.Refresh(node);
        return node;
    }

    // Makes the left child or one of its children red, borrowing from the right child when that has one to give.
    private static TNode WithRedToTheLeft(TNode node)
    {
        if (IsRed(node.Left) || IsRed(node.Left!.Left))
        {
            return node;
        }

        FlipColors(node);

        if (IsRed(node.Right!.Left))
        {
            node.Right = RotatedRight(node.Right);
            node = RotatedLeft(node);
            FlipColors(node);
        }

        return node;
    }

    private static TNode WithRedToTheRight(TNode node)
    {
        if (IsRed(node.Right) || IsRed(node.Right!.Left))
        {
            return node;
        }

        FlipColors(node);

        if (IsRed(node.Left!.Left))
        {
            node = RotatedRight(node);
            FlipColors(node);
        }

        return node;
    }

    private static TNode RotatedLeft(TNode node) => Recolored(BinaryTreeRotations.RotateLeft(node), node);

    private static TNode RotatedRight(TNode node) => Recolored(BinaryTreeRotations.RotateRight(node), node);

    // The node that came up takes the color of the one that went down, which now hangs from a red link.
    private static TNode Recolored(TNode raised, TNode lowered)
    {
        raised.IsRed = lowered.IsRed;
        lowered.IsRed = true;
        TKind.Refresh(lowered);
        TKind.Refresh(raised);
        return raised;
    }

    private static void FlipColors(TNode node)
    {
        node.IsRed = !node.IsRed;
        node.Left!.IsRed = !node.Left.IsRed;
        node.Right!.IsRed = !node.Right.IsRed;
    }

    private static bool IsRed(TNode? node) => node is { IsRed: true };
}
