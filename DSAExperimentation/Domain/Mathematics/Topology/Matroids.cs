using System.Numerics;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.Domain.Computing.FloatingPoint;
using DSAExperimentation.Domain.Mathematics.Algebra.Modules;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Topology;

// A matroid is a finite ground set with an independence law: every subset of an independent set is
// independent, the empty set is independent, and when two independent sets differ in size the smaller
// can be enlarged from the larger (the exchange axiom). No field, metric or topology appears in the
// contract - that is the point. The rank function r(S) is the largest independent subset of S; it is
// monotone, bounded by |S|, and submodular (the discrete convexity content): r(A)+r(B) >= r(A union B)+r(A intersect B).
// The vector and graphic witnesses reduce to U1's field/vector-space arithmetic and the graph framework's
// adjacency traversal, and the law suite checks every axiom on small finite ground sets.
/// <summary>A finite matroid: a ground set with an independence and rank law.</summary>
/// <typeparam name="TElement">The ground element type.</typeparam>
public interface IMatroid<TElement>
    where TElement : notnull
{
    /// <summary>The finite ground set; its elements are distinct.</summary>
    IReadOnlyList<TElement> GroundSet { get; }

    /// <summary>Says whether a subset of the ground set is independent.</summary>
    /// <param name="elements">A subset of the ground set.</param>
    /// <returns>True when the subset is independent.</returns>
    bool IsIndependent(IReadOnlyList<TElement> elements);

    /// <summary>Returns the rank of a subset: the largest independent subset size inside it.</summary>
    /// <param name="elements">A subset of the ground set.</param>
    /// <returns>The rank of the subset.</returns>
    int Rank(IReadOnlyList<TElement> elements);
}

/// <summary>Law checks for matroids: heredity, exchange, rank axioms and submodularity.</summary>
public static class MatroidLaws
{
    /// <summary>Checks the empty-set and hereditary independence axioms.</summary>
    /// <typeparam name="TElement">The ground element type.</typeparam>
    /// <param name="matroid">The matroid candidate.</param>
    /// <returns>True when the empty set and every subset of an independent set are independent.</returns>
    public static bool IsHereditary<TElement>(IMatroid<TElement> matroid)
        where TElement : notnull
    {
        ArgumentNullException.ThrowIfNull(matroid);

        if (!matroid.IsIndependent([]))
        {
            return false;
        }

        foreach (var subset in Subsets(matroid.GroundSet))
        {
            if (!matroid.IsIndependent(subset))
            {
                continue;
            }

            for (var index = 0; index < subset.Count; index++)
            {
                var smaller = new TElement[subset.Count - 1];

                for (var copy = 0; copy < index; copy++)
                {
                    smaller[copy] = subset[copy];
                }

                for (var copy = index + 1; copy < subset.Count; copy++)
                {
                    smaller[copy - 1] = subset[copy];
                }

                if (!matroid.IsIndependent(smaller))
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>Checks the matroid exchange axiom for every pair of independent subsets.</summary>
    /// <typeparam name="TElement">The ground element type.</typeparam>
    /// <param name="matroid">The matroid candidate.</param>
    /// <returns>True when every smaller independent set can be enlarged from a larger one.</returns>
    public static bool SatisfiesExchange<TElement>(IMatroid<TElement> matroid)
        where TElement : notnull
    {
        ArgumentNullException.ThrowIfNull(matroid);
        var independent = Subsets(matroid.GroundSet).Where(matroid.IsIndependent).ToList();

        foreach (var smaller in independent)
        {
            var smallerSet = smaller.ToHashSet();

            foreach (var larger in independent)
            {
                if (larger.Count <= smaller.Count)
                {
                    continue;
                }

                var extended = false;

                foreach (var candidate in larger)
                {
                    if (smallerSet.Contains(candidate))
                    {
                        continue;
                    }

                    var enlarged = new List<TElement>(smaller) { candidate };

                    if (matroid.IsIndependent(enlarged))
                    {
                        extended = true;
                        break;
                    }
                }

                if (!extended)
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>Checks that Rank is the maximum independent subset size and is bounded and monotone.</summary>
    /// <typeparam name="TElement">The ground element type.</typeparam>
    /// <param name="matroid">The matroid candidate.</param>
    /// <returns>True when the rank axioms hold.</returns>
    public static bool SatisfiesRankAxioms<TElement>(IMatroid<TElement> matroid)
        where TElement : notnull
    {
        ArgumentNullException.ThrowIfNull(matroid);

        if (matroid.Rank([]) != 0)
        {
            return false;
        }

        var subsets = Subsets(matroid.GroundSet);

        foreach (var subset in subsets)
        {
            var rank = matroid.Rank(subset);

            if (rank < 0 || rank > subset.Count)
            {
                return false;
            }

            var maximumIndependent = 0;
            var subsetSet = subset.ToHashSet();

            foreach (var inner in subsets)
            {
                if (inner.Count <= maximumIndependent || !inner.All(subsetSet.Contains))
                {
                    continue;
                }

                if (matroid.IsIndependent(inner))
                {
                    maximumIndependent = inner.Count;
                }
            }

            if (rank != maximumIndependent)
            {
                return false;
            }

            foreach (var larger in subsets)
            {
                if (subsetSet.IsSubsetOf(larger) && matroid.Rank(larger) < rank)
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>Checks the submodular inequality r(A)+r(B) ≥ r(A∪B)+r(A∩B).</summary>
    /// <typeparam name="TElement">The ground element type.</typeparam>
    /// <param name="matroid">The matroid candidate.</param>
    /// <returns>True when the rank function is submodular on every pair of subsets.</returns>
    public static bool IsRankSubmodular<TElement>(IMatroid<TElement> matroid)
        where TElement : notnull
    {
        ArgumentNullException.ThrowIfNull(matroid);
        var subsets = Subsets(matroid.GroundSet);

        foreach (var left in subsets)
        {
            var leftSet = left.ToHashSet();

            foreach (var right in subsets)
            {
                var rightSet = right.ToHashSet();
                var union = leftSet.Union(rightSet).ToList();
                var intersection = leftSet.Intersect(rightSet).ToList();
                var leftSide = matroid.Rank(left) + matroid.Rank(right);
                var rightSide = matroid.Rank(union) + matroid.Rank(intersection);

                if (leftSide < rightSide)
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>Checks all matroid axioms and rank submodularity.</summary>
    /// <typeparam name="TElement">The ground element type.</typeparam>
    /// <param name="matroid">The matroid candidate.</param>
    /// <returns>True when every law holds.</returns>
    public static bool SatisfiesAll<TElement>(IMatroid<TElement> matroid)
        where TElement : notnull =>
        IsHereditary(matroid)
        && SatisfiesExchange(matroid)
        && SatisfiesRankAxioms(matroid)
        && IsRankSubmodular(matroid);

    /// <summary>Enumerates all subsets of a finite list without duplicates.</summary>
    /// <typeparam name="TElement">The element type.</typeparam>
    /// <param name="groundSet">The finite list.</param>
    /// <returns>Every subset in mask order.</returns>
    public static IReadOnlyList<IReadOnlyList<TElement>> Subsets<TElement>(IReadOnlyList<TElement> groundSet)
    {
        ArgumentNullException.ThrowIfNull(groundSet);
        var result = new List<IReadOnlyList<TElement>>(1 << groundSet.Count);

        for (var mask = 0; mask < (1 << groundSet.Count); mask++)
        {
            var subset = new List<TElement>();

            for (var index = 0; index < groundSet.Count; index++)
            {
                if ((mask & (1 << index)) != 0)
                {
                    subset.Add(groundSet[index]);
                }
            }

            result.Add(subset);
        }

        return result;
    }
}

/// <summary>Coordinates over U1's prime field witness, implementing U1's vector-space contract.</summary>
/// <typeparam name="TField">The coefficient field witness.</typeparam>
public readonly struct CoordinateVectorSpace<TField> : IVectorSpace<long[], long>
    where TField : struct, IField<long>
{
    /// <inheritdoc/>
    public static long[] Identity => [];

    /// <inheritdoc/>
    public static long[] Combine(long[] left, long[] right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        var size = Math.Max(left.Length, right.Length);
        var result = new long[size];

        for (var index = 0; index < size; index++)
        {
            var leftValue = index < left.Length ? left[index] : TField.Identity;
            var rightValue = index < right.Length ? right[index] : TField.Identity;
            result[index] = TField.Combine(leftValue, rightValue);
        }

        return result;
    }

    /// <inheritdoc/>
    public static long[] Invert(long[] value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var result = new long[value.Length];

        for (var index = 0; index < value.Length; index++)
        {
            result[index] = TField.Invert(value[index]);
        }

        return result;
    }

    /// <inheritdoc/>
    public static long[] Scale(long[] value, long scalar)
    {
        ArgumentNullException.ThrowIfNull(value);
        var result = new long[value.Length];

        for (var index = 0; index < value.Length; index++)
        {
            result[index] = TField.Multiply(value[index], scalar);
        }

        return result;
    }
}

/// <summary>The vector matroid of a finite list of coordinate vectors over a U1 field witness.</summary>
/// <typeparam name="TField">The coefficient field witness.</typeparam>
public sealed class VectorMatroid<TField> : IMatroid<int>
    where TField : struct, IField<long>
{
    private readonly long[][] _vectors;

    /// <summary>Builds the matroid whose ground elements are the supplied vectors' indices.</summary>
    /// <param name="vectors">The coordinate vectors, all of the same dimension.</param>
    public VectorMatroid(IReadOnlyList<long[]> vectors)
    {
        ArgumentNullException.ThrowIfNull(vectors);

        if (vectors.Count == 0)
        {
            _vectors = [];
            GroundSet = [];
            return;
        }

        var dimension = vectors[0].Length;
        _vectors = new long[vectors.Count][];

        for (var index = 0; index < vectors.Count; index++)
        {
            ArgumentNullException.ThrowIfNull(vectors[index]);

            if (vectors[index].Length != dimension)
            {
                throw new ArgumentException("All vectors must have the same dimension.", nameof(vectors));
            }

            _vectors[index] = (long[])vectors[index].Clone();
        }

        GroundSet = Enumerable.Range(0, vectors.Count).ToArray();
    }

    /// <inheritdoc/>
    public IReadOnlyList<int> GroundSet { get; }

    /// <inheritdoc/>
    public bool IsIndependent(IReadOnlyList<int> elements)
    {
        ArgumentNullException.ThrowIfNull(elements);
        var distinct = elements.Distinct().ToList();
        return distinct.Count == Rank(distinct);
    }

    /// <inheritdoc/>
    public int Rank(IReadOnlyList<int> elements)
    {
        ArgumentNullException.ThrowIfNull(elements);
        var rows = new List<long[]>();

        foreach (var index in elements.Distinct())
        {
            if (index < 0 || index >= _vectors.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(elements));
            }

            rows.Add((long[])_vectors[index].Clone());
        }

        if (rows.Count == 0 || rows[0].Length == 0)
        {
            return 0;
        }

        var dimension = rows[0].Length;
        var rank = 0;

        for (var column = 0; column < dimension && rank < rows.Count; column++)
        {
            var pivot = rank;

            while (pivot < rows.Count && rows[pivot][column] == TField.Identity)
            {
                pivot++;
            }

            if (pivot == rows.Count)
            {
                continue;
            }

            (rows[rank], rows[pivot]) = (rows[pivot], rows[rank]);
            var inverse = TField.MultiplicativeInverse(rows[rank][column]);
            rows[rank] = CoordinateVectorSpace<TField>.Scale(rows[rank], inverse);

            for (var row = rank + 1; row < rows.Count; row++)
            {
                var factor = rows[row][column];

                if (factor == TField.Identity)
                {
                    continue;
                }

                var scaled = CoordinateVectorSpace<TField>.Scale(rows[rank], factor);
                rows[row] = CoordinateVectorSpace<TField>.Combine(rows[row], CoordinateVectorSpace<TField>.Invert(scaled));
            }

            rank++;
        }

        return rank;
    }
}

// A chirotope keeps only the sign of the determinant of every triple. Its laws are those of determinants with the numbers
// forgotten: exchanging two vectors turns the sign, and the three products in each relation of Grassmann and Plücker,
// which add up to 0, must be able to do so, that is they are all 0 or two of them have opposite signs. The sign is worked
// out in integers in the same proportions as the coordinates, so it is that of the vectors as given, however short.
/// <summary>A rank-3 oriented matroid chirotope realized by finite vectors.</summary>
public sealed class OrientedMatroid
{
    private readonly BigInteger[][] _vectors;
    private readonly int[] _orientationSigns;

    /// <summary>Builds an oriented matroid from vectors in R^3.</summary>
    /// <param name="vectors">The ground-set vectors, each with three coordinates.</param>
    public OrientedMatroid(IReadOnlyList<double[]> vectors)
    {
        ArgumentNullException.ThrowIfNull(vectors);
        if (vectors.Count < 3 || vectors.Any(vector => vector is null || vector.Length != 3))
        {
            throw new ArgumentException("At least three 3D vectors are required.", nameof(vectors));
        }

        _vectors = vectors.Select(CommonIntegerMultiple.Of).ToArray();
        _orientationSigns = Enumerable.Repeat(1, _vectors.Length).ToArray();
    }

    private OrientedMatroid(BigInteger[][] vectors, int[] orientationSigns)
    {
        _vectors = vectors;
        _orientationSigns = orientationSigns;
    }

    /// <summary>The number of ground-set elements.</summary>
    public int ElementCount => _vectors.Length;

    /// <summary>Computes the chirotope sign of an ordered triple.</summary>
    /// <param name="first">The first element index.</param>
    /// <param name="second">The second element index.</param>
    /// <param name="third">The third element index.</param>
    /// <returns>-1, 0 or +1 for negative, coplanar or positive orientation.</returns>
    public int Chirotope(int first, int second, int third)
    {
        ValidateIndex(first);
        ValidateIndex(second);
        ValidateIndex(third);
        return Determinant(_vectors[first], _vectors[second], _vectors[third]).Sign
            * _orientationSigns[first] * _orientationSigns[second] * _orientationSigns[third];
    }

    /// <summary>Returns a reoriented copy flipping the sign on triples containing the element.</summary>
    /// <param name="element">The element to reorient.</param>
    /// <returns>The reoriented oriented matroid.</returns>
    public OrientedMatroid Reorient(int element)
    {
        ValidateIndex(element);
        var signs = (int[])_orientationSigns.Clone();
        signs[element] = -signs[element];
        return new OrientedMatroid(_vectors, signs);
    }

    /// <summary>Checks the alternating chirotope law.</summary>
    /// <returns>True when swapping two arguments reverses the sign.</returns>
    public bool IsAlternating() => IsAlternating(ElementCount, Chirotope);

    /// <summary>Checks the alternating law on any assignment of signs to triples.</summary>
    /// <param name="elementCount">The number of ground-set elements.</param>
    /// <param name="sign">The sign of an ordered triple of elements.</param>
    /// <returns>True when swapping two arguments reverses the sign.</returns>
    public static bool IsAlternating(int elementCount, Func<int, int, int, int> sign)
    {
        ArgumentNullException.ThrowIfNull(sign);
        var elements = Enumerable.Range(0, elementCount).ToArray();
        return elements.All(first => elements.All(second => elements.All(third =>
            sign(first, second, third) == -sign(second, first, third)
            && sign(first, second, third) == -sign(first, third, second))));
    }

    /// <summary>Checks the signs of the three-term Grassmann-Plücker relations.</summary>
    /// <returns>True when the three products of every relation can add up to 0.</returns>
    public bool SatisfiesGrassmannPlucker() => SatisfiesGrassmannPlucker(ElementCount, Chirotope);

    /// <summary>Checks the Grassmann-Plücker relations on any alternating assignment of signs to triples.</summary>
    /// <param name="elementCount">The number of ground-set elements.</param>
    /// <param name="sign">The sign of an ordered triple of elements.</param>
    /// <returns>True when the three products of every relation can add up to 0, which makes the signs an oriented matroid.</returns>
    public static bool SatisfiesGrassmannPlucker(int elementCount, Func<int, int, int, int> sign)
    {
        ArgumentNullException.ThrowIfNull(sign);

        for (var a = 0; a < elementCount; a++)
        {
            for (var b = 0; b < elementCount; b++)
            {
                for (var c = b + 1; c < elementCount; c++)
                {
                    for (var d = c + 1; d < elementCount; d++)
                    {
                        for (var e = d + 1; e < elementCount; e++)
                        {
                            var first = sign(a, b, c) * sign(a, d, e);
                            var second = -sign(a, b, d) * sign(a, c, e);
                            var third = sign(a, b, e) * sign(a, c, d);
                            var canVanish = Math.Min(first, Math.Min(second, third)) == -Math.Max(first, Math.Max(second, third));

                            if (!canVanish)
                            {
                                return false;
                            }
                        }
                    }
                }
            }
        }

        return true;
    }

    private static BigInteger Determinant(BigInteger[] first, BigInteger[] second, BigInteger[] third) =>
        (first[0] * ((second[1] * third[2]) - (second[2] * third[1])))
        - (first[1] * ((second[0] * third[2]) - (second[2] * third[0])))
        + (first[2] * ((second[0] * third[1]) - (second[1] * third[0])));

    private void ValidateIndex(int index)
    {
        if (index < 0 || index >= _vectors.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
    }
}

/// <summary>An undirected graph edge used as a graphic matroid ground element.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <param name="First">The first endpoint.</param>
/// <param name="Second">The second endpoint.</param>
public readonly record struct GraphEdge<TVertex>(TVertex First, TVertex Second);

/// <summary>The graphic matroid of a finite graph: independent sets are forests.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
public sealed class GraphicMatroid<TVertex> : IMatroid<int>
    where TVertex : notnull
{
    private readonly List<TVertex> _vertices;
    private readonly List<GraphEdge<TVertex>> _edges;

    /// <summary>Builds the graphic matroid of a finite graph.</summary>
    /// <param name="vertices">The distinct graph vertices.</param>
    /// <param name="edges">The graph edges; ground element i is edge i.</param>
    public GraphicMatroid(IReadOnlyList<TVertex> vertices, IReadOnlyList<GraphEdge<TVertex>> edges)
    {
        ArgumentNullException.ThrowIfNull(vertices);
        ArgumentNullException.ThrowIfNull(edges);
        _vertices = [.. vertices];
        _edges = [.. edges];
        GroundSet = Enumerable.Range(0, edges.Count).ToArray();
    }

    /// <inheritdoc/>
    public IReadOnlyList<int> GroundSet { get; }

    /// <inheritdoc/>
    public bool IsIndependent(IReadOnlyList<int> elements)
    {
        ArgumentNullException.ThrowIfNull(elements);
        var distinct = elements.Distinct().ToList();
        return distinct.Count == Rank(distinct);
    }

    /// <inheritdoc/>
    public int Rank(IReadOnlyList<int> elements)
    {
        ArgumentNullException.ThrowIfNull(elements);
        var adjacency = new Dictionary<TVertex, List<TVertex>>();

        foreach (var vertex in _vertices)
        {
            adjacency[vertex] = [];
        }

        foreach (var index in elements.Distinct())
        {
            if (index < 0 || index >= _edges.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(elements));
            }

            var edge = _edges[index];

            if (!adjacency.TryGetValue(edge.First, out var firstNeighbors)
                || !adjacency.TryGetValue(edge.Second, out var secondNeighbors))
            {
                throw new ArgumentException("An edge endpoint is not a vertex of the graph.", nameof(elements));
            }

            firstNeighbors.Add(edge.Second);
            secondNeighbors.Add(edge.First);
        }

        var visited = new HashSet<TVertex>();
        var components = 0;

        foreach (var start in _vertices)
        {
            if (!visited.Add(start))
            {
                continue;
            }

            components++;
            var stack = new Stack<TVertex>();
            stack.Push(start);

            while (stack.Count > 0)
            {
                var current = stack.Pop();
                var children = new ListChildren<TVertex>(adjacency[current]);

                for (var index = 0; index < children.Count; index++)
                {
                    var next = children.Get(index);

                    if (visited.Add(next))
                    {
                        stack.Push(next);
                    }
                }
            }
        }

        return _vertices.Count - components;
    }
}
