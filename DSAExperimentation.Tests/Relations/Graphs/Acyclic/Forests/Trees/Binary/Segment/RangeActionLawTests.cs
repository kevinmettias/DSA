using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

// The review's range-action laws (the architecture review of 2026-12-04, its contract-testing
// passage): a no-update changes no aggregate, a new update composed onto a pending one applies
// exactly as the two applied in turn, and applying one update to a range's aggregate equals
// combining the update applied to each element separately. Both shipped witnesses are held to them
// over fixed samples, and the helpers are generic over the contract, so a new operation is tested by
// naming it here. The arriving update in the composition law is a real update: NoUpdate means
// nothing arrives, and an operation that keeps only its outer update would not survive a composed
// no-update being read as one.
public sealed partial class RangeActionLawTests
{
    private static readonly int[] Elements = [-4, -1, 0, 2, 7];

    private static readonly int[] Adds = [-3, -1, 0, 2, 5];

    private static readonly int?[] Assignments = [null, -2, 0, 5];

    // The general laws cannot see an ApplyUpdate that ignores its update - every comparison they make
    // goes through ApplyUpdate itself - so each operation also states two known results: adding d to
    // a range of k sums changes their sum by d * k, and assigning v to a non-empty range makes its
    // maximum v.
    [Fact]
    public void RangeAddSum_HoldsTheRangeActionLaws()
    {
        Assert.Equal(20, RangeAddSumOperation<int>.ApplyUpdate(10, 5, 2));
        Assert.Equal(7, RangeAddSumOperation<int>.ApplyUpdate(7, 0, 3));
        AssertRangeActionLaws<int, int, RangeAddSumOperation<int>>(Elements, Adds);
    }

    [Fact]
    public void RangeAssignMax_HoldsTheRangeActionLaws()
    {
        Assert.Equal(7, RangeAssignMaxOperation<int>.ApplyUpdate(3, 7, 3));
        Assert.Equal(2, RangeAssignMaxOperation<int>.ApplyUpdate(5, 2, 4));
        Assert.Equal(5, RangeAssignMaxOperation<int>.ApplyUpdate(5, null, 4));
        AssertRangeActionLaws<int, int?, RangeAssignMaxOperation<int>>(Elements, Assignments);
    }

    private static void AssertRangeActionLaws<TElement, TUpdate, TOperation>(
        IReadOnlyList<TElement> elements,
        IReadOnlyList<TUpdate> updates)
        where TOperation : IRangeUpdateOperation<TElement, TUpdate>
    {
        foreach (var element in elements)
        {
            Assert.Equal(element, TOperation.ApplyUpdate(element, TOperation.NoUpdate, 1));
        }

        foreach (var update in updates)
        {
            Assert.Equal(update, TOperation.ComposeUpdate(update, TOperation.NoUpdate));
        }

        AssertComposition<TElement, TUpdate, TOperation>(elements, updates);
        AssertAggregationCompatibility<TElement, TUpdate, TOperation>(elements, updates);
    }

    private static void AssertComposition<TElement, TUpdate, TOperation>(
        IReadOnlyList<TElement> elements,
        IReadOnlyList<TUpdate> updates)
        where TOperation : IRangeUpdateOperation<TElement, TUpdate>
    {
        var arrivals = updates
            .Where(update => !EqualityComparer<TUpdate>.Default.Equals(update, TOperation.NoUpdate))
            .ToList();

        foreach (var element in elements)
        {
            foreach (var inner in updates)
            {
                foreach (var outer in arrivals)
                {
                    Assert.Equal(
                        TOperation.ApplyUpdate(TOperation.ApplyUpdate(element, inner, 1), outer, 1),
                        TOperation.ApplyUpdate(element, TOperation.ComposeUpdate(outer, inner), 1));
                }
            }
        }
    }

    private static void AssertAggregationCompatibility<TElement, TUpdate, TOperation>(
        IReadOnlyList<TElement> elements,
        IReadOnlyList<TUpdate> updates)
        where TOperation : IRangeUpdateOperation<TElement, TUpdate>
    {
        for (var length = 1; length <= Math.Min(3, elements.Count); length++)
        {
            var range = elements.Take(length).ToList();
            var aggregate = AggregateOf<TElement, TOperation>(range);

            foreach (var update in updates)
            {
                var combined = AggregateOf<TElement, TOperation>(
                    [.. range.Select(element => TOperation.ApplyUpdate(element, update, 1))]);

                Assert.Equal(combined, TOperation.ApplyUpdate(aggregate, update, length));
            }
        }
    }

    private static TElement AggregateOf<TElement, TOperation>(IReadOnlyList<TElement> elements)
        where TOperation : IMonoid<TElement>
    {
        var aggregate = TOperation.Identity;

        foreach (var element in elements)
        {
            aggregate = TOperation.Combine(aggregate, element);
        }

        return aggregate;
    }
}
