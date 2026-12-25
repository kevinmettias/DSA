using DSAExperimentation.Transitions.Allocation.Arenas;

namespace DSAExperimentation.Tests.Transitions.Allocation.Arenas;

// Three spawns, a despawn and a spawn into the freed slot: every step reads the picked live entity and advances it, so
// the checksum counts each read value and every earlier advance - 10, 20, 11, then 30 once the despawn swaps the last
// handle into the first place, then 40 - the same whichever slots the arena chose.
public sealed partial class ArenaReadingsTests
{
    [Fact]
    public void ChecksumOf_SpawnsAndADespawn_SumsTheValuesRead() =>
        Assert.Equal(
            111L,
            ArenaReadings.ChecksumOf(new FreeListArena<int>(), [(10, 0), (20, 1), (30, 0), (null, 0), (40, 2)]));
}
