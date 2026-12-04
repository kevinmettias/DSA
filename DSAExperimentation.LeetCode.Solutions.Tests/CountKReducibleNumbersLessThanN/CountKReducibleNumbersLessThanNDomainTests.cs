using DSAExperimentation.LeetCode.Solutions.CountKReducibleNumbersLessThanN;

namespace DSAExperimentation.LeetCode.Solutions.Tests.CountKReducibleNumbersLessThanN;

public sealed partial class CountKReducibleNumbersLessThanNDomainTests
{
    [Fact]
    public void IsInDomain_AndTheRefusal_AgreeAroundTheBound()
    {
        var largest = CountKReducibleNumbersLessThanNSolution.LargestRepresentableBinaryLength;

        Assert.True(CountKReducibleNumbersLessThanNDomain.IsInDomain(new string('1', largest), 1));
        Assert.False(CountKReducibleNumbersLessThanNDomain.IsInDomain(new string('1', largest + 1), 1));
        Assert.Throws<ArgumentOutOfRangeException>(
            () => CountKReducibleNumbersLessThanNSolution.ParseBinaryDigits(new string('1', largest + 1)));
    }
}
