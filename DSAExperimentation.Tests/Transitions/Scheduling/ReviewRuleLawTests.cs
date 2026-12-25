using DSAExperimentation.Transitions.Scheduling;

namespace DSAExperimentation.Tests.Transitions.Scheduling;

// What every review rule promises, tried on all sequences of up to five answers: after an answer there is
// at least a day to wait, and a better answer never brings the item back sooner than a worse one would.
public sealed class ReviewRuleLawTests
{
    private const int Answers = 5;

    [Fact]
    public void SuperMemoTwo_WaitsLongerForBetterAnswers() =>
        AssertLaws<SuperMemoTwoMemory, int>(default(SuperMemoTwo), [0, 1, 2, 3, 4, 5]);

    [Fact]
    public void LeitnerBoxes_WaitLongerForBetterAnswers() =>
        AssertLaws<int, bool>(new LeitnerBoxes([1, 2, 5, 9]), [false, true]);

    private static void AssertLaws<TMemory, TGrade>(IReviewRule<TMemory, TGrade> rule, TGrade[] fromWorstToBest)
    {
        TMemory[] memories = [rule.Fresh];

        for (var answer = 0; answer < Answers; answer++)
        {
            var next = memories.Select(memory => fromWorstToBest.Select(grade => rule.After(memory, grade)).ToArray()).ToArray();

            Assert.All(next, after =>
            {
                var waits = after.Select(rule.IntervalOf).ToArray();
                Assert.True(waits[0] >= 1);
                Assert.Equal(waits.Order(), waits);
            });

            memories = [.. next.SelectMany(after => after).Distinct()];
        }
    }
}
