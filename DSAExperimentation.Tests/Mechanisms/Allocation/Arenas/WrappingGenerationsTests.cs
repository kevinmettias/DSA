using DSAExperimentation.Mechanisms.Allocation.Arenas;

namespace DSAExperimentation.Tests.Mechanisms.Allocation.Arenas;

// The wrapping generation rule: it starts at generation 1, steps by one, and goes back to the first at int.MaxValue.
public sealed partial class WrappingGenerationsTests
{
    [Fact]
    public void First_IsOne() => Assert.Equal(1, WrappingGenerations.First);

    [Fact]
    public void TryAdvance_AtIntMaxValue_WrapsToTheFirst() =>
        Assert.Equal((true, 1), (WrappingGenerations.TryAdvance(int.MaxValue, out var next), next));
}
