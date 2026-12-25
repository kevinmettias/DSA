using DSAExperimentation.Transitions.Scheduling.Deadlines;

namespace DSAExperimentation.Tests.Transitions.Scheduling.Deadlines;

// A differential test of the arbitrary-deadline configuration (the review's deadline-management
// family): a seeded stream of schedules at deadlines before, at and after the current moment and of
// takes at nondecreasing times must answer exactly as a list model of the stated rule - an item is due
// when its deadline is not later than now, and the earliest due item leaves first, insertion order
// breaking ties on one deadline.
public sealed partial class DeadlineQueueModelTests
{
    private const int OpCount = 300;

    private const int Horizon = 5;

    [Fact]
    public void DeadlineQueue_AgreesWithItsModel()
    {
        var queue = new DeadlineQueue<int>();
        var model = new DeadlineModel();
        var random = new Random(86420);
        var now = 0;
        var nextItem = 0;

        for (var op = 0; op < OpCount; op++)
        {
            now += random.Next(0, 3);

            switch (random.Next(0, 3))
            {
                case 0:
                    Schedule((queue, model, now), nextItem++, now + random.Next(-3, 6));
                    break;
                case 1:
                    Take(queue, model, now);
                    break;
                default:
                    Assert.Equal(model.Count, queue.Count);
                    break;
            }
        }
    }

    // The bucketed configuration hands out the same answers under its narrower contract: every
    // deadline lies at or after now and at most the horizon ahead, and the rule it implements is the
    // same earliest-due-first order.
    [Fact]
    public void BucketedDeadlineQueue_AgreesWithTheSameModel()
    {
        var queue = new BucketedDeadlineQueue<int>(Horizon);
        var model = new DeadlineModel();
        var random = new Random(97531);
        var now = 0;
        var nextItem = 0;

        for (var op = 0; op < OpCount; op++)
        {
            now += random.Next(0, 3);

            switch (random.Next(0, 3))
            {
                case 0:
                    Schedule((queue, model, now), nextItem++, now + random.Next(0, Horizon + 1));
                    break;
                case 1:
                    Take(queue, model, now);
                    break;
                default:
                    Assert.Equal(model.Count, queue.Count);
                    break;
            }
        }
    }

    private static void Schedule(
        (IDeadlineQueue<int> Queue, DeadlineModel Model, int Now) schedule,
        int item,
        int deadline)
    {
        schedule.Queue.Schedule(item, deadline, schedule.Now);
        schedule.Model.Schedule(item, deadline);
    }

    private static void Take(IDeadlineQueue<int> queue, DeadlineModel model, int now)
    {
        var modelTook = model.TryTake(now, out var expected);
        var queueTook = queue.TryTake(now, out var actual);

        Assert.Equal(modelTook, queueTook);

        if (modelTook)
        {
            Assert.Equal(expected, actual);
        }
    }

    // The rule as a list: earliest deadline first, insertion order on a tie, a deadline not later
    // than now makes the item due.
    private sealed class DeadlineModel
    {
        private readonly List<(int Item, int Deadline, int Sequence)> _entries = [];
        private int _nextSequence;

        public int Count => _entries.Count;

        public void Schedule(int item, int deadline) =>
            _entries.Add((item, deadline, _nextSequence++));

        public bool TryTake(int now, out int item)
        {
            var due = _entries
                .Where(entry => entry.Deadline <= now)
                .OrderBy(entry => entry.Deadline)
                .ThenBy(entry => entry.Sequence)
                .ToList();

            if (due.Count == 0)
            {
                item = 0;
                return false;
            }

            _entries.Remove(due[0]);
            item = due[0].Item;
            return true;
        }
    }
}
