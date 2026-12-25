using DSAExperimentation.Transitions.Allocation;

namespace DSAExperimentation.Tests.Transitions.Allocation;

// A differential test of the bounded allocation family (the review's allocation family): a seeded
// stream of allocations and releases of issued, released and never-issued identities must answer
// exactly as a model of the stated rule - the smallest free identity of a fixed pool, refusal once
// every identity is held, and refusal to take back an identity that was never issued or is released
// already.
public sealed partial class BoundedAllocatorModelTests
{
    private const int Capacity = 6;

    private const int OpCount = 300;

    [Fact]
    public void BoundedAllocator_AgreesWithItsModel()
    {
        var allocator = new BoundedAllocator(Capacity);
        var model = new AllocatorModel(Capacity);
        var random = new Random(67890);

        for (var op = 0; op < OpCount; op++)
        {
            if (random.Next(0, 2) == 0)
            {
                Assert.Equal(model.TryAllocate(out var expected), allocator.TryAllocate(out var actual));

                if (expected >= 0)
                {
                    Assert.Equal(expected, actual);
                }
            }
            else
            {
                var candidate = random.Next(-1, Capacity + 1);

                Assert.Equal(model.TryRelease(candidate), allocator.TryRelease(candidate));
            }
        }
    }

    // The rule as a counter and a sorted set: the counter names the never-issued identities, the set
    // the released ones, and the smallest free identity is the set's least or the counter until the
    // pool is exhausted, where allocation is refused.
    private sealed class AllocatorModel(int capacity)
    {
        private readonly SortedSet<int> _released = [];
        private readonly int _capacity = capacity;
        private int _nextFresh;

        public bool TryAllocate(out int number)
        {
            if (_released.Count > 0)
            {
                number = _released.Min;
                _released.Remove(number);
                return true;
            }

            if (_nextFresh < _capacity)
            {
                number = _nextFresh++;
                return true;
            }

            number = -1;
            return false;
        }

        public bool TryRelease(int number) =>
            number >= 0 && number < _nextFresh && _released.Add(number);
    }
}
