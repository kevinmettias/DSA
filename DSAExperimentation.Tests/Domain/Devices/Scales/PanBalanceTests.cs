using DSAExperimentation.Domain.Devices.Scales;

namespace DSAExperimentation.Tests.Domain.Devices.Scales;

public sealed partial class PanBalanceTests
{
    [Theory]
    [InlineData(new[] { 3, 4 }, new[] { 7 }, WeighingOutcome.Level)]
    [InlineData(new[] { 3, 5 }, new[] { 7 }, WeighingOutcome.LeftHeavier)]
    [InlineData(new int[0], new[] { 1 }, WeighingOutcome.RightHeavier)]
    [InlineData(new int[0], new int[0], WeighingOutcome.Level)]
    public void Weigh_TwoPans_ComparesTheirTotals(int[] left, int[] right, WeighingOutcome outcome) =>
        Assert.Equal(outcome, PanBalance.Weigh<int>(left, right));
}
