using DSAExperimentation.Relations.Orders.Preferences;

namespace DSAExperimentation.Tests.Relations.Orders.Preferences;

public sealed class RevealedExpectationTests
{
    // Choices made with known utilities have an explanation, though it need not be the same one.
    [Fact]
    public void Utilities_OfChoicesByAnExpectedUtility_ExplainAllOfThem()
    {
        var random = new Random(20261224);

        for (var round = 0; round < 50; round++)
        {
            double[] own = [.. Enumerable.Range(0, 5).Select(_ => (random.NextDouble() * 10) - 5)];
            (double[] Taken, double[] Left)[] choices =
            [
                .. Enumerable.Range(0, 12).Select(_ => (First: Law(random, 5), Second: Law(random, 5)))
                    .Select(pair => Mean(own, pair.First) > Mean(own, pair.Second) ? (pair.First, pair.Second) : (pair.Second, pair.First)),
            ];

            var found = Assert.IsType<double[]>(RevealedExpectation.Utilities(choices));

            Assert.All(found, utility => Assert.InRange(utility, -1e-12, 1 + 1e-12));
            Assert.All(choices, choice => Assert.True(Mean(found, choice.Taken) > Mean(found, choice.Left)));
        }
    }

    // A preference that runs in a circle, and one that turns round when the same third lottery is mixed into both sides.
    [Fact]
    public void Utilities_OfChoicesThatBreakAnAxiom_DoNotExist()
    {
        double[] first = [0.5, 0.2, 0.3];
        double[] second = [0.1, 0.6, 0.3];
        double[] third = [0.3, 0.3, 0.4];

        Assert.NotNull(RevealedExpectation.Utilities([(first, second), (second, third)]));
        Assert.Null(RevealedExpectation.Utilities([(first, second), (second, third), (third, first)]));
        Assert.Null(RevealedExpectation.Utilities([(first, second), (Half(second, third), Half(first, third))]));
        Assert.Null(RevealedExpectation.Utilities([(first, first)]));
        Assert.Throws<ArgumentException>(() => RevealedExpectation.Utilities([(first, [0.5, 0.5])]));
        Assert.Throws<ArgumentException>(() => RevealedExpectation.Utilities([(first, [0.5, 0.4, 0.3])]));

        static double[] Half(double[] left, double[] right) => [.. left.Zip(right, (own, other) => (own + other) / 2)];
    }

    // Winning 1 on rain rather than 2 on sun says that rain has a chance above 2/3; the second choice keeps it below 3/4.
    [Fact]
    public void Beliefs_OfChoicesBetweenBets_LieBetweenTheOddsTheyShow()
    {
        var found = Assert.IsType<double[]>(RevealedExpectation.Beliefs([([1, 0], [0, 2]), ([0, 3], [1, 0])]));

        Assert.Equal(1, found.Sum(), 1e-14);
        Assert.InRange(found[0], (2 / 3.0) + 1e-6, 0.75 - 1e-6);
        Assert.Null(RevealedExpectation.Beliefs([([1, 0], [0, 2]), ([0, 2], [1, 0])]));
        Assert.Null(RevealedExpectation.Beliefs([([1, 2], [3, 2])]));
    }

    private static double Mean(double[] weights, double[] law) => weights.Zip(law, (weight, chance) => weight * chance).Sum();

    private static double[] Law(Random random, int size)
    {
        double[] parts = [.. Enumerable.Range(0, size).Select(_ => random.NextDouble())];

        return [.. parts.Select(part => part / parts.Sum())];
    }
}
