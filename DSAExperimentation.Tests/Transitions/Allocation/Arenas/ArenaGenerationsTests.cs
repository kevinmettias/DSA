using DSAExperimentation.Transitions.Allocation.Arenas;

namespace DSAExperimentation.Tests.Transitions.Allocation.Arenas;

// The shared generation rule: a removal advances a generation by one, wrapping from int.MaxValue back to the first, and
// growing the generations starts each new slot at the first generation, leaving the earlier ones alone.
public sealed partial class ArenaGenerationsTests
{
    [Fact]
    public void After_AnOrdinaryGeneration_IsTheNextOne() => Assert.Equal(8, ArenaGenerations.After(7));

    [Fact]
    public void After_TheLargestGeneration_WrapsToTheFirst() => Assert.Equal(1, ArenaGenerations.After(int.MaxValue));

    [Fact]
    public void Grow_TwoSlotsLonger_StartsTheNewOnesAtTheFirst()
    {
        var generations = new[] { 5, 6 };
        ArenaGenerations.Grow(ref generations, 4, ArenaGenerations.First);

        Assert.Equal([5, 6, 1, 1], generations);
    }
}
