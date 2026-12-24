using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class ExponentialFamilyTests
{
    // n trials with the same chance p = 1/(1 + e^−θ): A(θ) = n·log(1 + e^θ), the mean is np and the variance np(1 − p).
    [Fact]
    public void Members_OfTheBinomialFamily_HaveTheKnownMoments()
    {
        var family = new ExponentialFamily([.. Enumerable.Range(0, 6).Select(count => new double[] { count })], [1, 5, 10, 10, 5, 1]);

        foreach (var theta in (double[])[-2, 0, 0.7, 3])
        {
            var chance = 1 / (1 + Math.Exp(-theta));

            Assert.Equal(5 * Math.Log(1 + Math.Exp(theta)), family.LogPartition([theta]), 12);
            Assert.Equal(5 * chance, Assert.Single(family.Mean([theta])), 12);
            Assert.Equal(5 * chance * (1 - chance), family.FisherInformation([theta])[0, 0], 12);
            Assert.Equal(10 * Math.Pow(chance, 2) * Math.Pow(1 - chance, 3), family.Distribution([theta])[2], 12);
        }

        Assert.Equal(5000.0, family.LogPartition([1000.0]), 9);
    }

    // Everything follows from A: its slopes, how they change, and how far it lies above a tangent.
    [Fact]
    public void LogPartition_GivesMeansInformationAndRelativeEntropy()
    {
        var random = new Random(29);

        for (var trial = 0; trial < 40; trial++)
        {
            double[] Some(int count, double size) => [.. Enumerable.Range(0, count).Select(_ => size * ((2 * random.NextDouble()) - 1))];
            var family = new ExponentialFamily([.. Enumerable.Range(0, 6).Select(_ => Some(2, 2))], [.. Some(6, 1).Select(value => value + 1.5)]);
            var (theta, other) = (Some(2, 1), Some(2, 1));
            const double Step = 1e-5;
            double[] Moved(int place, double by) => [.. theta.Select((value, own) => own == place ? value + by : value)];

            for (var place = 0; place < 2; place++)
            {
                var (above, below) = (Moved(place, Step), Moved(place, -Step));
                Assert.Equal((family.LogPartition(above) - family.LogPartition(below)) / (2 * Step), family.Mean(theta)[place], 8);

                for (var second = 0; second < 2; second++)
                {
                    Assert.Equal(
                        (family.Mean(above)[second] - family.Mean(below)[second]) / (2 * Step), family.FisherInformation(theta)[place, second], 8);
                }
            }

            var (reference, compared) = (family.Distribution(theta), family.Distribution(other));
            Assert.Equal(1, reference.Sum(), 12);
            Assert.Equal(reference.Zip(compared, (own, their) => own * Math.Log(own / their)).Sum(), family.Divergence(theta, other), 10);

            // The means lead back to the parameters, and A and its conjugate touch there and nowhere else.
            var mean = family.Mean(theta);
            Assert.All(theta.Zip(family.ParameterOf(mean)), pair => Assert.Equal(pair.First, pair.Second, 8));
            Assert.Equal(family.Divergence(theta, other), family.LogPartition(other) + family.Conjugate(mean) - other.Zip(mean, (x, y) => x * y).Sum(), 9);
        }
    }

    // A die whose average is 4.5 instead of 3.5: with nothing else known, Jaynes (1963) gives these probabilities and the
    // entropy 1.61358 for it.
    [Fact]
    public void ParameterOf_TheAverageOfALoadedDie_IsTheOneOfJaynes()
    {
        var family = new ExponentialFamily([.. Enumerable.Range(1, 6).Select(face => new double[] { face })]);
        var probabilities = family.Distribution(family.ParameterOf([4.5]));

        Assert.All(new[] { 0.05435, 0.07877, 0.11416, 0.16545, 0.23977, 0.34749 }.Zip(probabilities), pair => Assert.Equal(pair.First, pair.Second, 1e-5));
        Assert.Equal(1.61358, -family.Conjugate([4.5]), 1e-5);
        Assert.Equal(-Math.Log(6), family.Conjugate([3.5]), 12);
        Assert.Throws<ArgumentException>(() => family.ParameterOf([6.5]));
        Assert.Throws<ArgumentException>(() => new ExponentialFamily([[0, 0], [1, 2]]).ParameterOf([0.5, 1.5]));
        Assert.Throws<ArgumentException>(() => new ExponentialFamily([[0], [1]], [1, 0]));
    }

    // Two outcomes share the largest value, so far out each has half of the probability.
    [Fact]
    public void Distribution_AtAHugeParameter_AddsUpToOne()
    {
        var family = new ExponentialFamily([[0], [1], [1]]);

        Assert.Equal([0, 0.5, 0.5], family.Distribution([1e30]));
        Assert.Equal([1, 0, 0], family.Distribution([-1e30]));
        Assert.Equal([1.0], family.Mean([1e30]));
        Assert.All((double[])[-1, 0, 1, 2], mean => Assert.Throws<ArgumentException>(() => family.ParameterOf([mean])));
    }

    // Points of a grid in the plane. One is strictly inside the others exactly when each line through it and another one has some
    // of them on both sides.
    [Fact]
    public void ParameterOf_MeansOnAGrid_ExistsExactlyStrictlyInside()
    {
        var random = new Random(30);
        var (inside, outside) = (0, 0);

        for (var trial = 0; trial < 3000; trial++)
        {
            double[][] outcomes = [.. Enumerable.Range(0, random.Next(1, 8)).Select(_ => new double[] { random.Next(5), random.Next(5) })];
            double[] mean = [random.Next(9) / 2.0, random.Next(9) / 2.0];
            (double X, double Y)[] seen = [.. outcomes.Select(outcome => (outcome[0] - mean[0], outcome[1] - mean[1]))];
            var others = seen.Where(point => point != (0, 0)).ToArray();
            var expected = others.Length > 0 && others.All(line =>
                seen.Any(point => (line.X * point.Y) - (line.Y * point.X) > 0) && seen.Any(point => (line.X * point.Y) - (line.Y * point.X) < 0));
            var family = new ExponentialFamily(outcomes);

            if (expected)
            {
                inside++;
                Assert.All(mean.Zip(family.Mean(family.ParameterOf(mean))), pair => Assert.Equal(pair.First, pair.Second, 1e-9));
            }
            else
            {
                outside++;
                Assert.Throws<ArgumentException>(() => family.ParameterOf(mean));
            }
        }

        Assert.True(inside > 300 && outside > 300, $"{inside} and {outside}");
    }

    // Far from the start, where a plain Newton step would overshoot.
    [Fact]
    public void ParameterOf_AMeanNearTheEdge_IsFound()
    {
        var family = new ExponentialFamily([[0], [1]]);

        Assert.All((double[])[1e-6, 0.001, 0.4, 0.999], chance =>
            Assert.Equal(Math.Log(chance / (1 - chance)), Assert.Single(family.ParameterOf([chance])), 1e-5));
    }
}
