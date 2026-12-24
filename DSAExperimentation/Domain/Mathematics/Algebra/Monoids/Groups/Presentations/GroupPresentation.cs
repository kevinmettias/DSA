using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Modules;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Presentations;

// A group given by generators and by words in them that are to be the identity. Letters are numbers other than 0: k + 1 is
// generator k and -(k + 1) its inverse. Whether such a group is trivial cannot be decided in general, so what is offered is
// what can be: the largest abelian quotient, always, and the cosets of a subgroup when they are found within a limit.
/// <summary>A finitely presented group.</summary>
public sealed class GroupPresentation
{
    /// <summary>Presents a group.</summary>
    /// <param name="generatorCount">The number of generators.</param>
    /// <param name="relators">The words that are the identity: k + 1 stands for generator k and -(k + 1) for its inverse.</param>
    public GroupPresentation(int generatorCount, params IReadOnlyList<int[]> relators)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(generatorCount);
        ArgumentNullException.ThrowIfNull(relators);
        GeneratorCount = generatorCount;
        Relators = relators;

        foreach (var relator in relators)
        {
            RequireWord(relator);
        }
    }

    /// <summary>The number of generators.</summary>
    public int GeneratorCount { get; }

    /// <summary>The words that are the identity.</summary>
    public IReadOnlyList<int[]> Relators { get; }

    /// <summary>The group with all its generators made to commute.</summary>
    /// <returns>The largest abelian quotient, in which only how often a relator uses each generator still matters.</returns>
    public AbelianInvariants Abelianization() => AbelianInvariants.OfRelations(
        [.. Relators.Select(relator => Enumerable.Range(1, GeneratorCount)
            .Select(letter => (BigInteger)(relator.Count(own => own == letter) - relator.Count(own => own == -letter))).ToArray())],
        GeneratorCount);

    /// <summary>The group as permutations of the cosets of a subgroup.</summary>
    /// <param name="subgroup">Words that generate the subgroup; none for the trivial one, whose cosets are the elements.</param>
    /// <param name="limit">The most cosets to number on the way, which can be more than there are in the end.</param>
    /// <returns>The cosets, or null when the limit was reached, which says nothing about their number.</returns>
    public CosetTable? Cosets(IReadOnlyList<int[]> subgroup, int limit)
    {
        ArgumentNullException.ThrowIfNull(subgroup);
        ArgumentOutOfRangeException.ThrowIfLessThan(limit, 1);

        foreach (var word in subgroup)
        {
            RequireWord(word);
        }

        return CosetEnumeration.Run(this, subgroup, limit);
    }

    /// <summary>The number of elements, when it is found within a limit.</summary>
    /// <param name="limit">The most elements to number on the way.</param>
    /// <returns>The order of the group, or null when the limit was reached: the group may be infinite or only large.</returns>
    public int? Order(int limit) => Cosets([], limit)?.Count;

    private void RequireWord(int[] word)
    {
        ArgumentNullException.ThrowIfNull(word);

        if (word.Any(letter => letter == 0 || letter > GeneratorCount || letter < -GeneratorCount))
        {
            throw new ArgumentException("A letter stands for no generator.", nameof(word));
        }
    }
}
