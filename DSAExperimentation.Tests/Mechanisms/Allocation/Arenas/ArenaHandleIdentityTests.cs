using DSAExperimentation.DataStructures.Capabilities.Properties;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.Mechanisms.Allocation.Arenas;
using SmallestFree = DSAExperimentation.Mechanisms.Allocation.SmallestFreeAllocator;

using StringArena = DSAExperimentation.Mechanisms.Allocation.Arenas.GenerationalArena<
    string, DSAExperimentation.Mechanisms.Allocation.SmallestFreeAllocator>;

namespace DSAExperimentation.Tests.Mechanisms.Allocation.Arenas;

// Program B's identity cases composed across families (the review of cc92615f, its item 1 names the
// generational arenas): an arena's handles keying general property storage. A handle's identity is its
// slot and its generation - ArenaHandle's own record equality, StructuralIdentity - so state kept beside
// the arena for a removed value never reaches the value that reuses its slot, in a hashed map or set.
// Keyed by the slot alone, the same storage hands the old value's state to the new one: the dangling-
// index bug the generation exists to prevent, here in the storage rather than the arena.
public sealed class ArenaHandleIdentityTests
{
    [Fact]
    public void PropertyMap_KeyedByHandle_KeepsARemovedValuesStateFromTheValueReusingItsSlot()
    {
        var (stale, fresh) = ReusedSlot();

        Assert.Equal((false, (string?)null), StateOf(new HashVertexMap<ArenaHandle, string>(), stale, fresh));
        Assert.Equal((false, (string?)null), StateOf(new HashVertexMap<ArenaHandle, string, StructuralIdentity<ArenaHandle>>(), stale, fresh));
    }

    [Fact]
    public void PropertyMap_KeyedBySlotAlone_LeaksTheRemovedValuesState()
    {
        var (stale, fresh) = ReusedSlot();

        Assert.Equal((true, "state of the removed value"), StateOf(new HashVertexMap<ArenaHandle, string, SlotOnlyIdentity>(), stale, fresh));
    }

    [Fact]
    public void PropertySet_KeyedByHandle_DoesNotCountTheReusingValueAsMarked()
    {
        var (stale, fresh) = ReusedSlot();
        IPropertySet<ArenaHandle> marked = new HashVertexSet<ArenaHandle>();
        marked.Add(stale);

        Assert.False(marked.Contains(fresh));
        Assert.True(marked.Contains(stale));
    }

    // A value inserted and removed, and another inserted into the slot it freed: the two handles share
    // the index and differ in generation.
    private static (ArenaHandle Stale, ArenaHandle Fresh) ReusedSlot()
    {
        var arena = new StringArena(new SmallestFree(0));
        Assert.True(arena.TryInsert("removed", out var stale));
        Assert.True(arena.Remove(stale));
        Assert.True(arena.TryInsert("reusing", out var fresh));
        Assert.Equal(stale.Index, fresh.Index);
        Assert.NotEqual(stale.Generation, fresh.Generation);
        Assert.False(arena.Contains(stale));

        return (stale, fresh);
    }

    // State recorded for the removed value's handle, then read through the general contract for the
    // handle of the value that reused the slot.
    private static (bool Found, string? Value) StateOf<TMap>(TMap map, ArenaHandle stale, ArenaHandle fresh)
        where TMap : struct, IPropertyMap<ArenaHandle, string>
    {
        map.Set(stale, "state of the removed value");
        var found = map.TryGetValue(fresh, out var value);

        return (found, found ? value : null);
    }

    // The identity an index into a reused array has: the slot, without its generation.
    private readonly struct SlotOnlyIdentity : IVertexIdentity<ArenaHandle>
    {
        public static bool Same(ArenaHandle left, ArenaHandle right) => left.Index == right.Index;

        public static int HashOf(ArenaHandle vertex) => vertex.Index;
    }
}
