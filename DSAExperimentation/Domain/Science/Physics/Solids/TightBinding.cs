using DSAExperimentation.Transformations.LinearMaps;
using DSAExperimentation.Transformations.LinearMaps.Spectra;

namespace DSAExperimentation.Domain.Science.Physics.Solids;

/// <summary>The tight-binding Hamiltonian on a finite lattice graph.</summary>
public static class TightBinding
{
    /// <summary>Builds the hopping Hamiltonian H = onsite·I − hopping·A for the bond graph.</summary>
    /// <param name="sites">The number of lattice sites.</param>
    /// <param name="bonds">The undirected lattice bonds.</param>
    /// <param name="hopping">The hopping amplitude t.</param>
    /// <param name="onsite">The onsite energy.</param>
    /// <returns>The symmetric Hamiltonian matrix.</returns>
    public static double[,] Hamiltonian(
        int sites, IReadOnlyList<(int From, int To)> bonds, double hopping, double onsite)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sites);
        ArgumentNullException.ThrowIfNull(bonds);
        var joined = bonds
            .Where(bond => bond.From != bond.To)
            .SelectMany(bond => ((int Row, int Column)[])[(bond.From, bond.To), (bond.To, bond.From)])
            .CountBy(place => place)
            .ToDictionary();

        if (joined.Keys.Any(place => (uint)place.Row >= (uint)sites))
        {
            throw new ArgumentException("Every bond must join two of the sites.", nameof(bonds));
        }

        return RealMatrix.Tabulate(sites, sites, (row, column) =>
            row == column ? onsite : -hopping * joined.GetValueOrDefault((row, column)));
    }

    /// <summary>The tight-binding eigenvalues of the bond graph Hamiltonian.</summary>
    /// <param name="sites">The number of sites.</param>
    /// <param name="bonds">The undirected bonds.</param>
    /// <param name="hopping">The hopping amplitude.</param>
    /// <param name="onsite">The onsite energy.</param>
    /// <returns>The eigenvalues ascending.</returns>
    public static double[] Spectrum(
        int sites, IReadOnlyList<(int From, int To)> bonds, double hopping, double onsite) =>
        [.. SymmetricEigenbasis.Of(Hamiltonian(sites, bonds, hopping, onsite)).Values];
}
