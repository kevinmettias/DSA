using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.Mechanisms.Allocation;

// The bookkeeping both contiguous strategies share: the free runs in start order, the runs handed out
// keyed by their start, and the exact release that keeps the two in step. Only the choice of which
// sufficient run to take differs between the strategies, so it is a parameter of TryAllocate rather
// than a second copy of the release and coalescing rules.
internal sealed class ContiguousFreeRuns
{
    private readonly List<Run> _free = [];
    private readonly HashMap<int, int> _lengthByStart = new();

    public ContiguousFreeRuns(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(capacity, 1);
        _free.Add(new Run(0, capacity));
        FreeCount = capacity;
    }

    public int FreeCount { get; private set; }

    public bool TryAllocate(int length, AllocationFit fit, out int start)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(length, 1);

        var chosen = -1;

        for (var index = 0; index < _free.Count; index++)
        {
            var run = _free[index];

            if (run.Length < length)
            {
                continue;
            }

            if (fit == AllocationFit.First)
            {
                chosen = index;
                break;
            }

            if (chosen < 0 || run.Length < _free[chosen].Length)
            {
                chosen = index;
            }
        }

        if (chosen < 0)
        {
            start = 0;
            return false;
        }

        var selected = _free[chosen];
        start = selected.Start;

        if (selected.Length == length)
        {
            _free.RemoveAt(chosen);
        }
        else
        {
            _free[chosen] = new Run(selected.Start + length, selected.Length - length);
        }

        _lengthByStart.Set(start, length);
        FreeCount -= length;
        return true;
    }

    public bool TryRelease(int start, int length)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(length, 1);

        if (!_lengthByStart.TryGetValue(start, out var held) || held != length)
        {
            return false;
        }

        _lengthByStart.TryRemove(start);
        InsertFree(new Run(start, length));
        FreeCount += length;
        return true;
    }

    // Keeps the free runs in start order and merges the released run with a free neighbour on either
    // side, so two adjacent releases become one run again and a later request can take the whole.
    private void InsertFree(Run run)
    {
        var position = 0;

        while (position < _free.Count && _free[position].Start < run.Start)
        {
            position++;
        }

        _free.Insert(position, run);

        if (position > 0 && _free[position - 1].End == run.Start)
        {
            var previous = _free[position - 1];
            run = new Run(previous.Start, previous.Length + run.Length);
            _free[position - 1] = run;
            _free.RemoveAt(position);
            position--;
        }

        if (position + 1 < _free.Count && run.End == _free[position + 1].Start)
        {
            var next = _free[position + 1];
            _free[position] = new Run(run.Start, run.Length + next.Length);
            _free.RemoveAt(position + 1);
        }
    }

    private readonly record struct Run(int Start, int Length)
    {
        public int End => Start + Length;
    }
}
