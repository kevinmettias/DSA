using DSAExperimentation.Mechanisms.Allocation;

namespace DSAExperimentation.Tests.Mechanisms.Allocation;

// A differential test of the contiguous strategies (the review's allocation family): a seeded stream
// of requests and releases - of runs the model holds, of pairs that may or may not name one, and of
// free-count questions - must answer exactly as a model of the stated rules: the free runs are the
// maximal stretches of unallocated identities; first-fit takes the earliest run long enough and
// best-fit the smallest such run, the earlier start on a length tie; a release succeeds only for the
// start and length a request was given, and the neighbours merge again.
public sealed partial class ContiguousAllocatorModelTests
{
    private const int Capacity = 8;

    private const int OpCount = 300;

    [Fact]
    public void FirstFit_AgreesWithItsModel() =>
        AssertDifferential(
            new FirstFitContiguousAllocator(Capacity),
            new ContiguousModel(Capacity, Fit.First),
            seed: 31415);

    [Fact]
    public void BestFit_AgreesWithItsModel() =>
        AssertDifferential(
            new BestFitContiguousAllocator(Capacity),
            new ContiguousModel(Capacity, Fit.Best),
            seed: 27182);

    private static void AssertDifferential(IContiguousAllocator allocator, ContiguousModel model, int seed)
    {
        var random = new Random(seed);

        for (var op = 0; op < OpCount; op++)
        {
            switch (random.Next(0, 4))
            {
                case 0:
                    Allocate(allocator, model, random.Next(1, 6));
                    break;
                case 1:
                    ReleaseKnownRun(allocator, model, random);
                    break;
                case 2:
                    Release(allocator, model, random.Next(Capacity), random.Next(1, 6));
                    break;
                default:
                    Assert.Equal(model.FreeCount, allocator.FreeCount);
                    break;
            }
        }
    }

    private static void Allocate(IContiguousAllocator allocator, ContiguousModel model, int length)
    {
        var modelAllocated = model.TryAllocate(length, out var expectedStart);
        var allocatorAllocated = allocator.TryAllocate(length, out var actualStart);

        Assert.Equal(modelAllocated, allocatorAllocated);

        if (modelAllocated)
        {
            Assert.Equal(expectedStart, actualStart);
        }
    }

    private static void ReleaseKnownRun(IContiguousAllocator allocator, ContiguousModel model, Random random)
    {
        if (model.TryHeldRun(random.Next(model.Count), out var start, out var length) == false)
        {
            return;
        }

        Release(allocator, model, start, length);
    }

    private static void Release(IContiguousAllocator allocator, ContiguousModel model, int start, int length) =>
        Assert.Equal(model.TryRelease(start, length), allocator.TryRelease(start, length));

    private enum Fit
    {
        First,
        Best,
    }

    private sealed class ContiguousModel(int capacity, Fit fit)
    {
        private readonly bool[] _allocated = new bool[capacity];
        private readonly Dictionary<int, int> _lengthByStart = [];
        private readonly int _capacity = capacity;
        private readonly Fit _fit = fit;

        public int FreeCount => _capacity - _lengthByStart.Values.Sum();

        public int Count => _lengthByStart.Count;

        public bool TryAllocate(int length, out int start)
        {
            var chosen = Choose(length);

            if (chosen < 0)
            {
                start = 0;
                return false;
            }

            start = chosen;

            for (var offset = 0; offset < length; offset++)
            {
                _allocated[start + offset] = true;
            }

            _lengthByStart[start] = length;
            return true;
        }

        public bool TryRelease(int start, int length)
        {
            if (!_lengthByStart.TryGetValue(start, out var held) || held != length)
            {
                return false;
            }

            _lengthByStart.Remove(start);

            for (var offset = 0; offset < length; offset++)
            {
                _allocated[start + offset] = false;
            }

            return true;
        }

        public bool TryHeldRun(int index, out int start, out int length)
        {
            if (index >= _lengthByStart.Count)
            {
                start = 0;
                length = 0;
                return false;
            }

            var entry = _lengthByStart.ElementAt(index);
            start = entry.Key;
            length = entry.Value;
            return true;
        }

        // The first or best free run long enough, earlier start on a length tie.
        private int Choose(int length)
        {
            var bestStart = -1;
            var bestLength = int.MaxValue;

            for (var candidate = 0; candidate < _capacity; candidate++)
            {
                // Only a run's first identity names the run; a later candidate would offer the
                // run's tail as if it were a smaller run starting there.
                if (candidate > 0 && !_allocated[candidate - 1])
                {
                    continue;
                }

                var runLength = RunLengthAt(candidate);

                if (runLength < length)
                {
                    continue;
                }

                if (_fit == Fit.First)
                {
                    return candidate;
                }

                if (runLength < bestLength)
                {
                    bestStart = candidate;
                    bestLength = runLength;
                }
            }

            return bestStart;
        }

        // The maximal free run starting exactly at the candidate, or zero when it is allocated.
        private int RunLengthAt(int candidate)
        {
            if (_allocated[candidate])
            {
                return 0;
            }

            var length = 0;

            while (candidate + length < _capacity && !_allocated[candidate + length])
            {
                length++;
            }

            return length;
        }
    }
}
