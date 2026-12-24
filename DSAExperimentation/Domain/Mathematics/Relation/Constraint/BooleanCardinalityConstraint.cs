namespace DSAExperimentation.Domain.Mathematics.Relation.Constraint;

// A cardinality constraint over boolean variables: between a lower and an upper bound of the listed
// variables are true. A variable listed twice counts twice, so the constraint is a weighted sum
// bounded on both sides; Minesweeper's number on a small torus, whose neighborhood reaches one cell
// twice, is such a sum. Exactly k is the bounds k and k, at most k the bounds 0 and k, at least k the
// bounds k and the members' count. Bounds that no sum meets - a lower above the upper, a lower above
// the members' count, an upper below zero - are allowed and simply unsatisfiable, so a caller's
// out-of-range number reads as a constraint nothing satisfies rather than an error.
//
// It is the boolean case of IMaximumMultiplicity's capacity rule turned into a two-sided count, and the
// constraint the review's survey of cc92615f (finding 10) named for constrained model counting:
// Algorithms/Search/ModelCounting counts the assignments satisfying a set of them.
/// <summary>A bound on how many of a list of boolean variables are true: between a lower and an upper count.</summary>
public readonly struct BooleanCardinalityConstraint
{
    private readonly int[] _members;

    private BooleanCardinalityConstraint(ReadOnlySpan<int> members, int lower, int upper)
    {
        foreach (var member in members)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(member, nameof(members));
        }

        _members = [.. members];
        Lower = lower;
        Upper = upper;
    }

    /// <summary>Gets the variables the constraint counts, each from 0; a variable listed twice counts twice.</summary>
    public ReadOnlySpan<int> Members => _members;

    /// <summary>Gets the fewest of the members that may be true.</summary>
    public int Lower { get; }

    /// <summary>Gets the most of the members that may be true.</summary>
    public int Upper { get; }

    // The counts an assignment can reach are the subset sums of how often each variable is listed: every count up
    // to the members' number when none repeats, and only 0 and 2 for one variable listed twice.
    /// <summary>Gets whether some assignment of the members meets the bounds.</summary>
    public bool IsSatisfiable
    {
        get
        {
            var reachable = new bool[Members.Length + 1];
            reachable[0] = true;

            foreach (var multiplicity in _members.CountBy(member => member).Select(pair => pair.Value))
            {
                for (var count = Members.Length; count >= multiplicity; count--)
                {
                    reachable[count] |= reachable[count - multiplicity];
                }
            }

            for (var count = Math.Max(Lower, 0); count <= Math.Min(Upper, Members.Length); count++)
            {
                if (reachable[count])
                {
                    return true;
                }
            }

            return false;
        }
    }

    /// <summary>The constraint that exactly a number of the members are true.</summary>
    /// <param name="members">The variables counted, each from 0.</param>
    /// <param name="count">How many of them are true.</param>
    /// <returns>The constraint.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A member is negative.</exception>
    public static BooleanCardinalityConstraint Exactly(ReadOnlySpan<int> members, int count) => new(members, count, count);

    /// <summary>The constraint that at most a number of the members are true.</summary>
    /// <param name="members">The variables counted, each from 0.</param>
    /// <param name="count">The most of them that may be true.</param>
    /// <returns>The constraint.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A member is negative.</exception>
    public static BooleanCardinalityConstraint AtMost(ReadOnlySpan<int> members, int count) => new(members, 0, count);

    /// <summary>The constraint that at least a number of the members are true.</summary>
    /// <param name="members">The variables counted, each from 0.</param>
    /// <param name="count">The fewest of them that may be true.</param>
    /// <returns>The constraint.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A member is negative.</exception>
    public static BooleanCardinalityConstraint AtLeast(ReadOnlySpan<int> members, int count) => new(members, count, members.Length);

    /// <summary>The constraint that between two numbers of the members are true, both included.</summary>
    /// <param name="members">The variables counted, each from 0.</param>
    /// <param name="lower">The fewest of them that may be true.</param>
    /// <param name="upper">The most of them that may be true.</param>
    /// <returns>The constraint.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A member is negative.</exception>
    public static BooleanCardinalityConstraint Between(ReadOnlySpan<int> members, int lower, int upper) => new(members, lower, upper);

    /// <summary>Tells whether an assignment meets the bounds.</summary>
    /// <param name="assignment">Every variable's value, indexed by variable; it must reach every member.</param>
    /// <returns>true when the members true, counted with repetition, are between the bounds.</returns>
    public bool IsSatisfiedBy(ReadOnlySpan<bool> assignment)
    {
        var count = 0;

        foreach (var member in Members)
        {
            if (assignment[member])
            {
                count++;
            }
        }

        return Lower <= count && count <= Upper;
    }
}
