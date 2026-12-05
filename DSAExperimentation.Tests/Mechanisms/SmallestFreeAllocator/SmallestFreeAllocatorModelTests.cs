using Allocator = DSAExperimentation.Mechanisms.SmallestFreeAllocator.SmallestFreeAllocator;

namespace DSAExperimentation.Tests.Mechanisms.SmallestFreeAllocator;

// A differential test of the smallest-free allocator (the review's allocation family): a seeded stream
// of allocations and releases of issued, already-released and never-issued numbers must answer exactly
// as a model of the stated rule - always hand out the smallest number not currently held, starting at
// the first number and growing; a number is takeable back only when it was issued and is not released
// at the moment of the call.
public sealed partial class SmallestFreeAllocatorModelTests
{
    private const int First = 3;

    private const int OpCount = 300;

    [Fact]
    public void Allocator_AgreesWithItsModel()
    {
        var allocator = new Allocator(First);
        var model = new AllocatorModel(First);
        var random = new Random(112233);
        var nextFresh = First;

        for (var op = 0; op < OpCount; op++)
        {
            if (random.Next(0, 2) == 0)
            {
                var allocated = allocator.Allocate();

                Assert.Equal(model.Allocate(), allocated);
                nextFresh = Math.Max(nextFresh, allocated + 1);
            }
            else
            {
                var candidate = First - 1 + random.Next(0, nextFresh - First + 3);

                Assert.Equal(model.TryRelease(candidate), allocator.TryRelease(candidate));
            }
        }
    }

    // The rule as a counter and a sorted set: the counter stands for the never-issued numbers above
    // it, the set for the released numbers below it, and the smallest free number is the set's least
    // or the counter.
    private sealed class AllocatorModel(int first)
    {
        private readonly SortedSet<int> _released = [];
        private readonly int _first = first;
        private int _nextFresh = first;

        public int Allocate()
        {
            if (_released.Count > 0)
            {
                var released = _released.Min;
                _released.Remove(released);
                return released;
            }

            return _nextFresh++;
        }

        public bool TryRelease(int number)
        {
            var issued = number >= _first && number < _nextFresh;

            if (!issued || !_released.Add(number))
            {
                return false;
            }

            return true;
        }
    }
}
