using DSAExperimentation.Transitions.Allocation.Arenas;

namespace DSAExperimentation.Tests.Transitions.Allocation.Arenas;

// The arena laws over IGenerationalArena (program S), run by every arm: a seeded stream of insertions, reads, writes and
// removals through live and stale handles answers exactly as a dictionary model - a handle resolves exactly while its
// value is held, reads what was last written through it, and goes stale for good at its removal, even once its slot is
// reused - and a handle from another arena resolves in none.
public abstract class GenerationalArenaLawTests<TArena>
    where TArena : IGenerationalArena<int>
{
    private const int OpCount = 600;
    private const int Seed = 4111;

    [Fact]
    public void Steps_ASeededStream_AnswerAsTheHandleModel()
    {
        var model = new HandleModel(Create(), new Random(Seed));

        for (var op = 0; op < OpCount; op++)
        {
            model.Step(op);
        }

        model.AssertEveryHandle();
    }

    [Fact]
    public void Contains_AHandleFromAnotherArena_IsFalse()
    {
        Create().TryInsert(1, out var handle);

        Assert.False(Create().Contains(handle));
    }

    protected abstract TArena Create();

    // The arena under test beside the handles it should hold: the live ones with their last values, and the stale ones.
    private sealed class HandleModel(TArena arena, Random random)
    {
        private const int Kinds = 4;

        private readonly Dictionary<ArenaHandle, int> _live = [];
        private readonly List<ArenaHandle> _stale = [];

        // One step of the stream, its kind drawn: an insertion, a removal, a write, or a check of every handle.
        public void Step(int value)
        {
            switch (random.Next(Kinds))
            {
                case 0:
                    Insert(value);
                    break;
                case 1:
                    RemoveOne();
                    break;
                case 2:
                    WriteOne(value);
                    break;
                default:
                    AssertEveryHandle();
                    break;
            }
        }

        public void AssertEveryHandle()
        {
            Assert.Equal(_live.Count, arena.Count);

            foreach (var (handle, value) in _live)
            {
                Assert.Equal((true, value), (arena.TryGet(handle, out var read), read));
            }

            foreach (var handle in _stale)
            {
                Assert.Equal((false, false), (arena.Contains(handle), arena.TrySet(handle, 0)));
            }
        }

        private void Insert(int value)
        {
            Assert.True(arena.TryInsert(value, out var handle));
            Assert.False(_live.ContainsKey(handle));
            _live[handle] = value;
        }

        private void RemoveOne()
        {
            if (_live.Count == 0)
            {
                return;
            }

            var handle = _live.Keys.ElementAt(random.Next(_live.Count));
            Assert.True(arena.Remove(handle));
            Assert.False(arena.Remove(handle));
            _live.Remove(handle);
            _stale.Add(handle);
        }

        private void WriteOne(int value)
        {
            if (_live.Count == 0)
            {
                return;
            }

            var handle = _live.Keys.ElementAt(random.Next(_live.Count));
            Assert.True(arena.TrySet(handle, value));
            _live[handle] = value;
        }
    }
}
