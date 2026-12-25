using DSAExperimentation.Relations.Graphs.Acyclic.Orderings;

namespace DSAExperimentation.Transitions.Histories;

/// <summary>An operation in a conflict schedule.</summary>
/// <param name="Transaction">The transaction label.</param>
/// <param name="Item">The data item.</param>
/// <param name="IsWrite">Whether the operation is a write.</param>
public sealed record ScheduleOperation(string Transaction, string Item, bool IsWrite);

/// <summary>Conflict serializability via the precedence graph cycle test.</summary>
public static class Serializability
{
    /// <summary>Checks whether a schedule is conflict-serializable.</summary>
    /// <param name="operations">The ordered operations.</param>
    /// <returns>True when the precedence graph is acyclic.</returns>
    public static bool IsConflictSerializable(IReadOnlyList<ScheduleOperation> operations)
    {
        ArgumentNullException.ThrowIfNull(operations);
        var names = operations.Select(operation => operation.Transaction).Distinct().Order().ToList();
        var index = names.Select((name, position) => (name, position)).ToDictionary(pair => pair.name, pair => pair.position);
        var edges = new List<(int From, int To)>();

        for (var first = 0; first < operations.Count; first++)
        {
            for (var second = first + 1; second < operations.Count; second++)
            {
                if (operations[first].Transaction != operations[second].Transaction
                    && operations[first].Item == operations[second].Item
                    && (operations[first].IsWrite || operations[second].IsWrite))
                {
                    edges.Add((index[operations[first].Transaction], index[operations[second].Transaction]));
                }
            }
        }

        return !DeadlockDetection.HasDeadlock(names.Count, [.. edges.Distinct()]);
    }
}
