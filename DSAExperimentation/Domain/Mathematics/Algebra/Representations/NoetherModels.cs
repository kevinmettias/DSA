namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>Finite Noether moment-map and symmetry-conservation witnesses.</summary>
public static class NoetherModels
{
    /// <summary>The rotational moment map (angular momentum) q_x p_y − q_y p_x.</summary>
    /// <param name="qx">The q_x coordinate.</param>
    /// <param name="qy">The q_y coordinate.</param>
    /// <param name="px">The p_x momentum.</param>
    /// <param name="py">The p_y momentum.</param>
    /// <returns>The angular momentum.</returns>
    public static double AngularMomentum(double qx, double qy, double px, double py) =>
        (qx * py) - (qy * px);

    /// <summary>Checks invariance of angular momentum under simultaneous SO(2) rotation of q and p.</summary>
    /// <param name="qx">The q_x coordinate.</param>
    /// <param name="qy">The q_y coordinate.</param>
    /// <param name="px">The p_x momentum.</param>
    /// <param name="py">The p_y momentum.</param>
    /// <param name="angle">The rotation angle.</param>
    /// <param name="tolerance">The numerical tolerance, as a fraction of the length of q times that of p.</param>
    /// <returns>True when the moment map is invariant.</returns>
    public static bool AngularMomentumIsRotationInvariant(
        double qx, double qy, double px, double py, double angle, double tolerance = 1e-9)
    {
        var cosine = Math.Cos(angle);
        var sine = Math.Sin(angle);
        var rotatedQx = (cosine * qx) - (sine * qy);
        var rotatedQy = (sine * qx) + (cosine * qy);
        var rotatedPx = (cosine * px) - (sine * py);
        var rotatedPy = (sine * px) + (cosine * py);
        var original = AngularMomentum(qx, qy, px, py);
        var rotated = AngularMomentum(rotatedQx, rotatedQy, rotatedPx, rotatedPy);
        var size = Math.Sqrt((qx * qx) + (qy * qy)) * Math.Sqrt((px * px) + (py * py));

        return Math.Abs(original - rotated) <= tolerance * size;
    }
}
