namespace DSAExperimentation.Domain.Science.Chemistry;

/// <summary>Finite Hückel molecular-orbital energies for a linear conjugated chain.</summary>
public static class HuckelChain
{
    /// <summary>Computes the Hückel orbital energies α + 2β cos(kπ/(N+1)).</summary>
    /// <param name="atomCount">The number of conjugated atoms, positive.</param>
    /// <param name="alpha">The Coulomb integral α.</param>
    /// <param name="beta">The resonance integral β.</param>
    /// <returns>The orbital energies in ascending order.</returns>
    public static double[] Energies(int atomCount, double alpha = 0.0, double beta = -1.0)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(atomCount);
        return [.. Enumerable.Range(1, atomCount)
            .Select(orbital => alpha + (2 * beta * Math.Cos(orbital * Math.PI / (atomCount + 1))))
            .Order()];
    }
}

/// <summary>Hückel molecular-orbital spectrum and aromaticity rule for a conjugated ring.</summary>
public static class HuckelCycle
{
    /// <summary>Computes cycle-adjacency eigenvalues α + 2β cos(2πk/n).</summary>
    /// <param name="atomCount">The ring size, at least three.</param>
    /// <param name="alpha">The Coulomb integral α.</param>
    /// <param name="beta">The resonance integral β.</param>
    /// <returns>The orbital energies in ascending order.</returns>
    public static double[] Energies(int atomCount, double alpha = 0.0, double beta = -1.0)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(atomCount, 3);
        return [.. Enumerable.Range(0, atomCount)
            .Select(orbital => alpha + (2 * beta * Math.Cos(2 * Math.PI * orbital / atomCount)))
            .Order()];
    }

    // The lowest orbital of a ring stands alone and the ones above it come in pairs of equal energy, so 2, 6, 10, ...
    // electrons fill whole levels. The electrons count, not the atoms: an ion has more or fewer of them than atoms.
    /// <summary>Checks Hückel's rule: a planar conjugated ring is aromatic with 4n+2 pi electrons.</summary>
    /// <param name="atomCount">The number of conjugated ring atoms, at least three.</param>
    /// <param name="electronCount">The number of pi electrons.</param>
    /// <returns>True when there are 4n+2 electrons and they leave some orbital empty.</returns>
    public static bool IsAromatic(int atomCount, int electronCount)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(atomCount, 3);
        ArgumentOutOfRangeException.ThrowIfNegative(electronCount);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(electronCount, 2 * atomCount);
        return electronCount % 4 == 2 && electronCount < 2 * atomCount;
    }

    /// <summary>Sums the lowest orbital energies occupied by spin-paired electrons.</summary>
    /// <param name="atomCount">The ring size.</param>
    /// <param name="electronCount">The even number of pi electrons.</param>
    /// <param name="alpha">The Coulomb integral α.</param>
    /// <param name="beta">The resonance integral β.</param>
    /// <returns>The total pi-orbital energy.</returns>
    public static double TotalEnergy(
        int atomCount, int electronCount, double alpha = 0.0, double beta = -1.0)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(electronCount);
        if (electronCount % 2 != 0)
        {
            throw new ArgumentException("Closed-shell electron count must be even.", nameof(electronCount));
        }

        var orbitals = Energies(atomCount, alpha, beta);
        var pairs = electronCount / 2;
        if (pairs > orbitals.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(electronCount));
        }

        return orbitals.Take(pairs).Sum(energy => 2 * energy);
    }
}
