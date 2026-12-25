using DSAExperimentation.Domain.Science.Economics;

namespace DSAExperimentation.Tests.Domain.Science.Economics;

public sealed class OrderQuantityTests
{
    [Fact]
    public void Economic_OfAnOrder_MakesOrderingCostAsMuchAsStoring()
    {
        var size = OrderQuantity.Economic(1000.0, 2.0, 10.0);

        Assert.Equal(20.0, size, 12);
        Assert.Equal(1000.0 / size * 2.0, size / 2.0 * 10.0, 9);
    }
}
