using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Solutions.KthSmallestElementInABST;

namespace DSAExperimentation.LeetCode.Solutions.Tests.KthSmallestElementInABST;

// The promise's catalog cases: LeetCodeCatalog.Cases is the examples, then the dataset. The rank past
// the tree's size is the one guarantee generated cases break.
public sealed partial class KthSmallestElementInABSTPromiseTests
{
    // A tree in LeetCode's level-order notation, the rank asked for, and whether the input is a
    // search tree with that rank inside it.
    public static TheoryData<int?[], int, bool> Inputs =>
        new()
        {
            { [3, 1, 4, null, 2], 1, true },
            { [5, 3, 6, 2, 4, null, null, 1], 3, true },
            { [3, 1, 4, null, 2], 5, false },
            { [3, 1, 4, null, 2], 0, false },
            { [2, 3, 1], 1, false },
        };

    [Theory]
    [MemberData(nameof(Inputs))]
    public void IsKeptBy_Input_HoldsForASearchTreeAndARankInsideIt(int?[] levelOrder, int rank, bool expected)
        => Assert.Equal(expected, KthSmallestElementInABSTPromise.IsKeptBy(LeetCodeWireFormat.ToBinaryTree(levelOrder), rank));

    [Fact]
    public void IsKeptBy_CatalogCases_DropsOnlyTheRanksPastTheTreesSize()
        => CatalogPromiseAssertions.KeepsExactlyTheCasesInsideTheStatedGuarantee(
            LeetCodeCatalog.Cases("kth-smallest-element-in-a-bst"),
            testCase => KthSmallestElementInABSTPromise.IsKeptBy(
                LeetCodeWireFormat.ToBinaryTree(testCase.Input<int?[]>(0)), testCase.Input<int>(1)),
            36,
            testCase => IsInsideStatedGuarantee(testCase.Input<int?[]>(0), testCase.Input<int>(1)));

    // The statement's "Given the root of a binary search tree" and "1 <= k <= n", read without the
    // promise: the tree walked in order is non-decreasing, and the rank is inside its node count.
    private static bool IsInsideStatedGuarantee(int?[] levelOrder, int rank)
    {
        var values = new List<int>();
        WalkInOrder(LeetCodeWireFormat.ToBinaryTree(levelOrder), values);

        return rank >= 1 && rank <= values.Count && !values.Zip(values.Skip(1)).Any(pair => pair.First > pair.Second);
    }

    private static void WalkInOrder(DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.BinaryTreeNode<int>? node, List<int> values)
    {
        if (node is null)
        {
            return;
        }

        WalkInOrder(node.Left, values);
        values.Add(node.Value);
        WalkInOrder(node.Right, values);
    }
}
