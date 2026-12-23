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

/// <summary>The Chern number of a two-band Bloch Hamiltonian d(k)·σ on a finite momentum grid.</summary>
public static class ChernNumber
{
    /// <summary>Computes the Fukui-Hatsugai-Suzuki lattice Chern number of the lower band.</summary>
    /// <param name="dx">The d_x component as a function of (kx, ky).</param>
    /// <param name="dy">The d_y component.</param>
    /// <param name="dz">The d_z component.</param>
    /// <param name="gridSize">The Brillouin-zone grid size per direction.</param>
    /// <returns>The discrete Chern number.</returns>
    public static double Of(
        Func<double, double, double> dx,
        Func<double, double, double> dy,
        Func<double, double, double> dz,
        int gridSize = 16)
    {
        ArgumentNullException.ThrowIfNull(dx);
        ArgumentNullException.ThrowIfNull(dy);
        ArgumentNullException.ThrowIfNull(dz);
        ArgumentOutOfRangeException.ThrowIfLessThan(gridSize, 4);
        var state = new (Complex First, Complex Second)[gridSize, gridSize];
        var step = 2.0 * Math.PI / gridSize;

        for (var row = 0; row < gridSize; row++)
        {
            for (var column = 0; column < gridSize; column++)
            {
                var kx = column * step;
                var ky = row * step;
                state[row, column] = LowerBandVector(dx(kx, ky), dy(kx, ky), dz(kx, ky));
            }
        }

        var totalFlux = 0.0;
        for (var row = 0; row < gridSize; row++)
        {
            for (var column = 0; column < gridSize; column++)
            {
                var nextRow = (row + 1) % gridSize;
                var nextColumn = (column + 1) % gridSize;
                var current = state[row, column];
                var right = state[row, nextColumn];
                var up = state[nextRow, column];
                var upRight = state[nextRow, nextColumn];

                var linkX = Overlap(current, right);
                var linkY = Overlap(current, up);
                var linkXUp = Overlap(up, upRight);
                var linkYRight = Overlap(right, upRight);

                var plaquette = linkX * linkYRight * Complex.Conjugate(linkXUp) * Complex.Conjugate(linkY);
                totalFlux += Math.Atan2(plaquette.Imaginary, plaquette.Real);
            }
        }

        return totalFlux / (2.0 * Math.PI);
    }

    private static (Complex First, Complex Second) LowerBandVector(double dx, double dy, double dz)
    {
        var radius = Math.Sqrt((dx * dx) + (dy * dy) + (dz * dz));
        if (radius < 1e-12)
        {
            return (Complex.One, Complex.Zero);
        }

        var (first, second) = radius + dz > 1e-8
            ? (new Complex(dx, -dy), new Complex(-(dz + radius), 0.0))
            : (new Complex(dz - radius, 0.0), new Complex(dx, dy));
        var norm = Math.Sqrt(first.SquaredMagnitude + second.SquaredMagnitude);
        return (first / norm, second / norm);
    }

    private static Complex Overlap(
        (Complex First, Complex Second) left,
        (Complex First, Complex Second) right)
    {
        var overlap = (Complex.Conjugate(left.First) * right.First)
            + (Complex.Conjugate(left.Second) * right.Second);
        var magnitude = overlap.Magnitude;
        return magnitude < 1e-12 ? Complex.One : overlap / magnitude;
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
