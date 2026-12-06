using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Contracts.Topologies;

// The two tier laws as functions over a successor value and its roots, so a suite can assert
// "no violation" and a negative fixture can assert that the same law reports the defect. Vertex
// identity is EqualityComparer<TVertex>.Default, the identity the contracts state. Public because
// the solutions test project composes it too (a public test class there cannot inherit the generic
// suite with an internal solution type in its arguments), and it is a test assembly's helper, not
// shipped code.
/// <summary>The two tier laws over a successor value and its roots, as violation lists.</summary>
public static class SuccessorLaws
{
    /// <summary>Reports every violation of the DAG tier's laws: a path that re-enters a vertex it holds.</summary>
    public static IReadOnlyList<string> DagViolations<TVertex, TSuccessors, TChildren>(
        TSuccessors successors, IEnumerable<TVertex> roots)
        where TVertex : notnull
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
    {
        var violations = new List<string>();
        var identity = EqualityComparer<TVertex>.Default;

        foreach (var root in roots)
        {
            WalkPath<TVertex, TSuccessors, TChildren>(root, new HashSet<TVertex>(identity), successors, violations);
        }

        return violations;
    }

    /// <summary>Reports every violation of the tree tier's laws, including the DAG law.</summary>
    public static IReadOnlyList<string> TreeViolations<TVertex, TSuccessors, TChildren>(
        TSuccessors successors, IEnumerable<TVertex> roots)
        where TVertex : notnull
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
    {
        var violations = DagViolations<TVertex, TSuccessors, TChildren>(successors, roots).ToList();
        var identity = EqualityComparer<TVertex>.Default;
        var rootsSet = new HashSet<TVertex>(roots, identity);
        var reachable = Reachable<TVertex, TSuccessors, TChildren>(successors, roots, identity);

        CountIncomingEdges<TVertex, TSuccessors, TChildren>(successors, reachable, rootsSet, violations);
        AssertReachedOnce<TVertex, TSuccessors, TChildren>(successors, roots, reachable, violations);

        return violations;
    }

    private static void WalkPath<TVertex, TSuccessors, TChildren>(
        TVertex node, HashSet<TVertex> path, TSuccessors successors, List<string> violations)
        where TVertex : notnull
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
    {
        path.Add(node);

        var children = successors.Successors(node);
        for (var i = 0; i < children.Count; i++)
        {
            var child = children.Get(i);

            if (path.Contains(child))
            {
                violations.Add($"A path re-entered {child}, so the relation has a cycle.");
            }
            else
            {
                WalkPath<TVertex, TSuccessors, TChildren>(child, path, successors, violations);
            }
        }

        path.Remove(node);
    }

    private static HashSet<TVertex> Reachable<TVertex, TSuccessors, TChildren>(
        TSuccessors successors, IEnumerable<TVertex> roots, IEqualityComparer<TVertex> identity)
        where TVertex : notnull
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
    {
        var reachable = new HashSet<TVertex>(identity);

        foreach (var root in roots)
        {
            Collect<TVertex, TSuccessors, TChildren>(root, successors, reachable);
        }

        return reachable;
    }

    private static void Collect<TVertex, TSuccessors, TChildren>(
        TVertex node, TSuccessors successors, HashSet<TVertex> reachable)
        where TVertex : notnull
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
    {
        if (!reachable.Add(node))
        {
            return;
        }

        var children = successors.Successors(node);
        for (var i = 0; i < children.Count; i++)
        {
            Collect<TVertex, TSuccessors, TChildren>(children.Get(i), successors, reachable);
        }
    }

    private static void CountIncomingEdges<TVertex, TSuccessors, TChildren>(
        TSuccessors successors, HashSet<TVertex> reachable, HashSet<TVertex> roots, List<string> violations)
        where TVertex : notnull
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
    {
        var incoming = new Dictionary<TVertex, int>(EqualityComparer<TVertex>.Default);

        foreach (var vertex in reachable)
        {
            incoming[vertex] = 0;
        }

        foreach (var source in reachable)
        {
            var children = successors.Successors(source);
            for (var i = 0; i < children.Count; i++)
            {
                incoming[children.Get(i)]++;
            }
        }

        foreach (var (vertex, count) in incoming)
        {
            if (count > 1)
            {
                violations.Add($"{vertex} has {count} incoming edges, so it is shared by two parents.");
            }

            if (roots.Contains(vertex) ? count != 0 : count != 1)
            {
                violations.Add($"{vertex} has {count} incoming edges, so it is not attached to exactly one parent.");
            }
        }
    }

    private static void AssertReachedOnce<TVertex, TSuccessors, TChildren>(
        TSuccessors successors, IEnumerable<TVertex> roots, HashSet<TVertex> reachable, List<string> violations)
        where TVertex : notnull
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
    {
        var visited = new HashSet<TVertex>(EqualityComparer<TVertex>.Default);

        foreach (var root in roots)
        {
            VisitOnce<TVertex, TSuccessors, TChildren>(root, successors, visited, violations);
        }

        if (visited.Count != reachable.Count)
        {
            violations.Add($"The walks reached {visited.Count} of {reachable.Count} reachable vertices.");
        }
    }

    private static void VisitOnce<TVertex, TSuccessors, TChildren>(
        TVertex node, TSuccessors successors, HashSet<TVertex> visited, List<string> violations)
        where TVertex : notnull
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
    {
        if (!visited.Add(node))
        {
            violations.Add($"{node} was reached twice, so it has two ancestries.");
            return;
        }

        var children = successors.Successors(node);
        for (var i = 0; i < children.Count; i++)
        {
            VisitOnce<TVertex, TSuccessors, TChildren>(children.Get(i), successors, visited, violations);
        }
    }
}
