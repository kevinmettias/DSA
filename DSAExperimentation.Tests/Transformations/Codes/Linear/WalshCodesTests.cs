using DSAExperimentation.Transformations.Codes.Linear;

namespace DSAExperimentation.Tests.Transformations.Codes.Linear;

public sealed class WalshCodesTests
{
    [Fact]
    public void WalshCodes_AreOrthogonalAndSeparateCdmaUsers()
    {
        var hadamard = WalshCodes.Hadamard(4);
        Assert.True(WalshCodes.IsOrthogonal(hadamard));

        var userOne = WalshCodes.Spread(hadamard[0], [0, 1]);
        var userTwo = WalshCodes.Spread(hadamard[1], [1, 1]);
        var superposed = userOne.Zip(userTwo, (first, second) => first + second).ToArray();

        Assert.Equal([0, 1], WalshCodes.Despread(hadamard[0], superposed));
        Assert.Equal([1, 1], WalshCodes.Despread(hadamard[1], superposed));
        Assert.Equal([0, 1], WalshCodes.Despread(hadamard[0], userOne));
    }
}
