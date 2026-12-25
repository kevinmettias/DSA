using DSAExperimentation.Transitions.Scheduling.Deadlines;

namespace DSAExperimentation.Tests.Transitions.Scheduling.Deadlines;

// Timers fire in deadline order as time passes - one due before the next schedule fires before it - and every timer
// left fires at the latest deadline, the first scheduled first among equals.
public sealed partial class DeadlineReadingsTests
{
    [Fact]
    public void FiredOf_TimersDueAtDifferentMoments_FireInDeadlineOrder() =>
        Assert.Equal(["b", "a", "d", "c"], DeadlineReadings.FiredOf<DeadlineQueue<string>, string>(new DeadlineQueue<string>(),
        [
            ("a", 5, 0),
            ("b", 2, 1),
            ("c", 9, 3),
            ("d", 7, 6),
        ]));
}
