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

    /// <summary>The bounding boxes of the leaf nodes in tree order.</summary>
    public IReadOnlyList<Aabb> LeafBounds
    {
        get
        {
            var bounds = new List<Aabb>();
            CollectLeafBounds(_root, bounds);
            return bounds;
        }
    }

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

            var (left, right) = SplitQuadratic(node.Items, entry => entry.Box);
            _leafCount++;
            return (new RTreeNode(left.Bounds, leaf: true) { Items = left.Entries },
                new RTreeNode(right.Bounds, leaf: true) { Items = right.Entries });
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

        var (leftChildren, rightChildren) = SplitQuadratic(node.Children, child => child.Bounds);
        return (new RTreeNode(leftChildren.Bounds, leaf: false) { Children = leftChildren.Entries },
            new RTreeNode(rightChildren.Bounds, leaf: false) { Children = rightChildren.Entries });
    }

    // Guttman's quadratic split. The two entries that would waste the most area together start the groups; then,
    // one at a time, the entry with the strongest preference joins the group it enlarges less. A group that needs
    // every remaining entry to reach the minimum takes them all.
    private (SplitGroup<TEntry> Left, SplitGroup<TEntry> Right) SplitQuadratic<TEntry>(
        List<TEntry> entries, Func<TEntry, Aabb> boxOf)
    {
        var (first, second) = PickSeeds(entries, boxOf);
        var left = new SplitGroup<TEntry>(entries[first], boxOf(entries[first]));
        var right = new SplitGroup<TEntry>(entries[second], boxOf(entries[second]));
        var rest = entries.Where((_, index) => index != first && index != second).ToList();

        while (rest.Count > 0)
        {
            var starved = left.Entries.Count + rest.Count == _minEntries ? left
                : right.Entries.Count + rest.Count == _minEntries ? right
                : null;
            var next = starved is null
                ? rest.MaxBy(entry => Math.Abs(left.Enlargement(boxOf(entry)) - right.Enlargement(boxOf(entry))))!
                : rest[0];
            var group = starved ?? PreferredGroup(left, right, boxOf(next));
            group.Add(next, boxOf(next));
            rest.Remove(next);
        }

        return (left, right);
    }

    private static (int First, int Second) PickSeeds<TEntry>(List<TEntry> entries, Func<TEntry, Aabb> boxOf)
    {
        var seeds = (First: 0, Second: 1);
        var worstWaste = double.NegativeInfinity;

        for (var first = 0; first < entries.Count; first++)
        {
            for (var second = first + 1; second < entries.Count; second++)
            {
                var (firstBox, secondBox) = (boxOf(entries[first]), boxOf(entries[second]));
                var waste = Area(firstBox.Union(secondBox)) - Area(firstBox) - Area(secondBox);
                if (waste > worstWaste)
                {
                    worstWaste = waste;
                    seeds = (first, second);
                }
            }
        }

        return seeds;
    }

    // The smaller enlargement wins, then the smaller area, then the fewer entries.
    private static SplitGroup<TEntry> PreferredGroup<TEntry>(
        SplitGroup<TEntry> left, SplitGroup<TEntry> right, Aabb box)
    {
        var leftCost = (left.Enlargement(box), Area(left.Bounds), left.Entries.Count);
        var rightCost = (right.Enlargement(box), Area(right.Bounds), right.Entries.Count);
        return leftCost.CompareTo(rightCost) <= 0 ? left : right;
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

    private static void CollectLeafBounds(RTreeNode? node, List<Aabb> bounds)
    {
        if (node is null)
        {
            return;
        }

        if (node.IsLeaf)
        {
            bounds.Add(node.Bounds);
            return;
        }

        foreach (var child in node.Children!)
        {
            CollectLeafBounds(child, bounds);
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

    private sealed class SplitGroup<TEntry>(TEntry seed, Aabb bounds)
    {
        public List<TEntry> Entries { get; } = [seed];

        public Aabb Bounds { get; private set; } = bounds;

        public double Enlargement(Aabb box) => Area(Bounds.Union(box)) - Area(Bounds);

        public void Add(TEntry entry, Aabb box)
        {
            Entries.Add(entry);
            Bounds = Bounds.Union(box);
        }
    }

    private sealed class RTreeNode(Aabb bounds, bool leaf)
    {
        public Aabb Bounds { get; set; } = bounds;

        public bool IsLeaf { get; } = leaf;

        public List<(Aabb Box, TItem Item)>? Items { get; init; } = leaf ? [] : null;

        public List<RTreeNode>? Children { get; init; } = leaf ? null : [];
    }
}
