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
        var energies = new double[atomCount];
        for (var index = 0; index < atomCount; index++)
        {
            energies[index] = alpha + (2 * beta * Math.Cos((index + 1) * Math.PI / (atomCount + 1)));
        }

        Array.Sort(energies);
        return energies;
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
        var energies = new double[atomCount];
        for (var index = 0; index < atomCount; index++)
        {
            energies[index] = alpha + (2 * beta * Math.Cos(2 * Math.PI * index / atomCount));
        }

        Array.Sort(energies);
        return energies;
    }

    /// <summary>Checks the Hückel 4n+2 closed-shell aromatic electron count for a ring.</summary>
    /// <param name="ringSize">The number of conjugated ring atoms.</param>
    /// <returns>True when the ring has 4n+2 pi electrons.</returns>
    public static bool IsAromatic(int ringSize)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(ringSize, 3);
        return ringSize % 4 == 2;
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

        var total = 0.0;
        for (var index = 0; index < pairs; index++)
        {
            total += 2 * orbitals[index];
        }

        return total;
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
