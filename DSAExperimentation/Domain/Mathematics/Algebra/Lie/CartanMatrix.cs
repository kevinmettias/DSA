using DSAExperimentation.Domain.Mathematics.Algebra.Modules;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Lie;

// A simple Lie algebra over the complex numbers is fixed by the angles and relative lengths of its simple roots, and
// those by the whole numbers a_ij = 2(α_i, α_j)/(α_i, α_i): 2 on the diagonal, and 0, −1, −2 or −3 elsewhere. Which tables of
// that kind occur is settled by one condition, that the products (α_i, α_j) they give are those of independent vectors, so
// the constructor can test it. The connected ones are A to G; the numbering of their nodes is Bourbaki's.
/// <summary>The Cartan matrix of a finite root system.</summary>
public sealed class CartanMatrix
{
    private readonly int[][] _entries;
    private readonly int[] _squaredLengths;

    /// <summary>Reads a Cartan matrix.</summary>
    /// <param name="entries">The rows: entry [i][j] is 2(α_i, α_j)/(α_i, α_i).</param>
    /// <exception cref="ArgumentException">There is no finite root system with that matrix.</exception>
    public CartanMatrix(int[][] entries)
    {
        ArgumentNullException.ThrowIfNull(entries);
        _entries = [.. entries.Select(row => (int[])[.. row])];
        var indices = Enumerable.Range(0, Rank).ToArray();

        if (Rank == 0 || _entries.Any(row => row.Length != Rank)
            || !indices.All(i => indices.All(j => i == j
                ? _entries[i][j] == 2
                : _entries[i][j] <= 0 && (_entries[i][j] == 0) == (_entries[j][i] == 0))))
        {
            throw new ArgumentException("A Cartan matrix has 2 on its diagonal and matching numbers of at most 0 elsewhere.", nameof(entries));
        }

        (_squaredLengths, IsConnected) = Lengths();
        Rational[][] products = [.. indices.Select(i => indices.Select(j => (Rational)(_squaredLengths[i] * _entries[i][j])).ToArray())];

        if (!DefiniteForm.IsPositiveDefinite(products))
        {
            throw new ArgumentException("No independent roots have these angles, so the root system is not finite.", nameof(entries));
        }
    }

    /// <summary>The number of simple roots.</summary>
    public int Rank => _entries.Length;

    /// <summary>Whether the simple roots do not fall into two sets at right angles, so that the Lie algebra is simple.</summary>
    public bool IsConnected { get; }

    /// <summary>The number 2(α_i, α_j)/(α_i, α_i).</summary>
    /// <param name="row">The index i.</param>
    /// <param name="column">The index j.</param>
    public int this[int row, int column] => _entries[row][column];

    /// <summary>The squared length of a simple root, where the shortest one connected with it has 1.</summary>
    /// <param name="root">The index of the simple root.</param>
    /// <returns>1, 2 or 3.</returns>
    public int SquaredLength(int root) => _squaredLengths[root];

    /// <summary>A(n), of the matrices of size n + 1 with trace 0.</summary>
    /// <param name="rank">n, at least 1.</param>
    /// <returns>The matrix.</returns>
    public static CartanMatrix A(int rank) => Chain(rank, 1, 1, 1);

    /// <summary>B(n), of the antisymmetric matrices of size 2n + 1. The last root is short.</summary>
    /// <param name="rank">n, at least 2.</param>
    /// <returns>The matrix.</returns>
    public static CartanMatrix B(int rank) => Chain(rank, 2, 1, 2);

    /// <summary>C(n), of the matrices of size 2n that belong to an alternating form. The last root is long.</summary>
    /// <param name="rank">n, at least 2.</param>
    /// <returns>The matrix.</returns>
    public static CartanMatrix C(int rank) => Chain(rank, 2, 2, 1);

    /// <summary>D(n), of the antisymmetric matrices of size 2n. The last two roots both meet the one before them.</summary>
    /// <param name="rank">n, at least 3; D(3) is A(3).</param>
    /// <returns>The matrix.</returns>
    public static CartanMatrix D(int rank)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(rank, 3);
        return FromBonds(rank, [.. Enumerable.Range(0, rank - 2).Select(node => (node, node + 1, 1, 1)), (rank - 3, rank - 1, 1, 1)]);
    }

    /// <summary>E(6), E(7) or E(8).</summary>
    /// <param name="rank">6, 7 or 8.</param>
    /// <returns>The matrix.</returns>
    public static CartanMatrix E(int rank)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(rank, 6);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(rank, 8);
        return FromBonds(rank, [(0, 2, 1, 1), (1, 3, 1, 1), .. Enumerable.Range(2, rank - 3).Select(node => (node, node + 1, 1, 1))]);
    }

    /// <summary>F(4), whose first two roots are long.</summary>
    /// <returns>The matrix.</returns>
    public static CartanMatrix F4() => FromBonds(4, [(0, 1, 1, 1), (1, 2, 1, 2), (2, 3, 1, 1)]);

    /// <summary>G(2), whose first root is short.</summary>
    /// <returns>The matrix.</returns>
    public static CartanMatrix G2() => FromBonds(2, [(0, 1, 3, 1)]);

    private static CartanMatrix Chain(int rank, int least, int forward, int back)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(rank, least);
        return FromBonds(rank, [.. Enumerable.Range(0, rank - 1).Select(node =>
            node == rank - 2 ? (node, node + 1, forward, back) : (node, node + 1, 1, 1))]);
    }

    private static CartanMatrix FromBonds(int rank, (int From, int To, int Forward, int Back)[] bonds)
    {
        int[][] entries = [.. Enumerable.Range(0, rank).Select(row => Enumerable.Range(0, rank).Select(column => row == column ? 2 : 0).ToArray())];

        foreach (var (from, to, forward, back) in bonds)
        {
            (entries[from][to], entries[to][from]) = (-forward, -back);
        }

        return new(entries);
    }

    // From (α_i, α_i)·a_ij = 2(α_i, α_j) = (α_j, α_j)·a_ji the length of a root follows from that of a neighbour.
    private (int[] Lengths, bool IsConnected) Lengths()
    {
        var lengths = new Rational[Rank];
        var parts = 0;

        for (var start = 0; start < Rank; start++)
        {
            if (lengths[start].Sign > 0)
            {
                continue;
            }

            parts++;
            lengths[start] = 1;
            var part = new List<int> { start };

            for (var read = 0; read < part.Count; read++)
            {
                var node = part[read];

                foreach (var next in Enumerable.Range(0, Rank).Where(next => _entries[node][next] < 0))
                {
                    var length = lengths[node] * new Rational(_entries[node][next], _entries[next][node]);

                    if (lengths[next].Sign == 0)
                    {
                        lengths[next] = length;
                        part.Add(next);
                    }
                    else if (lengths[next] != length)
                    {
                        throw new ArgumentException("No roots have lengths and angles that fit together this way.");
                    }
                }
            }

            var least = part.Select(node => lengths[node]).Min();
            part.ForEach(node => lengths[node] /= least);
        }

        return lengths.All(length => length.Denominator.IsOne)
            ? ([.. lengths.Select(length => (int)length.Numerator)], parts == 1)
            : throw new ArgumentException("No finite root system has roots of these lengths.");
    }
}
