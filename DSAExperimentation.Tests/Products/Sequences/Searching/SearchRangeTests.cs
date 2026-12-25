using DSAExperimentation.Products.Sequences.Searching;

namespace DSAExperimentation.Tests.Products.Sequences.Searching;

public sealed class SearchRangeTests
{
    // Every range up to nine candidates with every place the answers can turn, none included.
    [Fact]
    public void Narrowed_ToTheEnd_LeavesTheFirstYesAfterFewQuestions()
    {
        for (var length = 0; length < 10; length++)
        {
            for (var firstYes = 0; firstYes <= length; firstYes++)
            {
                var (range, questions) = (new SearchRange<int>(0, length), 0);

                while (range.IsOpen)
                {
                    var middle = range.Middle;
                    Assert.InRange(middle, range.First, range.End - 1);
                    range = range.Narrowed(middle, middle >= firstYes);
                    questions++;
                }

                Assert.Equal(firstYes, range.First);
                Assert.True(1 << questions <= 2 * (length + 1), $"{questions} questions for {length} candidates");
            }
        }
    }

    [Fact]
    public void Middle_OfARangeAtTheTopOfTheType_DoesNotOverflow() =>
        Assert.Equal(int.MaxValue - 1, new SearchRange<int>(int.MaxValue - 2, int.MaxValue).Middle);

    [Fact]
    public void Middle_OfARangeBelowZero_IsInIt() => Assert.Equal(-4L, new SearchRange<long>(-5, -2).Middle);
}
