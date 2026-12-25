using DSAExperimentation.Domain.Science.Laws;
using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Tests.Domain.Science.Laws;

public sealed class QueuesTests
{
    [Fact]
    public void MeanLength_AtHalfOfTheService_IsOneCustomer()
    {
        var length = Queues.MeanLength(Units.Hertz, 2.0 * Units.Hertz);

        Assert.Equal(1.0, length, 12);
        Assert.Equal(1.0, length / Units.Hertz / Units.Second, 12);
        Assert.Throws<ArgumentOutOfRangeException>(() => Queues.MeanLength(Units.Hertz, Units.Hertz));
    }
}
