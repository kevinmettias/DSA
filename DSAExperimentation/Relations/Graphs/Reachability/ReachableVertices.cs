using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Graphs.Searching;
using DSAExperimentation.Relations.Graphs.ShortestPaths;
using System.Diagnostics.CodeAnalysis;

namespace DSAExperimentation.Relations.Graphs.Reachability;

// The least set that holds the starts and, with each vertex, everything one step from it. The states an automaton can be
// in, the roots a reflection makes of the simple ones, the worlds common knowledge speaks of and the elements a set of
// generators makes are all this set, for a step of their own. The step is a function, because each of those callers has one
// in a line; a search that must not allocate takes a successor type and FewestSteps.
//
// Two vertices are one when the comparer says so, so a vertex may be an array compared by what it holds.
/// <summary>Everything that can be reached from some starts, and the fewest steps to it.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
public sealed class ReachableVertices<TVertex>
    where TVertex : notnull
{
    private readonly Dictionary<TVertex, int> _steps;
    private readonly Dictionary<TVertex, TVertex> _before;
    private readonly List<TVertex> _inOrder = [];

    private ReachableVertices(IEqualityComparer<TVertex>? comparer)
    {
        _steps = new(comparer);
        _before = new(comparer);
    }

    /// <summary>The vertices reached, the starts first and then by the number of steps.</summary>
    public IReadOnlyList<TVertex> InOrder => _inOrder;

    /// <summary>How many vertices were reached, with the starts.</summary>
    public int Count => _inOrder.Count;

    /// <summary>Finds everything that can be reached.</summary>
    /// <param name="starts">Where to begin.</param>
    /// <param name="next">What is one step from a vertex; an answer may repeat.</param>
    /// <param name="comparer">Says which vertices are the same, or null for their own equality.</param>
    /// <returns>The vertices reached.</returns>
    public static ReachableVertices<TVertex> From(
        IEnumerable<TVertex> starts, Func<TVertex, IEnumerable<TVertex>> next, IEqualityComparer<TVertex>? comparer = null) =>
        Until(starts, next, static _ => false, comparer);

    /// <summary>Finds a nearest vertex with some property, and stops there.</summary>
    /// <param name="starts">Where to begin.</param>
    /// <param name="next">What is one step from a vertex; an answer may repeat.</param>
    /// <param name="isSought">The property.</param>
    /// <param name="path">A way with the fewest steps from a start to such a vertex, both included, or nothing.</param>
    /// <param name="comparer">Says which vertices are the same, or null for their own equality.</param>
    /// <returns>False when no vertex that can be reached has the property.</returns>
    public static bool TryFind(
        IEnumerable<TVertex> starts, Func<TVertex, IEnumerable<TVertex>> next, Func<TVertex, bool> isSought,
        out IReadOnlyList<TVertex> path, IEqualityComparer<TVertex>? comparer = null)
    {
        var reached = Until(starts, next, isSought, comparer);
        var isFound = reached.Count > 0 && isSought(reached.InOrder[^1]);
        path = isFound ? reached.PathTo(reached.InOrder[^1]) : [];
        return isFound;
    }

    /// <summary>Whether a vertex can be reached.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <returns>True for a start and for whatever can be reached from one.</returns>
    public bool Contains(TVertex vertex) => _steps.ContainsKey(vertex);

    /// <summary>The fewest steps from a start to a vertex.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <returns>The number of steps, or null when the vertex cannot be reached.</returns>
    public int? StepsTo(TVertex vertex) => _steps.TryGetValue(vertex, out var steps) ? steps : null;

    /// <summary>The vertex before another on the way that <see cref="PathTo"/> gives.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <param name="before">The vertex one step before it.</param>
    /// <returns>False for a start, and for a vertex that cannot be reached.</returns>
    public bool TryGetBefore(TVertex vertex, [MaybeNullWhen(false)] out TVertex before) => _before.TryGetValue(vertex, out before);

    /// <summary>A way with the fewest steps.</summary>
    /// <param name="vertex">Where the way ends.</param>
    /// <returns>The vertices from a start to this one, or nothing when it cannot be reached.</returns>
    public IReadOnlyList<TVertex> PathTo(TVertex vertex)
    {
        if (!Contains(vertex))
        {
            return [];
        }

        var start = vertex;

        while (_before.TryGetValue(start, out var before))
        {
            start = before;
        }

        return ShortestPath.Path(_before, start, vertex);
    }

    private static ReachableVertices<TVertex> Until(
        IEnumerable<TVertex> starts, Func<TVertex, IEnumerable<TVertex>> next, Func<TVertex, bool> isSought, IEqualityComparer<TVertex>? comparer)
    {
        ArgumentNullException.ThrowIfNull(starts);
        ArgumentNullException.ThrowIfNull(next);
        ArgumentNullException.ThrowIfNull(isSought);

        var reached = new ReachableVertices<TVertex>(comparer);
        FewestSteps.From<
            TVertex, ListChildren<TVertex>, ListedSuccessors<TVertex>, HashVertexMap<TVertex, int>, Listing, HashVertexMap<TVertex, TVertex>>(
            new(next), starts, new(reached._steps), new(reached._inOrder, isSought), new(reached._before));
        return reached;
    }

    // Lists the vertices as they are taken and ends the search at one that is sought.
    private readonly struct Listing(List<TVertex> inOrder, Func<TVertex, bool> isSought) : ISearchVisitor<TVertex, int>
    {
        public bool Visit(TVertex vertex, int value)
        {
            inOrder.Add(vertex);
            return !isSought(vertex);
        }
    }
}
