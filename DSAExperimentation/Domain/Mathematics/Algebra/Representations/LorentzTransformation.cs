namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>Special-relativity Lorentz transformations and invariant facts.</summary>
public static class LorentzTransformation
{
    /// <summary>The Lorentz factor γ = 1/√(1 − v²/c²).</summary>
    /// <param name="velocity">The relative velocity.</param>
    /// <param name="speedOfLight">The speed of light.</param>
    /// <returns>The gamma factor.</returns>
    public static double LorentzFactor(double velocity, double speedOfLight = 299_792_458.0)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(speedOfLight);
        if (Math.Abs(velocity) >= speedOfLight)
        {
            throw new ArgumentOutOfRangeException(nameof(velocity), "Velocity must be below c.");
        }

        var beta = velocity / speedOfLight;
        return 1.0 / Math.Sqrt(1.0 - (beta * beta));
    }

    /// <summary>Transforms a coordinate time to the boosted frame: t' = γ(t − vx/c²).</summary>
    /// <param name="time">The unprimed time t.</param>
    /// <param name="position">The unprimed position x.</param>
    /// <param name="velocity">The boost velocity v.</param>
    /// <param name="speedOfLight">The speed of light.</param>
    /// <returns>The primed time t'.</returns>
    public static double TransformTime(double time, double position, double velocity, double speedOfLight = 299_792_458.0) =>
        LorentzFactor(velocity, speedOfLight) * (time - (velocity * position / (speedOfLight * speedOfLight)));

    /// <summary>Transforms a coordinate position to the boosted frame: x' = γ(x − vt).</summary>
    /// <param name="position">The unprimed position x.</param>
    /// <param name="time">The unprimed time t.</param>
    /// <param name="velocity">The boost velocity v.</param>
    /// <param name="speedOfLight">The speed of light.</param>
    /// <returns>The primed position x'.</returns>
    public static double TransformPosition(double position, double time, double velocity, double speedOfLight = 299_792_458.0) =>
        LorentzFactor(velocity, speedOfLight) * (position - (velocity * time));

    /// <summary>Time dilation: the lab elapsed time γ·τ for proper time τ.</summary>
    /// <param name="properTime">The proper time τ.</param>
    /// <param name="velocity">The speed v.</param>
    /// <param name="speedOfLight">The speed of light.</param>
    /// <returns>The lab-frame elapsed time.</returns>
    public static double DilatedTime(double properTime, double velocity, double speedOfLight = 299_792_458.0) =>
        properTime * LorentzFactor(velocity, speedOfLight);

    /// <summary>Length contraction: the proper length L₀ / γ in the boosted frame.</summary>
    /// <param name="properLength">The proper length L₀.</param>
    /// <param name="velocity">The speed v.</param>
    /// <param name="speedOfLight">The speed of light.</param>
    /// <returns>The contracted length.</returns>
    public static double ContractedLength(double properLength, double velocity, double speedOfLight = 299_792_458.0) =>
        properLength / LorentzFactor(velocity, speedOfLight);

    /// <summary>The relativistic velocity addition (u + v)/(1 + uv/c²).</summary>
    /// <param name="first">The first velocity u.</param>
    /// <param name="second">The second velocity v.</param>
    /// <param name="speedOfLight">The speed of light.</param>
    /// <returns>The combined velocity.</returns>
    public static double AddVelocities(double first, double second, double speedOfLight = 299_792_458.0) =>
        (first + second) / (1.0 + (first * second / (speedOfLight * speedOfLight)));

    /// <summary>The spacetime interval s² = c²t² − x².</summary>
    /// <param name="time">The time separation.</param>
    /// <param name="position">The spatial separation.</param>
    /// <param name="speedOfLight">The speed of light.</param>
    /// <returns>The interval squared.</returns>
    public static double IntervalSquared(double time, double position, double speedOfLight = 299_792_458.0) =>
        (speedOfLight * speedOfLight * time * time) - (position * position);

    /// <summary>Rest-energy equivalence E = mc².</summary>
    /// <param name="mass">The rest mass.</param>
    /// <param name="speedOfLight">The speed of light.</param>
    /// <returns>The rest energy.</returns>
    public static double RestEnergy(double mass, double speedOfLight = 299_792_458.0) =>
        mass * speedOfLight * speedOfLight;
}
