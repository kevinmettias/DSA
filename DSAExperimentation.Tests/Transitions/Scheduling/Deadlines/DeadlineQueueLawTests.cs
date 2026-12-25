using DSAExperimentation.Transitions.Scheduling.Deadlines;

namespace DSAExperimentation.Tests.Transitions.Scheduling.Deadlines;

// The deadline schedule's laws over IDeadlineQueue (program S), run by every arm: a seeded stream of schedules, each due
// within the horizon of its moment, and takes at nondecreasing times answers exactly as a list model of the rule - an
// item is due when its deadline is not later than now, the earliest due item leaves first, and the one scheduled first
// leaves first among equal deadlines - with the count checked after every call; and a time earlier than one already
// named is refused.
public abstract class DeadlineQueueLawTests<TQueue>
    where TQueue : IDeadlineQueue<int>
{
    private const int Horizon = 6;
    private const int Operations = 2000;
    private const int Seed = 8642;
    private const int OperationKinds = 2;
    private const int LongestStep = 3;

    [Fact]
    public void SchedulesAndTakes_AnswerAsTheEarliestDueModel()
    {
        var queue = Create(Horizon);
        var model = new List<(int Item, int Deadline)>();
        var random = new Random(Seed);
        var now = 0;

        for (var operation = 0; operation < Operations; operation++)
        {
            now += random.Next(LongestStep);

            if (random.Next(OperationKinds) == 0)
            {
                var deadline = now + random.Next(Horizon + 1);
                queue.Schedule(operation, deadline, now);
                model.Add((operation, deadline));
            }
            else
            {
                AssertTakesAsTheModel(queue, model, now);
            }

            Assert.Equal(model.Count, queue.Count);
        }
    }

    [Fact]
    public void TryTake_TwoItemsDueTogether_TakesTheFirstScheduled()
    {
        var queue = Create(Horizon);
        queue.Schedule(1, deadline: 3, now: 0);
        queue.Schedule(2, deadline: 3, now: 1);

        queue.TryTake(3, out var first);

        Assert.Equal(1, first);
    }

    [Fact]
    public void Schedule_AnEarlierTimeThanOneNamed_IsRefused()
    {
        var queue = Create(Horizon);
        queue.Schedule(1, deadline: 5, now: 3);

        Assert.Throws<ArgumentOutOfRangeException>(() => queue.Schedule(2, 4, 2));
    }

    protected abstract TQueue Create(int horizon);

    // The model's earliest due item, the first scheduled among equal deadlines, is what the queue takes, or nothing.
    private static void AssertTakesAsTheModel(TQueue queue, List<(int Item, int Deadline)> model, int now)
    {
        var due = model.Where(entry => entry.Deadline <= now).ToList();
        var taken = queue.TryTake(now, out var item);
        Assert.Equal(due.Count > 0, taken);

        if (taken)
        {
            var expected = due.MinBy(entry => entry.Deadline);
            Assert.Equal(expected.Item, item);
            model.Remove(expected);
        }
    }
}
