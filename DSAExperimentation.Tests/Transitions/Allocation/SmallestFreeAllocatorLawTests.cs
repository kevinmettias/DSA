using DSAExperimentation.Transitions.Allocation;

namespace DSAExperimentation.Tests.Transitions.Allocation;

// The smallest-free laws over ISmallestFreeAllocator (program S), run by every arm: seeded streams of allocations and of
// releases of held, released and never-issued numbers answer exactly as a sorted-set model of the rule - an allocation
// hands out the smallest number not held, from the first upward, and a release succeeds exactly for a number issued and
// still held. The universe ends at int.MaxValue, where an allocation refuses instead of wrapping (the 2026-12-09 review),
// and starts at a first number of 0 or more.
public abstract class SmallestFreeAllocatorLawTests<TAllocator>
    where TAllocator : ISmallestFreeAllocator
{
    private const int Streams = 40;
    private const int StepsPerStream = 300;
    private const int LargestFirst = 5;
    private const int StrayReach = 3;
    private const int Seed = 1845;

    [Fact]
    public void Steps_SeededStreams_AnswerAsTheSmallestFreeModel()
    {
        var random = new Random(Seed);

        for (var stream = 0; stream < Streams; stream++)
        {
            var first = random.Next(LargestFirst);
            AssertStreamAnswersAsModel(Create(first), first, random);
        }
    }

    [Fact]
    public void TryRelease_TheSameNumberTwice_RefusesTheSecond()
    {
        var allocator = Create(0);
        allocator.TryAllocate(out var number);

        Assert.True(allocator.TryRelease(number));
        Assert.False(allocator.TryRelease(number));
    }

    [Fact]
    public void TryAllocate_PastTheLargestInt_RefusesUntilANumberIsReleased()
    {
        var allocator = Create(int.MaxValue - 1);
        allocator.TryAllocate(out var nextToLast);
        allocator.TryAllocate(out var last);

        Assert.Equal((int.MaxValue - 1, int.MaxValue), (nextToLast, last));
        Assert.Equal((false, 0), (allocator.TryAllocate(out var refused), refused));
        Assert.True(allocator.TryRelease(int.MaxValue));
        Assert.Equal((true, int.MaxValue), (allocator.TryAllocate(out var again), again));
    }

    [Fact]
    public void Create_ANegativeFirstNumber_Throws() => Assert.Throws<ArgumentOutOfRangeException>(() => Create(-1));

    protected abstract TAllocator Create(int first);

    private static void AssertStreamAnswersAsModel(TAllocator allocator, int first, Random random)
    {
        var model = new SmallestFreeModel(first);

        for (var step = 0; step < StepsPerStream; step++)
        {
            if (random.Next(2) == 0)
            {
                Assert.True(allocator.TryAllocate(out var number));
                Assert.Equal(model.Allocate(), number);
                continue;
            }

            var candidate = first - 1 + random.Next(model.NextFresh - first + StrayReach);
            Assert.Equal(model.TryRelease(candidate), allocator.TryRelease(candidate));
        }
    }

    // The rule as a counter and a sorted set: the counter stands for the never-issued numbers above it, the set for the
    // released numbers below it, and the smallest free number is the set's least or the counter.
    private sealed class SmallestFreeModel(int first)
    {
        private readonly SortedSet<int> _released = [];
        private readonly int _first = first;

        public int NextFresh { get; private set; } = first;

        public int Allocate()
        {
            if (_released.Count == 0)
            {
                return NextFresh++;
            }

            var least = _released.Min;
            _released.Remove(least);
            return least;
        }

        public bool TryRelease(int number)
        {
            var issued = number >= _first && number < NextFresh;

            return issued && _released.Add(number);
        }
    }
}
