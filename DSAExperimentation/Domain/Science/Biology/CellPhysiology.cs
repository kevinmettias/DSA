namespace DSAExperimentation.Domain.Science.Biology;

/// <summary>Finite cell-physiology relations: Nernst equilibrium and logistic growth.</summary>
public static class CellPhysiology
{
    private const double Faraday = 96485.33212;
    private const double GasConstant = 8.314462618;

    /// <summary>The Nernst equilibrium potential in millivolts for one ion species.</summary>
    /// <param name="charge">The ion valence, nonzero.</param>
    /// <param name="temperatureCelsius">The temperature in degrees Celsius.</param>
    /// <param name="outside">The extracellular concentration, positive.</param>
    /// <param name="inside">The intracellular concentration, positive.</param>
    /// <returns>The equilibrium potential in millivolts.</returns>
    public static double NernstPotentialMv(
        int charge, double temperatureCelsius, double outside, double inside)
    {
        if (charge == 0 || outside <= 0 || inside <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(charge));
        }

        var kelvin = temperatureCelsius + 273.15;
        if (kelvin <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(temperatureCelsius));
        }

        return (GasConstant * kelvin / (charge * Faraday)) * Math.Log(outside / inside) * 1000.0;
    }

    /// <summary>One explicit step of logistic cell-population growth.</summary>
    /// <param name="population">The current population.</param>
    /// <param name="growthRate">The intrinsic growth rate.</param>
    /// <param name="carryingCapacity">The carrying capacity, positive.</param>
    /// <param name="dt">The positive time step.</param>
    /// <returns>The next population.</returns>
    public static double LogisticStep(
        double population, double growthRate, double carryingCapacity, double dt)
    {
        if (carryingCapacity <= 0 || dt <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(carryingCapacity));
        }

        return population + (dt * growthRate * population * (1 - (population / carryingCapacity)));
    }
}

/// <summary>Finite Boolean and Hill gene-regulation models.</summary>
public static class GeneRegulation
{
    /// <summary>One synchronous step of the three-node repressilator Boolean network.</summary>
    /// <param name="state">The current three-node state.</param>
    /// <returns>The next state where each gene is repressed by its predecessor.</returns>
    public static bool[] RepressilatorStep(IReadOnlyList<bool> state)
    {
        ArgumentNullException.ThrowIfNull(state);
        if (state.Count != 3)
        {
            throw new ArgumentException("The repressilator has three nodes.", nameof(state));
        }

        return [!state[2], !state[0], !state[1]];
    }

    /// <summary>Hill repression activation ratio A/(1 + (R/K)^n).</summary>
    /// <param name="activator">The activator level.</param>
    /// <param name="repressor">The repressor level.</param>
    /// <param name="dissociationConstant">The positive dissociation constant K.</param>
    /// <param name="hillCoefficient">The positive Hill coefficient n.</param>
    /// <returns>The regulated transcription level.</returns>
    public static double HillRepression(
        double activator, double repressor, double dissociationConstant, double hillCoefficient)
    {
        if (activator < 0 || repressor < 0 || dissociationConstant <= 0 || hillCoefficient <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(dissociationConstant));
        }

        return activator / (1 + Math.Pow(repressor / dissociationConstant, hillCoefficient));
    }
}
