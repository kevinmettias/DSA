using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>Polynomial root finding for the low-degree polynomials used by control witnesses.</summary>
public static class PolynomialRoots
{
    /// <summary>Finds the complex roots of a real polynomial given in ascending coefficient order.</summary>
    /// <param name="coefficients">Coefficients from the constant term upward.</param>
    /// <returns>The roots; empty for a nonzero constant polynomial.</returns>
    public static Complex[] Of(IReadOnlyList<double> coefficients)
    {
        ArgumentNullException.ThrowIfNull(coefficients);
        var degree = coefficients.Count - 1;
        while (degree > 0 && Math.Abs(coefficients[degree]) < 1e-12)
        {
            degree--;
        }

        if (degree < 0 || (degree == 0 && Math.Abs(coefficients[0]) < 1e-12))
        {
            throw new ArgumentException("A polynomial needs at least one nonzero coefficient.", nameof(coefficients));
        }

        if (degree == 0)
        {
            return [];
        }

        if (degree == 1)
        {
            return [new Complex(-coefficients[0] / coefficients[1], 0)];
        }

        if (degree == 2)
        {
            var a = coefficients[2];
            var b = coefficients[1];
            var c = coefficients[0];
            var discriminant = new Complex((b * b) - (4 * a * c), 0);
            var root = Complex.Sqrt(discriminant);
            return
            [
                (-b + root) / (2 * a),
                (-b - root) / (2 * a),
            ];
        }

        if (degree > 16)
        {
            throw new ArgumentException("Polynomial degree is too large for this witness.", nameof(coefficients));
        }

        var leading = coefficients[degree];
        var radius = 1.0;
        for (var index = 0; index < degree; index++)
        {
            radius = Math.Max(radius, 1.0 + (Math.Abs(coefficients[index] / leading)));
        }

        var roots = new Complex[degree];
        for (var index = 0; index < degree; index++)
        {
            var angle = (2.0 * Math.PI * (index + 0.25)) / degree;
            roots[index] = Complex.FromPolarCoordinates(radius, angle);
        }

        for (var iteration = 0; iteration < 500; iteration++)
        {
            var maximumDelta = 0.0;
            for (var index = 0; index < degree; index++)
            {
                var value = Evaluate(coefficients, degree, roots[index]);
                var denominator = new Complex(leading, 0);
                for (var other = 0; other < degree; other++)
                {
                    if (other != index)
                    {
                        denominator *= roots[index] - roots[other];
                    }
                }

                if (denominator.Magnitude < 1e-18)
                {
                    denominator = new Complex(1e-18, 0);
                }

                var delta = value / denominator;
                roots[index] -= delta;
                maximumDelta = Math.Max(maximumDelta, delta.Magnitude);
            }

            if (maximumDelta < 1e-12)
            {
                break;
            }
        }

        return roots;
    }

    private static Complex Evaluate(IReadOnlyList<double> coefficients, int degree, Complex value)
    {
        var result = new Complex(coefficients[degree], 0);
        for (var index = degree - 1; index >= 0; index--)
        {
            result = (result * value) + coefficients[index];
        }

        return result;
    }
}
