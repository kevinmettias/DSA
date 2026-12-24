using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>The Chern number of a two-band Bloch Hamiltonian d(k)·σ on a finite momentum grid.</summary>
public static class ChernNumber
{
    /// <summary>Computes the Fukui-Hatsugai-Suzuki lattice Chern number of the lower band.</summary>
    /// <param name="dx">The d_x component as a function of (kx, ky).</param>
    /// <param name="dy">The d_y component.</param>
    /// <param name="dz">The d_z component.</param>
    /// <param name="gridSize">The Brillouin-zone grid size per direction.</param>
    /// <returns>The discrete Chern number.</returns>
    /// <exception cref="ArgumentException">d vanishes at a grid point: the bands touch, and neither has a Chern number.</exception>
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
        // Only the direction of d matters. Divided by its largest component, its square neither vanishes nor overflows.
        var largest = Math.Max(Math.Abs(dx), Math.Max(Math.Abs(dy), Math.Abs(dz)));
        if (!(largest > 0.0 && double.IsFinite(largest)))
        {
            throw new ArgumentException("The bands touch at a grid point, so neither has a Chern number.");
        }

        var (x, y, z) = (dx / largest, dy / largest, dz / largest);
        var radius = Math.Sqrt((x * x) + (y * y) + (z * z));

        // Two formulas for the same state, and each vanishes in one direction of d.
        var (first, second) = z >= 0.0
            ? (new Complex(x, -y), new Complex(-(z + radius), 0.0))
            : (new Complex(z - radius, 0.0), new Complex(x, y));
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
