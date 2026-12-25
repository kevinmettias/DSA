using DSAExperimentation.Transitions.Scheduling;

namespace DSAExperimentation.Tests.Transitions.Scheduling;

// The intervals are worked out by hand from the published text of the SM-2 algorithm (Wozniak 1990):
// 1 day, 6 days, then the last interval times the easiness factor, rounded up.
public sealed class SuperMemoTwoTests
{
    private static readonly SuperMemoTwo Rule = default;

    // Grade 4 leaves the factor at 2.5: 15, 37.5, 95, 237.5.
    // Grade 5 adds 0.1 each time, first used at 2.8: 16.8, 49.3, 150.
    // Grade 3 takes 0.14 off each time, first used at 2.08: 12.48, 25.22, 46.8.
    // One of each, 4 then 3 then 5: the third interval uses 2.5 - 0.14 + 0.1 = 2.46, which gives 14.76.
    [Theory]
    [InlineData("4 4 4 4 4 4", "1 6 15 38 95 238")]
    [InlineData("5 5 5 5 5", "1 6 17 50 150")]
    [InlineData("3 3 3 3 3", "1 6 13 26 47")]
    [InlineData("4 3 5", "1 6 15")]
    public void Intervals_FollowThePublishedRule(string grades, string expected) =>
        Assert.Equal(Numbers(expected), IntervalsAfter(Numbers(grades)));

    // Two fives make the factor 2.7. A failure keeps it and starts the intervals again, so the third
    // one after it is 6 times 2.7, 16.2 days rounded up.
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void AFailedAnswer_StartsAgainAndKeepsTheFactor(int failure)
    {
        var before = Remember([5, 5]);

        Assert.Equal(270, before.EasinessPercent);
        Assert.Equal(270, Rule.After(before, failure).EasinessPercent);
        Assert.Equal([1, 6, 1, 1, 6, 17], IntervalsAfter([5, 5, failure, 4, 4, 4]));
    }

    // 2.5 less eight times 0.14 is 1.38, and a ninth time would pass the floor.
    [Fact]
    public void TheFactor_StopsAtItsFloor()
    {
        Assert.Equal(138, Remember([.. Enumerable.Repeat(3, 8)]).EasinessPercent);
        Assert.Equal(130, Remember([.. Enumerable.Repeat(3, 9)]).EasinessPercent);
        Assert.Equal(130, Remember([.. Enumerable.Repeat(3, 20)]).EasinessPercent);
    }

    [Fact]
    public void AnItemNeverReviewed_IsDueAtOnce()
    {
        Assert.Equal(0, Rule.IntervalOf(Rule.Fresh));
        Assert.Equal(new SuperMemoTwoMemory(Passes: 0, Interval: 0, EasinessPercent: 250), Rule.Fresh);
    }

    [Fact]
    public void OnlyAnAnswerBelowFour_IsAskedAgainOnTheSameDay() =>
        Assert.Equal([0, 1, 2, 3], Enumerable.Range(0, 6).Where(grade => Rule.AsksAgain(grade)));

    [Theory]
    [InlineData(-1)]
    [InlineData(6)]
    public void AGradeOffTheScale_IsRefused(int grade)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Rule.After(Rule.Fresh, grade));
        Assert.Throws<ArgumentOutOfRangeException>(() => Rule.AsksAgain(grade));
    }

    // Perfect answers forever: the days outgrow an int instead of wrapping round to a date in the past.
    [Fact]
    public void AnIntervalTooLongToCount_IsReported() =>
        Assert.Throws<OverflowException>(() => Remember([.. Enumerable.Repeat(5, 40)]));

    private static SuperMemoTwoMemory Remember(int[] grades) =>
        grades.Aggregate(Rule.Fresh, (memory, grade) => Rule.After(memory, grade));

    private static int[] IntervalsAfter(int[] grades)
    {
        var memory = Rule.Fresh;
        return [.. grades.Select(grade => Rule.IntervalOf(memory = Rule.After(memory, grade)))];
    }

    private static int[] Numbers(string text) => [.. text.Split(' ').Select(int.Parse)];
}
