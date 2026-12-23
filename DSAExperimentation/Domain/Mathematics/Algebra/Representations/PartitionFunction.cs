namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>Finite statistical-mechanics partition and free-energy relations.</summary>
public static class PartitionFunction
{
    /// <summary>The partition function Z(β) = Σ g(E) e^{−βE} as a Laplace transform of the density.</summary>
    /// <param name="states">Energy levels and degeneracies.</param>
    /// <param name="beta">The inverse temperature β.</param>
    /// <returns>The partition function.</returns>
    public static double PartitionFromDensity(
        IReadOnlyList<(double Energy, double Degeneracy)> states, double beta)
    {
        ArgumentNullException.ThrowIfNull(states);
        var total = 0.0;
        foreach (var (energy, degeneracy) in states)
        {
            total += degeneracy * Math.Exp(-beta * energy);
        }

        return total;
    }

    /// <summary>The Helmholtz free energy F = −k_B T log Z.</summary>
    /// <param name="partitionFunction">The partition function Z, positive.</param>
    /// <param name="temperature">The positive temperature T.</param>
    /// <param name="boltzmannConstant">The Boltzmann constant kB.</param>
    /// <returns>The free energy.</returns>
    public static double FreeEnergy(
        double partitionFunction, double temperature, double boltzmannConstant = 1.0)
    {
        if (partitionFunction <= 0 || temperature <= 0 || boltzmannConstant <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(partitionFunction));
        }

        return -boltzmannConstant * temperature * Math.Log(partitionFunction);
    }
}
