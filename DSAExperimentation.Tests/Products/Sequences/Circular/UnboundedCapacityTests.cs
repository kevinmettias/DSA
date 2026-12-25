using DSAExperimentation.Products.Sequences.Circular;

namespace DSAExperimentation.Tests.Products.Sequences.Circular;

public sealed partial class UnboundedCapacityTests
{
    [Fact]
    public void IsFullAt_AnyCount_ReturnsFalse() => Assert.False(default(UnboundedCapacity).IsFullAt(int.MaxValue));
}
