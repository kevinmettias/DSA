using DSAExperimentation.Relations.Orders.Preferences;

namespace DSAExperimentation.Tests.Relations.Orders.Preferences;

public sealed class DutchBookTests
{
    [Fact]
    public void DutchBook_DetectsIncoherentComplementPricesAndAcceptsCoherent()
    {
        bool[][] events =
        [
            [true, false],
            [false, true],
        ];

        Assert.True(DutchBook.HasSureLoss(events, [0.6, 0.6]));
        Assert.False(DutchBook.HasSureLoss(events, [0.3, 0.7]));
    }

    // The four events hold in three of the last four worlds each, so together they pay 3 there and 0 in the first
    // world, while three units of their union pay the same: the prices 4 * 0.4 and 3 * 0.5 cannot both be right.
    [Fact]
    public void HasSureLoss_WhenOnlyUnequalStakesLose_FindsThem()
    {
        bool[][] events =
        [
            [false, false, true, true, true],
            [false, true, false, true, true],
            [false, true, true, false, true],
            [false, true, true, true, false],
            [false, true, true, true, true],
        ];

        Assert.True(DutchBook.HasSureLoss(events, [0.4, 0.4, 0.4, 0.4, 0.5]));
        Assert.False(DutchBook.HasSureLoss(events, [0.375, 0.375, 0.375, 0.375, 0.5]));
    }

    // Prices read off a probability over the worlds never lose for sure (de Finetti).
    [Fact]
    public void HasSureLoss_ForPricesOfAProbability_IsFalse()
    {
        var random = new Random(20261224);

        for (var round = 0; round < 200; round++)
        {
            var weights = Enumerable.Range(0, random.Next(1, 6)).Select(_ => (double)random.Next(1, 9)).ToArray();
            var events = Enumerable.Range(0, random.Next(1, 6)).Select(_ => weights.Select(_ => random.Next(2) == 0).ToArray()).ToArray();
            var prices = events.Select(item => item.Zip(weights, (pays, weight) => pays ? weight : 0.0).Sum() / weights.Sum()).ToArray();

            Assert.False(DutchBook.HasSureLoss(events, prices));
        }
    }
}
