using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class ShorsAlgorithmTests
{
[Fact]
    public void ShorsAlgorithm_FindsOrdersAndFactorsSmallComposites()
    {
        Assert.Equal(4, ShorsAlgorithm.FindOrder(7, 15));
        Assert.Equal(6, ShorsAlgorithm.FindOrder(2, 9));

        var fifteen = ShorsAlgorithm.Factor(15);
        Assert.NotNull(fifteen);
        Assert.Equal(15, fifteen!.Value.First * fifteen.Value.Second);
        Assert.True(fifteen.Value.First is 3 or 5);

        var twentyOne = ShorsAlgorithm.Factor(21);
        Assert.NotNull(twentyOne);
        Assert.Equal(21, twentyOne!.Value.First * twentyOne.Value.Second);
    }
}
