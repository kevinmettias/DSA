using DSAExperimentation.Operations.Measures.Estimation;

namespace DSAExperimentation.Tests.Operations.Measures.Estimation;

public sealed class FisherRaoMetricTests
{
    // A coin with chance sin²(a) is at the angle a, so two coins are 2|a - b| apart.
    [Fact]
    public void Distance_BetweenTwoCoins_IsTwiceTheAngleBetweenThem()
    {
        Assert.Equal(Math.PI, FisherRaoMetric.Distance([1, 0], [0, 1]), 1e-14);
        Assert.Equal(Math.PI / 2, FisherRaoMetric.Distance([0.5, 0.5], [0, 1]), 1e-14);
        Assert.Equal(Math.PI / 3, FisherRaoMetric.Distance([0.25, 0.75], [0.75, 0.25]), 1e-14);
        Assert.Equal(2e-9, FisherRaoMetric.Distance(Coin(1), Coin(1 + 1e-9)), 1e-15);

        static double[] Coin(double angle) => [Math.Pow(Math.Sin(angle), 2), Math.Pow(Math.Cos(angle), 2)];
    }

    // The way is cut into small steps, each measured by the Fisher information. The straight way, which mixes the two laws, is
    // longer.
    [Fact]
    public void Between_RunsAlongTheShortestWay()
    {
        double[] first = [0.7, 0.2, 0.1];
        double[] second = [0.1, 0.3, 0.6];
        var distance = FisherRaoMetric.Distance(first, second);

        Assert.Equal(distance, LengthOf(share => FisherRaoMetric.Between(first, second, share)), 1e-6);
        Assert.InRange(LengthOf(share => [.. first.Zip(second, (left, right) => ((1 - share) * left) + (share * right))]), 1.005 * distance, 1.2 * distance);
        Assert.Equal(distance / 4, FisherRaoMetric.Distance(first, FisherRaoMetric.Between(first, second, 0.25)), 1e-14);

        static double LengthOf(Func<double, double[]> way)
        {
            const int Steps = 2000;

            return Enumerable.Range(0, Steps).Sum(step =>
            {
                var (from, to) = (way(step / (double)Steps), way((step + 1) / (double)Steps));

                return Math.Sqrt(FisherRaoMetric.SquaredLength(way((step + 0.5) / Steps), [.. to.Zip(from, (after, before) => after - before)]));
            });
        }
    }

    // Two outcomes that are no longer told apart bring laws closer, unless their ratio is the same under both laws.
    [Fact]
    public void Distance_WhenOutcomesAreNoLongerToldApart_DoesNotGrow()
    {
        var random = new Random(20261224);

        for (var round = 0; round < 500; round++)
        {
            var (first, second) = (Law(), Law());

            Assert.True(FisherRaoMetric.Distance(Merged(first), Merged(second)) <= FisherRaoMetric.Distance(first, second) + 1e-14);
            Assert.Equal(
                FisherRaoMetric.Distance(Merged(first), Merged(second)),
                FisherRaoMetric.Distance([.. Merged(first).SelectMany(Split)], [.. Merged(second).SelectMany(Split)]),
                1e-14);
        }

        double[] Law()
        {
            double[] sizes = [.. Enumerable.Range(0, 4).Select(_ => random.NextDouble())];

            return [.. sizes.Select(size => size / sizes.Sum())];
        }

        static double[] Merged(double[] law) => [law[0] + law[1], law[2], law[3]];

        static double[] Split(double chance) => [0.3 * chance, 0.7 * chance];
    }

    // To second order the relative entropy from a law to one near it is half the square of their distance.
    [Fact]
    public void SquaredLength_OfASmallChange_IsTwiceTheRelativeEntropy()
    {
        double[] law = [0.5, 0.3, 0.2];
        double[] change = [1e-4, -3e-4, 2e-4];
        double[] near = [.. law.Zip(change, (chance, step) => chance + step)];
        var entropy = law.Zip(near, (own, other) => own * Math.Log(own / other)).Sum();

        Assert.Equal(1, FisherRaoMetric.SquaredLength(law, change) / (2 * entropy), 1e-2);
        Assert.Equal(1, FisherRaoMetric.SquaredLength(law, change) / Math.Pow(FisherRaoMetric.Distance(law, near), 2), 1e-2);
        Assert.Equal(double.PositiveInfinity, FisherRaoMetric.SquaredLength([1, 0], [-1, 1]));
        Assert.Throws<ArgumentException>(() => FisherRaoMetric.Distance([0.5, 0.4], [0.5, 0.5]));
    }
}
