using DSAExperimentation.Relations.Graphs;

namespace DSAExperimentation.Relations.Orders;

/// <summary>Finite mereology: strict part-of relations, overlap and atoms.</summary>
public static class Mereology
{
    /// <summary>Checks that a proper-part relation is irreflexive and transitive.</summary>
    /// <param name="properPart">The square proper-part matrix.</param>
    /// <returns>True when the relation is a strict partial order.</returns>
    public static bool IsStrictPartialOrder(bool[][] properPart)
    {
        ArgumentNullException.ThrowIfNull(properPart);

        return properPart.Length > 0
            ? RelationLaws.IsStrictOrder(new JaggedWeights<bool>(properPart, properPart.Length))
            : throw new ArgumentException("The part-of matrix must be nonempty and square.", nameof(properPart));
    }

    /// <summary>Checks whether two objects share a common part.</summary>
    /// <param name="first">The first object.</param>
    /// <param name="second">The second object.</param>
    /// <param name="properPart">The proper-part matrix.</param>
    /// <returns>True when some object is (improperly) part of both.</returns>
    public static bool Overlaps(int first, int second, bool[][] properPart)
    {
        ArgumentNullException.ThrowIfNull(properPart);
        var count = properPart.Length;
        if (first < 0 || first >= count || second < 0 || second >= count)
        {
            throw new ArgumentOutOfRangeException(nameof(first));
        }

        for (var part = 0; part < count; part++)
        {
            var partOfFirst = part == first || properPart[part][first];
            var partOfSecond = part == second || properPart[part][second];
            if (partOfFirst && partOfSecond)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Checks whether an object has no proper part.</summary>
    /// <param name="candidate">The candidate atom.</param>
    /// <param name="properPart">The proper-part matrix.</param>
    /// <returns>True when no other object is a proper part of candidate.</returns>
    public static bool IsAtom(int candidate, bool[][] properPart)
    {
        ArgumentNullException.ThrowIfNull(properPart);
        if (candidate < 0 || candidate >= properPart.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(candidate));
        }

        for (var other = 0; other < properPart.Length; other++)
        {
            if (properPart[other][candidate])
            {
                return false;
            }
        }

        return true;
    }
}
