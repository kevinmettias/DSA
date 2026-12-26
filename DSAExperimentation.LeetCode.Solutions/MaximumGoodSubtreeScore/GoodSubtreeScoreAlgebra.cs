using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Folding;
using DSAExperimentation.Values.Numbers.Notation;

namespace DSAExperimentation.LeetCode.Solutions.MaximumGoodSubtreeScore;

// LC 3575's per-subtree knapsack: a subset of a subtree is "good" only if no decimal
// digit 0-9 is used by more than one of its chosen values, so entry [mask] is the best
// sum reachable using exactly `mask` as the union of chosen values' digits. Merging
// two subtrees' arrays is a disjoint-mask knapsack merge, one array per child plus
// one for this node's own value, exactly the way a 0/1 knapsack merges items - mask
// has only 2^10 = 1024 states because there are only 10 decimal digits.
//
// The problem asks for the best entry of every node's array, summed over the nodes. That sum
// is gathered beside the fold (BestScore), and the fold itself knows nothing of it.
//
// This algebra answers one LeetCode problem and nothing else, which is why it lives
// beside the solution rather than in Algorithms/ (ARCHITECTURE.md 17.3), the same shape
// CountWaysToBuildRoomsInAnAntColony's two shares already take.
internal readonly struct GoodSubtreeScoreAlgebra(int[] vals) : IFoldAlgebra<RootedTreeNode, long[]>
{
    private const int MaskCount = 1 << DecimalDigits.Size;
    private const long Unreachable = long.MinValue / 2;

    // The caller states every node's value up front as the algebra's own field, indexed
    // by RootedTreeNode.Id, so each fold reads only the values it was handed.
    public long[] Empty => EmptyDp();

    public long[] Combine(RootedTreeNode node, ReadOnlySpan<long[]> children)
    {
        var merged = EmptyDp();

        foreach (var child in children)
        {
            merged = MergeDisjoint(merged, child);
        }

        return MergeDisjoint(merged, OwnValueDp(node));
    }

    private static long[] MergeDisjoint(long[] left, long[] right)
    {
        var next = EmptyDp();

        for (var leftMask = 0; leftMask < MaskCount; leftMask++)
        {
            if (left[leftMask] == Unreachable)
            {
                continue;
            }

            MergeAcrossRightMasks(left, right, next, leftMask);
        }

        return next;
    }

    // Folds every right-hand mask disjoint from leftMask into next: the union's own
    // digits are free, so the two scores simply add and the better one wins.
    private static void MergeAcrossRightMasks(long[] left, long[] right, long[] next, int leftMask)
    {
        for (var rightMask = 0; rightMask < MaskCount; rightMask++)
        {
            if (right[rightMask] == Unreachable || (leftMask & rightMask) != 0)
            {
                continue;
            }

            var combinedMask = leftMask | rightMask;
            var combinedScore = left[leftMask] + right[rightMask];

            if (combinedScore > next[combinedMask])
            {
                next[combinedMask] = combinedScore;
            }
        }
    }

    // A one-item "child" that either contributes this node's own value or nothing -
    // merged through the same disjoint-mask knapsack as a real child, so a value
    // whose own digits repeat (its mask computation fails) simply leaves nothing
    // beyond the always-present empty choice.
    private long[] OwnValueDp(RootedTreeNode node)
    {
        var dp = EmptyDp();
        var value = vals[node.Id];

        if (TryDigitMask(value, out var mask))
        {
            dp[mask] = value;
        }

        return dp;
    }

    private static bool TryDigitMask(int value, out int mask)
    {
        mask = 0;

        while (value > 0)
        {
            var bit = 1 << (value % DecimalDigits.Size);

            if ((mask & bit) != 0)
            {
                mask = 0;
                return false;
            }

            mask |= bit;
            value /= DecimalDigits.Size;
        }

        return true;
    }
    private static long[] EmptyDp()
    {
        var dp = new long[MaskCount];
        Array.Fill(dp, Unreachable);
        dp[0] = 0;
        return dp;
    }

    /// <summary>The best score of a node's subtree, the empty choice included.</summary>
    internal readonly struct BestScore : IVertexShare<RootedTreeNode, long[], long>
    {
        public long Of(RootedTreeNode vertex, long[] help, ReadOnlySpan<long[]> childHelps)
        {
            var best = 0L;

            foreach (var score in help)
            {
                best = Math.Max(best, score);
            }

            return best;
        }
    }
}
