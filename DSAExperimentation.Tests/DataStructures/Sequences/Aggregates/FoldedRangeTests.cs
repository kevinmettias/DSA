using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Aggregates;

// The folded range keeps nothing, so there is nothing for its query to disagree with: every case here is the
// range read straight off the values. The string cases are the point of the type - a monoid that neither
// commutes nor inverts nor repeats, which no other version of the family accepts.
public sealed class FoldedRangeTests
{
    private static readonly long[] Values = [3, 1, 4, 1, 5];
    private static readonly string[] Letters = ["a", "b", "c", "d"];

    public static TheoryData<int, int, long> RangesToSums =>
        new() { { 0, 0, 3L }, { 1, 3, 6L }, { 0, 4, 14L }, { 4, 4, 5L } };

    public static TheoryData<int, int> RangesOutOfBoundsOrReversed =>
        new() { { -1, 2 }, { 2, 5 }, { 3, 2 } };

    [Fact]
    public void Count_IsTheNumberOfValues() =>
        Assert.Equal(5, new FoldedRange<long, Addition<long>>(Values).Count);

    [Theory]
    [MemberData(nameof(RangesToSums))]
    public void ARange_IsItsValuesCombined(int left, int right, long expected) =>
        Assert.Equal(expected, new FoldedRange<long, Addition<long>>(Values).Query(left, right));

    [Theory]
    [MemberData(nameof(RangesOutOfBoundsOrReversed))]
    public void ARangeOutsideTheSequenceOrReversed_IsRefused(int left, int right) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new FoldedRange<long, Addition<long>>(Values).Query(left, right));

    [Fact]
    public void APositionOutsideTheSequence_IsRefusedOnUpdate() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new FoldedRange<long, Addition<long>>(Values).Update(5, 0L));

    [Fact]
    public void NoValues_IsRefused() =>
        Assert.Throws<ArgumentNullException>(() => new FoldedRange<long, Addition<long>>(null!));

    [Fact]
    public void AnUpdatedPosition_IsReadByEveryRangeThatCoversIt()
    {
        var folded = new FoldedRange<long, Addition<long>>(Values);

        folded.Update(2, 10L);

        Assert.Equal(20L, folded.Query(0, 4));
        Assert.Equal(10L, folded.Query(2, 2));
        Assert.Equal(4L, folded.Query(0, 1));
    }

    // Joining is not commutative, so a range read in index order is the only reading that can be right: a
    // structure that combined the same values in another order would give "cb" here, or "dcba".
    [Fact]
    public void JoiningStrings_ReadsTheRangeInIndexOrder()
    {
        var folded = new FoldedRange<string, Concatenation>(Letters);

        Assert.Equal("abcd", folded.Query(0, 3));
        Assert.Equal("bc", folded.Query(1, 2));
        Assert.Equal("d", folded.Query(3, 3));
    }

    // The identity makes the fold total without a first value to begin at, and the empty string is what the
    // identity law demands of joining.
    [Fact]
    public void TheEmptyString_LeavesEitherSideUnchanged()
    {
        Assert.Equal(string.Empty, Concatenation.Identity);
        Assert.Equal("a", Concatenation.Combine(Concatenation.Identity, "a"));
        Assert.Equal("a", Concatenation.Combine("a", Concatenation.Identity));
        Assert.Equal("abc", Concatenation.Combine(Concatenation.Combine("a", "b"), "c"));
        Assert.Equal("abc", Concatenation.Combine("a", Concatenation.Combine("b", "c")));
    }

    [Fact]
    public void AnUpdatedPosition_IsJoinedInItsPlace()
    {
        var folded = new FoldedRange<string, Concatenation>(Letters);

        folded.Update(1, "xy");

        Assert.Equal("axycd", folded.Query(0, 3));
    }
}
