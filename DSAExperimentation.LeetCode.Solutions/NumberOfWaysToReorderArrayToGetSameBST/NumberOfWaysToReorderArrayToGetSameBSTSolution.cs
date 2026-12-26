using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Recursion.Recurrences;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.LeetCode.Solutions.NumberOfWaysToReorderArrayToGetSameBST;

// LeetCode 1569. Number of Ways to Reorder Array to Get Same BST: how many other
// permutations of nums insert into the same binary search tree, modulo 1e9+7.
//
// The first two strategies count the same quantity the same way - a subtree whose children
// hold sizeL and sizeR values contributes C(sizeL + sizeR, sizeL) interleavings of
// its two children's already-counted insertion sequences, times each child's own
// count - and differ only in how the tree is obtained: re-filtering a fresh pair of
// lists at every recursive call, or building the tree once and folding it. Both
// take each binomial from the same memoized Pascal's triangle - the baseline through
// a hand-rolled Dictionary memo, since a baseline uses no library implementation
// (ARCHITECTURE 17.5), the composed arm through this repo's Memoizer - so the
// comparison isolates list-splitting-and-filtering against build-once-then-fold. The
// answer excludes the original array itself, hence the subtracted 1.
//
// The third says what is counted: a permutation builds this tree when every value comes after
// its parent, so these are the linear extensions of the tree. They are all n! orders divided
// by the size of every subtree, and no binomial is needed at all.
[LeetCodeQuestion("number-of-ways-to-reorder-array-to-get-same-bst", LeetCodeAnswerOrder.AsWritten, Promise = typeof(NumberOfWaysToReorderArrayToGetSameBSTPromise))]
internal static class NumberOfWaysToReorderArrayToGetSameBSTSolution
{
    // The textbook answer: at each call the first element is the root, the rest are
    // re-scanned into a fresh "less than root" / "greater than root" List<int>, and
    // the two halves recurse. Deliberately BCL-only - it is the arm the composed
    // solution below has to justify itself against.
    public static int CountWaysByListSplitting(int[] nums) => ExcludeOriginal(SplitWays(nums));

    // Build the actual BST via this repo's own BinarySearchTree<int>.Insert, then
    // fold it bottom-up with this repo's own TreeFold/IFoldAlgebra catamorphism -
    // the same machinery TreeMetrics closes over BinaryTreeNode<int> for - so every
    // node's (size, ways) is computed in one walk rather than by re-partitioning the
    // input at every level.
    public static int CountWaysByTreeFold(int[] nums)
    {
        var (_, ways) = AssistedFold.KeptAside<
            BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>,
            int, long, SizeAlgebra<BinaryTreeNode<int>>, Interleavings,
            MultiplicativeCommutativeMonoid<PrimeField<LeetCodeModulus>, long>>(Tree(nums), default, default);

        return ExcludeOriginal(ways);
    }

    public static int CountWaysBySubtreeSizes(int[] nums) =>
        ExcludeOriginal(LinearExtensions.CountModulo<
            BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>, LeetCodeModulus>(Tree(nums)));

    private static BinaryTreeNode<int>? Tree(int[] nums)
    {
        var tree = new BinarySearchTree<int>();

        foreach (var value in nums)
        {
            tree.Insert(value);
        }

        return tree.Root;
    }

    // Pascal's rule, named: a binomial coefficient is the sum of the two terms above
    // it in the triangle, and the edges of the triangle are 1.
    private sealed class PascalRow : IRecurrence<(int N, int K), long>
    {
        public long Replay((int N, int K) state, IRecurrence<(int N, int K), long> rest)
        {
            var (n, k) = state;

            if (k == 0 || k == n)
            {
                return 1;
            }

            var aboveLeft = rest.Replay((n - 1, k - 1), rest);
            var aboveRight = rest.Replay((n - 1, k), rest);

            return (aboveLeft + aboveRight) % LeetCodeModulus.Value;
        }
    }

    private static long SplitWays(int[] arr)
    {
        if (arr.Length <= 1)
        {
            return 1;
        }

        var root = arr[0];
        var left = new List<int>();
        var right = new List<int>();

        for (var i = 1; i < arr.Length; i++)
        {
            var belongsLeft = arr[i] < root;
            (belongsLeft ? left : right).Add(arr[i]);
        }

        return DictionaryChoose(left.Count + right.Count, left.Count) * SplitWays([.. left]) % LeetCodeModulus.Value
            * SplitWays([.. right]) % LeetCodeModulus.Value;
    }

    // The baseline's binomial: Pascal's rule over a fresh Dictionary memo per call - the
    // same triangle PascalRow states and the same per-call table Memoizer keeps, with
    // the lookup and store written out by hand.
    private static long DictionaryChoose(int itemCount, int pickCount)
    {
        var memo = new Dictionary<(int N, int K), long>();

        return DictionaryPascalEntry((itemCount, pickCount), memo);
    }

    private static long DictionaryPascalEntry((int N, int K) state, Dictionary<(int N, int K), long> memo)
    {
        if (memo.TryGetValue(state, out var cached))
        {
            return cached;
        }

        var result = DictionaryPascalStep(state, memo);
        memo[state] = result;
        return result;
    }

    // A binomial coefficient is the sum of the two terms above it in the triangle, and
    // the edges of the triangle are 1.
    private static long DictionaryPascalStep((int N, int K) state, Dictionary<(int N, int K), long> memo)
    {
        var (n, k) = state;

        if (k == 0 || k == n)
        {
            return 1;
        }

        var aboveLeft = DictionaryPascalEntry((n - 1, k - 1), memo);
        var aboveRight = DictionaryPascalEntry((n - 1, k), memo);

        return (aboveLeft + aboveRight) % LeetCodeModulus.Value;
    }

    // Every count above includes the original array's own insertion order, which LC
    // does not count as a reordering.
    private static int ExcludeOriginal(long ways) =>
        (int)((ways - 1 + LeetCodeModulus.Value) % LeetCodeModulus.Value);

    private static long Choose(int itemCount, int pickCount) =>
        Memoizer.Memoize<(int N, int K), long>((itemCount, pickCount), new PascalRow());

    // The ways to run the insertion sequences of a node's two subtrees side by side. Which of the
    // two is chosen first makes no difference, C(n, k) = C(n, n - k), and a lone child has one way.
    private readonly struct Interleavings : IVertexShare<BinaryTreeNode<int>, int, long>
    {
        public long Of(BinaryTreeNode<int> vertex, int help, ReadOnlySpan<int> childHelps) =>
            childHelps is [var left, var right] ? Choose(left + right, left) : 1;
    }
}
