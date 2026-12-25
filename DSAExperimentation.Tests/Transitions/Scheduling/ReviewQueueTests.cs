using DSAExperimentation.Transitions.Scheduling;
using DSAExperimentation.Transitions.Scheduling.Deadlines;

namespace DSAExperimentation.Tests.Transitions.Scheduling;

// A queue of items to review: each comes back on the day its rule names, the longest overdue first.
public sealed class ReviewQueueTests
{
    [Fact]
    public void AnItem_ComesBackOnTheDayTheRuleNames()
    {
        var queue = Boxes();
        queue.Add("a", now: 10);

        Assert.Equal(["a"], TakeAll(queue, 10));
        Assert.Equal(13, queue.Grade("a", true, now: 10));
        Assert.Empty(TakeAll(queue, 12));
        Assert.Equal(["a"], TakeAll(queue, 13));
        Assert.Equal(14, queue.Grade("a", false, now: 13));
        Assert.Equal(["a"], TakeAll(queue, 14));
    }

    // The wait starts at the review and not at the day the item was due.
    [Fact]
    public void ALateReview_StartsTheNextWaitWhenItHappens()
    {
        var queue = Boxes();
        queue.Add("a", now: 0);

        Assert.Equal(["a"], TakeAll(queue, 50));
        Assert.Equal(53, queue.Grade("a", true, now: 50));
    }

    [Fact]
    public void ItemsDue_ComeLongestOverdueFirst()
    {
        var queue = Boxes();

        foreach (var item in new[] { "a", "b", "c" })
        {
            queue.Add(item, now: 0);
        }

        Assert.Equal(["a", "b", "c"], TakeAll(queue, 0));
        queue.Grade("a", true, now: 0);
        queue.Grade("b", false, now: 0);
        queue.Grade("c", true, now: 0);

        Assert.Equal(["b", "a", "c"], TakeAll(queue, 9));
    }

    // SM-2's last step: an answer below four is asked again the same day until it scores four. The
    // repeats change neither the memory nor the day the first answer named.
    [Fact]
    public void AWeakAnswer_IsAskedAgainTheSameDayAndKeepsItsDate()
    {
        var queue = new ReviewQueue<string, SuperMemoTwoMemory, int, SuperMemoTwo, DeadlineQueue<string>>(default, new());
        queue.Add("a", now: 0);
        Assert.Equal(["a"], TakeAll(queue, 0));

        Assert.Equal(0, queue.Grade("a", 3, now: 0));
        Assert.Equal(["a"], TakeAll(queue, 0));
        var memory = queue.MemoryOf("a");
        Assert.Equal(0, queue.Grade("a", 1, now: 0));
        Assert.Equal(["a"], TakeAll(queue, 0));
        Assert.Equal(1, queue.Grade("a", 4, now: 0));

        Assert.Equal(new SuperMemoTwoMemory(Passes: 1, Interval: 1, EasinessPercent: 236), memory);
        Assert.Equal(memory, queue.MemoryOf("a"));
        Assert.Empty(TakeAll(queue, 0));

        // The next day's answer is a review of its own again.
        Assert.Equal(["a"], TakeAll(queue, 1));
        Assert.Equal(7, queue.Grade("a", 5, now: 1));

        // The factor is 2.46 now and 2.32 after a three, and 6 times that is 13.92. A failed repeat does not start again.
        Assert.Equal(["a"], TakeAll(queue, 7));
        Assert.Equal(7, queue.Grade("a", 3, now: 7));
        Assert.Equal(["a"], TakeAll(queue, 7));
        Assert.Equal(7, queue.Grade("a", 0, now: 7));
        Assert.Equal(["a"], TakeAll(queue, 7));
        Assert.Equal(21, queue.Grade("a", 5, now: 7));
    }

    // The learner may stop before repeating. What comes on a later day is no repeat but a review of its own, whether the day
    // that the weak answer named has passed or is still to come.
    [Fact]
    public void AWeakAnswerThatIsNotRepeatedTheSameDay_IsReviewedAgainOnTheNext()
    {
        Check(new DeadlineQueue<string>());
        Check(new BucketedDeadlineQueue<string>(horizon: 20));
        Check(new ScanDeadlineQueue<string>());

        static void Check<TQueue>(TQueue waiting)
            where TQueue : class, IDeadlineQueue<string>
        {
            var queue = new ReviewQueue<string, SuperMemoTwoMemory, int, SuperMemoTwo, TQueue>(default, waiting);
            queue.Add("a", now: 0);
            Assert.Equal(["a"], TakeAll(queue, 0));
            Assert.Equal(0, queue.Grade("a", 2, now: 0));

            // A two starts again and leaves the factor at 2.50. The five on day 5 is the first pass, so one day and 2.60.
            Assert.Equal(["a"], TakeAll(queue, 5));
            Assert.Equal(6, queue.Grade("a", 5, now: 5));
            Assert.Equal(new SuperMemoTwoMemory(Passes: 1, Interval: 1, EasinessPercent: 260), queue.MemoryOf("a"));
            Assert.Empty(TakeAll(queue, 5));

            // The three on day 6 is the second pass, so six days, to day 12, and 2.46. It is answered again on day 7 only:
            // the third pass, 6 times 2.46, which is 14.76.
            Assert.Equal(["a"], TakeAll(queue, 6));
            Assert.Equal(6, queue.Grade("a", 3, now: 6));
            Assert.Equal(["a"], TakeAll(queue, 7));
            Assert.Equal(22, queue.Grade("a", 4, now: 7));
            Assert.Equal(new SuperMemoTwoMemory(Passes: 3, Interval: 15, EasinessPercent: 246), queue.MemoryOf("a"));
        }
    }

    [Fact]
    public void AQueueThatHoldsItemsAlready_IsRefused()
    {
        var waiting = new DeadlineQueue<string>();
        waiting.Schedule("a", 3, now: 0);

        Assert.Throws<ArgumentException>(() =>
            new ReviewQueue<string, int, bool, LeitnerBoxes, DeadlineQueue<string>>(new([1, 3, 9]), waiting));
    }

    [Fact]
    public void AnItemInHand_IsNotHandedOutTwice()
    {
        var queue = Boxes();
        queue.Add("a", now: 0);

        Assert.True(queue.TryTake(0, out _));
        Assert.False(queue.TryTake(1000, out _));
        Assert.Equal(1, queue.Count);
    }

    [Fact]
    public void WhatTheQueueDoesNotHold_IsRefused()
    {
        var queue = Boxes();
        queue.Add("a", now: 0);

        Assert.Throws<ArgumentException>(() => queue.Add("a", now: 0));
        Assert.Throws<InvalidOperationException>(() => queue.Grade("a", true, now: 0));
        Assert.Throws<KeyNotFoundException>(() => queue.Grade("b", true, now: 0));
        Assert.Throws<KeyNotFoundException>(() => queue.MemoryOf("b"));
    }

    // Every deadline queue of the library gives the same reviews.
    [Fact]
    public void AnyDeadlineQueue_GivesTheSameReviews()
    {
        var heap = Reviews(new DeadlineQueue<int>());

        Assert.Equal(heap, Reviews(new BucketedDeadlineQueue<int>(horizon: 27)));
        Assert.Equal(heap, Reviews(new ScanDeadlineQueue<int>()));
        Assert.True(heap.Length > 100);
    }

    private static string[] Reviews<TQueue>(TQueue due)
        where TQueue : class, IDeadlineQueue<int>
    {
        var random = new Random(116);
        var queue = new ReviewQueue<int, int, bool, LeitnerBoxes, TQueue>(new([1, 3, 9, 27]), due);
        var log = new List<string>();

        for (var item = 0; item < 20; item++)
        {
            queue.Add(item, now: 0);
        }

        for (var day = 0; day < 200; day++)
        {
            while (queue.TryTake(day, out var item))
            {
                log.Add($"{day}: {item} until {queue.Grade(item, random.Next(4) > 0, day)}");
            }
        }

        return [.. log];
    }

    private static ReviewQueue<string, int, bool, LeitnerBoxes, DeadlineQueue<string>> Boxes() =>
        new(new([1, 3, 9]), new());

    private static List<string> TakeAll<TMemory, TGrade, TRule, TQueue>(
        ReviewQueue<string, TMemory, TGrade, TRule, TQueue> queue, int now)
        where TRule : IReviewRule<TMemory, TGrade>
        where TQueue : class, IDeadlineQueue<string>
    {
        var taken = new List<string>();

        while (queue.TryTake(now, out var item))
        {
            taken.Add(item);
        }

        return taken;
    }
}
