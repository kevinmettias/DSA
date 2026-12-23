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
