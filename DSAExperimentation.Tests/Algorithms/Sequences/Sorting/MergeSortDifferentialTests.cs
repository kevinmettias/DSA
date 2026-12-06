using DSAExperimentation.Algorithms.Sequences.Sorting;

namespace DSAExperimentation.Tests.Algorithms.Sequences.Sorting;

// The review's sorting note (merge sort in the recursive-decomposition family): the sort's
// postcondition is an ordering of the input under the caller's comparer, and by its documentation a
// stable one. Seeded arrays with duplicates check it against the ordering reference, a descending
// comparer checks the order is the caller's, and keyed pairs check equal keys keep their original
// order; the input array is checked to be untouched by the copying overload.
public sealed partial class MergeSortDifferentialTests
{
    private const int TrialCount = 100;

    [Fact]
    public void SortedCopy_MatchesTheOrderingReferenceOnRandomArrays()
    {
        var random = new Random(31415);

        for (var trial = 0; trial < TrialCount; trial++)
        {
            var items = RandomItems(random);
            var original = items.ToArray();

            Assert.Equal([.. items.Order()], MergeSort.SortedCopy<int>(items));
            Assert.Equal(original, items);
        }
    }

    [Fact]
    public void Sort_MatchesTheReferenceUnderADescendingComparer()
    {
        var random = new Random(27182);
        var descending = Comparer<int>.Create((left, right) => right.CompareTo(left));

        for (var trial = 0; trial < TrialCount; trial++)
        {
            var items = RandomItems(random);
            var expected = items.OrderBy(item => item, descending).ToArray();

            MergeSort.Sort(items, descending);

            Assert.Equal(expected, items);
        }
    }

    [Fact]
    public void EqualKeys_KeepTheirOriginalOrder()
    {
        var random = new Random(16180);
        var byKey = Comparer<(int Key, int Original)>.Create((left, right) => left.Key.CompareTo(right.Key));

        for (var trial = 0; trial < TrialCount; trial++)
        {
            var items = new (int Key, int Original)[random.Next(0, 40)];

            for (var index = 0; index < items.Length; index++)
            {
                items[index] = (random.Next(-3, 4), index);
            }

            var sorted = MergeSort.SortedCopy<(int Key, int Original)>(items, byKey);

            foreach (var group in sorted.GroupBy(pair => pair.Key))
            {
                Assert.Equal(group.Select(pair => pair.Original).Order(), group.Select(pair => pair.Original));
            }
        }
    }

    private static int[] RandomItems(Random random)
    {
        var items = new int[random.Next(0, 40)];

        for (var index = 0; index < items.Length; index++)
        {
            items[index] = random.Next(-10, 11);
        }

        return items;
    }
}
