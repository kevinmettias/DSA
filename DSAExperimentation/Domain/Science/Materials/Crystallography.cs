namespace DSAExperimentation.Domain.Science.Materials;

/// <summary>Crystallography facts: Bragg diffraction and cubic interplanar spacing.</summary>
public static class Crystallography
{
    /// <summary>The Bragg angle θ = asin(λ / (2d)) in radians for first-order diffraction.</summary>
    /// <param name="wavelength">The incident wavelength λ.</param>
    /// <param name="planeSpacing">The interplanar spacing d.</param>
    /// <returns>The diffraction angle in radians.</returns>
    public static double BraggAngle(double wavelength, double planeSpacing)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(wavelength);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(planeSpacing);
        var ratio = wavelength / (2.0 * planeSpacing);
        if (ratio > 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(wavelength), "The wavelength exceeds twice the spacing.");
        }

        return Math.Asin(ratio);
    }

    /// <summary>The cubic lattice interplanar spacing d = a / √(h² + k² + l²).</summary>
    /// <param name="latticeConstant">The cubic lattice constant a.</param>
    /// <param name="h">The Miller index h.</param>
    /// <param name="k">The Miller index k.</param>
    /// <param name="l">The Miller index l.</param>
    /// <returns>The plane spacing.</returns>
    public static double CubicPlaneSpacing(double latticeConstant, int h, int k, int l)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(latticeConstant);
        var sum = (h * h) + (k * k) + (l * l);
        if (sum == 0)
        {
            throw new ArgumentException("The Miller indices cannot all be zero.", nameof(h));
        }

        return latticeConstant / Math.Sqrt(sum);
    }
}
