using DSAExperimentation.DataStructures.Capabilities.Spatial;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Spatial;

// The k-d tree range counter (program S; the dedicated arm of IPointRectangleCounts): a binary tree whose levels
// split alternately by x and by y, each node keeping its subtree's size and bounding box - a rectangle's count adds a
// subtree it holds whole, skips one it misses, and descends only through the boxes it cuts. Nodes live in parallel
// arrays, linked by index, and the count walks an explicit stack, so an insertion order that leaves the tree deep
// costs time rather than the call stack. Unbalanced: points arrive one at a time and are never rebuilt, so the depth
// is the insertion order's to decide, O(log n) expected for random points.
/// <summary>Points in a two-dimensional tree whose subtrees know their size and bounding box.</summary>
public sealed class PointKdTree : IPointRectangleCounts
{
    private const int None = -1;

    private readonly List<(int X, int Y)> _points = [];
    private readonly List<(int Left, int Right)> _children = [];
    private readonly List<AxisBox> _boxes = [];
    private readonly List<int> _sizes = [];

    /// <inheritdoc/>
    public int Count => _points.Count;

    /// <inheritdoc/>
    public void Add(int x, int y)
    {
        var added = _points.Count;
        _points.Add((x, y));
        _children.Add((None, None));
        _boxes.Add(new(x, y, x, y));
        _sizes.Add(1);

        if (added > 0)
        {
            Descend(added, x, y);
        }
    }

    // From the root, every node on the way grows to hold the point, and the point hangs where the path runs out:
    // even depths compare x, odd depths y, ties going right.
    private void Descend(int added, int x, int y)
    {
        var (node, depth) = (0, 0);

        while (true)
        {
            _sizes[node]++;
            _boxes[node] = _boxes[node].Including(x, y);
            var goesRight = IsRightOf(node, depth, x, y);
            var (left, right) = _children[node];
            var next = goesRight ? right : left;

            if (next == None)
            {
                _children[node] = goesRight ? (left, added) : (added, right);

                return;
            }

            (node, depth) = (next, depth + 1);
        }
    }

    private bool IsRightOf(int node, int depth, int x, int y)
    {
        var (nodeX, nodeY) = _points[node];

        if (depth % 2 == 0)
        {
            return x >= nodeX;
        }

        return y >= nodeY;
    }

    /// <inheritdoc/>
    public int CountIn(int minX, int minY, int maxX, int maxY)
    {
        var query = new AxisBox(minX, minY, maxX, maxY);

        if (query.IsEmpty || _points.Count == 0)
        {
            return 0;
        }

        var (total, pending) = (0, new Stack<int>([0]));

        while (pending.TryPop(out var node))
        {
            total += CountAt(query, node, pending);
        }

        return total;
    }

    // A subtree held whole counts its size; one missed counts nothing; one cut counts its own point and queues its
    // children.
    private int CountAt(AxisBox query, int node, Stack<int> pending)
    {
        if (query.IsDisjointFrom(_boxes[node]))
        {
            return 0;
        }

        if (query.Contains(_boxes[node]))
        {
            return _sizes[node];
        }

        var (left, right) = _children[node];
        PushIfPresent(pending, left);
        PushIfPresent(pending, right);
        var (x, y) = _points[node];

        return query.Contains(x, y) ? 1 : 0;
    }

    private static void PushIfPresent(Stack<int> pending, int node)
    {
        if (node != None)
        {
            pending.Push(node);
        }
    }
}
