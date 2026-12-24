namespace DSAExperimentation.DataStructures.Sequences;

// A persistent relaxed-radix-balanced vector after Bagwell and Rompf's RRB-Trees: every leaf is equally deep,
// a node has at most Width slots, and each branch stores the running lengths of its children. Appending fills
// nodes completely, which gives the plain radix tree. Concatenation leaves nodes with fewer slots, so a lookup
// starts at the slot the radix names, never too far right, and steps to the one the running lengths name.
//
// Every node off the right edge has at least two slots, so a vector of n > 1 elements is at most
// 1 + log2(n - 1) levels deep however it was built. An append adds a one-slot node to the right edge only once
// the edge below it is full; a concatenation repacks the nodes along the seam; and a slice is the
// concatenation of its parts.
/// <summary>An immutable persistent vector with structural sharing over chunked radix nodes.</summary>
/// <typeparam name="TElement">The element type.</typeparam>
public sealed class RrbVector<TElement> : IRandomAccessSequence<TElement>
{
    private const int WidthBits = 2;
    private const int Width = 1 << WidthBits;

    private readonly Node? _root;

    private RrbVector(Node? root)
    {
        _root = root;
    }

    /// <summary>The empty persistent vector.</summary>
    public static RrbVector<TElement> Empty { get; } = new(null);

    /// <inheritdoc/>
    public int Length => _root?.Length ?? 0;

    /// <summary>The number of node levels from the root to the leaf chunks, zero when empty.</summary>
    public int Depth => _root is null ? 0 : _root.Height + 1;

    /// <summary>The leaf chunk lengths of the relaxed tree in left-to-right order.</summary>
    public IReadOnlyList<int> RelaxedChunkSizes =>
        [.. Nodes().OfType<LeafNode>().Select(leaf => leaf.Length)];

    /// <inheritdoc/>
    public TElement Get(int index)
    {
        if (_root is null || index < 0 || index >= Length)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }

        return _root.Get(index);
    }

    /// <summary>Returns a new vector with one element appended, copying only the right edge.</summary>
    /// <param name="value">The appended value.</param>
    /// <returns>The extended vector.</returns>
    public RrbVector<TElement> Append(TElement value)
    {
        if (_root is null)
        {
            return new RrbVector<TElement>(new LeafNode([value]));
        }

        return new RrbVector<TElement>(
            _root.TryAppend(value) ?? new BranchNode([_root, SingleElementNode(_root.Height, value)]));
    }

    /// <summary>Returns a new vector with one element prepended, sharing untouched subtrees.</summary>
    /// <param name="value">The prepended value.</param>
    /// <returns>The extended vector.</returns>
    public RrbVector<TElement> Prepend(TElement value) =>
        new RrbVector<TElement>(new LeafNode([value])).Concat(this);

    /// <summary>Concatenates two vectors, rebuilding only the nodes along the seam between them.</summary>
    /// <param name="other">The vector to concatenate after this one.</param>
    /// <returns>The concatenated persistent vector.</returns>
    public RrbVector<TElement> Concat(RrbVector<TElement> other)
    {
        ArgumentNullException.ThrowIfNull(other);
        if (_root is null)
        {
            return other;
        }

        return other._root is null ? this : new RrbVector<TElement>(Join(_root, other._root));
    }

    /// <summary>Returns a slice sharing untouched subtrees with this vector.</summary>
    /// <param name="start">The first position.</param>
    /// <param name="length">The slice length.</param>
    /// <returns>The persistent slice.</returns>
    public RrbVector<TElement> Slice(int start, int length)
    {
        if (start < 0 || length < 0 || start > Length - length)
        {
            throw new ArgumentOutOfRangeException(nameof(start));
        }

        if (length == 0)
        {
            return Empty;
        }

        return length == Length ? this : new RrbVector<TElement>(_root!.Slice(start, length));
    }

    /// <summary>Counts node objects shared by reference with another version.</summary>
    /// <param name="other">The other vector version.</param>
    /// <returns>The number of shared nodes.</returns>
    public int SharedNodeCount(RrbVector<TElement> other)
    {
        ArgumentNullException.ThrowIfNull(other);
        var nodes = new HashSet<Node>(Nodes(), ReferenceEqualityComparer.Instance);
        nodes.IntersectWith(other.Nodes());
        return nodes.Count;
    }

    private IEnumerable<Node> Nodes()
    {
        var pending = new Stack<Node>();
        if (_root is not null)
        {
            pending.Push(_root);
        }

        while (pending.TryPop(out var node))
        {
            yield return node;
            if (node is BranchNode branch)
            {
                foreach (var child in branch.Children.Reverse())
                {
                    pending.Push(child);
                }
            }
        }
    }

    private static Node SingleElementNode(int height, TElement value)
    {
        Node node = new LeafNode([value]);
        while (node.Height < height)
        {
            node = new BranchNode([node]);
        }

        return node;
    }

    private static Node Join(Node left, Node right) => Root(Repack(Merge(left, right)));

    // A root with one child adds a level and no choice, so the child takes its place.
    private static Node Root(Node[] nodes)
    {
        var root = nodes.Length == 1 ? nodes[0] : new BranchNode(nodes);
        while (root is BranchNode { Children: [var only] })
        {
            root = only;
        }

        return root;
    }

    // The one or two nodes, as tall as the taller argument, that hold both arguments in order. Only the last
    // child of the left tree and the first child of the right one change, so the recursion follows the seam.
    private static Node[] Merge(Node left, Node right)
    {
        var height = Math.Max(left.Height, right.Height);
        if (height == 0)
        {
            return [left, right];
        }

        Node[] before = [];
        Node[] after = [];
        if (left.Height == height)
        {
            var children = ((BranchNode)left).Children;
            (before, left) = (children[..^1], children[^1]);
        }

        if (right.Height == height)
        {
            var children = ((BranchNode)right).Children;
            (right, after) = (children[0], children[1..]);
        }

        var merged = Repack([.. before, .. Merge(left, right), .. after]);
        if (merged.Length <= Width)
        {
            return [new BranchNode(merged)];
        }

        var half = (merged.Length + 1) / 2;
        return [new BranchNode(merged[..half]), new BranchNode(merged[half..])];
    }

    // Moves slots between neighbouring nodes of one level until there are as few nodes as the slots need and
    // each has at least two. Nodes before the first short one and after the last are kept as they are.
    private static Node[] Repack(Node[] nodes)
    {
        var needed = (nodes.Sum(node => node.SlotCount) + Width - 1) / Width;
        if (nodes.Length == 1 || (nodes.Length == needed && nodes.All(node => node.SlotCount > 1)))
        {
            return nodes;
        }

        var first = Array.FindIndex(nodes, node => node.SlotCount < Width);
        var last = Array.FindLastIndex(nodes, node => node.SlotCount < Width);
        if (first == last)
        {
            // One node with a single slot among full ones takes slots from a neighbour.
            (first, last) = first > 0 ? (first - 1, last) : (first, last + 1);
        }

        var uneven = nodes[first..(last + 1)];
        return [.. nodes[..first], .. uneven[0].Regroup(uneven), .. nodes[(last + 1)..]];
    }

    // Full groups in order, except that the last two share when the last would get a single slot.
    private static IEnumerable<TSlot[]> Groups<TSlot>(TSlot[] slots)
    {
        var start = 0;
        while (start < slots.Length)
        {
            var remaining = slots.Length - start;
            var size = remaining == Width + 1 ? Width - 1 : Math.Min(Width, remaining);
            yield return slots[start..(start + size)];
            start += size;
        }
    }

    private abstract class Node
    {
        public abstract int Height { get; }

        public abstract int Length { get; }

        public abstract int SlotCount { get; }

        public abstract TElement Get(int index);

        // Null when the right edge below this node is full.
        public abstract Node? TryAppend(TElement value);

        public abstract Node Slice(int start, int length);

        // Redistributes the slots of nodes of this node's kind.
        public abstract IEnumerable<Node> Regroup(Node[] nodes);
    }

    private sealed class LeafNode(TElement[] items) : Node
    {
        public override int Height => 0;

        public override int Length => items.Length;

        public override int SlotCount => items.Length;

        public override TElement Get(int index) => items[index];

        public override Node? TryAppend(TElement value) =>
            items.Length < Width ? new LeafNode([.. items, value]) : null;

        public override Node Slice(int start, int length) =>
            length == items.Length ? this : new LeafNode(items[start..(start + length)]);

        public override IEnumerable<Node> Regroup(Node[] nodes) =>
            Groups(nodes.SelectMany(node => ((LeafNode)node).Items).ToArray()).Select(group => new LeafNode(group));

        private TElement[] Items => items;
    }

    private sealed class BranchNode : Node
    {
        private readonly int[] _ends;

        public BranchNode(Node[] children)
        {
            Children = children;
            Height = children[0].Height + 1;
            _ends = new int[children.Length];
            var end = 0;
            for (var slot = 0; slot < children.Length; slot++)
            {
                end = checked(end + children[slot].Length);
                _ends[slot] = end;
            }
        }

        public Node[] Children { get; }

        public override int Height { get; }

        public override int Length => _ends[^1];

        public override int SlotCount => Children.Length;

        public override TElement Get(int index)
        {
            var slot = SlotOf(index);
            return Children[slot].Get(index - StartOf(slot));
        }

        public override Node? TryAppend(TElement value)
        {
            if (Children[^1].TryAppend(value) is { } last)
            {
                return new BranchNode([.. Children[..^1], last]);
            }

            return Children.Length < Width
                ? new BranchNode([.. Children, SingleElementNode(Height - 1, value)])
                : null;
        }

        public override Node Slice(int start, int length)
        {
            if (length == Length)
            {
                return Root([this]);
            }

            var end = start + length;
            var first = SlotOf(start);
            var last = SlotOf(end - 1);
            if (first == last)
            {
                return Children[first].Slice(start - StartOf(first), length);
            }

            var head = Children[first].Slice(start - StartOf(first), _ends[first] - start);
            var tail = Children[last].Slice(0, end - StartOf(last));
            return last - first == 1
                ? Join(head, tail)
                : Join(Join(head, Root(Children[(first + 1)..last])), tail);
        }

        public override IEnumerable<Node> Regroup(Node[] nodes) =>
            Groups(nodes.SelectMany(node => ((BranchNode)node).Children).ToArray())
                .Select(group => new BranchNode(group));

        private int StartOf(int slot) => slot == 0 ? 0 : _ends[slot - 1];

        // A child holds at most Width^Height elements, so the radix digit is never past the right slot.
        private int SlotOf(int index)
        {
            var slot = (int)((long)index >> (WidthBits * Height));
            while (_ends[slot] <= index)
            {
                slot++;
            }

            return slot;
        }
    }
}
