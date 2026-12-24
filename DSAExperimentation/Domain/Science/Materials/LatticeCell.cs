using System.Collections.Immutable;

namespace DSAExperimentation.Domain.Science.Materials;

// A cell's shape is the products of its edges with one another, its metric: the squares of a, b and c down
// the diagonal and the products that tell the angles beside it. A lattice system is then a pattern of
// metric entries that are equal or zero, and what is left free is what an experiment measures. The
// numbers are whole, so that two lattices can be told apart or found equal without rounding.
/// <summary>The cells of each lattice system, and the edges of a lattice within them.</summary>
public static class LatticeCell
{
    private const int Dimensions = 3;

    // Primitive edges in halves of the cell's: along, half along and half back.
    private static readonly ImmutableArray<int[]> s_primitive = [[2, 0, 0], [0, 2, 0], [0, 0, 2]];
    private static readonly ImmutableArray<int[]> s_baseCentered = [[1, 1, 0], [-1, 1, 0], [0, 0, 2]];
    private static readonly ImmutableArray<int[]> s_bodyCentered = [[-1, 1, 1], [1, -1, 1], [1, 1, -1]];
    private static readonly ImmutableArray<int[]> s_faceCentered = [[0, 1, 1], [1, 0, 1], [1, 1, 0]];

    /// <summary>Counts the numbers a system's cell is given by.</summary>
    /// <param name="system">The system.</param>
    /// <returns>Six for a triclinic cell, down to one for a cube.</returns>
    public static int FreeNumbers(LatticeSystem system) => system switch
    {
        LatticeSystem.Triclinic => 6,
        LatticeSystem.Monoclinic => 4,
        LatticeSystem.Orthorhombic => 3,
        LatticeSystem.Cubic => 1,
        _ => 2,
    };

    /// <summary>Builds a system's cell from its free numbers.</summary>
    /// <param name="system">The system.</param>
    /// <param name="numbers">
    /// The squares of the edges that may differ, a before b before c, and then the products that may: b.c, a.c
    /// and a.b of a triclinic cell, a.c of a monoclinic one, and the one product of a rhombohedral one. A
    /// hexagonal cell's a squared is even, since a.b is half of it.
    /// </param>
    /// <returns>The metric: the products of the edges a, b and c with one another.</returns>
    public static long[,] Metric(LatticeSystem system, params ReadOnlySpan<long> numbers)
    {
        ArgumentOutOfRangeException.ThrowIfNotEqual(numbers.Length, FreeNumbers(system));

        return system switch
        {
            LatticeSystem.Triclinic => Of(numbers[0], numbers[1], numbers[2], numbers[3], numbers[4], numbers[5]),
            LatticeSystem.Monoclinic => Of(numbers[0], numbers[1], numbers[2], 0, numbers[3], 0),
            LatticeSystem.Orthorhombic => Of(numbers[0], numbers[1], numbers[2], 0, 0, 0),
            LatticeSystem.Tetragonal => Of(numbers[0], numbers[0], numbers[1], 0, 0, 0),
            LatticeSystem.Rhombohedral => Of(numbers[0], numbers[0], numbers[0], numbers[1], numbers[1], numbers[1]),
            LatticeSystem.Hexagonal => Of(numbers[0], numbers[0], numbers[1], 0, 0, -HalfOf(numbers[0])),
            _ => Of(numbers[0], numbers[0], numbers[0], 0, 0, 0),
        };
    }

    /// <summary>Lists three edges that make the whole lattice, centers and all.</summary>
    /// <param name="centering">Where the cell has points.</param>
    /// <returns>The edges, each by its parts along a, b and c in halves of those.</returns>
    public static ImmutableArray<int[]> PrimitiveEdges(LatticeCentering centering) => centering switch
    {
        LatticeCentering.BaseCentered => s_baseCentered,
        LatticeCentering.BodyCentered => s_bodyCentered,
        LatticeCentering.FaceCentered => s_faceCentered,
        _ => s_primitive,
    };

    /// <summary>Finds the products of a centered lattice's own edges.</summary>
    /// <param name="metric">The cell's metric.</param>
    /// <param name="centering">Where the cell has points.</param>
    /// <returns>Four times the products of <see cref="PrimitiveEdges"/> with one another, so that halves are whole.</returns>
    public static long[,] FourfoldMetric(long[,] metric, LatticeCentering centering)
    {
        var edges = PrimitiveEdges(centering);
        var products = new long[Dimensions, Dimensions];

        for (var entry = 0; entry < products.Length * products.Length; entry++)
        {
            // Every pair of new edges against every pair of old ones.
            var (pair, parts) = Math.DivRem(entry, products.Length);
            var ((row, column), (one, other)) = (Math.DivRem(pair, Dimensions), Math.DivRem(parts, Dimensions));
            products[row, column] += edges[row][one] * metric[one, other] * edges[column][other];
        }

        return products;
    }

    private static long HalfOf(long square) =>
        long.IsEvenInteger(square) ? square / 2 : throw new ArgumentException("A hexagonal cell's a squared must be even.", nameof(square));

    private static long[,] Of(long a, long b, long c, long bc, long ac, long ab) => new[,] { { a, ab, ac }, { ab, b, bc }, { ac, bc, c } };
}
