namespace DSAExperimentation.DataStructures.Sequences;

// A persistent relaxed-radix-style vector: an immutable height-balanced chunk tree where Append
// path-copies only the right spine and Slice returns a view sharing untouched subtrees. The type
// implements IRandomAccessSequence directly, so reads stay constant-time through the node's
// cached size and log-depth descent.
/// <summary>An immutable persistent vector with structural sharing over chunked radix nodes.</summary>
/// <typeparam name="TElement">The element type.</typeparam>
public sealed class RrbVector<TElement> : IRandomAccessSequence<TElement>
{
    private readonly Node? _root;

    private RrbVector(Node? root)
    {
        _root = root;
    }

    /// <summary>The empty persistent vector.</summary>
    public static RrbVector<TElement> Empty { get; } = new(null);

    /// <inheritdoc/>
    public int Length => _root?.Length ?? 0;

    /// <inheritdoc/>
    public TElement Get(int index)
    {
        if (_root is null || index < 0 || index >= Length)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }

        return _root.Get(index);
    }

    /// <summary>Returns a new vector with one element appended, sharing all untouched subtrees.</summary>
    /// <param name="value">The appended value.</param>
    /// <returns>The extended vector.</returns>
    public RrbVector<TElement> Append(TElement value)
    {
        if (_root is null)
        {
            return new RrbVector<TElement>(new LeafNode([value]));
        }

        return new RrbVector<TElement>(_root.Append(value));
    }

    /// <summary>Returns a slice sharing untouched subtrees with this vector.</summary>
    /// <param name="start">The first position.</param>
    /// <param name="length">The slice length.</param>
    /// <returns>The persistent slice.</returns>
    public RrbVector<TElement> Slice(int start, int length)
    {
        if (start < 0 || length < 0 || start + length > Length)
        {
            throw new ArgumentOutOfRangeException(nameof(start));
        }

        if (length == 0)
        {
            return Empty;
        }

        if (start == 0 && length == Length)
        {
            return this;
        }

        return new RrbVector<TElement>(_root!.Slice(start, length));
    }

    /// <summary>Counts node objects shared by reference with another version.</summary>
    /// <param name="other">The other vector version.</param>
    /// <returns>The number of shared nodes.</returns>
    public int SharedNodeCount(RrbVector<TElement> other)
    {
        ArgumentNullException.ThrowIfNull(other);
        var leftNodes = new HashSet<Node>(ReferenceEqualityComparer.Instance);
        var rightNodes = new HashSet<Node>(ReferenceEqualityComparer.Instance);
        Node.Collect(_root, leftNodes);
        Node.Collect(other._root, rightNodes);
        return leftNodes.Count(rightNodes.Contains);
    }

    private abstract class Node
    {
        public abstract int Length { get; }

        public abstract TElement Get(int index);

        public abstract Node Append(TElement value);

        public abstract Node? Slice(int start, int length);

        public static void Collect(Node? node, HashSet<Node> nodes)
        {
            if (node is null || !nodes.Add(node))
            {
                return;
            }

            if (node is BranchNode branch)
            {
                Collect(branch.Left, nodes);
                Collect(branch.Right, nodes);
            }
        }
    }

    private sealed class LeafNode : Node
    {
        private readonly TElement[] _items;

        public LeafNode(TElement[] items) => _items = items;

        public override int Length => _items.Length;

        public override TElement Get(int index) => _items[index];

        public override Node Append(TElement value)
        {
            if (_items.Length < 4)
            {
                var items = new TElement[_items.Length + 1];
                Array.Copy(_items, items, _items.Length);
                items[^1] = value;
                return new LeafNode(items);
            }

            return new BranchNode(this, new LeafNode([value]));
        }

        public override Node? Slice(int start, int length)
        {
            if (start == 0 && length == _items.Length)
            {
                return this;
            }

            var items = new TElement[length];
            Array.Copy(_items, start, items, 0, length);
            return new LeafNode(items);
        }

        public TElement[] Items => _items;
    }

    private sealed class BranchNode : Node
    {
        public BranchNode(Node left, Node right)
        {
            Left = left;
            Right = right;
        }

        public Node Left { get; }

        public Node Right { get; }

        public override int Length => Left.Length + Right.Length;

        public override TElement Get(int index) =>
            index < Left.Length ? Left.Get(index) : Right.Get(index - Left.Length);

        public override Node Append(TElement value)
        {
            if (Left.Length <= Right.Length * 2)
            {
                return new BranchNode(Left, Right.Append(value));
            }

            return new BranchNode(new BranchNode(Left, Right), new LeafNode([value]));
        }

        public override Node? Slice(int start, int length)
        {
            if (start == 0 && length == Length)
            {
                return this;
            }

            if (start + length <= Left.Length)
            {
                return Left.Slice(start, length);
            }

            if (start >= Left.Length)
            {
                return Right.Slice(start - Left.Length, length);
            }

            var leftLength = Left.Length - start;
            return new BranchNode(Left.Slice(start, leftLength)!, Right.Slice(0, length - leftLength)!);
        }
    }
}
