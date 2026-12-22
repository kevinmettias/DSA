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

/// <summary>A small R-tree-style box index backed by a bounding-volume hierarchy rebuild on insert.</summary>
/// <typeparam name="TItem">The payload type.</typeparam>
public sealed class RTree<TItem>
{
    private readonly List<(Aabb Box, TItem Item)> _entries = [];
    private BoundingVolumeHierarchy<TItem>? _index;

    /// <summary>The number of indexed entries.</summary>
    public int Count => _entries.Count;

    /// <summary>Inserts a boxed item.</summary>
    /// <param name="box">The item's bounding box.</param>
    /// <param name="item">The payload.</param>
    public void Insert(Aabb box, TItem item)
    {
        _entries.Add((box, item));
        _index = null;
    }

    /// <summary>Queries overlapping entries.</summary>
    /// <param name="query">The query box.</param>
    /// <returns>Overlapping payloads.</returns>
    public IReadOnlyList<TItem> Query(Aabb query)
    {
        _index ??= new BoundingVolumeHierarchy<TItem>(_entries);
        return _index.Query(query);
    }
}
