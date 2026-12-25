using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

// The size augmentation's laws (program S, R6): a monoid - an identity on both sides and associative combination,
// the property a rotation's regrouping relies on - in which every value counts one and the count reads back as is.
public sealed partial class SubtreeSizeTests
{
    public static TheoryData<int, int, int> Triples { get; } = new()
    {
        { 0, 0, 0 },
        { 1, 2, 3 },
        { 7, 0, 11 },
        { 1_000, 1, 999_999 },
    };

    public static TheoryData<int> Counts { get; } = new() { 0, 1, 7, 1_000_000 };

    [Theory]
    [MemberData(nameof(Counts))]
    public void Identity_LeavesEveryCountUnchanged(int count)
    {
        Assert.Equal(count, SubtreeSize<int>.Combine(SubtreeSize<int>.Identity, count));
        Assert.Equal(count, SubtreeSize<int>.Combine(count, SubtreeSize<int>.Identity));
    }

    [Theory]
    [MemberData(nameof(Triples))]
    public void Combine_IsAssociative(int first, int second, int third) =>
        Assert.Equal(
            SubtreeSize<int>.Combine(SubtreeSize<int>.Combine(first, second), third),
            SubtreeSize<int>.Combine(first, SubtreeSize<int>.Combine(second, third)));

    [Fact]
    public void Lift_CountsEveryValueOnce() =>
        Assert.All([int.MinValue, -1, 0, 42], value => Assert.Equal(1, SubtreeSize<int>.Lift(value)));

    [Fact]
    public void CountOf_ReadsTheSizeBack() => Assert.Equal(17, SubtreeSize<int>.CountOf(17));
}
