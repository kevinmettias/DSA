using DSAExperimentation.DataStructures.Sequences.Circular;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Circular;

public sealed partial class UnboundedCapacityTests
{
    [Fact]
    public void IsFullAt_AnyCount_ReturnsFalse() => Assert.False(default(UnboundedCapacity).IsFullAt(int.MaxValue));
}
