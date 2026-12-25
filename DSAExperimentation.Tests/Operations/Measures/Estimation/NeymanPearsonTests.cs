using DSAExperimentation.Operations.Measures.Estimation;
using DSAExperimentation.Relations.Constraints.Linear;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Tests.Operations.Measures.Estimation;

public sealed class NeymanPearsonTests
{
    // Ten tosses, a fair coin against one that shows heads three times in four. Nine or ten heads come from the fair coin with
    // chance 11/1024 and eight with 45/1024, so a size of 1/20 takes in eight heads with chance (51.2 - 11)/45 = 67/75.
    [Fact]
    public void MostPowerful_ForTenTosses_RejectsManyHeadsAndDrawsLotsAtEight()
    {
        long[] ways = [1, 10, 45, 120, 210, 252, 210, 120, 45, 10, 1];
        Rational[] fair = [.. ways.Select(count => new Rational(count, 1024))];
        Rational[] bent = [.. ways.Select((count, heads) => new Rational(count * (long)Math.Pow(3, heads), 1 << 20))];

        var test = NeymanPearson.MostPowerful(fair, bent, new(1, 20));

        Assert.Equal([0, 0, 0, 0, 0, 0, 0, 0, new(67, 75), 1, 1], test.Rejections);
        Assert.Equal(new Rational(1, 20), test.Size);
        Assert.Equal(bent[10] + bent[9] + (new Rational(67, 75) * bent[8]), test.Power);
    }

    // The tests of a given size fill a polytope, over which the linear program finds the greatest power without any ratio.
    [Fact]
    public void MostPowerful_OnRandomLaws_HasThePowerThatTheLinearProgramFinds()
    {
        var random = new Random(20261224);

        for (var round = 0; round < 200; round++)
        {
            var outcomes = random.Next(1, 7);
            var (first, second) = (Law(outcomes), Law(outcomes));
            var size = new Rational(random.Next(0, 13), 12);

            var test = NeymanPearson.MostPowerful(first, second, size);

            double[][] limits =
            [
                [.. first.Select(AsDouble)],
                .. Enumerable.Range(0, outcomes).Select(own => Enumerable.Range(0, outcomes).Select(other => own == other ? 1.0 : 0.0).ToArray()),
            ];
            var best = SimplexSolver.Maximize(limits, [AsDouble(size), .. Enumerable.Repeat(1.0, outcomes)], [.. second.Select(AsDouble)]);

            Assert.Equal(best.Objective, AsDouble(test.Power), 1e-12);
            Assert.True(test.Size <= size);
            Assert.All(test.Rejections, chance => Assert.True(chance >= Rational.Identity && chance <= Rational.One));
        }

        // Some chances are 0, under one law or under both.
        Rational[] Law(int outcomes)
        {
            int[] weights = [.. Enumerable.Range(0, outcomes).Select(_ => random.Next(0, 5))];
            weights[random.Next(outcomes)]++;

            return [.. weights.Select(weight => new Rational(weight, weights.Sum()))];
        }

        static double AsDouble(Rational value) => (double)value.Numerator / (double)value.Denominator;
    }

    [Fact]
    public void MostPowerful_RefusesWhatIsNoLaw()
    {
        Rational[] half = [new(1, 2), new(1, 2)];

        Assert.Throws<ArgumentException>(() => NeymanPearson.MostPowerful(half, [1], 0));
        Assert.Throws<ArgumentException>(() => NeymanPearson.MostPowerful(half, [new(1, 2), new(1, 3)], 0));
        Assert.Throws<ArgumentException>(() => NeymanPearson.MostPowerful([2, -1], half, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => NeymanPearson.MostPowerful(half, half, 2));
    }
}
