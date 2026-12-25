using DSAExperimentation.Algorithms.Sequences.Searching;
using DSAExperimentation.DataStructures.Sequences;
using DSAExperimentation.DataStructures.Sequences.Sorted;
using DSAExperimentation.DataStructures.Values;

namespace DSAExperimentation.Tests.Algorithms.Sequences.Searching;

// One search, five ways of obtaining what it needs (program Y, proof F). Sortedness can be checked on every
// call, checked once and kept in a type, created by sorting, maintained through every change, or promised by the
// caller. Each arm pays differently - O(n) every call, O(n) once, O(n log n) once, O(n) per change, nothing -
// and each reaches the same bisection, so the answers must agree element for element.
//
// The set is in the comparison because it is the arm that maintains the order: it answers by rank rather than by
// index into an array, and a rank in a set of the same members is the index the others return. Verified is in it
// because it is the general form of the second way - a value and a property as two type parameters - and the
// comparison is where the named type and the general one are held to the same answer. VerifiedTests states the
// one place they part.
public sealed class OneSearchFiveGuaranteesTests
{
    private static readonly int[] Sorted = [2, 3, 5, 7, 11, 13, 17];
    private static readonly int[] Unsorted = [5, 2, 7, 3];

    // The members out of order with three strangers among them, which the set is given and then relieved of.
    private static readonly int[] Arriving = [5, 2, 12, 7, 3, 4, 11, 18, 13, 17];
    private static readonly int[] Leaving = [4, 12, 18];

    public static TheoryData<int> MembersAndStrangers =>
        new() { 2, 3, 5, 7, 11, 13, 17, 1, 4, 12, 18 };

    [Theory]
    [MemberData(nameof(MembersAndStrangers))]
    public void EveryWayOfObtainingTheGuarantee_FindsTheSameIndex(int target)
    {
        var order = Comparer<int>.Default;
        var expected = Array.IndexOf(Sorted, target) is var at && at >= 0 ? at : (int?)null;

        Assert.Equal(expected, CheckedSearch.Find(Sorted, target));
        Assert.Equal(expected, Searched(SortedRun<int>.Of(Sorted, order), target));
        Assert.Equal(expected, Searched(SortedRun<int>.BySorting(Unsorted.Concat(Sorted).Distinct().ToArray(), order), target));
        Assert.Equal(expected, BinarySearch.Find(Sorted, target));
        Assert.Equal(expected, InTheSet(target));
        Assert.Equal(expected, BinarySearch.Find(Verified<int[], SortedByTheirOwnOrder<int>>.Of(Sorted), target));
    }

    // Checked on every call: an unsorted array is refused rather than searched, because a bisection of it can
    // walk away from an element that is there.
    [Fact]
    public void AnUnsortedArray_IsRefusedByTheArmThatChecksEveryCall() =>
        Assert.Throws<ArgumentException>(() => CheckedSearch.Find(Unsorted, 7));

    // Checked once: an unsorted sequence does not become a run at all, which is the guarantee the type carries.
    [Fact]
    public void AnUnsortedSequence_DoesNotBecomeARun()
    {
        Assert.Throws<ArgumentException>(() => SortedRun<int>.Of(Unsorted, Comparer<int>.Default));
        Assert.False(SortedRun<int>.TryOf(Unsorted, Comparer<int>.Default, out var refused));
        Assert.Equal(0, refused.Length);
        Assert.True(SortedRun<int>.TryOf(Sorted, Comparer<int>.Default, out var accepted));
        Assert.Equal(Sorted.Length, accepted.Length);
    }

    // The half a type alone cannot keep: the run copies, so a later write to the array it was made from cannot
    // leave a run that still claims an order the data no longer has.
    [Fact]
    public void AChangeToTheData_CannotReachARunMadeFromIt()
    {
        int[] elements = [.. Sorted];
        var run = SortedRun<int>.Of(elements, Comparer<int>.Default);

        elements[0] = 100;

        Assert.Equal(2, run.Get(0));
        Assert.True(SortedOrder.IsSorted<int, SortedRun<int>>(run, run.Order));
        Assert.Equal(0, Searched(run, 2));
        Assert.False(SortedOrder.IsSorted(elements, Comparer<int>.Default));
    }

    // Maintained through every change: the set stays in order through inserts and deletes in any sequence, and
    // its rank is the index the other arms give.
    [Fact]
    public void TheSetMaintainingTheOrder_RanksAsTheOtherArmsIndex()
    {
        var set = new SortedArraySet<int>();

        foreach (var arrival in Arriving)
        {
            set.Insert(arrival);
        }

        foreach (var departure in Leaving)
        {
            Assert.True(set.TryDelete(departure));
        }

        Assert.False(set.TryDelete(18));
        Assert.Equal(Sorted.Length, set.Count);

        for (var rank = 0; rank < Sorted.Length; rank++)
        {
            Assert.Equal(Sorted[rank], set.Select(rank));
            Assert.Equal(rank, set.RankOf(Sorted[rank]));
        }

        Assert.Equal(Sorted.Length, set.RankOf(18));
        Assert.False(set.Has(18));
    }

    // The default run is the empty run: a struct cannot refuse default, and an empty sequence is sorted under
    // every order, so nothing is claimed that is not true.
    [Fact]
    public void TheDefaultRun_IsTheEmptyRun()
    {
        SortedRun<int> run = default;

        Assert.Equal(0, run.Length);
        Assert.True(SortedOrder.IsSorted<int, SortedRun<int>>(run, run.Order));
        Assert.Null(Searched(run, 7));
        Assert.Throws<IndexOutOfRangeException>(() => run.Get(0));
    }

    [Fact]
    public void NoElementsOrNoOrder_IsRefused()
    {
        Assert.Throws<ArgumentNullException>(() => SortedRun<int>.Of(null!, Comparer<int>.Default));
        Assert.Throws<ArgumentNullException>(() => SortedRun<int>.Of(Sorted, null!));
        Assert.Throws<ArgumentNullException>(() => SortedRun<int>.BySorting(null!, Comparer<int>.Default));
        Assert.Throws<ArgumentNullException>(() => SortedRun<int>.BySorting(Sorted, null!));
        Assert.Throws<ArgumentNullException>(() => CheckedSearch.Find(null!, 7, Comparer<int>.Default));
        Assert.Throws<ArgumentNullException>(() => CheckedSearch.Find(Sorted, 7, null!));
        Assert.Throws<ArgumentNullException>(
            () => SortedOrder.IsSorted(Sorted, null!));
    }

    private static int? Searched(SortedRun<int> run, int target) => run.Find(target);

    // The set's rank, read as the other arms' index: present members rank where they sit, and a stranger ranks
    // where it would go, which is not an index into the members at all.
    private static int? InTheSet(int target)
    {
        var set = new SortedArraySet<int>();

        foreach (var member in Sorted)
        {
            set.Insert(member);
        }

        return set.Has(target) ? set.RankOf(target) : null;
    }
}
