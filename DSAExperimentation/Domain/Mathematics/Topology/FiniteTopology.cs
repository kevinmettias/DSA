namespace DSAExperimentation.Domain.Mathematics.Topology;

/// <summary>Finite spatial logic over topological interior and closure operators.</summary>
public static class FiniteTopology
{
    /// <summary>Checks the finite-topology axioms over bitmask open sets.</summary>
    /// <param name="universeMask">The nonempty universe bitmask.</param>
    /// <param name="opens">The open-set bitmasks.</param>
    /// <returns>True when empty/universe are open and finite unions/intersections are open.</returns>
    public static bool IsTopology(int universeMask, IReadOnlyList<int> opens)
    {
        if (universeMask <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(universeMask));
        }

        ArgumentNullException.ThrowIfNull(opens);
        var openSet = opens.ToHashSet();
        if (!openSet.Contains(0) || !openSet.Contains(universeMask))
        {
            return false;
        }

        if (openSet.Any(mask => (mask & ~universeMask) != 0))
        {
            return false;
        }

        foreach (var first in openSet)
        {
            foreach (var second in openSet)
            {
                if (!openSet.Contains(first | second) || !openSet.Contains(first & second))
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>The interior of a subset: the union of all open subsets of the subset.</summary>
    /// <param name="subsetMask">The subset bitmask.</param>
    /// <param name="opens">The open-set bitmasks.</param>
    /// <returns>The interior bitmask.</returns>
    public static int Interior(int subsetMask, IReadOnlyList<int> opens)
    {
        ArgumentNullException.ThrowIfNull(opens);
        var interior = 0;
        foreach (var openSet in opens)
        {
            if ((openSet & ~subsetMask) == 0)
            {
                interior |= openSet;
            }
        }

        return interior;
    }

    /// <summary>The closure of a subset in a finite universe.</summary>
    /// <param name="subsetMask">The subset bitmask.</param>
    /// <param name="universeMask">The universe bitmask.</param>
    /// <param name="opens">The open-set bitmasks.</param>
    /// <returns>The closure bitmask.</returns>
    public static int Closure(int subsetMask, int universeMask, IReadOnlyList<int> opens) =>
        universeMask & ~Interior(universeMask & ~subsetMask, opens);
}
