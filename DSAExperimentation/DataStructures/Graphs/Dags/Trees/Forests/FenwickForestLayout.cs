using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;

// The child relation of one of the two trees a Fenwick array holds implicitly, built once from the
// size and the tree's parent step: the positions whose parent is a position are that position's
// children in increasing order, and a position with no parent is a forest root. Both successor
// witnesses share this scan, and it reads the same step the tree's own walks climb
// (FenwickUpdateTreeParent, FenwickQueryTreeParent), so the downward view is the upward one turned
// round rather than a second statement of the arithmetic.
internal sealed class FenwickForestLayout
{
    private readonly int[] _childStarts;

    private readonly int[] _childCounts;

    public int[] Children { get; private set; } = [];

    public int[] Roots { get; private set; } = [];

    private FenwickForestLayout(int size)
    {
        _childStarts = new int[size + 1];
        _childCounts = new int[size + 1];
    }

    public OffsetChildren Successors(int position) =>
        new(Children, _childStarts[position], _childCounts[position]);

    public static FenwickForestLayout UpdateTree(int size) =>
        From(size, new FenwickUpdateTreeParent(size));

    public static FenwickForestLayout QueryTree(int size) =>
        From(size, default(FenwickQueryTreeParent));

    private static FenwickForestLayout From<TStep>(int size, TStep step)
        where TStep : struct, IParentStep<int>
    {
        var layout = new FenwickForestLayout(size);
        layout.Roots = layout.CountChildren(size, step);
        layout.Children = new int[layout.StartChildren(size)];
        layout.FillChildren(size, step);

        return layout;
    }

    // One pass counts each position's children and collects the positions with no parent, in
    // increasing position order.
    private int[] CountChildren<TStep>(int size, TStep step)
        where TStep : struct, IParentStep<int>
    {
        var roots = new List<int>();

        for (var position = 1; position <= size; position++)
        {
            if (step.TryParent(position, out var parent))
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

    private void FillChildren<TStep>(int size, TStep step)
        where TStep : struct, IParentStep<int>
    {
        var next = new int[size + 1];
        Array.Copy(_childStarts, next, _childStarts.Length);

        for (var position = 1; position <= size; position++)
        {
            if (step.TryParent(position, out var parent))
            {
                Children[next[parent]++] = position;
            }
        }
    }
}
