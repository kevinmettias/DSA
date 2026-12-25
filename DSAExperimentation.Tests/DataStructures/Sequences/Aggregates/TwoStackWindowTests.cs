using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Tests.Operations.Fixtures;
using DSAExperimentation.Values.Numbers;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Aggregates;

// TwoStackWindow, two stacks under addition, a window sum: each member once; the sliding-window contract suite holds the laws under maximum.
public sealed partial class TwoStackWindowTests
{
    [Fact]
    public void Push_ThenTryPeek_CombinesEveryKey()
    {
        var window = new TwoStackWindow<int, Addition<int>>();
        window.Push(0, 2);
        window.Push(1, 5);

        Assert.True(window.TryPeek(out var sum) && sum == 7);
    }

    [Fact]
    public void EvictBefore_DropsOnlyEarlierPositions()
    {
        var window = new TwoStackWindow<int, Addition<int>>();
        window.Push(0, 2);
        window.Push(1, 5);
        window.Push(1, 1);
        window.EvictBefore(1);

        Assert.True(window.TryPeek(out var sum) && sum == 6);
    }

    // Keys from 1e-7 to 1e6 of either sign, against the fraction each double stands for. A window that subtracted an
    // evicted key would keep the error of the largest key it ever held, which is far outside the bound of the ones left.
    [Fact]
    public void TryPeek_OverDoubles_StaysWithinTheBoundOfTheKeysInTheWindow()
    {
        const int width = 9;
        var random = new Random(12);
        var window = new TwoStackWindow<double, FloatingAddition<double>>();
        List<double> keys = [];
        var rounded = 0;

        for (var position = 0; position < 2_000; position++)
        {
            keys.Add((random.NextDouble() - 0.5) * Math.Pow(10, random.Next(-6, 7)));
            window.Push(position, keys[^1]);
            window.EvictBefore(position - width + 1);
            var inside = keys.TakeLast(width).ToList();
            var exact = inside.Aggregate(Rational.Identity, (sum, key) => sum + ExactNumbers.Of(key));
            var bound = RoundingError.Accumulated(FloatingAddition<double>.CombineRoundoff, width - 1) * inside.Sum(Math.Abs);

            Assert.True(window.TryPeek(out var sum));
            var error = ExactNumbers.Distance(ExactNumbers.Of(sum), exact);
            Assert.True(error <= bound, $"{error} is more than {bound} at {position}.");
            rounded += error > 0 ? 1 : 0;
        }

        Assert.True(rounded > 0, "some window should have been rounded, or this shows nothing");
    }

    [Fact]
    public void TryPeek_AnEmptyWindow_IsFalse() => Assert.False(new TwoStackWindow<int, Addition<int>>().TryPeek(out _));
}
