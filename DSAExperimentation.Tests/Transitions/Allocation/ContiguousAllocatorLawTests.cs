using DSAExperimentation.Transitions.Allocation;

namespace DSAExperimentation.Tests.Transitions.Allocation;

// The contiguous laws over IContiguousAllocator (the review's allocation family; program S), run by every arm under the
// rule its type states: a seeded stream of requests and releases - of runs the model holds, of pairs that may or may not
// name one, and of free-count questions - must answer exactly as a model of the stated rules: the free runs are the
// maximal stretches of unallocated identities; first-fit takes the earliest run long enough and best-fit the smallest
// such run, the earlier start on a length tie; a release succeeds only for the start and length a request was given, and
// the neighbours merge again. Two universes: a small one that fills and refuses often, and a larger one that fragments.
//
// The rule is read from the contract the arm's type states - IFirstFitContiguousAllocator or IBestFitContiguousAllocator
// (the 2026-12-09 review) - not declared beside it, so a configuration cannot be checked against a rule its type does
// not promise its consumers.
public abstract class ContiguousAllocatorLawTests<TAllocator>
    where TAllocator : IContiguousAllocator
{
    private const int SmallCapacity = 8;
    private const int LargeCapacity = 64;
    private const int OpCount = 300;
    private const int LongestRequest = 6;
    private const int SmallSeed = 31415;
    private const int LargeSeed = 27182;

    // The selection rule an arm's type states.
    private enum Fit
    {
        First,
        Best,
    }

    [Fact]
    public void Type_StatesExactlyOneSelectionRule() => Assert.NotEqual(IsFirstFit, IsBestFit);

    [Fact]
    public void Steps_ASmallUniverse_AnswerAsTheRuleModel() => AssertDifferential(SmallCapacity, SmallSeed);

    [Fact]
    public void Steps_ALargerUniverse_AnswerAsTheRuleModel() => AssertDifferential(LargeCapacity, LargeSeed);

    protected abstract TAllocator Create(int capacity);

    private static bool IsFirstFit => typeof(TAllocator).IsAssignableTo(typeof(IFirstFitContiguousAllocator));

    private static bool IsBestFit => typeof(TAllocator).IsAssignableTo(typeof(IBestFitContiguousAllocator));

    private void AssertDifferential(int capacity, int seed)
    {
        var allocator = Create(capacity);
        var model = new ContiguousModel(capacity, IsBestFit ? Fit.Best : Fit.First);
        var random = new Random(seed);

        for (var op = 0; op < OpCount; op++)
        {
            switch (random.Next(0, 4))
            {
                case 0:
                    Allocate(allocator, model, random.Next(1, LongestRequest));
                    break;
                case 1:
                    ReleaseKnownRun(allocator, model, random);
                    break;
                case 2:
                    Release(allocator, model, random.Next(capacity), random.Next(1, LongestRequest));
                    break;
                default:
                    Assert.Equal(model.FreeCount, allocator.FreeCount);
                    break;
            }
        }
    }

    private static void Allocate(TAllocator allocator, ContiguousModel model, int length)
    {
        var modelAllocated = model.TryAllocate(length, out var expectedStart);
        var allocatorAllocated = allocator.TryAllocate(length, out var actualStart);

        Assert.Equal(modelAllocated, allocatorAllocated);

        if (modelAllocated)
        {
            Assert.Equal(expectedStart, actualStart);
        }
    }

    private static void ReleaseKnownRun(TAllocator allocator, ContiguousModel model, Random random)
    {
        if (model.TryHeldRun(random.Next(model.Count), out var start, out var length) == false)
        {
            return;
        }

        Release(allocator, model, start, length);
    }

    private static void Release(TAllocator allocator, ContiguousModel model, int start, int length) =>
        Assert.Equal(model.TryRelease(start, length), allocator.TryRelease(start, length));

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
            if (_fit == Fit.First)
            {
                return FirstLongEnough(length);
            }

            return SmallestLongEnough(length);
        }

        private int FirstLongEnough(int length)
        {
            for (var candidate = 0; candidate < _capacity; candidate++)
            {
                if (RunLengthStartingAt(candidate) >= length)
                {
                    return candidate;
                }
            }

            return -1;
        }

        // The smallest run long enough; scanning upward keeps the earlier start on a tie.
        private int SmallestLongEnough(int length)
        {
            var (bestStart, bestLength) = (-1, int.MaxValue);

            for (var candidate = 0; candidate < _capacity; candidate++)
            {
                var runLength = RunLengthStartingAt(candidate);

                if (runLength >= length && runLength < bestLength)
                {
                    (bestStart, bestLength) = (candidate, runLength);
                }
            }

            return bestStart;
        }

        // The maximal free run the candidate starts, or zero when it starts none. Only a run's first identity names the
        // run; a later candidate would offer the run's tail as if it were a smaller run starting there.
        private int RunLengthStartingAt(int candidate)
        {
            if (candidate > 0 && !_allocated[candidate - 1])
            {
                return 0;
            }

            return RunLengthAt(candidate);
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
