namespace DSAExperimentation.Domain.Science.Engineering;

/// <summary>Finite thin-airfoil aerodynamics relations.</summary>
public static class Aerodynamics
{
    /// <summary>The thin-airfoil lift slope 2π per radian.</summary>
    public static double LiftSlope => 2.0 * Math.PI;

    /// <summary>The thin-airfoil lift coefficient C_l = 2π α.</summary>
    /// <param name="angleOfAttackRadians">The small angle of attack in radians.</param>
    /// <returns>The lift coefficient.</returns>
    public static double LiftCoefficient(double angleOfAttackRadians) =>
        LiftSlope * angleOfAttackRadians;

    /// <summary>The lift force L = 1/2 ρ v² S C_l.</summary>
    /// <param name="density">The fluid density.</param>
    /// <param name="speed">The freestream speed.</param>
    /// <param name="wingArea">The reference area.</param>
    /// <param name="liftCoefficient">The lift coefficient.</param>
    /// <returns>The lift force.</returns>
    public static double Lift(double density, double speed, double wingArea, double liftCoefficient) =>
        0.5 * density * speed * speed * wingArea * liftCoefficient;
}

/// <summary>Two-body orbital mechanics relations.</summary>
public static class OrbitalMechanics
{
    /// <summary>The circular orbital speed sqrt(μ/r).</summary>
    /// <param name="gravitationalParameter">The standard gravitational parameter μ.</param>
    /// <param name="radius">The orbital radius.</param>
    /// <returns>The speed.</returns>
    public static double CircularSpeed(double gravitationalParameter, double radius)
    {
        if (gravitationalParameter <= 0 || radius <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(radius));
        }

        return Math.Sqrt(gravitationalParameter / radius);
    }

    /// <summary>The vis-viva speed sqrt(μ(2/r − 1/a)).</summary>
    /// <param name="gravitationalParameter">The standard gravitational parameter μ.</param>
    /// <param name="radius">The current radius.</param>
    /// <param name="semiMajorAxis">The semi-major axis.</param>
    /// <returns>The orbital speed.</returns>
    public static double VisVivaSpeed(double gravitationalParameter, double radius, double semiMajorAxis)
    {
        if (gravitationalParameter <= 0 || radius <= 0 || semiMajorAxis <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(radius));
        }

        var value = gravitationalParameter * ((2 / radius) - (1 / semiMajorAxis));
        if (value < 0)
        {
            throw new ArgumentException("The orbit parameters do not define a bound orbit at this radius.");
        }

        return Math.Sqrt(value);
    }

    /// <summary>The total two-impulse Hohmann transfer delta-v between circular orbits.</summary>
    /// <param name="gravitationalParameter">The standard gravitational parameter μ.</param>
    /// <param name="innerRadius">The inner circular radius.</param>
    /// <param name="outerRadius">The outer circular radius, at least the inner radius.</param>
    /// <returns>The total delta-v.</returns>
    public static double HohmannDeltaV(
        double gravitationalParameter, double innerRadius, double outerRadius)
    {
        if (gravitationalParameter <= 0 || innerRadius <= 0 || outerRadius <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(innerRadius));
        }

        if (outerRadius < innerRadius)
        {
            throw new ArgumentException("Outer radius must be at least the inner radius.", nameof(outerRadius));
        }

        var transferAxis = 0.5 * (innerRadius + outerRadius);
        var first = Math.Sqrt(gravitationalParameter * ((2 / innerRadius) - (1 / transferAxis)))
            - CircularSpeed(gravitationalParameter, innerRadius);
        var second = CircularSpeed(gravitationalParameter, outerRadius)
            - Math.Sqrt(gravitationalParameter * ((2 / outerRadius) - (1 / transferAxis)));
        return first + second;
    }
}
