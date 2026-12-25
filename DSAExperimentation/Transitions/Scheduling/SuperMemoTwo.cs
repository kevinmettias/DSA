namespace DSAExperimentation.Transitions.Scheduling;

// The SM-2 algorithm as its author published it (P. A. Wozniak, Optimization of learning, 1990):
//
// - wait 1 day after the first pass, 6 after the second, then the last wait times the easiness factor,
//   rounded up;
// - an answer graded q changes the factor by 0.1 - (5 - q)(0.08 + (5 - q) 0.02), and it never goes
//   below 1.3;
// - an answer below 3 starts the waits again and leaves the factor alone;
// - an answer below 4 is asked again the same day until it scores 4.
//
// Every change of the factor is a whole number of hundredths, so it is kept as one and nothing is
// rounded but the days. The author's own program from the same time differs from the text: it rounds to
// the nearest day, multiplies by the factor from before the answer, and changes the factor after a
// failure too. This follows the text. Where the text leaves open which wait follows the first pass
// after a failure, it follows the program: 1 day again, then 6.
/// <summary>The SM-2 review rule: waits that grow by a factor of the item's own, learned from grades 0 to 5.</summary>
public readonly struct SuperMemoTwo : IReviewRule<SuperMemoTwoMemory, int>
{
    private const int BestGrade = 5;
    private const int LowestPass = 3;
    private const int LowestGradeNotRepeated = 4;
    private const int FirstInterval = 1;
    private const int SecondInterval = 6;
    private const int StartingEasiness = 250;
    private const int LowestEasiness = 130;
    private const int PercentScale = 100;

    /// <inheritdoc/>
    public SuperMemoTwoMemory Fresh => new(Passes: 0, Interval: 0, StartingEasiness);

    /// <summary>Takes an answer into account.</summary>
    /// <param name="memory">What was known of the item before the answer.</param>
    /// <param name="grade">
    /// 5 for a perfect answer, 4 for a right one after some thought, 3 for one that was hard to recall, 2 for a wrong
    /// one where the right one seemed easy, 1 for a wrong one where the right one was remembered, 0 for nothing at all.
    /// </param>
    /// <returns>What is known of the item now.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="grade"/> is not between 0 and 5.</exception>
    /// <exception cref="OverflowException">The next review is more than <see cref="int.MaxValue"/> days away.</exception>
    public SuperMemoTwoMemory After(SuperMemoTwoMemory memory, int grade)
    {
        if (IsFailure(grade))
        {
            return memory with { Passes = 0, Interval = FirstInterval };
        }

        var missing = BestGrade - grade;
        var easiness = Math.Max(LowestEasiness, memory.EasinessPercent + 10 - (missing * (8 + (missing * 2))));
        var interval = memory.Passes switch
        {
            0 => FirstInterval,
            1 => SecondInterval,
            _ => checked((int)((((long)memory.Interval * easiness) + PercentScale - 1) / PercentScale)),
        };

        return new(memory.Passes + 1, interval, easiness);
    }

    /// <summary>Says whether an answer fails, which starts the waits again.</summary>
    /// <param name="grade">The answer's grade, 0 to 5.</param>
    /// <returns><c>true</c> for a grade below 3.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="grade"/> is not between 0 and 5.</exception>
    public static bool IsFailure(int grade)
    {
        RequireGrade(grade);
        return grade < LowestPass;
    }

    /// <inheritdoc/>
    public int IntervalOf(SuperMemoTwoMemory memory) => memory.Interval;

    /// <inheritdoc/>
    public bool AsksAgain(int grade)
    {
        RequireGrade(grade);
        return grade < LowestGradeNotRepeated;
    }

    private static void RequireGrade(int grade)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(grade);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(grade, BestGrade);
    }
}
