using DSAExperimentation.Transitions.Scheduling;

namespace DSAExperimentation.Tests.Transitions.Scheduling;

// Leitner's boxes: a right answer moves a card one box on, a wrong one puts it back in the first.
public sealed class LeitnerBoxesTests
{
    private static readonly LeitnerBoxes Rule = new([1, 2, 5, 14]);

    [Theory]
    [InlineData("++++++", "2 5 14 14 14 14")]
    [InlineData("++-+", "2 5 1 2")]
    [InlineData("--+", "1 1 2")]
    public void ACard_MovesOneBoxOnOrBackToTheFirst(string answers, string expected)
    {
        var box = Rule.Fresh;
        var intervals = answers.Select(answer => Rule.IntervalOf(box = Rule.After(box, answer == '+'))).ToArray();

        Assert.Equal(expected.Split(' ').Select(int.Parse), intervals);
    }

    [Fact]
    public void ANewCard_LiesInTheFirstBox() => Assert.Equal(1, Rule.IntervalOf(Rule.Fresh));

    [Fact]
    public void NoCard_IsAskedTwiceInOneDay()
    {
        Assert.False(Rule.AsksAgain(true));
        Assert.False(Rule.AsksAgain(false));
    }

    // The boxes are the caller's array no longer once the rule has them.
    [Fact]
    public void ChangingTheArrayAfterwards_ChangesNothing()
    {
        int[] days = [1, 3];
        var rule = new LeitnerBoxes(days);
        days[0] = 100;

        Assert.Equal(1, rule.IntervalOf(rule.Fresh));
    }

    [Fact]
    public void Boxes_AreAtLeastOneAndEachWaitsLongerThanTheLast()
    {
        Assert.Throws<ArgumentException>(() => new LeitnerBoxes([]));
        Assert.Throws<ArgumentException>(() => new LeitnerBoxes([0, 2]));
        Assert.Throws<ArgumentException>(() => new LeitnerBoxes([1, 3, 3]));
        Assert.Throws<ArgumentNullException>(() => new LeitnerBoxes(null!));
    }
}
