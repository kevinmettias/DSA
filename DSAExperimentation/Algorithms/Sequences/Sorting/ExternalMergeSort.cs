namespace DSAExperimentation.Algorithms.Sequences.Sorting;

/// <summary>External-memory merge sort with sorted run generation and k-way merge.</summary>
public static class ExternalMergeSort
{
    /// <summary>Sorts values by external runs and k-way merge.</summary>
    /// <param name="values">The input values.</param>
    /// <param name="runSize">The number of values per generated run, positive.</param>
    /// <returns>The sorted values.</returns>
    public static IReadOnlyList<int> Sort(IReadOnlyList<int> values, int runSize)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(runSize);
        var runs = new List<int[]>();

        for (var start = 0; start < values.Count; start += runSize)
        {
            var length = Math.Min(runSize, values.Count - start);
            var run = new int[length];

            for (var index = 0; index < length; index++)
            {
                run[index] = values[start + index];
            }

            Array.Sort(run);
            runs.Add(run);
        }

        var queue = new PriorityQueue<int, (int Value, int Run, int Index)>();

        for (var run = 0; run < runs.Count; run++)
        {
            if (runs[run].Length > 0)
            {
                queue.Enqueue(run, (runs[run][0], run, 0));
            }
        }

        var result = new List<int>(values.Count);

        while (queue.TryDequeue(out var runIndex, out var priority))
        {
            result.Add(priority.Value);
            var nextIndex = priority.Index + 1;

            if (nextIndex < runs[runIndex].Length)
            {
                var next = runs[runIndex][nextIndex];
                queue.Enqueue(runIndex, (next, runIndex, nextIndex));
            }
        }

        return result;
    }
}
