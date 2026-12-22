using DSAExperimentation.Domain.Mathematics.Algebra.Notation;
using DSAExperimentation.Algorithms.Graphs.Traversal.DepthFirst;

namespace DSAExperimentation.LeetCode.Solutions.KthSmallestInLexicographicalOrder;

// LeetCode 440. K-th Smallest in Lexicographical Order: the lexicographical order of
// 1..upperBound is exactly the pre-order DFS of the implicit 10-ary "next digit" tree
// LexicographicalNumbersSolution (LC 386) already walks via this repo's own
// successor-function DepthFirstSearch.Traverse - the rank-th smallest is simply the
// (rank-1)-th element of that same order, one root-seeded Traverse call per digit 1-9
// since each root's subtree is a disjoint range.
[LeetCodeQuestion("k-th-smallest-in-lexicographical-order", LeetCodeAnswerOrder.AsWritten)]
internal static class KthSmallestInLexicographicalOrderSolution
{
    private const int MaxDigit = 9;

    // The textbook answer: generate every number 1..upperBound as a string and sort
    // ordinally - ordinal string comparison matches the same digit-by-digit order the
    // implicit 10-ary tree walks. Deliberately written without this repo's own
    // primitives - it is the arm the composed solution below has to justify itself
    // against.
    [LeetCodeReach(typeof(KthSmallestInLexicographicalOrderReach))]
    public static int FindKthNumberByGenerateAndSort(int upperBound, int rank)
    {
        var values = new string[upperBound];
        for (var i = 1; i <= upperBound; i++)
        {
            values[i - 1] = i.ToString();
        }

        Array.Sort(values, StringComparer.Ordinal);

        return int.Parse(values[rank - 1]);
    }

    // This repo's own DFS: DepthFirstSearch.Traverse walks the implicit 10-ary
    // "next digit" tree directly in lexicographical order, one root-seeded call per
    // digit 1-9 since each root's subtree is a disjoint range - no sort needed.
    [LeetCodeReach(typeof(KthSmallestInLexicographicalOrderReach))]
    public static int FindKthNumberByDepthFirstTraversal(int upperBound, int rank)
    {
        var order = new List<int>();
        for (var root = 1; root <= MaxDigit && root <= upperBound; root++)
        {
            var traversal = DepthFirstSearch.Traverse(root, current => Successors(current, upperBound));
            order.AddRange(traversal);
        }

        return order[rank - 1];
    }

    private static IEnumerable<int> Successors(int current, int upperBound)
    {
        for (var digit = 0; digit <= MaxDigit; digit++)
        {
            var next = (current * DecimalDigits.Size) + digit;
            if (next > upperBound)
            {
                yield break;
            }

            yield return next;
        }
    }
}
