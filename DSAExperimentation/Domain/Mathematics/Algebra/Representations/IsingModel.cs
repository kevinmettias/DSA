namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>The result of an Ising-model partition sum.</summary>
/// <param name="PartitionFunction">The partition function Z.</param>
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
        var partition = 0.0;
        var magnetizationSum = 0.0;
        var energySum = 0.0;
        var spins = new int[sites];

        for (var configuration = 0; configuration < configurations; configuration++)
        {
            var totalSpin = 0;
            for (var site = 0; site < sites; site++)
            {
                spins[site] = ((configuration >> site) & 1) == 0 ? -1 : 1;
                totalSpin += spins[site];
            }

            var energy = -(field * totalSpin);
            foreach (var (from, to) in bonds)
            {
                energy -= coupling * spins[from] * spins[to];
            }

            var weight = Math.Exp(-inverseTemperature * energy);
            partition += weight;
            magnetizationSum += totalSpin * weight;
            energySum += energy * weight;
        }

        return new IsingResult(partition, magnetizationSum / partition, energySum / partition);
    }
}
