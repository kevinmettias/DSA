using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for OrderedSetImplementationBenchmarks: on each order and size the AVL tree answers one spread per
// operation, none negative, and every other arm answers what the AVL tree does.
public sealed partial class OrderedSetImplementationBenchmarksTests
{
    public static TheoryData<InsertionOrder, int> Workloads { get; } = new()
    {
        { InsertionOrder.Random, 1_000 },
        { InsertionOrder.Random, 10_000 },
        { InsertionOrder.Ascending, 1_000 },
        { InsertionOrder.Ascending, 10_000 },
    };

    [Theory]
    [MemberData(nameof(Workloads))]
    public void AvlTree_EverySpread_IsNotNegative(InsertionOrder order, int operations) =>
        Assert.All(BuildHarness(order, operations).AvlTree(), spread => Assert.True(spread >= 0));

    [Theory]
    [MemberData(nameof(Workloads))]
    public void Setup_CalledAgain_RebuildsTheSameStream(InsertionOrder order, int operations)
    {
        var harness = BuildHarness(order, operations);
        var first = harness.AvlTree();
        harness.Setup();

        Assert.Equal(first, harness.AvlTree());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void AvlTreeStructComparer_AnswersTheAvlTree(InsertionOrder order, int operations)
    {
        var harness = BuildHarness(order, operations);

        Assert.Equal(harness.AvlTree(), harness.AvlTreeStructComparer());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void UnbalancedTree_AnswersTheAvlTree(InsertionOrder order, int operations)
    {
        var harness = BuildHarness(order, operations);

        Assert.Equal(harness.AvlTree(), harness.UnbalancedTree());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void Treap_AnswersTheAvlTree(InsertionOrder order, int operations)
    {
        var harness = BuildHarness(order, operations);

        Assert.Equal(harness.AvlTree(), harness.Treap());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void SkipList_AnswersTheAvlTree(InsertionOrder order, int operations)
    {
        var harness = BuildHarness(order, operations);

        Assert.Equal(harness.AvlTree(), harness.SkipList());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void SortedArray_AnswersTheAvlTree(InsertionOrder order, int operations)
    {
        var harness = BuildHarness(order, operations);

        Assert.Equal(harness.AvlTree(), harness.SortedArray());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void ComposedAvlTree_AnswersTheAvlTree(InsertionOrder order, int operations)
    {
        var harness = BuildHarness(order, operations);

        Assert.Equal(harness.AvlTree(), harness.ComposedAvlTree());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void ComposedUnbalancedTree_AnswersTheAvlTree(InsertionOrder order, int operations)
    {
        var harness = BuildHarness(order, operations);

        Assert.Equal(harness.AvlTree(), harness.ComposedUnbalancedTree());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void ComposedTreap_AnswersTheAvlTree(InsertionOrder order, int operations)
    {
        var harness = BuildHarness(order, operations);

        Assert.Equal(harness.AvlTree(), harness.ComposedTreap());
    }

    private static OrderedSetImplementationBenchmarks BuildHarness(InsertionOrder order, int operations)
    {
        var harness = new OrderedSetImplementationBenchmarks { Order = order, Operations = operations };
        harness.Setup();

        return harness;
    }
}
