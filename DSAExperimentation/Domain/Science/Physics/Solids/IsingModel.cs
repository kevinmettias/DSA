using DSAExperimentation.Operations.Measures;

namespace DSAExperimentation.Domain.Science.Physics.Solids;

/// <summary>The result of an Ising-model partition sum.</summary>
/// <param name="PartitionFunction">The partition function Z, infinite when it is larger than any double.</param>
/// <param name="Magnetization">The expected total magnetization.</param>
/// <param name="Energy">The expected energy.</param>
public sealed record IsingResult(double PartitionFunction, double Magnetization, double Energy);

// At inverse temperature β the chance of a configuration falls as exp(-β·energy), so the model is an exponential family whose
// statistic is the energy and whose parameter is -β. The spin is a second statistic, of parameter 0, for its mean.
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
        var energyAndSpin = new double[configurations][];

        for (var configuration = 0; configuration < configurations; configuration++)
        {
            var spin = TotalSpin(sites, configuration);
            var energy = -(field * spin);
            foreach (var (from, to) in bonds)
            {
                var areAlike = ((configuration >> from) & 1) == ((configuration >> to) & 1);
                energy -= areAlike ? coupling : -coupling;
            }

            energyAndSpin[configuration] = [energy, spin];
        }

        var family = new ExponentialFamily(energyAndSpin);
        double[] parameter = [-inverseTemperature, 0];
        var mean = family.Mean(parameter);

        return new IsingResult(Math.Exp(family.LogPartition(parameter)), Magnetization: mean[1], Energy: mean[0]);
    }

    private static int TotalSpin(int sites, int configuration) =>
        (2 * System.Numerics.BitOperations.PopCount((uint)configuration)) - sites;
}
