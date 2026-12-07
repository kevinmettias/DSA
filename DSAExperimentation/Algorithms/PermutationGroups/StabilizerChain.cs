using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

namespace DSAExperimentation.Algorithms.PermutationGroups;

// A permutation group known from its generators, held as Sims's stabilizer chain: for each point k,
// the group G(k) of elements fixing every point below k, and a table of representatives, one element
// of G(k) for each point of k's orbit under G(k), sending k there. Every element of the group is then
// one product of representatives, one per level, so the group's order is the product of the orbits'
// sizes, and an element belongs exactly when sifting it, dividing out one representative a level,
// reaches the identity. The chain is built by Knuth's formulation of the Schreier-Sims algorithm
// ("Efficient representation of perm groups", 1991): adding a generator to a level closes that
// level's table under it, and every element found at a level whose representative is already known
// yields an element of the next level down, kept as a new generator there when it does not sift. A
// group of degree n is held in at most n squared representatives however large it is: the Rubik's
// cube's 43,252,003,274,489,856,000 elements in a few hundred.
/// <summary>A permutation group as a stabilizer chain: its order and a membership test, built by Schreier-Sims.</summary>
public sealed class StabilizerChain
{
    private readonly int _degree;

    // [k][j]: an element fixing every point below k and sending k to j, or null when j is not in
    // k's orbit; and that element's inverse, kept for sifting.
    private readonly Permutation?[][] _representatives;
    private readonly Permutation?[][] _inverses;

    // The generators added at each level, all of them fixing every point below it.
    private readonly List<Permutation>[] _generators;

    /// <summary>Builds the chain of the group some permutations generate.</summary>
    /// <param name="degree">How many points the permutations move, one or more.</param>
    /// <param name="generators">The generators, each of that degree.</param>
    /// <exception cref="ArgumentException">A generator's degree differs.</exception>
    public StabilizerChain(int degree, IEnumerable<Permutation> generators)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(degree);
        _degree = degree;
        _representatives = new Permutation?[degree][];
        _inverses = new Permutation?[degree][];
        _generators = new List<Permutation>[degree];
        var identity = Permutation.Identity(degree);

        for (var level = 0; level < degree; level++)
        {
            _representatives[level] = new Permutation?[degree];
            _inverses[level] = new Permutation?[degree];
            _representatives[level][level] = identity;
            _inverses[level][level] = identity;
            _generators[level] = [];
        }

        foreach (var generator in generators)
        {
            if (generator.Degree != degree)
            {
                throw new ArgumentException("Every generator must have the chain's degree.", nameof(generators));
            }

            if (!Sifts(generator, 0))
            {
                Extend(0, generator);
            }
        }
    }

    /// <summary>The group's order: the product of every level's orbit size.</summary>
    public BigInteger Order
    {
        get
        {
            var order = BigInteger.One;

            foreach (var size in OrbitSizes)
            {
                order *= size;
            }

            return order;
        }
    }

    /// <summary>Each level's orbit size, the point k's orbit under the elements fixing every point below k.</summary>
    public IReadOnlyList<int> OrbitSizes =>
        [.. _representatives.Select(level => level.Count(representative => representative is not null))];

    /// <summary>Finds whether a permutation belongs to the group.</summary>
    /// <param name="permutation">A permutation of the chain's degree.</param>
    /// <returns>Whether it sifts through every level to the identity.</returns>
    public bool Contains(Permutation permutation) => permutation.Degree == _degree && Sifts(permutation, 0);

    // Divides out a representative per level from the given one down; false at the first level whose
    // table lacks the element's image.
    private bool Sifts(Permutation element, int fromLevel)
    {
        for (var level = fromLevel; level < _degree; level++)
        {
            var inverse = _inverses[level][element.Apply(level)];

            if (inverse is null)
            {
                return false;
            }

            element = inverse.Value.After(element);
        }

        return true;
    }

    // Knuth's A: adds an element of G(level) to the level's generators and closes the level's table
    // under it, combining it with every representative already there.
    private void Extend(int level, Permutation generator)
    {
        _generators[level].Add(generator);

        foreach (var representative in _representatives[level].OfType<Permutation>().ToArray())
        {
            Close(level, generator.After(representative));
        }
    }

    // Knuth's B: makes an element of G(level) represented. A new image becomes a representative, and
    // the level's generators carry it on; a known image gives, against its representative, an element
    // fixing the level's point too, which the next level must hold.
    private void Close(int level, Permutation element)
    {
        var image = element.Apply(level);
        var representative = _representatives[level][image];

        if (representative is null)
        {
            _representatives[level][image] = element;
            _inverses[level][image] = element.Inverse();

            foreach (var generator in _generators[level].ToArray())
            {
                Close(level, generator.After(element));
            }

            return;
        }

        var stabilized = _inverses[level][image]!.Value.After(element);

        if (!Sifts(stabilized, level + 1))
        {
            Extend(level + 1, stabilized);
        }
    }
}
