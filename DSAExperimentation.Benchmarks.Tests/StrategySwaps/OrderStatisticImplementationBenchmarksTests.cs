using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for OrderStatisticImplementationBenchmarks: the treap answers two queries per four values, and
// every other arm answers exactly what it does.
public sealed partial class OrderStatisticImplementationBenchmarksTests
{
    private const int QueriesPerFourValues = 2;

    [Theory]
    [InlineData(1_000)]
    [InlineData(20_000)]
    public void Treap_AnswersTwoQueriesPerFourValues(int count) =>
        Assert.Equal(count / 4 * QueriesPerFourValues, BuildHarness(count).Treap().Length);

    [Theory]
    [InlineData(1_000)]
    [InlineData(20_000)]
    public void SortedArray_AnswersTheTreap(int count)
    {
        var harness = BuildHarness(count);

        Assert.Equal(harness.Treap(), harness.SortedArray());
    }

    [Theory]
    [InlineData(1_000)]
    [InlineData(20_000)]
    public void FenwickCounts_AnswersTheTreap(int count)
    {
        var harness = BuildHarness(count);

        Assert.Equal(harness.Treap(), harness.FenwickCounts());
    }

    public static TheoryData<int> Counts { get; } = new() { 1_000, 20_000 };

    [Theory]
    [MemberData(nameof(Counts))]
    public void ComposedTreap_AnswersTheTreap(int count)
    {
        var harness = BuildHarness(count);

        Assert.Equal(harness.Treap(), harness.ComposedTreap());
    }

    [Theory]
    [MemberData(nameof(Counts))]
    public void ComposedAvl_AnswersTheTreap(int count)
    {
        var harness = BuildHarness(count);

        Assert.Equal(harness.Treap(), harness.ComposedAvl());
    }

    [Theory]
    [MemberData(nameof(Counts))]
    public void ComposedUnbalanced_AnswersTheTreap(int count)
    {
        var harness = BuildHarness(count);

        Assert.Equal(harness.Treap(), harness.ComposedUnbalanced());
    }

    [Theory]
    [MemberData(nameof(Counts))]
    public void LeftLeaningRedBlack_AnswersTheTreap(int count)
    {
        var harness = BuildHarness(count);

        Assert.Equal(harness.Treap(), harness.LeftLeaningRedBlack());
    }

    [Fact]
    public void Setup_CalledAgain_RebuildsTheSameValues()
    {
        var harness = BuildHarness(1_000);
        var first = harness.Treap();
        harness.Setup();

        Assert.Equal(first, harness.Treap());
    }

    private static OrderStatisticImplementationBenchmarks BuildHarness(int count)
    {
        var harness = new OrderStatisticImplementationBenchmarks { Count = count };
        harness.Setup();

        return harness;
    }
}
