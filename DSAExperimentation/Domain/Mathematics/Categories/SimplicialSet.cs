using DSAExperimentation.Domain.Mathematics.Algebra.Homology;
namespace DSAExperimentation.Domain.Mathematics.Categories;

// Finite simplicial sets and the nerve of a finite category: an ISimplicialSet exposes faces and
// degeneracies in each represented degree, with the simplicial identities checked by the law
// suite. The nerve's n-simplices are chains of n composable category morphisms; faces compose or
// drop endpoints and degeneracies insert identities. Its chain complex reuses U4's FiniteChainHomology.
/// <summary>A finite simplicial set with face and degeneracy operators.</summary>
public interface ISimplicialSet
{
    /// <summary>The highest represented simplex dimension.</summary>
    int Degree { get; }

    /// <summary>The number of n-simplices.</summary>
    /// <param name="degree">The simplex dimension.</param>
    /// <returns>The simplex count.</returns>
    int Count(int degree);

    /// <summary>The face d_i of an n-simplex.</summary>
    /// <param name="degree">The simplex dimension, at least 1.</param>
    /// <param name="simplex">The simplex index.</param>
    /// <param name="faceIndex">The face index in 0..degree.</param>
    /// <returns>The index of the (n-1)-simplex face.</returns>
    int Face(int degree, int simplex, int faceIndex);

    /// <summary>The degeneracy s_j of an n-simplex.</summary>
    /// <param name="degree">The simplex dimension, below <see cref="Degree"/>.</param>
    /// <param name="simplex">The simplex index.</param>
    /// <param name="degeneracyIndex">The degeneracy index in 0..degree.</param>
    /// <returns>The index of the (n+1)-simplex degeneracy.</returns>
    int Degeneracy(int degree, int simplex, int degeneracyIndex);
}

/// <summary>A finite category given by explicit source, target, identity and composition tables.</summary>
public sealed class FiniteCategory
{
    private readonly int[] _sources;
    private readonly int[] _targets;
    private readonly int[] _identities;
    private readonly int[,] _composition;

    /// <summary>Builds a finite category from explicit tables.</summary>
    /// <param name="objectCount">The number of objects.</param>
    /// <param name="sources">The source object of each morphism.</param>
    /// <param name="targets">The target object of each morphism.</param>
    /// <param name="identities">The identity morphism of each object.</param>
    /// <param name="composition">The composition table indexed [after, before].</param>
    public FiniteCategory(
        int objectCount,
        int[] sources,
        int[] targets,
        int[] identities,
        int[,] composition)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(objectCount);
        ArgumentNullException.ThrowIfNull(sources);
        ArgumentNullException.ThrowIfNull(targets);
        ArgumentNullException.ThrowIfNull(identities);
        ArgumentNullException.ThrowIfNull(composition);
        ObjectCount = objectCount;
        MorphismCount = sources.Length;
        _sources = sources;
        _targets = targets;
        _identities = identities;
        _composition = composition;
    }

    /// <summary>The number of objects.</summary>
    public int ObjectCount { get; }

    /// <summary>The number of morphisms.</summary>
    public int MorphismCount { get; }

    /// <summary>The source object of a morphism.</summary>
    /// <param name="morphism">The morphism index.</param>
    /// <returns>The source object.</returns>
    public int Source(int morphism) => _sources[morphism];

    /// <summary>The target object of a morphism.</summary>
    /// <param name="morphism">The morphism index.</param>
    /// <returns>The target object.</returns>
    public int Target(int morphism) => _targets[morphism];

    /// <summary>The identity morphism at an object.</summary>
    /// <param name="objectIndex">The object index.</param>
    /// <returns>The identity morphism.</returns>
    public int Identity(int objectIndex) => _identities[objectIndex];

    /// <summary>Composes two composable morphisms: after ∘ before.</summary>
    /// <param name="after">The morphism applied second.</param>
    /// <param name="before">The morphism applied first.</param>
    /// <returns>The composite morphism.</returns>
    public int Compose(int after, int before) => _composition[after, before];
}

/// <summary>The nerve of a finite category up to a chosen simplex degree.</summary>
public sealed class NerveSimplicialSet : ISimplicialSet
{
    private readonly FiniteCategory _category;
    private readonly List<Chain>[] _chains;
    private readonly Dictionary<string, int>[] _indices;

    /// <summary>Builds the nerve through the given maximum simplex dimension.</summary>
    /// <param name="category">The finite category.</param>
    /// <param name="maxDegree">The highest represented dimension.</param>
    public NerveSimplicialSet(FiniteCategory category, int maxDegree)
    {
        ArgumentNullException.ThrowIfNull(category);
        ArgumentOutOfRangeException.ThrowIfNegative(maxDegree);
        _category = category;
        Degree = maxDegree;
        _chains = new List<Chain>[maxDegree + 1];
        _indices = new Dictionary<string, int>[maxDegree + 1];

        for (var degree = 0; degree <= maxDegree; degree++)
        {
            _chains[degree] = [];
            _indices[degree] = new Dictionary<string, int>(StringComparer.Ordinal);
        }

        for (var objectIndex = 0; objectIndex < category.ObjectCount; objectIndex++)
        {
            Add(0, new Chain(objectIndex, []));
        }

        for (var degree = 1; degree <= maxDegree; degree++)
        {
            foreach (var previous in _chains[degree - 1])
            {
                var endObject = previous.Morphisms.Length == 0
                    ? previous.Start
                    : category.Target(previous.Morphisms[^1]);

                for (var morphism = 0; morphism < category.MorphismCount; morphism++)
                {
                    if (category.Source(morphism) == endObject)
                    {
                        Add(degree, new Chain(previous.Start, [.. previous.Morphisms, morphism]));
                    }
                }
            }
        }
    }

    /// <inheritdoc/>
    public int Degree { get; }

    /// <inheritdoc/>
    public int Count(int degree) => _chains[degree].Count;

    /// <inheritdoc/>
    public int Face(int degree, int simplex, int faceIndex)
    {
        if (degree < 1 || faceIndex < 0 || faceIndex > degree)
        {
            throw new ArgumentOutOfRangeException(nameof(faceIndex));
        }

        var chain = _chains[degree][simplex];
        var morphisms = chain.Morphisms;

        if (faceIndex == 0)
        {
            var start = _category.Target(morphisms[0]);
            return IndexOf(degree - 1, new Chain(start, morphisms[1..]));
        }

        if (faceIndex == degree)
        {
            return IndexOf(degree - 1, new Chain(chain.Start, morphisms[..^1]));
        }

        var merged = _category.Compose(morphisms[faceIndex], morphisms[faceIndex - 1]);
        var result = new int[degree - 1];

        for (var index = 0; index < faceIndex - 1; index++)
        {
            result[index] = morphisms[index];
        }

        result[faceIndex - 1] = merged;

        for (var index = faceIndex + 1; index < degree; index++)
        {
            result[index - 1] = morphisms[index];
        }

        return IndexOf(degree - 1, new Chain(chain.Start, result));
    }

    /// <inheritdoc/>
    public int Degeneracy(int degree, int simplex, int degeneracyIndex)
    {
        if (degree >= Degree || degeneracyIndex < 0 || degeneracyIndex > degree)
        {
            throw new ArgumentOutOfRangeException(nameof(degeneracyIndex));
        }

        var chain = _chains[degree][simplex];
        var morphisms = chain.Morphisms;
        var objectIndex = degeneracyIndex == 0
            ? chain.Start
            : _category.Target(morphisms[degeneracyIndex - 1]);
        var identity = _category.Identity(objectIndex);
        var result = new int[degree + 1];

        for (var index = 0; index < degeneracyIndex; index++)
        {
            result[index] = morphisms[index];
        }

        result[degeneracyIndex] = identity;

        for (var index = degeneracyIndex; index < degree; index++)
        {
            result[index + 1] = morphisms[index];
        }

        return IndexOf(degree + 1, new Chain(chain.Start, result));
    }

    private void Add(int degree, Chain chain)
    {
        var key = Key(chain);

        if (_indices[degree].ContainsKey(key))
        {
            return;
        }

        _indices[degree][key] = _chains[degree].Count;
        _chains[degree].Add(chain);
    }

    private int IndexOf(int degree, Chain chain)
    {
        var key = Key(chain);

        if (!_indices[degree].TryGetValue(key, out var index))
        {
            throw new InvalidOperationException("The face or degeneracy is not a generated simplex.");
        }

        return index;
    }

    private static string Key(Chain chain) =>
        $"{chain.Start}|{string.Join(",", chain.Morphisms)}";

    private sealed record Chain(int Start, int[] Morphisms);
}

/// <summary>Checks the simplicial identities on a finite simplicial set.</summary>
public static class SimplicialSetLaws
{
    /// <summary>Verifies all face, degeneracy and mixed simplicial identities within the represented degree.</summary>
    /// <param name="set">The finite simplicial set.</param>
    /// <returns>True when every in-range identity holds.</returns>
    public static bool SatisfiesIdentities(ISimplicialSet set)
    {
        ArgumentNullException.ThrowIfNull(set);

        for (var degree = 2; degree <= set.Degree; degree++)
        {
            for (var simplex = 0; simplex < set.Count(degree); simplex++)
            {
                for (var first = 0; first < degree; first++)
                {
                    for (var second = first + 1; second <= degree; second++)
                    {
                        var left = set.Face(
                            degree - 1,
                            set.Face(degree, simplex, second),
                            first);
                        var right = set.Face(
                            degree - 1,
                            set.Face(degree, simplex, first),
                            second - 1);

                        if (left != right)
                        {
                            return false;
                        }
                    }
                }
            }
        }

        return CheckDegeneracyFaces(set);
    }

    private static bool CheckDegeneracyFaces(ISimplicialSet set)
    {
        for (var degree = 0; degree < set.Degree; degree++)
        {
            for (var simplex = 0; simplex < set.Count(degree); simplex++)
            {
                for (var degeneracy = 0; degeneracy <= degree; degeneracy++)
                {
                    var degenerated = set.Degeneracy(degree, simplex, degeneracy);

                    for (var face = 0; face <= degree + 1; face++)
                    {
                        if (face == degeneracy || face == degeneracy + 1)
                        {
                            if (set.Face(degree + 1, degenerated, face) != simplex)
                            {
                                return false;
                            }

                            continue;
                        }

                        if (degree == 0)
                        {
                            continue;
                        }

                        var expected = face < degeneracy
                            ? set.Degeneracy(
                                degree - 1,
                                set.Face(degree, simplex, face),
                                degeneracy - 1)
                            : set.Degeneracy(
                                degree - 1,
                                set.Face(degree, simplex, face - 1),
                                degeneracy);

                        if (set.Face(degree + 1, degenerated, face) != expected)
                        {
                            return false;
                        }
                    }
                }
            }
        }

        return CheckDegeneracyDegeneracy(set);
    }

    private static bool CheckDegeneracyDegeneracy(ISimplicialSet set)
    {
        for (var degree = 0; degree + 2 <= set.Degree; degree++)
        {
            for (var simplex = 0; simplex < set.Count(degree); simplex++)
            {
                for (var first = 0; first <= degree; first++)
                {
                    for (var second = first; second <= degree; second++)
                    {
                        var left = set.Degeneracy(
                            degree + 1,
                            set.Degeneracy(degree, simplex, second),
                            first);
                        var right = set.Degeneracy(
                            degree + 1,
                            set.Degeneracy(degree, simplex, first),
                            second + 1);

                        if (left != right)
                        {
                            return false;
                        }
                    }
                }
            }
        }

        return true;
    }
}
