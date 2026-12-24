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

/// <summary>Finite chemical kinetics and Arrhenius rate relations.</summary>
public static class ChemicalKinetics
{
    /// <summary>The first-order concentration C(t) = C0 exp(−k t).</summary>
    /// <param name="initialConcentration">The initial concentration.</param>
    /// <param name="rateConstant">The positive first-order rate constant.</param>
    /// <param name="time">The elapsed time.</param>
    /// <returns>The remaining concentration.</returns>
    public static double FirstOrderConcentration(double initialConcentration, double rateConstant, double time)
    {
        if (rateConstant <= 0 || time < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(rateConstant));
        }

        return initialConcentration * Math.Exp(-rateConstant * time);
    }

    /// <summary>The first-order half-life ln 2 / k.</summary>
    /// <param name="rateConstant">The positive rate constant.</param>
    /// <returns>The half-life.</returns>
    public static double FirstOrderHalfLife(double rateConstant)
    {
        if (rateConstant <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(rateConstant));
        }

        return Math.Log(2) / rateConstant;
    }

    /// <summary>The Arrhenius rate constant A exp(−Ea/(R T)).</summary>
    /// <param name="preExponential">The pre-exponential factor A.</param>
    /// <param name="activationEnergy">The activation energy Ea in J/mol.</param>
    /// <param name="temperatureKelvin">The absolute temperature.</param>
    /// <param name="gasConstant">The ideal gas constant.</param>
    /// <returns>The rate constant.</returns>
    public static double ArrheniusRate(
        double preExponential, double activationEnergy, double temperatureKelvin,
        double gasConstant = 8.314462618)
    {
        if (temperatureKelvin <= 0 || activationEnergy < 0 || preExponential < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(temperatureKelvin));
        }

        return preExponential * Math.Exp(-activationEnergy / (gasConstant * temperatureKelvin));
    }
}
