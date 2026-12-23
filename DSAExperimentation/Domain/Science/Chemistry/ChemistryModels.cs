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
