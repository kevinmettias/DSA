namespace DSAExperimentation.Relations.Graphs.Acyclic.Orderings;

// Tasks of which some must wait for others, placed on several machines at once. With unit tasks and equal machines a
// schedule is a list of steps, and the two rules here differ only in which ready tasks go first: Hu takes those with the
// longest chain still behind them, which is optimal when every task has at most one successor, and Coffman and Graham
// compare the successors themselves, which is optimal on two machines whatever the order is. With machines of different
// speed and a cost for moving results between them the problem is hard, and HEFT is the usual greedy answer.
/// <summary>Schedules that keep the order of dependent tasks on several machines.</summary>
public static class PrecedenceSchedules
{
    /// <summary>Hu's highest level first, for unit tasks that each have at most one successor.</summary>
    /// <param name="tasks">The tasks, each with the one task that waits for it, or null.</param>
    /// <param name="machines">How many tasks can run in one step.</param>
    /// <returns>The tasks of each step, in the fewest steps there can be.</returns>
    public static IReadOnlyList<IReadOnlyList<string>> Hu(IReadOnlyList<(string Name, string? Next)> tasks, int machines)
    {
        ArgumentNullException.ThrowIfNull(tasks);
        var order = new PrecedenceOrder(
            [.. tasks.Select(task => task.Name)],
            [.. from task in tasks where task.Next is not null select (task.Name, task.Next)]);
        var levels = new int[tasks.Count];

        foreach (var task in order.LastFirst)
        {
            levels[task] = 1 + order.Successors[task].Select(next => levels[next]).DefaultIfEmpty().Max();
        }

        return InSteps(order, levels, machines);
    }

    /// <summary>Coffman and Graham's labels, for unit tasks in any order of precedence.</summary>
    /// <param name="tasks">The names of the tasks.</param>
    /// <param name="precedence">The pairs of which the first must be done before the second starts.</param>
    /// <param name="machines">How many tasks can run in one step.</param>
    /// <returns>The tasks of each step: the fewest there can be on two machines, and at most 2 − 2/m times as many on m.</returns>
    public static IReadOnlyList<IReadOnlyList<string>> CoffmanGraham(
        IReadOnlyList<string> tasks, IReadOnlyList<(string Before, string After)> precedence, int machines)
    {
        var order = new PrecedenceOrder(tasks, precedence);
        var direct = order.DirectSuccessors();
        var labels = new int[tasks.Count];
        var unlabeled = Enumerable.Range(0, tasks.Count).ToHashSet();

        // The next label goes to the task whose successors have the smallest labels, read from the largest down.
        for (var label = 1; label <= tasks.Count; label++)
        {
            var next = unlabeled
                .Where(task => direct[task].All(successor => labels[successor] > 0))
                .Select(task => (Task: task, Labels: direct[task].Select(successor => labels[successor]).OrderDescending().ToArray()))
                .Aggregate((best, other) => CompareLabels(other.Labels, best.Labels) < 0 ? other : best)
                .Task;
            labels[next] = label;
            unlabeled.Remove(next);
        }

        return InSteps(order, labels, machines);
    }

    /// <summary>The upward rank of each task: the mean cost of the most expensive chain from its start to the end.</summary>
    /// <param name="tasks">The tasks, each with its cost on every processor.</param>
    /// <param name="precedence">The dependent pairs, with the cost of moving the result to another processor.</param>
    /// <returns>The rank of each task, in the order of the tasks.</returns>
    public static double[] UpwardRanks(
        IReadOnlyList<(string Name, double[] Costs)> tasks,
        IReadOnlyList<(string Before, string After, double Transfer)> precedence)
    {
        var (order, transfers) = Prepare(tasks, precedence);
        return UpwardRanks(tasks, order, transfers);
    }

    /// <summary>HEFT: the tasks in order of their upward rank, each where it finishes first.</summary>
    /// <param name="tasks">The tasks, each with its cost on every processor.</param>
    /// <param name="precedence">The dependent pairs, with the cost of moving the result to another processor.</param>
    /// <returns>Where and when each task runs, in the order in which they were placed.</returns>
    public static IReadOnlyList<TaskPlacement> Heft(
        IReadOnlyList<(string Name, double[] Costs)> tasks,
        IReadOnlyList<(string Before, string After, double Transfer)> precedence)
    {
        var (order, transfers) = Prepare(tasks, precedence);
        var ranks = UpwardRanks(tasks, order, transfers);
        var placed = new TaskPlacement?[tasks.Count];
        var result = new List<TaskPlacement>();

        // Sorting is stable, so a task of cost 0 still comes after the ones it waits for.
        foreach (var task in Enumerable.Reverse(order.LastFirst).OrderByDescending(task => ranks[task]))
        {
            var best = Enumerable.Range(0, tasks[task].Costs.Length).Select(processor =>
            {
                var ready = order.Predecessors[task]
                    .Select(before => placed[before]!.Finish + (placed[before]!.Processor == processor ? 0.0 : transfers[(before, task)]))
                    .DefaultIfEmpty().Max();
                var start = EarliestGap(result.Where(other => other.Processor == processor), ready, tasks[task].Costs[processor]);
                return new TaskPlacement(tasks[task].Name, processor, start, start + tasks[task].Costs[processor]);
            }).MinBy(placement => placement.Finish)!;
            placed[task] = best;
            result.Add(best);
        }

        return result;
    }

    private static (PrecedenceOrder Order, Dictionary<(int Before, int After), double> Transfers) Prepare(
        IReadOnlyList<(string Name, double[] Costs)> tasks,
        IReadOnlyList<(string Before, string After, double Transfer)> precedence)
    {
        ArgumentNullException.ThrowIfNull(tasks);
        ArgumentNullException.ThrowIfNull(precedence);

        if (tasks.Any(task => task.Costs.Length == 0 || task.Costs.Length != tasks[0].Costs.Length || task.Costs.Any(cost => !(cost >= 0.0)))
            || precedence.Any(pair => !(pair.Transfer >= 0.0)))
        {
            throw new ArgumentException("Every task needs a cost of at least 0 on every processor.", nameof(tasks));
        }

        var order = new PrecedenceOrder(
            [.. tasks.Select(task => task.Name)], [.. precedence.Select(pair => (pair.Before, pair.After))]);
        var transfers = precedence.GroupBy(pair => (order.IndexOf(pair.Before), order.IndexOf(pair.After)))
            .ToDictionary(pairs => pairs.Key, pairs => pairs.Max(pair => pair.Transfer));
        return (order, transfers);
    }

    private static double[] UpwardRanks(
        IReadOnlyList<(string Name, double[] Costs)> tasks,
        PrecedenceOrder order,
        Dictionary<(int Before, int After), double> transfers)
    {
        var ranks = new double[tasks.Count];

        foreach (var task in order.LastFirst)
        {
            ranks[task] = tasks[task].Costs.Average()
                + order.Successors[task].Select(next => transfers[(task, next)] + ranks[next]).DefaultIfEmpty().Max();
        }

        return ranks;
    }

    // The first time from ready on at which the processor is idle for long enough.
    private static double EarliestGap(IEnumerable<TaskPlacement> busy, double ready, double cost)
    {
        var start = ready;

        foreach (var other in busy.OrderBy(placement => placement.Start).ThenBy(placement => placement.Finish))
        {
            if (start + cost <= other.Start)
            {
                break;
            }

            start = Math.Max(start, other.Finish);
        }

        return start;
    }

    private static List<IReadOnlyList<string>> InSteps(PrecedenceOrder order, int[] priorities, int machines)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(machines);
        var waiting = order.Predecessors.Select(before => before.Count).ToArray();
        var ready = Enumerable.Range(0, waiting.Length).Where(task => waiting[task] == 0).ToList();
        var steps = new List<IReadOnlyList<string>>();

        while (ready.Count > 0)
        {
            var step = ready.OrderByDescending(task => priorities[task]).Take(machines).ToArray();
            ready.RemoveAll(step.Contains);
            steps.Add([.. step.Select(task => order.Names[task])]);
            ready.AddRange(step.SelectMany(task => order.Successors[task]).Where(next => --waiting[next] == 0));
        }

        return steps;
    }

    private static int CompareLabels(int[] left, int[] right)
    {
        var difference = left.Zip(right).Select(pair => pair.First.CompareTo(pair.Second)).FirstOrDefault(sign => sign != 0);
        return difference != 0 ? difference : left.Length.CompareTo(right.Length);
    }

    // The tasks by number, with the ones directly before and after each and an order in which every task comes after all
    // the tasks that wait for it.
    private sealed class PrecedenceOrder
    {
        private readonly Dictionary<string, int> _numbers;

        public PrecedenceOrder(IReadOnlyList<string> names, IReadOnlyList<(string Before, string After)> pairs)
        {
            ArgumentNullException.ThrowIfNull(names);
            ArgumentNullException.ThrowIfNull(pairs);
            Names = names;
            _numbers = names.Select((name, index) => (name, index)).ToDictionary(pair => pair.name, pair => pair.index);
            Successors = [.. names.Select(_ => new HashSet<int>())];
            Predecessors = [.. names.Select(_ => new HashSet<int>())];

            foreach (var (before, after) in pairs)
            {
                Successors[IndexOf(before)].Add(IndexOf(after));
                Predecessors[IndexOf(after)].Add(IndexOf(before));
            }

            var waiting = Successors.Select(next => next.Count).ToArray();
            var free = new Queue<int>(Enumerable.Range(0, names.Count).Where(task => waiting[task] == 0));
            var order = new List<int>();

            while (free.TryDequeue(out var task))
            {
                order.Add(task);

                foreach (var before in Predecessors[task].Where(before => --waiting[before] == 0))
                {
                    free.Enqueue(before);
                }
            }

            LastFirst = order.Count == names.Count
                ? order
                : throw new InvalidOperationException("The precedence graph contains a cycle.");
        }

        public IReadOnlyList<string> Names { get; }

        public HashSet<int>[] Successors { get; }

        public HashSet<int>[] Predecessors { get; }

        public List<int> LastFirst { get; }

        public int IndexOf(string name) =>
            _numbers.TryGetValue(name, out var index) ? index : throw new ArgumentException($"There is no task {name}.", nameof(name));

        // Without the pairs that follow from others, which would hide from the labels which tasks really come next.
        public int[][] DirectSuccessors()
        {
            var later = new HashSet<int>[Names.Count];

            foreach (var task in LastFirst)
            {
                later[task] = [.. Successors[task], .. Successors[task].SelectMany(next => later[next])];
            }

            return [.. Successors.Select(next => next.Where(task => !next.Any(other => later[other].Contains(task))).ToArray())];
        }
    }
}

/// <summary>Where and when a task runs.</summary>
/// <param name="Task">The name of the task.</param>
/// <param name="Processor">The processor, counted from 0.</param>
/// <param name="Start">When it starts.</param>
/// <param name="Finish">When it is done.</param>
public sealed record TaskPlacement(string Task, int Processor, double Start, double Finish);
