namespace DSAExperimentation.DataStructures.Associative.Spatial;

/// <summary>An axis-aligned bounding box.</summary>
/// <param name="MinX">The minimum x-coordinate.</param>
/// <param name="MinY">The minimum y-coordinate.</param>
/// <param name="MaxX">The maximum x-coordinate.</param>
/// <param name="MaxY">The maximum y-coordinate.</param>
public readonly record struct Aabb(double MinX, double MinY, double MaxX, double MaxY)
{
    /// <summary>Tests whether two boxes overlap (touching counts as overlap).</summary>
    /// <param name="other">The other box.</param>
    /// <returns>True when the boxes intersect.</returns>
    public bool Intersects(Aabb other) =>
        MinX <= other.MaxX && MaxX >= other.MinX && MinY <= other.MaxY && MaxY >= other.MinY;

    /// <summary>The union bounding box of two boxes.</summary>
    /// <param name="other">The other box.</param>
    /// <returns>The enclosing box.</returns>
    public Aabb Union(Aabb other) =>
        new(Math.Min(MinX, other.MinX), Math.Min(MinY, other.MinY), Math.Max(MaxX, other.MaxX), Math.Max(MaxY, other.MaxY));
}

/// <summary>A bounding-volume hierarchy over finite axis-aligned boxes.</summary>
/// <typeparam name="TItem">The payload type.</typeparam>
public sealed class BoundingVolumeHierarchy<TItem>
{
    private readonly Node? _root;

    /// <summary>Builds a BVH from boxed items by median center splits.</summary>
    /// <param name="items">The boxed payloads.</param>
    public BoundingVolumeHierarchy(IReadOnlyList<(Aabb Box, TItem Item)> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        _root = Build(items, 0);
    }

    /// <summary>Returns all items whose boxes intersect the query box.</summary>
    /// <param name="query">The query box.</param>
    /// <returns>The overlapping payloads.</returns>
    public IReadOnlyList<TItem> Query(Aabb query)
    {
        var result = new List<TItem>();
        Query(_root, query, result);
        return result;
    }

    private static Node? Build(IReadOnlyList<(Aabb Box, TItem Item)> items, int depth)
    {
        if (items.Count == 0)
        {
            return null;
        }

        var bounds = items[0].Box;

        foreach (var item in items.Skip(1))
        {
            bounds = bounds.Union(item.Box);
        }

        if (items.Count == 1)
        {
            return new Node(bounds, item: items[0]);
        }

        var axisX = (bounds.MaxX - bounds.MinX) >= (bounds.MaxY - bounds.MinY);
        var ordered = items
            .OrderBy(entry => axisX
                ? (entry.Box.MinX + entry.Box.MaxX) / 2.0
                : (entry.Box.MinY + entry.Box.MaxY) / 2.0)
            .ToArray();
        var middle = ordered.Length / 2;
        return new Node(
            bounds,
            left: Build(ordered[..middle], depth + 1),
            right: Build(ordered[middle..], depth + 1));
    }

    private static void Query(Node? node, Aabb query, List<TItem> result)
    {
        if (node is null || !node.Bounds.Intersects(query))
        {
            return;
        }

        if (node.Item is not null)
        {
            result.Add(node.Item.Value.Item);
            return;
        }

        Query(node.Left, query, result);
        Query(node.Right, query, result);
    }

    private sealed class Node
    {
        public Node(Aabb bounds, (Aabb Box, TItem Item)? item = null, Node? left = null, Node? right = null)
        {
            Bounds = bounds;
            Item = item;
            Left = left;
            Right = right;
        }

        public Aabb Bounds { get; }

        public (Aabb Box, TItem Item)? Item { get; }

        public Node? Left { get; }

        public Node? Right { get; }
    }
}

/// <summary>A dynamic R-tree box index with M/m fanout, least-enlargement insertion and quadratic splits.</summary>
/// <typeparam name="TItem">The payload type.</typeparam>
public sealed class RTree<TItem>
{
    private readonly int _maxEntries;
    private readonly int _minEntries;
    private RTreeNode? _root;
    private int _height;
    private int _leafCount;

    /// <summary>Builds an R-tree with maximum and minimum node occupancies.</summary>
    /// <param name="maxEntries">The maximum entries per node, at least 4.</param>
    /// <param name="minEntries">The minimum entries per non-root node, at least 2 and at most maxEntries/2.</param>
    public RTree(int maxEntries = 4, int minEntries = 2)
    {
        if (maxEntries < 4 || minEntries < 2 || maxEntries < minEntries * 2)
        {
            throw new ArgumentOutOfRangeException(nameof(maxEntries));
        }

        _maxEntries = maxEntries;
        _minEntries = minEntries;
    }

    /// <summary>The number of indexed entries.</summary>
    public int Count { get; private set; }

    /// <summary>The maximum fanout bound M.</summary>
    public int MaxEntries => _maxEntries;

    /// <summary>The minimum fanout bound m for non-root nodes.</summary>
    public int MinEntries => _minEntries;

    /// <summary>The current tree height in node levels, zero when empty.</summary>
    public int Height => _height;

    /// <summary>The number of leaf nodes.</summary>
    public int LeafCount => _leafCount;

    /// <summary>Inserts a boxed item using least-enlargement descent and node splitting.</summary>
    /// <param name="box">The item's bounding box.</param>
    /// <param name="item">The payload.</param>
    public void Insert(Aabb box, TItem item)
    {
        Count++;
        if (_root is null)
        {
            _root = new RTreeNode(bounds: box, leaf: true);
            _root.Items!.Add((box, item));
            _height = 1;
            _leafCount = 1;
            return;
        }

        var (updated, split) = InsertNode(_root, box, item);
        _root = updated;
        if (split is not null)
        {
            var newRoot = new RTreeNode(bounds: updated.Bounds.Union(split.Bounds), leaf: false);
            newRoot.Children!.Add(updated);
            newRoot.Children.Add(split);
            _root = newRoot;
            _height++;
        }
    }

    /// <summary>Queries overlapping entries.</summary>
    /// <param name="query">The query box.</param>
    /// <returns>Overlapping payloads.</returns>
    public IReadOnlyList<TItem> Query(Aabb query)
    {
        var result = new List<TItem>();
        QueryNode(_root, query, result);
        return result;
    }

    private (RTreeNode Node, RTreeNode? Split) InsertNode(RTreeNode node, Aabb box, TItem item)
    {
        if (node.IsLeaf)
        {
            node.Items!.Add((box, item));
            node.Bounds = ComputeLeafBounds(node.Items);
            if (node.Items.Count <= _maxEntries)
            {
                return (node, null);
            }

            var (left, right) = SplitLeaf(node.Items);
            _leafCount++;
            return (new RTreeNode(ComputeLeafBounds(left), leaf: true) { Items = left },
                new RTreeNode(ComputeLeafBounds(right), leaf: true) { Items = right });
        }

        RTreeNode bestChild = node.Children![0];
        var bestEnlargement = double.PositiveInfinity;
        var bestArea = double.PositiveInfinity;
        foreach (var child in node.Children)
        {
            var enlargement = Area(child.Bounds.Union(box)) - Area(child.Bounds);
            var area = Area(child.Bounds);
            if (enlargement < bestEnlargement - 1e-12
                || (Math.Abs(enlargement - bestEnlargement) <= 1e-12 && area < bestArea))
            {
                bestEnlargement = enlargement;
                bestArea = area;
                bestChild = child;
            }
        }

        var (updatedChild, split) = InsertNode(bestChild, box, item);
        var index = node.Children.IndexOf(bestChild);
        node.Children[index] = updatedChild;
        if (split is not null)
        {
            node.Children.Add(split);
        }

        node.Bounds = ComputeChildBounds(node.Children);
        if (node.Children.Count <= _maxEntries)
        {
            return (node, null);
        }

        var (leftChildren, rightChildren) = SplitInternal(node.Children);
        return (new RTreeNode(ComputeChildBounds(leftChildren), leaf: false) { Children = leftChildren },
            new RTreeNode(ComputeChildBounds(rightChildren), leaf: false) { Children = rightChildren });
    }

    private (List<(Aabb Box, TItem Item)> Left, List<(Aabb Box, TItem Item)> Right) SplitLeaf(
        List<(Aabb Box, TItem Item)> items)
    {
        var seedFirst = 0;
        var seedSecond = 1;
        var worstWaste = double.NegativeInfinity;
        for (var first = 0; first < items.Count; first++)
        {
            for (var second = first + 1; second < items.Count; second++)
            {
                var waste = Area(items[first].Box.Union(items[second].Box))
                    - Area(items[first].Box) - Area(items[second].Box);
                if (waste > worstWaste)
                {
                    worstWaste = waste;
                    seedFirst = first;
                    seedSecond = second;
                }
            }
        }

        var left = new List<(Aabb Box, TItem Item)> { items[seedFirst] };
        var right = new List<(Aabb Box, TItem Item)> { items[seedSecond] };
        var leftBounds = items[seedFirst].Box;
        var rightBounds = items[seedSecond].Box;
        for (var index = 0; index < items.Count; index++)
        {
            if (index == seedFirst || index == seedSecond)
            {
                continue;
            }

            var item = items[index];
            var remaining = items.Count - index;
            var leftEnlargement = Area(leftBounds.Union(item.Box)) - Area(leftBounds);
            var rightEnlargement = Area(rightBounds.Union(item.Box)) - Area(rightBounds);
            var chooseLeft = left.Count < _minEntries
                || (right.Count >= _minEntries && leftEnlargement < rightEnlargement - 1e-12)
                || (right.Count >= _minEntries && Math.Abs(leftEnlargement - rightEnlargement) <= 1e-12
                    && Area(leftBounds) < Area(rightBounds));
            if (chooseLeft && left.Count < _maxEntries)
            {
                left.Add(item);
                leftBounds = leftBounds.Union(item.Box);
            }
            else
            {
                right.Add(item);
                rightBounds = rightBounds.Union(item.Box);
            }

            _ = remaining;
        }

        return (left, right);
    }

    private (List<RTreeNode> Left, List<RTreeNode> Right) SplitInternal(List<RTreeNode> children)
    {
        var seedFirst = 0;
        var seedSecond = 1;
        var worstWaste = double.NegativeInfinity;
        for (var first = 0; first < children.Count; first++)
        {
            for (var second = first + 1; second < children.Count; second++)
            {
                var waste = Area(children[first].Bounds.Union(children[second].Bounds))
                    - Area(children[first].Bounds) - Area(children[second].Bounds);
                if (waste > worstWaste)
                {
                    worstWaste = waste;
                    seedFirst = first;
                    seedSecond = second;
                }
            }
        }

        var left = new List<RTreeNode> { children[seedFirst] };
        var right = new List<RTreeNode> { children[seedSecond] };
        var leftBounds = children[seedFirst].Bounds;
        var rightBounds = children[seedSecond].Bounds;
        for (var index = 0; index < children.Count; index++)
        {
            if (index == seedFirst || index == seedSecond)
            {
                continue;
            }

            var child = children[index];
            var leftEnlargement = Area(leftBounds.Union(child.Bounds)) - Area(leftBounds);
            var rightEnlargement = Area(rightBounds.Union(child.Bounds)) - Area(rightBounds);
            var chooseLeft = left.Count < _minEntries
                || (right.Count >= _minEntries && leftEnlargement < rightEnlargement - 1e-12)
                || (right.Count >= _minEntries && Math.Abs(leftEnlargement - rightEnlargement) <= 1e-12
                    && Area(leftBounds) < Area(rightBounds));
            if (chooseLeft && left.Count < _maxEntries)
            {
                left.Add(child);
                leftBounds = leftBounds.Union(child.Bounds);
            }
            else
            {
                right.Add(child);
                rightBounds = rightBounds.Union(child.Bounds);
            }
        }

        return (left, right);
    }

    private static void QueryNode(RTreeNode? node, Aabb query, List<TItem> result)
    {
        if (node is null || !node.Bounds.Intersects(query))
        {
            return;
        }

        if (node.IsLeaf)
        {
            foreach (var (box, item) in node.Items!)
            {
                if (box.Intersects(query))
                {
                    result.Add(item);
                }
            }

            return;
        }

        foreach (var child in node.Children!)
        {
            QueryNode(child, query, result);
        }
    }

    private static Aabb ComputeLeafBounds(List<(Aabb Box, TItem Item)> items)
    {
        var bounds = items[0].Box;
        for (var index = 1; index < items.Count; index++)
        {
            bounds = bounds.Union(items[index].Box);
        }

        return bounds;
    }

    private static Aabb ComputeChildBounds(List<RTreeNode> children)
    {
        var bounds = children[0].Bounds;
        for (var index = 1; index < children.Count; index++)
        {
            bounds = bounds.Union(children[index].Bounds);
        }

        return bounds;
    }

    private static double Area(Aabb box) =>
        Math.Max(0, box.MaxX - box.MinX) * Math.Max(0, box.MaxY - box.MinY);

    private sealed class RTreeNode(Aabb bounds, bool leaf)
    {
        public Aabb Bounds { get; set; } = bounds;

        public bool IsLeaf { get; } = leaf;

        public List<(Aabb Box, TItem Item)>? Items { get; init; } = leaf ? [] : null;

        public List<RTreeNode>? Children { get; init; } = leaf ? null : [];
    }
}
