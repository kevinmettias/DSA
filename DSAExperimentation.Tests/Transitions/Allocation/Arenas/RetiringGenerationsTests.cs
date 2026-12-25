using DSAExperimentation.Transitions.Allocation.Arenas;

namespace DSAExperimentation.Tests.Transitions.Allocation.Arenas;

// The retiring generation rule: it starts at generation 1 and steps by one, and at int.MaxValue it refuses, keeping the
// generation it was given, so the arena retires the slot.
public sealed partial class RetiringGenerationsTests
{
    [Fact]
    public void First_IsOne() => Assert.Equal(1, RetiringGenerations.First);

    [Fact]
    public void TryAdvance_AnOrdinaryGeneration_IsTheNextOne() =>
        Assert.Equal((true, 8), (RetiringGenerations.TryAdvance(7, out var next), next));

    [Fact]
    public void TryAdvance_AtIntMaxValue_RefusesAndKeepsTheGeneration() =>
        Assert.Equal((false, int.MaxValue), (RetiringGenerations.TryAdvance(int.MaxValue, out var next), next));
}
