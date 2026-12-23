namespace DSAExperimentation.Domain.Science.Ecology;

/// <summary>Population ecology and evolution models: logistic growth, Lotka-Volterra and selection.</summary>
public static class EcologyModels
{
    /// <summary>One logistic-growth step N' = N + r·N·(1 − N/K)·Δt.</summary>
    /// <param name="population">The current population N.</param>
    /// <param name="growthRate">The intrinsic growth rate r.</param>
    /// <param name="carryingCapacity">The carrying capacity K.</param>
    /// <param name="deltaTime">The positive time step.</param>
    /// <returns>The next population.</returns>
    public static double LogisticStep(double population, double growthRate, double carryingCapacity, double deltaTime)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(population);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(carryingCapacity);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(deltaTime);
        return population + (growthRate * population * (1.0 - (population / carryingCapacity)) * deltaTime);
    }

    /// <summary>One Lotka-Volterra predator-prey Euler step.</summary>
    /// <param name="prey">The prey population.</param>
    /// <param name="predator">The predator population.</param>
    /// <param name="preyGrowth">The prey growth rate α.</param>
    /// <param name="predationRate">The predation rate β.</param>
    /// <param name="predatorGrowth">The predator conversion rate δ.</param>
    /// <param name="predatorDeath">The predator death rate γ.</param>
    /// <param name="deltaTime">The positive time step.</param>
    /// <returns>The next (prey, predator).</returns>
    public static (double Prey, double Predator) LotkaVolterraStep(
        double prey, double predator, double preyGrowth, double predationRate, double predatorGrowth,
        double predatorDeath, double deltaTime)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(prey);
        ArgumentOutOfRangeException.ThrowIfNegative(predator);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(deltaTime);
        var nextPrey = prey + (deltaTime * ((preyGrowth * prey) - (predationRate * prey * predator)));
        var nextPredator = predator + (deltaTime * ((predatorGrowth * prey * predator) - (predatorDeath * predator)));
        return (Math.Max(0.0, nextPrey), Math.Max(0.0, nextPredator));
    }

    /// <summary>The next allele frequency under viability selection p' = p·w(p) / mean fitness.</summary>
    /// <param name="alleleFrequency">The allele frequency p in [0, 1].</param>
    /// <param name="fitnessAa">The heterozygote fitness w_Aa.</param>
    /// <param name="fitnessAA">The homozygote fitness w_AA.</param>
    /// <param name="fitnessaa">The homozygote fitness w_aa.</param>
    /// <returns>The allele frequency after one generation.</returns>
    public static double SelectionNextFrequency(
        double alleleFrequency, double fitnessAA, double fitnessAa, double fitnessaa)
    {
        if (alleleFrequency < 0.0 || alleleFrequency > 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(alleleFrequency));
        }

        var q = 1.0 - alleleFrequency;
        var mean = (alleleFrequency * alleleFrequency * fitnessAA)
            + (2.0 * alleleFrequency * q * fitnessAa)
            + (q * q * fitnessaa);
        if (mean <= 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(fitnessAA));
        }

        var numerator = (alleleFrequency * alleleFrequency * fitnessAA)
            + (alleleFrequency * q * fitnessAa);
        return numerator / mean;
    }
}
