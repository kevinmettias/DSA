using DSAExperimentation.Algorithms.Graphs.Laplacian;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>The result of an Ising-model partition sum.</summary>
/// <param name="PartitionFunction">The partition function Z.</param>
/// <param name="Magnetization">The expected total magnetization.</param>
/// <param name="Energy">The expected energy.</param>
public sealed record IsingResult(double PartitionFunction, double Magnetization, double Energy);

/// <summary>The tight-binding Hamiltonian on a finite lattice graph.</summary>
public static class TightBinding
{
    /// <summary>Builds the hopping Hamiltonian H = onsite·I − hopping·A for the bond graph.</summary>
    /// <param name="sites">The number of lattice sites.</param>
    /// <param name="bonds">The undirected lattice bonds.</param>
    /// <param name="hopping">The hopping amplitude t.</param>
    /// <param name="onsite">The onsite energy.</param>
    /// <returns>The symmetric Hamiltonian matrix.</returns>
    public static double[][] Hamiltonian(
        int sites, IReadOnlyList<(int From, int To)> bonds, double hopping, double onsite)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sites);
        ArgumentNullException.ThrowIfNull(bonds);
        var matrix = new double[sites][];
        for (var row = 0; row < sites; row++)
        {
            matrix[row] = new double[sites];
            matrix[row][row] = onsite;
        }

        foreach (var (from, to) in bonds)
        {
            if (from == to)
            {
                continue;
            }

            matrix[from][to] -= hopping;
            matrix[to][from] -= hopping;
        }

        return matrix;
    }

    /// <summary>The tight-binding eigenvalues of the bond graph Hamiltonian.</summary>
    /// <param name="sites">The number of sites.</param>
    /// <param name="bonds">The undirected bonds.</param>
    /// <param name="hopping">The hopping amplitude.</param>
    /// <param name="onsite">The onsite energy.</param>
    /// <returns>The eigenvalues ascending.</returns>
    public static double[] Spectrum(
        int sites, IReadOnlyList<(int From, int To)> bonds, double hopping, double onsite) =>
        GraphLaplacian.Spectrum(Hamiltonian(sites, bonds, hopping, onsite));
}

/// <summary>The Bloch band dispersion of the one-dimensional tight-binding chain.</summary>
public static class BlochBand
{
    /// <summary>The chain dispersion E(k) = onsite − 2·t·cos(k).</summary>
    /// <param name="waveNumber">The wave number k in radians.</param>
    /// <param name="hopping">The hopping amplitude t.</param>
    /// <param name="onsite">The onsite energy.</param>
    /// <returns>The energy.</returns>
    public static double ChainEnergy(double waveNumber, double hopping, double onsite) =>
        onsite - (2.0 * hopping * Math.Cos(waveNumber));
}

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

/// <summary>Polarization states as Jones vectors in U52's C².</summary>
public static class Polarization
{
    /// <summary>The linear polarization Jones vector (cos θ, sin θ).</summary>
    /// <param name="angle">The polarization angle in radians.</param>
    /// <returns>A normalized two-component complex vector.</returns>
    public static ComplexVector Linear(double angle) =>
        new(new Complex(Math.Cos(angle), 0.0), new Complex(Math.Sin(angle), 0.0));
}
