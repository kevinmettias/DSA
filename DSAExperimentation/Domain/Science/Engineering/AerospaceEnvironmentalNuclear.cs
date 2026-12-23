namespace DSAExperimentation.Domain.Science.Engineering;

/// <summary>Aerospace relations: rocket equation, lift and thrust-to-weight.</summary>
public static class AerospaceEngineering
{
    private const double StandardGravity = 9.80665;

    /// <summary>The ideal rocket equation Δv = I_sp g₀ ln(m₀/m_f).</summary>
    /// <param name="specificImpulseSeconds">The specific impulse in seconds.</param>
    /// <param name="initialMass">The initial wet mass m₀.</param>
    /// <param name="finalMass">The final dry mass m_f.</param>
    /// <returns>The achievable velocity change in metres per second.</returns>
    public static double DeltaV(double specificImpulseSeconds, double initialMass, double finalMass)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(specificImpulseSeconds);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(finalMass);
        if (initialMass <= finalMass)
        {
            throw new ArgumentException("Initial mass must exceed final mass.", nameof(initialMass));
        }

        return specificImpulseSeconds * StandardGravity * Math.Log(initialMass / finalMass);
    }

    /// <summary>The aerodynamic lift L = ½ρv²SC_L.</summary>
    /// <param name="density">The air density ρ.</param>
    /// <param name="speed">The airspeed v.</param>
    /// <param name="wingArea">The wing area S.</param>
    /// <param name="liftCoefficient">The lift coefficient C_L.</param>
    /// <returns>The lift force.</returns>
    public static double Lift(double density, double speed, double wingArea, double liftCoefficient)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(density);
        ArgumentOutOfRangeException.ThrowIfNegative(speed);
        ArgumentOutOfRangeException.ThrowIfNegative(wingArea);
        return 0.5 * density * speed * speed * wingArea * liftCoefficient;
    }

    /// <summary>The thrust-to-weight ratio T/(mg).</summary>
    /// <param name="thrustNewtons">The thrust T.</param>
    /// <param name="massKilograms">The mass m.</param>
    /// <returns>The dimensionless ratio.</returns>
    public static double ThrustToWeight(double thrustNewtons, double massKilograms)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(massKilograms);
        return thrustNewtons / (massKilograms * StandardGravity);
    }
}

/// <summary>Environmental-engineering relations: mixing, BOD decay and removal efficiency.</summary>
public static class EnvironmentalEngineering
{
    /// <summary>The mixed concentration (Q₁C₁ + Q₂C₂)/(Q₁ + Q₂).</summary>
    /// <param name="flow1">The first flow Q₁.</param>
    /// <param name="concentration1">The first concentration C₁.</param>
    /// <param name="flow2">The second flow Q₂.</param>
    /// <param name="concentration2">The second concentration C₂.</param>
    /// <returns>The mixed concentration.</returns>
    public static double MixedConcentration(
        double flow1, double concentration1, double flow2, double concentration2)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(flow1);
        ArgumentOutOfRangeException.ThrowIfNegative(flow2);
        if (flow1 + flow2 <= 0.0)
        {
            throw new ArgumentException("At least one flow must be positive.");
        }

        return ((flow1 * concentration1) + (flow2 * concentration2)) / (flow1 + flow2);
    }

    /// <summary>First-order biochemical oxygen demand BOD(t) = BOD₀·e^(−k t).</summary>
    /// <param name="initialBod">The initial BOD.</param>
    /// <param name="decayRate">The positive decay rate k.</param>
    /// <param name="time">The elapsed time.</param>
    /// <returns>The remaining BOD.</returns>
    public static double BodRemaining(double initialBod, double decayRate, double time)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(decayRate);
        ArgumentOutOfRangeException.ThrowIfNegative(time);
        return initialBod * Math.Exp(-decayRate * time);
    }

    /// <summary>The removal efficiency (inlet − outlet)/inlet.</summary>
    /// <param name="inlet">The inlet concentration.</param>
    /// <param name="outlet">The outlet concentration.</param>
    /// <returns>The fractional removal efficiency.</returns>
    public static double RemovalEfficiency(double inlet, double outlet)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(inlet);
        ArgumentOutOfRangeException.ThrowIfNegative(outlet);
        if (inlet <= 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(inlet));
        }

        return (inlet - outlet) / inlet;
    }
}

/// <summary>Nuclear-engineering relations: decay, activity and energy release.</summary>
public static class NuclearEngineering
{
    private const double SpeedOfLight = 299_792_458.0;

    /// <summary>The remaining nuclei N(t) = N₀·2^(−t / half-life).</summary>
    /// <param name="initialNuclei">The initial nucleus count N₀.</param>
    /// <param name="halfLifeSeconds">The positive half-life.</param>
    /// <param name="timeSeconds">The elapsed time.</param>
    /// <returns>The remaining nuclei.</returns>
    public static double RemainingNuclei(double initialNuclei, double halfLifeSeconds, double timeSeconds)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(initialNuclei);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(halfLifeSeconds);
        ArgumentOutOfRangeException.ThrowIfNegative(timeSeconds);
        return initialNuclei * Math.Pow(2.0, -timeSeconds / halfLifeSeconds);
    }

    /// <summary>The activity A = λN with λ = ln 2 / half-life.</summary>
    /// <param name="nuclei">The present nucleus count.</param>
    /// <param name="halfLifeSeconds">The positive half-life.</param>
    /// <returns>The activity in decays per second.</returns>
    public static double Activity(double nuclei, double halfLifeSeconds)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(nuclei);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(halfLifeSeconds);
        return (Math.Log(2.0) / halfLifeSeconds) * nuclei;
    }

    /// <summary>The mass-energy release mc² of a fission/fusion mass defect.</summary>
    /// <param name="massDefectKilograms">The mass defect in kilograms.</param>
    /// <returns>The energy in joules.</returns>
    public static double MassEnergy(double massDefectKilograms) =>
        massDefectKilograms * SpeedOfLight * SpeedOfLight;
}
