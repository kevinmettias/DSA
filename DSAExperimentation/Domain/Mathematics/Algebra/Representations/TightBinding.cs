using DSAExperimentation.Algorithms.Matrices.Spectra;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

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
        [.. SymmetricEigenbasis.Of(Hamiltonian(sites, bonds, hopping, onsite)).Values];
}
