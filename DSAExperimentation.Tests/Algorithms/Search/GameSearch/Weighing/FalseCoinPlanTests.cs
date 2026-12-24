using DSAExperimentation.Algorithms.Search.GameSearch.Weighing;
using DSAExperimentation.Domain.Devices.Scales;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.Weighing;

// Dyson's theorem (Mathematical Gazette 30, 1946): w weighings find a false coin and which way it is
// false among 3 to (3^w - 3) / 2 coins, and with a good coin to hand among one more.
public sealed partial class FalseCoinPlanTests
{
    private const int TwoWeighings = 2;
    private const int ThreeWeighings = 3;
    private const int Most = 4;

    [Fact]
    public void Fewest_CoinsAlone_IsDysonsNumber()
    {
        var plan = new FalseCoinPlan();

        for (var coins = 3; coins <= 14; coins++)
        {
            var expected = coins <= 3 ? TwoWeighings : coins <= 12 ? ThreeWeighings : Most;
            Assert.Equal(expected, plan.Fewest(new(coins, 0, 0, 0), Most));
        }

        Assert.Equal(-1, plan.Fewest(new(2, 0, 0, 0), Most));
    }

    [Fact]
    public void Fewest_WithAGoodCoin_DoesForOneMore()
    {
        var plan = new FalseCoinPlan();

        Assert.Equal(1, plan.Fewest(new(1, 0, 0, 1), Most));
        Assert.Equal(TwoWeighings, plan.Fewest(new(4, 0, 0, 1), Most));
        Assert.Equal(ThreeWeighings, plan.Fewest(new(13, 0, 0, 1), Most));
        Assert.Equal(Most, plan.Fewest(new(14, 0, 0, 1), Most));
    }

    [Fact]
    public void Fewest_WhichWayIsKnown_IsTheLogarithmToBaseThree()
    {
        var plan = new FalseCoinPlan();

        Assert.Equal(0, plan.Fewest(new(0, 1, 0, 0), Most));
        Assert.Equal(TwoWeighings, plan.Fewest(new(0, 9, 0, 0), Most));
        Assert.Equal(ThreeWeighings, plan.Fewest(new(0, 10, 0, 0), Most));
        Assert.Equal(ThreeWeighings, plan.Fewest(new(0, 27, 0, 0), Most));
    }

    [Fact]
    public void TryFirst_TwelveCoins_FollowedOnABalanceFindsEveryFalseCoin()
    {
        var plan = new FalseCoinPlan();

        for (var falseCoin = 0; falseCoin < 12; falseCoin++)
        {
            foreach (var weight in (int[])[9, 11])
            {
                var weights = Enumerable.Repeat(10, 12).ToArray();
                weights[falseCoin] = weight;

                Assert.Equal((falseCoin, weight > 10), Follow(plan, weights));
            }
        }
    }

    // Weighs real coins by the plan and returns the one it names and whether it is heavy.
    private static (int Coin, bool IsHeavy) Follow(FalseCoinPlan plan, int[] weights)
    {
        var kinds = new List<int>[] { [.. Enumerable.Range(0, weights.Length)], [], [], [] };

        for (var weighings = ThreeWeighings; weighings > 0; weighings--)
        {
            var known = new CoinSuspicion(kinds[0].Count, kinds[1].Count, kinds[2].Count, kinds[3].Count);

            if (!plan.TryFirst(known, weighings, out var left, out var right))
            {
                break;
            }

            var pans = new[] { Take(kinds, left), Take(kinds, right) };
            var outcome = PanBalance.Weigh<int>(WeightsOf(pans[0], weights), WeightsOf(pans[1], weights));
            kinds = Sort(kinds, pans, outcome);
            Assert.Equal(FalseCoinPlan.After(known, left, right, outcome), new(kinds[0].Count, kinds[1].Count, kinds[2].Count, kinds[3].Count));
        }

        Assert.Equal(1, kinds[1].Count + kinds[2].Count);
        Assert.Empty(kinds[0]);

        return kinds[1].Count == 1 ? (kinds[1][0], true) : (kinds[2][0], false);
    }

    // Takes the load's coins of each kind out of the piles.
    private static List<int>[] Take(List<int>[] kinds, PanLoad load)
    {
        int[] counts = [load.Either, load.Heavy, load.Light, load.Good];
        var taken = kinds.Select((kind, index) => kind.Take(counts[index]).ToList()).ToArray();

        for (var kind = 0; kind < kinds.Length; kind++)
        {
            kinds[kind].RemoveRange(0, counts[kind]);
        }

        return taken;
    }

    private static int[] WeightsOf(List<int>[] pan, int[] weights) => [.. pan.SelectMany(kind => kind).Select(coin => weights[coin])];

    // What each coin may still be: a coin off the pans is good once they tip, and one on them once level.
    private static List<int>[] Sort(List<int>[] off, List<int>[][] pans, WeighingOutcome outcome)
    {
        if (outcome == WeighingOutcome.Level)
        {
            return [off[0], off[1], off[2], [.. off[3], .. pans.SelectMany(pan => pan).SelectMany(kind => kind)]];
        }

        var (down, up) = outcome == WeighingOutcome.LeftHeavier ? (pans[0], pans[1]) : (pans[1], pans[0]);

        return
        [
            [],
            [.. down[0], .. down[1]],
            [.. up[0], .. up[2]],
            [.. off.SelectMany(kind => kind), .. down[2], .. down[3], .. up[1], .. up[3]],
        ];
    }
}
