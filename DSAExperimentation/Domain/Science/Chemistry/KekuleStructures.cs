using DSAExperimentation.Algorithms.Graphs.Matching;

namespace DSAExperimentation.Domain.Science.Chemistry;

// A Kekule structure places a double bond on some of the bonds so that every carbon of the conjugated system carries exactly
// one, which is a perfect matching of the molecular graph. Pauling, Brockway and Beach read a bond's order off how often it is
// double among all of them: a single bond is 1 and a double bond 2, so the order is 1 plus that share. The same count decides
// aromaticity in Kekule's sense: a molecule with no structure at all has no way to place its double bonds.
/// <summary>The ways to place the double bonds of a conjugated molecule, and the bond orders that follow.</summary>
public static class KekuleStructures
{
    /// <summary>Counts the ways to place the double bonds.</summary>
    /// <param name="atomCount">The number of atoms of the conjugated system.</param>
    /// <param name="bonds">The bonds, each pair of atoms at most once.</param>
    /// <returns>The number of Kekule structures.</returns>
    public static long Count(int atomCount, IReadOnlyList<(int First, int Second)> bonds) =>
        PerfectMatchings.Count(atomCount, bonds);

    /// <summary>The bond orders of Pauling, between 1 for a bond that is never double and 2 for one that always is.</summary>
    /// <param name="atomCount">The number of atoms of the conjugated system.</param>
    /// <param name="bonds">The bonds, each pair of atoms at most once.</param>
    /// <returns>The order of each bond, in the order given.</returns>
    /// <exception cref="ArgumentException">The molecule has no Kekule structure, so the orders are undefined.</exception>
    public static double[] BondOrders(int atomCount, IReadOnlyList<(int First, int Second)> bonds)
    {
        if (Count(atomCount, bonds) == 0)
        {
            throw new ArgumentException("A molecule without a Kekule structure has no bond orders.", nameof(bonds));
        }

        return [.. PerfectMatchings.EdgeShares(atomCount, bonds).Select(share => 1 + share)];
    }

    /// <summary>The bonds of a ring of atoms, numbered around it.</summary>
    /// <param name="atomCount">The ring size, at least three.</param>
    /// <returns>The bonds.</returns>
    public static (int First, int Second)[] Ring(int atomCount)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(atomCount, 3);

        return [.. Enumerable.Range(0, atomCount).Select(atom => (atom, (atom + 1) % atomCount))];
    }

    /// <summary>The bonds of a row of rings fused along a bond each, as in naphthalene and anthracene.</summary>
    /// <param name="ringCount">The number of six-membered rings, at least one.</param>
    /// <returns>The bonds of the molecule, whose atoms are numbered from one end.</returns>
    public static (int First, int Second)[] FusedRings(int ringCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(ringCount);

        // Two rows of 2n + 1 atoms, joined at both ends and at every shared bond.
        var side = (2 * ringCount) + 1;
        List<(int, int)> bonds = [.. Enumerable.Range(0, side - 1).SelectMany(atom => new[] { (atom, atom + 1), (side + atom, side + atom + 1) })];
        bonds.AddRange(Enumerable.Range(0, ringCount + 1).Select(rung => (2 * rung, side + (2 * rung))));

        return [.. bonds];
    }
}
