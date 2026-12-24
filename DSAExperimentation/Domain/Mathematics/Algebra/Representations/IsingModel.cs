namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>The result of an Ising-model partition sum.</summary>
/// <param name="PartitionFunction">The partition function Z, infinite when it is larger than any double.</param>
/// <param name="Magnetization">The expected total magnetization.</param>
/// <param name="Energy">The expected energy.</param>
public sealed record IsingResult(double PartitionFunction, double Magnetization, double Energy);

/// <summary>Ising spins on a finite graph, evaluated by exact enumeration.</summary>
public static class IsingModel
{
    /// <summary>Computes the exact partition sum and expectations over all spin configurations.</summary>
    /// <param name="sites">The number of sites, at most 20.</param>
    /// <param name="bonds">The undirected interaction bonds.</param>
    /// <param name="coupling">The coupling J.</param>
    /// <param name="field">The external field h.</param>
    /// <param name="inverseTemperature">The inverse temperature β.</param>
    /// <returns>The partition function, magnetization and energy.</returns>
    public static IsingResult Solve(
        int sites, IReadOnlyList<(int From, int To)> bonds, double coupling, double field, double inverseTemperature)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sites);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(sites, 20);
        ArgumentNullException.ThrowIfNull(bonds);
        ArgumentOutOfRangeException.ThrowIfNegative(inverseTemperature);
        var configurations = 1 << sites;
        var energies = new double[configurations];

        for (var configuration = 0; configuration < configurations; configuration++)
        {
            energies[configuration] = -(field * TotalSpin(sites, configuration));
            foreach (var (from, to) in bonds)
            {
                var areAlike = ((configuration >> from) & 1) == ((configuration >> to) & 1);
                energies[configuration] -= areAlike ? coupling : -coupling;
            }
        }

        // Weights relative to the ground state are between 0 and 1 at any temperature, and the averages need no others.
        var ground = energies.Min();
        var partition = 0.0;
        var magnetizationSum = 0.0;
        var energySum = 0.0;

        for (var configuration = 0; configuration < configurations; configuration++)
        {
            var weight = Math.Exp(-inverseTemperature * (energies[configuration] - ground));
            partition += weight;
            magnetizationSum += TotalSpin(sites, configuration) * weight;
            energySum += energies[configuration] * weight;
        }

        return new IsingResult(
            partition * Math.Exp(-inverseTemperature * ground), magnetizationSum / partition, energySum / partition);
    }

    private static int TotalSpin(int sites, int configuration) =>
        (2 * System.Numerics.BitOperations.PopCount((uint)configuration)) - sites;
}
