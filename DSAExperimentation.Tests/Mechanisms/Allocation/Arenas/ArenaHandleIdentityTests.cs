using DSAExperimentation.DataStructures.Capabilities.Properties;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.Mechanisms.Allocation.Arenas;
using SmallestFree = DSAExperimentation.Mechanisms.Allocation.SmallestFreeAllocator;

using StringArena = DSAExperimentation.Mechanisms.Allocation.Arenas.GenerationalArena<
    string, DSAExperimentation.Mechanisms.Allocation.SmallestFreeAllocator,
    DSAExperimentation.Mechanisms.Allocation.Arenas.WrappingGenerations>;

namespace DSAExperimentation.Tests.Mechanisms.Allocation.Arenas;

// Program B's identity cases composed across families (the review of cc92615f, its item 1 names the
// generational arenas): an arena's handles keying general property storage. A handle's identity is its
// slot and its generation - ArenaHandle's own record equality, StructuralIdentity - so state kept beside
// the arena for a removed value never reaches the value that reuses its slot, in a hashed map or set.
// Keyed by the slot alone, the same storage hands the old value's state to the new one: the dangling-
// index bug the generation exists to prevent, here in the storage rather than the arena. A handle is
// also scoped to its arena (B2): one arena never resolves another's handle, even at the same slot and
// generation, and the default handle resolves in none.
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

    [Fact]
    public void AnotherArenasHandle_AtTheSameSlotAndGeneration_ResolvesNowhere()
    {
        var first = new StringArena(new SmallestFree(0));
        var second = new StringArena(new SmallestFree(0));
        Assert.True(first.TryInsert("first's", out var firsts));
        Assert.True(second.TryInsert("second's", out var seconds));
        Assert.Equal((firsts.Index, firsts.Generation), (seconds.Index, seconds.Generation));
        Assert.NotEqual(firsts, seconds);

        Assert.False(second.TryGet(firsts, out _));
        Assert.False(second.Contains(firsts));
        Assert.False(second.TrySet(firsts, "overwritten"));
        Assert.False(second.Remove(firsts));
        Assert.True(second.TryGet(seconds, out var kept));
        Assert.Equal("second's", kept);
    }

    [Fact]
    public void AnotherDenseArenasHandle_ResolvesNowhere()
    {
        var first = new DenseGenerationalArena<string, SmallestFree>(new SmallestFree(0));
        var second = new DenseGenerationalArena<string, SmallestFree>(new SmallestFree(0));
        Assert.True(first.TryInsert("first's", out var firsts));
        Assert.True(second.TryInsert("second's", out _));

        Assert.False(second.TryGet(firsts, out _));
        Assert.False(second.Remove(firsts));
        Assert.Equal(1, second.Count);
    }

    [Fact]
    public void TheDefaultHandle_ResolvesInNoArena()
    {
        var arena = new StringArena(new SmallestFree(0));
        Assert.True(arena.TryInsert("held", out _));

        Assert.False(arena.TryGet(default, out _));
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
