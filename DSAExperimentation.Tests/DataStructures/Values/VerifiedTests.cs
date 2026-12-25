using DSAExperimentation.Algorithms.Sequences.Searching;
using DSAExperimentation.DataStructures.Sequences;
using DSAExperimentation.DataStructures.Values;
using DSAExperimentation.DataStructures.Sequences.Sorted;

namespace DSAExperimentation.Tests.DataStructures.Values;

// The general form of "checked once and kept in a type" (program Y, proof F), held to the same question as the
// named type: a search of what it carries agrees with a search of a sorted run, and the two differ in exactly one
// thing, which the last test states rather than hides.
public sealed class VerifiedTests
{
    private static readonly int[] Sorted = [2, 3, 5, 7, 11, 13, 17];

    [Fact]
    public void AValueWithTheProperty_IsCheckedAndCarriesIt()
    {
        var verified = Verified<int[], SortedByTheirOwnOrder<int>>.Of(Sorted);

        Assert.True(verified.IsChecked);
        Assert.Equal(Sorted, verified.Value);
        Assert.Equal(4, BinarySearch.Find(verified.Value, 11));
    }

    [Fact]
    public void AValueWithoutTheProperty_IsRefused()
    {
        var refusal = Assert.Throws<ArgumentException>(
            () => Verified<int[], SortedByTheirOwnOrder<int>>.Of([5, 2, 7, 3]));

        Assert.Contains(SortedByTheirOwnOrder<int>.Statement, refusal.Message, StringComparison.Ordinal);
        Assert.False(Verified<int[], SortedByTheirOwnOrder<int>>.TryOf([5, 2, 7, 3], out var reported));
        Assert.False(reported.IsChecked);
        Assert.True(Verified<int[], SortedByTheirOwnOrder<int>>.TryOf(Sorted, out var accepted));
        Assert.True(accepted.IsChecked);
    }

    // A struct cannot refuse its own default, and for a general property the default value need not have the
    // property, so the default carries nothing rather than vouching for something it never checked.
    [Fact]
    public void TheDefault_CarriesNothing()
    {
        Verified<int[], SortedByTheirOwnOrder<int>> unchecked_ = default;

        Assert.False(unchecked_.IsChecked);

        var refusal = Assert.Throws<InvalidOperationException>(() => unchecked_.Value);

        Assert.Contains(SortedByTheirOwnOrder<int>.Statement, refusal.Message, StringComparison.Ordinal);
    }

    // The limit, stated: the general type checks and does not copy, so a caller who keeps the array can write
    // through it and leave a checked value whose property no longer holds. No C# type can prevent that, which is
    // why a guarantee over data the caller can still change is held by a type that owns its data - SortedRun,
    // which under the same write still answers from the elements it took.
    [Fact]
    public void AWriteThroughTheCallersArray_OutlivesTheCheckButNotTheRun()
    {
        int[] elements = [.. Sorted];
        var verified = Verified<int[], SortedByTheirOwnOrder<int>>.Of(elements);
        var run = SortedRun<int>.Of(elements, Comparer<int>.Default);

        elements[0] = 100;

        Assert.False(
            SortedOrder.IsSorted(verified.Value, Comparer<int>.Default));
        Assert.True(SortedOrder.IsSorted<int, SortedRun<int>>(run, run.Order));
        Assert.Equal(100, verified.Value[0]);
        Assert.Equal(2, run.Get(0));
    }
}
