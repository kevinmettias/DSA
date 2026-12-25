using DSAExperimentation.Relations.Graphs.Acyclic.Orderings;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Orderings;

public sealed class PrecedenceSchedulesTests
{
    // The example of Topcuoglu, Hariri and Wu, who introduced the rule: ten tasks on three processors, done at 80.
    private static readonly (string Name, double[] Costs)[] Tasks =
    [
        ("1", [14, 16, 9]), ("2", [13, 19, 18]), ("3", [11, 13, 19]), ("4", [13, 8, 17]), ("5", [12, 13, 10]),
        ("6", [13, 16, 9]), ("7", [7, 15, 11]), ("8", [5, 11, 14]), ("9", [18, 12, 20]), ("10", [21, 7, 16]),
    ];

    private static readonly (string Before, string After, double Transfer)[] Transfers =
    [
        ("1", "2", 18), ("1", "3", 12), ("1", "4", 9), ("1", "5", 11), ("1", "6", 14), ("2", "8", 19), ("2", "9", 16),
        ("3", "7", 23), ("4", "8", 27), ("4", "9", 23), ("5", "9", 13), ("6", "8", 15), ("7", "10", 17), ("8", "10", 11),
        ("9", "10", 13),
    ];

    [Fact]
    public void Heft_ReproducesThePublishedExample()
    {
        double[] ranks = [108.0, 77.0, 80.0, 80.0, 69.0, 63.333, 42.667, 35.667, 44.333, 14.667];
        var placements = PrecedenceSchedules.Heft(Tasks, Transfers);

        Assert.All(ranks.Zip(PrecedenceSchedules.UpwardRanks(Tasks, Transfers)), pair => Assert.Equal(pair.First, pair.Second, 1e-3));
        Assert.Equal(80.0, placements.Max(placement => placement.Finish), 1e-9);
    }

    [Fact]
    public void Heft_KeepsEveryTransferAndNeverOverlaps()
    {
        var placements = PrecedenceSchedules.Heft(Tasks, Transfers);
        var byName = placements.ToDictionary(placement => placement.Task);

        Assert.Equal(Tasks.Length, byName.Count);
        Assert.All(Tasks, task =>
            Assert.Equal(task.Costs[byName[task.Name].Processor], byName[task.Name].Finish - byName[task.Name].Start, 1e-9));
        Assert.All(Transfers, pair =>
        {
            var (before, after) = (byName[pair.Before], byName[pair.After]);
            Assert.True(after.Start >= before.Finish + (before.Processor == after.Processor ? 0.0 : pair.Transfer) - 1e-9);
        });
        Assert.All(placements.GroupBy(placement => placement.Processor), lane =>
        {
            var ordered = lane.OrderBy(placement => placement.Start).ToArray();
            Assert.All(ordered.Zip(ordered.Skip(1)), pair => Assert.True(pair.First.Finish <= pair.Second.Start + 1e-9));
        });
    }

    // Two chains of three and two leaves: taking the leaves first wastes a machine at the end.
    [Fact]
    public void Hu_TakesTheLongestChainsFirst()
    {
        var steps = PrecedenceSchedules.Hu([("x", null), ("y", null), ("a", "b"), ("b", "c"), ("c", null)], 2);

        Assert.Equal(3, steps.Count);
        Assert.Contains("a", steps[0]);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    public void Hu_NeedsNoMoreStepsThanTheBestSchedule(int machines)
    {
        var random = new Random(17);
        for (var trial = 0; trial < 150; trial++)
        {
            var next = Enumerable.Range(0, 9).Select(task => random.Next(-1, task)).ToArray();
            var forest = next.Select((after, task) => ($"{task}", after < 0 ? null : $"{after}")).ToArray();
            var precedence = next.Select((after, task) => (Before: task, After: after)).Where(pair => pair.After >= 0).ToArray();
            var steps = PrecedenceSchedules.Hu(forest, machines);

            AssertKeepsTheOrder(steps, precedence, 9, machines);
            Assert.Equal(FewestSteps(9, precedence, machines), steps.Count);
        }
    }

    [Fact]
    public void CoffmanGraham_NeedsNoMoreStepsThanTheBestScheduleOnTwoMachines()
    {
        var random = new Random(23);
        for (var trial = 0; trial < 400; trial++)
        {
            var density = random.Next(10, 60);
            var precedence = (from before in Enumerable.Range(0, 8)
                              from after in Enumerable.Range(before + 1, 7 - before)
                              where random.Next(100) < density
                              select (Before: before, After: after)).ToArray();
            string[] names = [.. Enumerable.Range(0, 8).Select(task => $"{task}")];
            var steps = PrecedenceSchedules.CoffmanGraham(names, [.. precedence.Select(pair => ($"{pair.Before}", $"{pair.After}"))], 2);

            AssertKeepsTheOrder(steps, precedence, 8, 2);
            Assert.Equal(FewestSteps(8, precedence, 2), steps.Count);
        }
    }

    [Fact]
    public void Schedules_RefuseACycleAndAnUnknownTask()
    {
        Assert.Throws<InvalidOperationException>(() => PrecedenceSchedules.CoffmanGraham(["a", "b"], [("a", "b"), ("b", "a")], 2));
        Assert.Throws<InvalidOperationException>(() => PrecedenceSchedules.Hu([("a", "b"), ("b", "a")], 2));
        Assert.Throws<ArgumentException>(() => PrecedenceSchedules.CoffmanGraham(["a"], [("a", "z")], 2));
        Assert.Empty(PrecedenceSchedules.CoffmanGraham([], [], 1));
    }

    private static void AssertKeepsTheOrder(
        IReadOnlyList<IReadOnlyList<string>> steps, (int Before, int After)[] precedence, int count, int machines)
    {
        var at = steps.SelectMany((step, time) => step.Select(task => (Task: int.Parse(task), Time: time)))
            .ToDictionary(pair => pair.Task, pair => pair.Time);

        Assert.Equal(count, at.Count);
        Assert.All(steps, step => Assert.InRange(step.Count, 1, machines));
        Assert.All(precedence, pair => Assert.True(at[pair.Before] < at[pair.After]));
    }

    // The least number of steps over every choice of tasks at every step, by the set of tasks that are done.
    private static int FewestSteps(int count, (int Before, int After)[] precedence, int machines)
    {
        var needs = new int[count];
        foreach (var (before, after) in precedence)
        {
            needs[after] |= 1 << before;
        }

        var steps = Enumerable.Repeat(int.MaxValue, 1 << count).ToArray();
        steps[0] = 0;
        for (var done = 0; done < steps.Length; done++)
        {
            if (steps[done] == int.MaxValue)
            {
                continue;
            }

            var ready = Enumerable.Range(0, count).Where(task => (done & (1 << task)) == 0 && (needs[task] & ~done) == 0).Sum(task => 1 << task);
            for (var chosen = ready; chosen > 0; chosen = (chosen - 1) & ready)
            {
                if (int.PopCount(chosen) <= machines)
                {
                    steps[done | chosen] = Math.Min(steps[done | chosen], steps[done] + 1);
                }
            }
        }

        return steps[^1];
    }
}
