using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class RaoBlackwellTests
{
    // The first of some tosses estimates the chance of heads with variance p(1-p). Given the number of heads it becomes their
    // share, with variance p(1-p)/n.
    [Fact]
    public void Improve_TheFirstToss_GivesTheShareOfHeads()
    {
        const int Tosses = 6;
        var family = Coins(Tosses, [new(1, 3), new(3, 10), new(4, 5)]);
        int[] heads = [.. Enumerable.Range(0, 1 << Tosses).Select(tosses => BitOperations.PopCount((uint)tosses))];
        Rational[] first = [.. Enumerable.Range(0, 1 << Tosses).Select(tosses => (Rational)(tosses & 1))];

        var improved = RaoBlackwell.Improve(family, heads, first);

        Assert.Equal(heads.Select(count => new Rational(count, Tosses)), improved);
        Assert.Equal((new(3, 10), new(21, 100)), RaoBlackwell.Moments(family[1], first));
        Assert.Equal((new(3, 10), new(7, 200)), RaoBlackwell.Moments(family[1], improved));
    }

    // Three different serial numbers are drawn out of N. Twice the mean less 1 is N on average. Given the largest number m it
    // becomes m + m/3 - 1, the estimate that was made of the number of tanks. The largest number is complete, so nothing better
    // is right on average.
    [Fact]
    public void Improve_AnEstimateOfHowManySerialNumbersThereAre_UsesTheLargest()
    {
        const int Most = 9;
        int[][] draws =
        [
            .. from first in Enumerable.Range(1, Most)
               from second in Enumerable.Range(first + 1, Most - first)
               from third in Enumerable.Range(second + 1, Most - second)
               select new[] { first, second, third },
        ];
        Rational[][] family = [.. Enumerable.Range(3, Most - 2).Select(count => draws.Select(draw => draw[2] <= count ? new Rational(6, count * (count - 1) * (count - 2)) : 0).ToArray())];
        int[] largest = [.. draws.Select(draw => draw[2])];
        Rational[] byMean = [.. draws.Select(draw => new Rational((2 * draw.Sum()) - 3, 3))];

        var improved = RaoBlackwell.Improve(family, largest, byMean);

        Assert.Equal(largest.Select(number => new Rational(4 * number, 3) - 1), improved);
        Assert.True(RaoBlackwell.IsComplete(family, largest));
        Assert.All(family.Index(), member =>
        {
            var (before, after) = (RaoBlackwell.Moments(member.Item, byMean), RaoBlackwell.Moments(member.Item, improved));

            Assert.Equal(((Rational)(member.Index + 3), (Rational)(member.Index + 3)), (before.Mean, after.Mean));
            Assert.True(after.Variance <= before.Variance);
        });
    }

    // Two estimates that are right on average for every coin become the same one, as the number of heads is complete when there
    // are more coins than tosses. The tosses in their order are sufficient too, but keep more than is needed, and are not.
    [Fact]
    public void Improve_ByACompleteStatistic_LeavesOneEstimate()
    {
        const int Tosses = 3;
        Rational[][] family = Coins(Tosses, [new(1, 5), new(2, 5), new(3, 5), new(4, 5)]);
        int[] heads = [.. Enumerable.Range(0, 1 << Tosses).Select(tosses => BitOperations.PopCount((uint)tosses))];
        int[] order = [.. Enumerable.Range(0, 1 << Tosses)];
        Rational[] first = [.. order.Select(tosses => (Rational)(tosses & 1))];
        Rational[] mixed = [.. order.Select(tosses => ((tosses >> 1) & 1) + ((Rational)5 * ((tosses & 1) - ((tosses >> 2) & 1))))];

        Assert.True(RaoBlackwell.IsComplete(family, heads));
        Assert.Equal(RaoBlackwell.Improve(family, heads, first), RaoBlackwell.Improve(family, heads, mixed));

        Assert.True(RaoBlackwell.IsSufficient(family, order));
        Assert.False(RaoBlackwell.IsComplete(family, order));
        Assert.Equal(mixed, RaoBlackwell.Improve(family, order, mixed));

        // Three coins cannot tell apart all functions of a number from 0 to 3.
        Assert.False(RaoBlackwell.IsComplete(family[..3], heads));
    }

    [Fact]
    public void Improve_ByAStatisticThatLosesSomething_IsRefused()
    {
        var family = Coins(2, [new(1, 3), new(1, 2)]);
        int[] first = [0, 1, 0, 1];

        Assert.False(RaoBlackwell.IsSufficient(family, first));
        Assert.Throws<ArgumentException>(() => RaoBlackwell.Improve(family, first, [0, 0, 1, 1]));
        Assert.Throws<ArgumentException>(() => RaoBlackwell.IsSufficient(family, [0, 1]));
        Assert.Throws<ArgumentException>(() => RaoBlackwell.IsSufficient([[new(1, 2)]], [0]));
    }

    private static Rational[][] Coins(int tosses, Rational[] chances) =>
    [
        .. chances.Select(chance => Enumerable.Range(0, 1 << tosses).Select(outcome => Enumerable.Range(0, tosses)
            .Select(toss => (outcome >> toss & 1) == 1 ? chance : 1 - chance).Aggregate(Rational.One, Rational.Multiply)).ToArray()),
    ];
}
