using DSAExperimentation.Algorithms.Sequences.Searching;

namespace DSAExperimentation.Tests.Algorithms.Sequences.Searching;

// The equivalence the concept index records (ARCHITECTURE 21.4: a lower bound over a sorted array and
// the first true of a monotone predicate are two formulations of one computation), proved on the two
// library computations it names: BinarySearch.LowerBound and MonotonePredicateSearch.FirstTrue over
// the rule "items[i] is not less than the target", which sortedness makes monotone. The arrays are
// seeded, keep duplicates, and the targets fall below, inside and above them; the empty array, where
// neither form has a candidate to ask, answers zero from both.
public sealed partial class LowerBoundEquivalenceTests
{
    private const int SampleCount = 200;

    [Fact]
    public void LowerBound_EqualsFirstTrueOfTheNotLessThanRule()
    {
        var random = new Random(8675309);

        for (var sample = 0; sample < SampleCount; sample++)
        {
            var items = new int[random.Next(1, 20)];

            for (var index = 0; index < items.Length; index++)
            {
                items[index] = random.Next(-5, 6);
            }

            Array.Sort(items);
            var target = random.Next(-6, 7);

            var lowerBound = BinarySearch.LowerBound(items, target);
            var firstTrue = MonotonePredicateSearch.FirstTrue(
                0, items.Length - 1, new NotLessThan(items, target));

            Assert.Equal(lowerBound, firstTrue);
        }
    }

    [Fact]
    public void EmptyArray_BothAnswerZero()
    {
        int[] items = [];

        Assert.Equal(0, BinarySearch.LowerBound(items, 5));
        Assert.Equal(0, MonotonePredicateSearch.FirstTrue(0, items.Length - 1, new NotLessThan(items, 5)));
    }

    // The rule the equivalence instantiates: the first index of a sorted array whose element is not
    // less than the target. Making the array sorted is what makes it monotone; the search itself does
    // not check that, as the concept's precondition states.
    private readonly struct NotLessThan(int[] items, int target) : IMonotonePredicate<int>
    {
        public bool IsSatisfiedBy(int candidate) => items[candidate] >= target;
    }
}
