using DSAExperimentation.DataStructures.FenwickTree;
using DSAExperimentation.DataStructures.Graph.Contracts.Ordering;

namespace DSAExperimentation.DataStructures.Graph.Dags.Trees.Arrays;

// The child relation of one of the two trees a Fenwick array holds implicitly, built once from the
// size: the positions whose parent step lands on a position in 1..n are that position's children in
// increasing order, and a position whose step lands outside is a forest root. Both witnesses share
// this scan; FenwickIndex names the two steps, so a witness passes one of them and nothing restates
// the arithmetic.
internal sealed class FenwickForestLayout
{
    private readonly int[] _childStarts;

    private readonly int[] _childCounts;

    public int[] Children { get; }

    public int[] Roots { get; }

    public FenwickForestLayout(int size, Func<int, int> parentOf)
    {
        _childStarts = new int[size + 1];
        _childCounts = new int[size + 1];
        Roots = CountChildren(size, parentOf);
        Children = new int[StartChildren(size)];
        FillChildren(size, parentOf);
    }

    public OffsetChildren Successors(int position) =>
        new(Children, _childStarts[position], _childCounts[position]);

    // The update tree climbs by adding the lowest set bit, so a position whose step passes the end is
    // a root; the query tree climbs by taking it away, so a position whose step lands at 0 is one.
    public static FenwickForestLayout UpdateTree(int size) =>
        new(size, FenwickIndex.UpdateTreeParent);

    public static FenwickForestLayout QueryTree(int size) =>
        new(size, FenwickIndex.QueryTreeParent);

    // One pass counts each position's children and collects the positions whose step leaves the
    // forest, in increasing position order.
    private int[] CountChildren(int size, Func<int, int> parentOf)
    {
        var roots = new List<int>();

        for (var position = 1; position <= size; position++)
        {
            var parent = parentOf(position);

            if (IsInside(parent, size))
            {
                _childCounts[parent]++;
            }
            else
            {
                roots.Add(position);
            }
        }

        return [.. roots];
    }

    // The second pass turns the counts into the first child's offset, and answers where the table ends.
    private int StartChildren(int size)
    {
        var total = 0;

        for (var position = 1; position <= size; position++)
        {
            _childStarts[position] = total;
            total += _childCounts[position];
        }

        return total;
    }

    private void FillChildren(int size, Func<int, int> parentOf)
    {
        var next = new int[size + 1];
        Array.Copy(_childStarts, next, _childStarts.Length);

        for (var position = 1; position <= size; position++)
        {
            var parent = parentOf(position);

            if (IsInside(parent, size))
            {
                Children[next[parent]++] = position;
            }
        }
    }

    private static bool IsInside(int position, int size) => position >= 1 && position <= size;
}
