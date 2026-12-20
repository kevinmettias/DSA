using DSAExperimentation.DataStructures.Sequences.Deques.Queues;
using DSAExperimentation.Mechanisms.RateLimiters;
using DSAExperimentation.Tests.Mechanisms.Allocation;

namespace DSAExperimentation.Tests.Mechanisms.RateLimiters;

// The sliding-window log's cost in its injected bounded queue's operations (the review's finding 7.3): each
// decision peeks once per expired moment plus once to stop, dequeues each expired moment once, and
// enqueues once, whether admitted or refused - no Count or IsFull read and no other call. A mutant
// that peeks or dequeues needlessly, or checks the capacity separately, fails here with its answers
// unchanged.
public sealed partial class SlidingWindowLogLimiterTests
{
    [Fact]
    public void TryAdmit_OnAnEmptyLog_PeeksOnceAndEnqueuesOnce()
    {
        var (limiter, log) = CountingLimiter(limit: 2, windowLength: 3);
        var before = log.Counter.Snapshot();

        Assert.True(limiter.TryAdmit(0));
        Assert.Equal(
            new Dictionary<string, int>
            {
                [nameof(IBoundedQueue<int>.TryPeek)] = 1,
                [nameof(IBoundedQueue<int>.TryEnqueue)] = 1,
            },
            log.Counter.Since(before));
    }

    [Fact]
    public void TryAdmit_WithNothingExpired_PeeksOnceAndEnqueuesOnce()
    {
        var (limiter, log) = CountingLimiter(limit: 2, windowLength: 3);
        limiter.TryAdmit(0);
        var before = log.Counter.Snapshot();

        Assert.True(limiter.TryAdmit(1));
        Assert.Equal(
            new Dictionary<string, int>
            {
                [nameof(IBoundedQueue<int>.TryPeek)] = 1,
                [nameof(IBoundedQueue<int>.TryEnqueue)] = 1,
            },
            log.Counter.Since(before));
    }

    [Fact]
    public void TryAdmit_WhenFullWithoutExpiry_PeeksOnceAndEnqueuesOnce()
    {
        var (limiter, log) = CountingLimiter(limit: 1, windowLength: 3);
        limiter.TryAdmit(0);
        var before = log.Counter.Snapshot();

        Assert.False(limiter.TryAdmit(1));
        Assert.Equal(
            new Dictionary<string, int>
            {
                [nameof(IBoundedQueue<int>.TryPeek)] = 1,
                [nameof(IBoundedQueue<int>.TryEnqueue)] = 1,
            },
            log.Counter.Since(before));
    }

    [Fact]
    public void TryAdmit_ExpiringTwoMoments_PeeksThreeTimesDequeuesTwiceAndEnqueuesOnce()
    {
        var (limiter, log) = CountingLimiter(limit: 3, windowLength: 2);
        limiter.TryAdmit(1);
        limiter.TryAdmit(1);
        limiter.TryAdmit(2);
        var before = log.Counter.Snapshot();

        Assert.True(limiter.TryAdmit(3));
        Assert.Equal(
            new Dictionary<string, int>
            {
                [nameof(IBoundedQueue<int>.TryPeek)] = 3,
                [nameof(IBoundedQueue<int>.TryDequeue)] = 2,
                [nameof(IBoundedQueue<int>.TryEnqueue)] = 1,
            },
            log.Counter.Since(before));
    }

    private static (SlidingWindowLogLimiter<CountingQueue> Limiter, CountingQueue Log) CountingLimiter(int limit, int windowLength)
    {
        var log = new CountingQueue(limit);

        return (new SlidingWindowLogLimiter<CountingQueue>(log, windowLength), log);
    }

    // A bounded queue that counts the calls the limiter makes on it.
    private sealed class CountingQueue(int capacity) : IBoundedQueue<int>
    {
        private readonly BoundedQueue<int> _queue = new(capacity);

        public CallCounter Counter { get; } = new();

        public int Count
        {
            get
            {
                Counter.Count(nameof(Count));
                return _queue.Count;
            }
        }

        public bool IsFull
        {
            get
            {
                Counter.Count(nameof(IsFull));
                return _queue.IsFull;
            }
        }

        public bool TryEnqueue(int item)
        {
            Counter.Count(nameof(TryEnqueue));
            return _queue.TryEnqueue(item);
        }

        public bool TryPeek(out int item)
        {
            Counter.Count(nameof(TryPeek));
            return _queue.TryPeek(out item);
        }

        public bool TryDequeue(out int item)
        {
            Counter.Count(nameof(TryDequeue));
            return _queue.TryDequeue(out item);
        }
    }
}
