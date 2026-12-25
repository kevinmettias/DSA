using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.ShortestPaths;

namespace DSAExperimentation.Relations.Graphs.Cayley;

// A finitely generated group as a Cayley graph: vertices are group elements, edges are right
// multiplication by the generators. A finite ball around the identity is built for computation; the
// diagram is an ISuccessors witness over the existing ListChildren view, word length is the
// BreadthFirstDistances shortest-path engine rather than a second BFS, growth series collects the
// sphere sizes from that engine, and delta-hyperbolicity checks the finite Gromov four-point condition.
/// <summary>A finitely generated group for a Cayley diagram.</summary>
/// <typeparam name="TElement">The group element type.</typeparam>
public interface ICayleyGroup<TElement>
    where TElement : notnull
{
    /// <summary>The group identity.</summary>
    TElement Identity { get; }

    /// <summary>The chosen generating elements.</summary>
    IReadOnlyList<TElement> Generators { get; }

    /// <summary>Multiplies two elements.</summary>
    /// <param name="left">The first element.</param>
    /// <param name="right">The second element.</param>
    /// <returns>Their product.</returns>
    TElement Multiply(TElement left, TElement right);

    /// <summary>Finds an element's inverse.</summary>
    /// <param name="element">The element.</param>
    /// <returns>Its inverse.</returns>
    TElement Inverse(TElement element);
}

/// <summary>A finite-ball Cayley graph as an ISuccessors witness.</summary>
/// <typeparam name="TElement">The group element type.</typeparam>
public sealed class CayleyDiagram<TElement>
    where TElement : notnull
{
    private readonly Dictionary<TElement, List<TElement>> _edges;
    private readonly List<TElement> _elements;

    private CayleyDiagram(List<TElement> elements, Dictionary<TElement, List<TElement>> edges)
    {
        _elements = elements;
        _edges = edges;
    }

    /// <summary>The finite element set, identity first.</summary>
    public IReadOnlyList<TElement> Elements => _elements;

    /// <summary>Builds the ball of elements word-distance at most radius from the identity.</summary>
    /// <param name="group">The group and its generators.</param>
    /// <param name="radius">The maximum word distance, zero or more.</param>
    /// <returns>The finite Cayley diagram.</returns>
    public static CayleyDiagram<TElement> Ball(ICayleyGroup<TElement> group, int radius)
    {
        ArgumentNullException.ThrowIfNull(group);
        ArgumentOutOfRangeException.ThrowIfNegative(radius);
        var elements = new List<TElement> { group.Identity };
        var seen = new HashSet<TElement> { group.Identity };
        var frontier = new List<TElement> { group.Identity };

        for (var step = 0; step < radius; step++)
        {
            var next = new List<TElement>();

            foreach (var element in frontier)
            {
                foreach (var generator in group.Generators)
                {
                    var product = group.Multiply(element, generator);

                    if (seen.Add(product))
                    {
                        elements.Add(product);
                        next.Add(product);
                    }
                }
            }

            frontier = next;
        }

        var edges = new Dictionary<TElement, List<TElement>>();

        foreach (var element in elements)
        {
            var children = new List<TElement>();

            foreach (var generator in group.Generators)
            {
                var product = group.Multiply(element, generator);

                if (seen.Contains(product))
                {
                    children.Add(product);
                }
            }

            edges[element] = children;
        }

        return new(elements, edges);
    }

    /// <summary>Returns the right-multiplication successors of an element that lie in the ball.</summary>
    /// <param name="vertex">An element of the diagram.</param>
    /// <returns>The view of its outgoing generator edges.</returns>
    public ListChildren<TElement> Successors(TElement vertex) =>
        new(_edges.TryGetValue(vertex, out var children) ? children : []);

    /// <summary>Returns an element's index in the diagram, or -1 when absent.</summary>
    /// <param name="element">The element.</param>
    /// <returns>Its index.</returns>
    public int IndexOf(TElement element)
    {
        for (var index = 0; index < _elements.Count; index++)
        {
            if (EqualityComparer<TElement>.Default.Equals(_elements[index], element))
            {
                return index;
            }
        }

        return -1;
    }

    /// <summary>Finds the word length of a target from the identity by the existing BFS engine.</summary>
    /// <param name="identity">The identity generator element.</param>
    /// <param name="target">The element whose word length is wanted.</param>
    /// <returns>The shortest generator count, or null when outside the ball.</returns>
    public int? WordLength(TElement identity, TElement target) =>
        BreadthFirstDistances.To<CayleySuccessors<TElement>, CayleyVertices<TElement>, TElement, ListChildren<TElement>>(
            new CayleySuccessors<TElement>(this), new CayleyVertices<TElement>(this), identity, target);
}

/// <summary>The diagram's ISuccessors witness exposing the same edge map.</summary>
public readonly struct CayleySuccessors<TElement>(CayleyDiagram<TElement> diagram)
    : ISuccessors<TElement, ListChildren<TElement>>
    where TElement : notnull
{
    /// <inheritdoc/>
    public ListChildren<TElement> Successors(TElement vertex) => diagram.Successors(vertex);
}

/// <summary>The diagram's dense vertex universe for the BFS engine.</summary>
public readonly struct CayleyVertices<TElement>(CayleyDiagram<TElement> diagram) : IDenseVertices<TElement>
    where TElement : notnull
{
    /// <inheritdoc/>
    public int Count => diagram.Elements.Count;

    /// <inheritdoc/>
    public TElement VertexAt(int index) => diagram.Elements[index];

    /// <inheritdoc/>
    public int IndexOf(TElement vertex) => diagram.IndexOf(vertex);
}

/// <summary>What the distance in generators says about a group: how many elements lie at each distance, and how thin its triangles are.</summary>
public static class WordMetric
{
    /// <summary>Counts sphere sizes by generator distance from the identity.</summary>
    /// <typeparam name="TElement">The group element type.</typeparam>
    /// <param name="diagram">The Cayley diagram.</param>
    /// <param name="identity">The identity element.</param>
    /// <returns>Sphere counts indexed by distance.</returns>
    public static int[] GrowthSeries<TElement>(CayleyDiagram<TElement> diagram, TElement identity)
        where TElement : notnull
    {
        var distances = BreadthFirstDistances.From<CayleySuccessors<TElement>, CayleyVertices<TElement>, TElement, ListChildren<TElement>>(
            new CayleySuccessors<TElement>(diagram), new CayleyVertices<TElement>(diagram), identity);
        var series = new int[(distances.Values.DefaultIfEmpty(-1).Max()) + 1];

        foreach (var distance in distances.Values)
        {
            series[distance]++;
        }

        return series;
    }

    /// <summary>Checks the finite Gromov four-point condition with a delta allowance.</summary>
    /// <typeparam name="TElement">The group element type.</typeparam>
    /// <param name="diagram">The Cayley diagram.</param>
    /// <param name="delta">The allowed hyperbolicity constant.</param>
    /// <returns>True when every quadruple satisfies the four-point inequality with allowance 2*delta.</returns>
    public static bool IsDeltaHyperbolic<TElement>(CayleyDiagram<TElement> diagram, int delta)
        where TElement : notnull
    {
        var distances = AllDistances(diagram);

        for (var first = 0; first < diagram.Elements.Count; first++)
        {
            for (var second = 0; second < diagram.Elements.Count; second++)
            {
                for (var third = 0; third < diagram.Elements.Count; third++)
                {
                    for (var fourth = 0; fourth < diagram.Elements.Count; fourth++)
                    {
                        var left = distances[first][second] + distances[third][fourth];
                        var right = Math.Max(
                            distances[first][third] + distances[second][fourth],
                            distances[first][fourth] + distances[second][third]);

                        if (left > right + 2 * delta)
                        {
                            return false;
                        }
                    }
                }
            }
        }

        return true;
    }

    private static int[][] AllDistances<TElement>(CayleyDiagram<TElement> diagram)
        where TElement : notnull
    {
        var all = new int[diagram.Elements.Count][];

        for (var index = 0; index < all.Length; index++)
        {
            var map = BreadthFirstDistances.From<CayleySuccessors<TElement>, CayleyVertices<TElement>, TElement, ListChildren<TElement>>(
                new CayleySuccessors<TElement>(diagram),
                new CayleyVertices<TElement>(diagram),
                diagram.Elements[index]);
            all[index] = [.. diagram.Elements.Select(element => map.GetValueOrDefault(element, 100))];
        }

        return all;
    }
}
