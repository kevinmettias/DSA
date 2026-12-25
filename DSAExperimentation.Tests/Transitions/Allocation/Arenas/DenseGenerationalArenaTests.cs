using DSAExperimentation.Transitions.Allocation.Arenas;

using DenseArena = DSAExperimentation.Transitions.Allocation.Arenas.DenseGenerationalArena<
    string, DSAExperimentation.Transitions.Allocation.SmallestFreeAllocator>;
using SmallestFree = DSAExperimentation.Transitions.Allocation.SmallestFreeAllocator;

namespace DSAExperimentation.Tests.Transitions.Allocation.Arenas;

// The dense arena's two laws, checked after every random operation: it answers as a dictionary keyed by
// handle (removed handles stale for good), and its packed arrays are exactly the live values with each
// Handles[i] resolving to Values[i] - the packing moves values but never strands a handle.
public sealed class DenseGenerationalArenaTests
{
    private const int Operations = 3000;
    private const int OperationKinds = 4;
    private const int Seed = 2026;

    [Fact]
    public void DenseArena_UnderRandomOperations_StaysPackedAndAnswersAsADictionary()
    {
        var arena = new DenseArena(new SmallestFree(0));
        var model = new Dictionary<ArenaHandle, string>();
        var removed = new List<ArenaHandle>();
        var random = new Random(Seed);

        for (var operation = 0; operation < Operations; operation++)
        {
            var kind = model.Count == 0 ? 0 : random.Next(OperationKinds);
            var held = model.Count == 0 ? default : model.Keys.ElementAt(random.Next(model.Count));

            switch (kind)
            {
                case 0:
                    Assert.True(arena.TryInsert($"v{operation}", out var handle));
                    model[handle] = $"v{operation}";
                    break;
                case 1:
                    Assert.True(arena.TryGet(held, out var value));
                    Assert.Equal(model[held], value);
                    break;
                case 2:
                    Assert.True(arena.TrySet(held, $"w{operation}"));
                    model[held] = $"w{operation}";
                    break;
                default:
                    Assert.True(arena.Remove(held));
                    model.Remove(held);
                    removed.Add(held);
                    break;
            }

            AssertPacked(arena, model);
        }

        Assert.All(removed, stale => Assert.False(arena.Contains(stale)));
    }

    [Fact]
    public void Remove_TheLastPackedValue_LeavesTheRestInPlace()
    {
        var arena = new DenseArena(new SmallestFree(0));
        arena.TryInsert("a", out var a);
        arena.TryInsert("b", out var b);

        Assert.True(arena.Remove(b));

        Assert.Equal(["a"], arena.Values.ToArray());
        Assert.True(arena.TryGet(a, out var value));
        Assert.Equal("a", value);
    }

    [Fact]
    public void DenseGenerationalArena_ACallerScope_StampsEveryHandle()
    {
        var arena = new DenseArena(new SmallestFree(0), 7);
        arena.TryInsert("a", out var handle);

        Assert.Equal(7, handle.Scope);
    }

    [Fact]
    public void DenseGenerationalArena_ScopeZero_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new DenseArena(new SmallestFree(0), 0));

    private static void AssertPacked(DenseArena arena, Dictionary<ArenaHandle, string> model)
    {
        Assert.Equal(model.Count, arena.Count);
        Assert.Equal(model.Count, arena.Values.Length);
        Assert.Equal(model.Values.Order(), arena.Values.ToArray().Order());

        var values = arena.Values.ToArray();
        var handles = arena.Handles.ToArray();
        for (var position = 0; position < values.Length; position++)
        {
            Assert.True(arena.TryGet(handles[position], out var resolved));
            Assert.Equal(values[position], resolved);
        }
    }
}
