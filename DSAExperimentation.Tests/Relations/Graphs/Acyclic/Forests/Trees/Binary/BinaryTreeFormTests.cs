using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Tests.Relations.Graphs.Fixtures;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// The neutral form's reads and its one-time validation: a well-formed tree is read back as given, and
// each way an array pair can break the tree promise is refused at construction.
public sealed partial class BinaryTreeFormTests
{
    private const int Absent = BinaryTreeForm<int>.Absent;

    // Each row breaks the promise one way: values, left slots, right slots, and the rule that refuses it.
    // Naming the rule matters: a second root is also unreachable from the first, so a test that only
    // expected some ArgumentException could not tell the root rule from the reachability rule.
    public static TheoryData<int[], int[], int[], string> MalformedForms => new()
    {
        // A second root: two nodes no slot names.
        { [1, 2], [Absent, Absent], [Absent, Absent], BinaryTreeForm<int>.RootCountMessage },

        // A node reached twice: node 1 is node 0's left child and node 2's left child.
        { [1, 2, 3], [1, Absent, 1], [2, Absent, Absent], BinaryTreeForm<int>.ReachedTwiceMessage },

        // A slot past the last node.
        { [1], [5], [Absent], BinaryTreeForm<int>.OutOfRangeMessage },

        // A slot pointing at its own node: node 1 is its own left child, so the root never reaches it.
        { [1, 2], [Absent, 1], [Absent, Absent], BinaryTreeForm<int>.UnreachableMessage },

        // A cycle beside the tree: nodes 2 and 3 name each other, so the root reaches neither.
        { [1, 2, 3, 4], [1, Absent, 3, 2], [Absent, Absent, Absent, Absent], BinaryTreeForm<int>.UnreachableMessage },

        // No root at all: two nodes that name each other.
        { [1, 2], [1, 0], [Absent, Absent], BinaryTreeForm<int>.RootCountMessage },

        // Arrays of different lengths.
        { [1, 2], [Absent], [Absent, Absent], BinaryTreeForm<int>.LengthMessage },
    };

    [Fact]
    public void Reads_ReturnTheValuesAndSlotsGiven()
    {
        var form = TestBinaryTreeForms.Sample();

        Assert.Equal(TestBinaryTreeForms.SampleCount, form.Count);
        Assert.Equal(0, form.Root);
        Assert.Equal([1, 2, 3, 4, 5, 6], Enumerable.Range(0, form.Count).Select(form.ValueAt));
        Assert.Equal([1, 3, Absent, Absent, Absent, Absent], Enumerable.Range(0, form.Count).Select(form.LeftSlotOf));
        Assert.Equal([2, 4, 5, Absent, Absent, Absent], Enumerable.Range(0, form.Count).Select(form.RightSlotOf));
    }

    [Fact]
    public void Root_IsTheNodeNoSlotNames_WhereverItSits() =>
        Assert.Equal(2, new BinaryTreeForm<int>([10, 20, 30], [Absent, Absent, 0], [Absent, Absent, 1]).Root);

    [Fact]
    public void Constructor_CopiesItsArrays_SoTheCallersArraysCannotChangeTheTree()
    {
        int[] left = [1, Absent];
        var form = new BinaryTreeForm<int>([1, 2], left, [Absent, Absent]);

        left[0] = Absent;

        Assert.Equal(1, form.LeftSlotOf(0));
    }

    [Theory]
    [MemberData(nameof(MalformedForms))]
    public void Constructor_MalformedTree_ThrowsByTheRuleItBreaks(int[] values, int[] left, int[] right, string rule) =>
        Assert.StartsWith(rule, Assert.Throws<ArgumentException>(() => new BinaryTreeForm<int>(values, left, right)).Message);

    [Fact]
    public void ToBinaryTreeNode_WiresEachNodesSlots()
    {
        var root = TestBinaryTreeForms.Sample().ToBinaryTreeNode();

        Assert.Equal(1, root.Value);
        Assert.Equal(2, root.Left?.Value);
        Assert.Equal(3, root.Right?.Value);
        Assert.Equal(4, root.Left?.Left?.Value);
        Assert.Equal(5, root.Left?.Right?.Value);
        Assert.Null(root.Right?.Left);
        Assert.Equal(6, root.Right?.Right?.Value);
    }
}
