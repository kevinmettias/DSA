using DSAExperimentation.Products.Sequences.Synchronous;

namespace DSAExperimentation.Tests.Products.Sequences.Synchronous;

public sealed class SynchronousStepsTests
{
    // Every position takes the sum of itself and the one before it, so the rows are those of Pascal's triangle. A step that saw
    // its own new values would give 1, 1, 1, … in the first step.
    [Fact]
    public void After_EveryPositionReadsTheOldValues()
    {
        int[] start = [1, 0, 0, 0, 0];

        Assert.Equal([1, 1, 0, 0, 0], SynchronousSteps.After(new AddTheOneBefore(), start, 1));
        Assert.Equal([1, 4, 6, 4, 1], SynchronousSteps.After(new AddTheOneBefore(), start, 4));
        Assert.Equal([1, 0, 0, 0, 0], start);
    }

    [Fact]
    public void After_NoSteps_IsACopyOfTheStart()
    {
        int[] start = [3, 1];
        var copy = SynchronousSteps.After(new AddTheOneBefore(), start, 0);

        Assert.Equal(start, copy);
        Assert.NotSame(start, copy);
        Assert.Throws<ArgumentOutOfRangeException>(() => SynchronousSteps.After(new AddTheOneBefore(), start, -1));
        Assert.Empty(SynchronousSteps.After(new AddTheOneBefore(), Array.Empty<int>(), 5));
    }

    [Fact]
    public void After_ManySteps_IsSomeAndThenTheOthers()
    {
        int[] start = [2, -1, 4];

        for (var some = 0; some < 6; some++)
        {
            for (var others = 0; others < 6; others++)
            {
                Assert.Equal(
                    SynchronousSteps.After(new AddTheOneBefore(), start, some + others),
                    SynchronousSteps.After(new AddTheOneBefore(), SynchronousSteps.After(new AddTheOneBefore(), start, some), others));
            }
        }
    }

    private readonly struct AddTheOneBefore : ISynchronousStep<int>
    {
        public void Step(ReadOnlySpan<int> current, Span<int> next)
        {
            for (var index = 0; index < current.Length; index++)
            {
                next[index] = current[index] + (index == 0 ? 0 : current[index - 1]);
            }
        }
    }
}
