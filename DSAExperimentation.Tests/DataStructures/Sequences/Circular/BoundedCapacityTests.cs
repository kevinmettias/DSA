using DSAExperimentation.DataStructures.Sequences.Circular;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Circular;

public sealed partial class BoundedCapacityTests
{
    private const int Capacity = 3;

    [Fact]
    public void Constructor_CapacityBelowOne_ThrowsArgumentOutOfRangeException() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new BoundedCapacity(0));

    [Fact]
    public void Capacity_ReturnsTheBound() => Assert.Equal(Capacity, new BoundedCapacity(Capacity).Capacity);

    [Fact]
    public void IsFullAt_BelowTheBound_ReturnsFalse() => Assert.False(new BoundedCapacity(Capacity).IsFullAt(Capacity - 1));

    [Fact]
    public void IsFullAt_TheBound_ReturnsTrue() => Assert.True(new BoundedCapacity(Capacity).IsFullAt(Capacity));

    [Fact]
    public void Capacity_ByDefault_IsOne()
    {
        Assert.Equal(1, default(BoundedCapacity).Capacity);
        Assert.False(default(BoundedCapacity).IsFullAt(0));
        Assert.True(default(BoundedCapacity).IsFullAt(1));
    }
}
