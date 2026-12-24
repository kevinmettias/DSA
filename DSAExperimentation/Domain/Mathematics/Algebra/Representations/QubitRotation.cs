using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

// Multiplying a unitary by a number of size 1 changes nothing that can be measured. What is left is a turn of space, and turns
// multiply like Hamilton's quaternions of length 1, with -iX, -iY and -iZ for his i, j and k. A quaternion and its negative are the
// same turn. The angle between two turns is read from the short part of the quaternion, since its long part, like the trace of a
// matrix, shrinks only with the square of a small angle.
/// <summary>A unitary of one qubit without its global phase: w - i(xX + yY + zZ), where the four squares add up to 1.</summary>
/// <param name="W">The part along the identity.</param>
/// <param name="X">The part along X.</param>
/// <param name="Y">The part along Y.</param>
/// <param name="Z">The part along Z.</param>
public readonly record struct QubitRotation(double W, double X, double Y, double Z)
{
    /// <summary>The turn that changes nothing.</summary>
    public static QubitRotation Identity { get; } = new(1, 0, 0, 0);

    /// <summary>The turn the other way.</summary>
    public QubitRotation Inverse => new(W, -X, -Y, -Z);

    /// <summary>The angle in radians, from 0 to π.</summary>
    public double Angle => 2 * Math.Atan2(Math.Sqrt((X * X) + (Y * Y) + (Z * Z)), Math.Abs(W));

    /// <summary>The turn by an angle about an axis.</summary>
    /// <param name="x">The axis along X.</param>
    /// <param name="y">The axis along Y.</param>
    /// <param name="z">The axis along Z.</param>
    /// <param name="angle">The angle in radians.</param>
    /// <returns>The turn. The axis may have any length but 0.</returns>
    public static QubitRotation About(double x, double y, double z, double angle)
    {
        var scale = Math.Sin(angle / 2) / Math.Sqrt((x * x) + (y * y) + (z * z));
        return double.IsFinite(scale) ? new(Math.Cos(angle / 2), x * scale, y * scale, z * scale) : throw new ArgumentException("An axis needs a length.");
    }

    /// <summary>Takes the global phase from a unitary.</summary>
    /// <param name="unitary">The two-by-two unitary matrix.</param>
    /// <returns>The turn it makes.</returns>
    public static QubitRotation Of(Complex[][] unitary)
    {
        // Euler's angles are those of three turns about axes.
        var angles = SingleQubitSynthesis.Decompose(unitary);
        return About(0, 0, 1, angles.Alpha) * About(0, 1, 0, angles.Beta) * About(0, 0, 1, angles.Gamma);
    }

    /// <summary>First the right turn, then the left one.</summary>
    /// <param name="left">The turn made last.</param>
    /// <param name="right">The turn made first.</param>
    /// <returns>Both turns as one.</returns>
    public static QubitRotation operator *(QubitRotation left, QubitRotation right) => new(
        (left.W * right.W) - (left.X * right.X) - (left.Y * right.Y) - (left.Z * right.Z),
        (left.W * right.X) + (left.X * right.W) + (left.Y * right.Z) - (left.Z * right.Y),
        (left.W * right.Y) - (left.X * right.Z) + (left.Y * right.W) + (left.Z * right.X),
        (left.W * right.Z) + (left.X * right.Y) - (left.Y * right.X) + (left.Z * right.W));
}
