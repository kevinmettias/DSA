using DSAExperimentation.Algorithms.Ranges;
using DSAExperimentation.DataStructures.Capabilities.RangeQueries;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

namespace DSAExperimentation.Tests.Algorithms.Ranges;

// The reading is written once and run over every version of the family: what each one keeps - nothing, every
// prefix, every power-of-two window, a tree of partial combinations, low-bit blocks, fixed blocks - changes what
// it costs to answer and not what it answers.
public sealed class RangeReadingsTests
{
    private static readonly long[] Values = [3, 1, 4, 1, 5];

    // Every window of three: 3+1+4, 1+4+1, 4+1+5.
    private static readonly long[] WindowsOfThree = [8L, 6L, 10L];

    public static TheoryData<int> LengthsThatAreNoWindow =>
        new() { 0, -1, 6 };

    [Fact]
    public void EveryVersionOfTheFamily_CombinesTheSameWindows()
    {
        Assert.Equal(WindowsOfThree, Windows(new FoldedRange<long, Addition<long>>(Values)));
        Assert.Equal(WindowsOfThree, Windows(new PrefixSums<long, Addition<long>>(Values)));
        Assert.Equal(WindowsOfThree, Windows(new SegmentTree<long, Addition<long>>(Values)));
        Assert.Equal(WindowsOfThree, Windows(new BottomUpSegmentTree<long, Addition<long>>(Values)));
        Assert.Equal(WindowsOfThree, Windows(new FenwickTree<long, Addition<long>>(Values)));
        Assert.Equal(WindowsOfThree, Windows(new SumFenwickTree<long>(Values)));
        Assert.Equal(WindowsOfThree, Windows(new SqrtBlocks<long, Addition<long>>(Values)));
        Assert.Equal(WindowsOfThree, Windows(new PointAddArray<long, Addition<long>>(Values)));
    }

    // A sparse table keeps every power-of-two window and reads a range as two of them overlapping, which is why
    // it needs an idempotent operation and is read here under one.
    [Fact]
    public void TheSparseTable_CombinesTheSameWindowsUnderAnIdempotentOperation()
    {
        long[] maxima = [4L, 4L, 5L];

        Assert.Equal(maxima, RangeReadings.OverWindows<SparseTable<long, Maximum<long>>, long>(new(Values), 3));
        Assert.Equal(maxima, RangeReadings.OverWindows<FoldedRange<long, Maximum<long>>, long>(new(Values), 3));
    }

    [Fact]
    public void AWindowOfTheWholeSequence_IsOneValue() =>
        Assert.Equal([14L], Windows(new FoldedRange<long, Addition<long>>(Values), 5));

    [Fact]
    public void AWindowOfOne_IsEveryValue() =>
        Assert.Equal(Values, Windows(new FoldedRange<long, Addition<long>>(Values), 1));

    [Theory]
    [MemberData(nameof(LengthsThatAreNoWindow))]
    public void ALengthThatIsNoWindowOfTheSequence_IsRefused(int length) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Windows(new FoldedRange<long, Addition<long>>(Values), length));

    [Fact]
    public void AWorkspaceOfTheWrongLength_IsRefused()
    {
        var folded = new FoldedRange<long, Addition<long>>(Values);

        Assert.Throws<ArgumentException>(
            () => RangeReadings.OverWindows<FoldedRange<long, Addition<long>>, long>(folded, 3, new long[2]));
        Assert.Throws<ArgumentException>(
            () => RangeReadings.OverWindows<FoldedRange<long, Addition<long>>, long>(folded, 3, new long[4]));
    }

    [Fact]
    public void TheLeftmostWindowSatisfyingTheCondition_IsFound()
    {
        var folded = new FoldedRange<long, Addition<long>>(Values);

        Assert.Equal(0, RangeReadings.FirstWindowWhere<FoldedRange<long, Addition<long>>, long>(folded, 3, total => total >= 8L));
        Assert.Equal(2, RangeReadings.FirstWindowWhere<FoldedRange<long, Addition<long>>, long>(folded, 3, total => total >= 10L));
        Assert.Equal(-1, RangeReadings.FirstWindowWhere<FoldedRange<long, Addition<long>>, long>(folded, 3, total => total >= 11L));
    }

    [Fact]
    public void NoCondition_IsRefused() =>
        Assert.Throws<ArgumentNullException>(
            () => RangeReadings.FirstWindowWhere<FoldedRange<long, Addition<long>>, long>(
                new(Values), 3, null!));

    // Joining strings needs only a monoid, so the reading runs over the versions that ask for one and no more.
    [Fact]
    public void JoiningStrings_ReadsTheSameWindowsFromEveryVersionThatNeedsOnlyAMonoid()
    {
        string[] letters = ["a", "b", "c", "d"];
        string[] windows = ["abc", "bcd"];

        Assert.Equal(windows, RangeReadings.OverWindows<FoldedRange<string, Concatenation>, string>(new(letters), 3));
        Assert.Equal(windows, RangeReadings.OverWindows<SegmentTree<string, Concatenation>, string>(new(letters), 3));
        Assert.Equal(windows, RangeReadings.OverWindows<BottomUpSegmentTree<string, Concatenation>, string>(new(letters), 3));
    }

    private static long[] Windows<TRange>(TRange sequence, int length = 3)
        where TRange : IRangeQuery<long> =>
        RangeReadings.OverWindows<TRange, long>(sequence, length);
}
