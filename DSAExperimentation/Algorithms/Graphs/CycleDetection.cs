using DSAExperimentation.DataStructures.Graphs;

namespace DSAExperimentation.Algorithms.Graphs;

// Floyd's walk over a partial functional relation, ITrySuccessor: every vertex names at most one
// successor, so the path from a start has no branch off it. That is the type guarantee the two-speed
// walk relies on - the meeting point lies inside a cycle, and a second walk from the start and from
// the meeting point must rejoin at the cycle's entry. It is a graph-tier engine, generic over the
// successor witness, so a linked configuration reaches it through LinkedSuccessors' TryNext view
// rather than a node-specific body (§13.5); no visited set and no stack, so O(1) extra space.
/// <summary>
/// Detects whether a partial functional relation has a cycle reachable from a start, and where it begins,
/// in constant extra space.
/// </summary>
public static class CycleDetection
{
    /// <summary>Tests whether a functional successor walk from a start reaches a cycle.</summary>
    /// <typeparam name="TVertex">The relation's vertex type.</typeparam>
    /// <typeparam name="TStep">The relation's successor witness.</typeparam>
    /// <param name="start">The first vertex, or null for no walk.</param>
    /// <param name="step">The relation's successor step.</param>
    /// <returns>True when the walk reaches a cycle; false when it ends, or when start is null.</returns>
    public static bool HasCycle<TVertex, TStep>(TVertex? start, TStep step)
        where TVertex : class
        where TStep : struct, ITrySuccessor<TVertex>
        => FindMeetingPoint(start, step) is not null;

    // Floyd's tortoise-and-hare to find a meeting point inside the cycle, then the standard second
    // phase - reset one pointer to start, advance both one step at a time - to find the cycle's
    // entry vertex. Returns null if there is no cycle.
    /// <summary>Finds the vertex at which a functional successor walk enters its cycle.</summary>
    /// <typeparam name="TVertex">The relation's vertex type.</typeparam>
    /// <typeparam name="TStep">The relation's successor witness.</typeparam>
    /// <param name="start">The first vertex, or null for no walk.</param>
    /// <param name="step">The relation's successor step.</param>
    /// <returns>The vertex where the walk enters its cycle, or null when it has no cycle.</returns>
    public static TVertex? FindCycleStart<TVertex, TStep>(TVertex? start, TStep step)
        where TVertex : class
        where TStep : struct, ITrySuccessor<TVertex>
    {
        var meetingPoint = FindMeetingPoint(start, step);

        return meetingPoint is null ? null : FindEntryNode(start!, meetingPoint, step);
    }

    // The entry node of a cycle the meeting point lies on: the walk from the start and the walk from
    // the meeting point meet where the non-cyclic prefix joins the cycle.
    private static TVertex FindEntryNode<TVertex, TStep>(
        TVertex start, TVertex meetingPoint, TStep step)
        where TVertex : class
        where TStep : struct, ITrySuccessor<TVertex>
    {
        var fromStart = start;
        var fromMeetingPoint = meetingPoint;
        var identity = EqualityComparer<TVertex>.Default;

        while (!identity.Equals(fromStart, fromMeetingPoint))
        {
            // Every vertex walked here on the cycle or the prefix leading to it has a successor:
            // the meeting point was found inside the cycle, and the path from start has no branch
            // off it in a functional relation, so this walk cannot reach a vertex with no successor
            // before the two walks meet.
            _ = step.TryNext(fromStart, out fromStart);
            _ = step.TryNext(fromMeetingPoint, out fromMeetingPoint);
        }

        return fromMeetingPoint;
    }

    // The meeting point is a vertex both walks stepped onto, so it is returned without a cast.
    private static TVertex? FindMeetingPoint<TVertex, TStep>(TVertex? start, TStep step)
        where TVertex : class
        where TStep : struct, ITrySuccessor<TVertex>
    {
        if (start is null)
        {
            return null;
        }

        var slow = start;
        var fast = start;
        var identity = EqualityComparer<TVertex>.Default;

        while (step.TryNext(fast, out var fastNext) && step.TryNext(fastNext, out var fastTwo))
        {
            // The fast walk advances two steps while the slow walk advances one, so when the fast
            // walk has two successors the slow walk has the one leading toward it as well.
            if (!step.TryNext(slow, out var slowNext))
            {
                return null;
            }

            slow = slowNext;
            fast = fastTwo;

            if (identity.Equals(slow, fast))
            {
                return slow;
            }
        }

        return null;
    }
}
