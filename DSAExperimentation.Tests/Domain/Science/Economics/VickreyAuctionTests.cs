using DSAExperimentation.Domain.Science.Economics;

namespace DSAExperimentation.Tests.Domain.Science.Economics;

public sealed class VickreyAuctionTests
{
    [Fact]
    public void VickreyAuction_ChargesTheSecondPrice()
    {
        var (winner, payment) = VickreyAuction.Award([10.0, 20.0, 15.0]);
        Assert.Equal(1, winner);
        Assert.Equal(15.0, payment, 12);
        Assert.True(VickreyAuction.IsTruthfulDominant(20.0, 15.0, [0.0, 10.0, 14.0, 16.0, 25.0]));
    }

    [Fact]
    public void Award_EqualHighestBids_GoesToTheFirstAtItsOwnBid() =>
        Assert.Equal((1, 20.0), VickreyAuction.Award([10.0, 20.0, 20.0]));
}
