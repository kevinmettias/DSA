using DSAExperimentation.Transitions.Allocation;

namespace DSAExperimentation.Tests.Transitions.Allocation;

// LeetCode 2502's example on ten units under first-fit: requests answer their starts or a refusal, and a free answers
// every unit its owner held, across the runs it was given.
public sealed partial class ContiguousReadingsTests
{
    [Fact]
    public void AnswersOf_TheMemoryExample_AnswersStartsRefusalsAndFreedUnits() =>
        Assert.Equal(
            [0, 1, 2, 1, 3, 1, 6, 3, -1, 0],
            ContiguousReadings.AnswersOf(
                new FirstFitContiguousAllocator(10),
                [(1, 1), (1, 2), (1, 3), (null, 2), (3, 4), (1, 1), (1, 1), (null, 1), (10, 2), (null, 7)]));
}
