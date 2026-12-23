namespace DSAExperimentation.Domain.Science.Biochemistry;

/// <summary>Michaelis-Menten enzyme kinetics and competitive inhibition.</summary>
public static class EnzymeKinetics
{
    /// <summary>The reaction velocity V = Vmax·[S] / (Km + [S]).</summary>
    /// <param name="maximumVelocity">The maximum velocity Vmax.</param>
    /// <param name="michaelisConstant">The Michaelis constant Km.</param>
    /// <param name="substrate">The substrate concentration [S].</param>
    /// <returns>The reaction velocity.</returns>
    public static double Velocity(double maximumVelocity, double michaelisConstant, double substrate)
    {
        if (maximumVelocity < 0.0 || michaelisConstant <= 0.0 || substrate < 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(substrate));
        }

        return maximumVelocity * substrate / (michaelisConstant + substrate);
    }

    /// <summary>The apparent Michaelis constant under competitive inhibition Km(1 + [I]/Ki).</summary>
    /// <param name="michaelisConstant">The uninhibited Km.</param>
    /// <param name="inhibitor">The inhibitor concentration [I].</param>
    /// <param name="inhibitorConstant">The inhibition constant Ki.</param>
    /// <returns>The apparent Km.</returns>
    public static double CompetitiveApparentKm(double michaelisConstant, double inhibitor, double inhibitorConstant)
    {
        if (inhibitorConstant <= 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(inhibitorConstant));
        }

        return michaelisConstant * (1.0 + (inhibitor / inhibitorConstant));
    }
}

/// <summary>First-order pharmacokinetics and the Fick principle.</summary>
public static class Pharmacokinetics
{
    /// <summary>Remaining concentration C(t) = C0·2^(−t / half-life).</summary>
    /// <param name="initialConcentration">The initial concentration.</param>
    /// <param name="halfLife">The positive elimination half-life.</param>
    /// <param name="time">The elapsed time.</param>
    /// <returns>The remaining concentration.</returns>
    public static double Concentration(double initialConcentration, double halfLife, double time)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(halfLife);
        ArgumentOutOfRangeException.ThrowIfNegative(time);
        return initialConcentration * Math.Pow(2.0, -time / halfLife);
    }

    /// <summary>The Fick principle oxygen consumption: CO·(Ca − Cv).</summary>
    /// <param name="cardiacOutput">The cardiac output in litres per minute.</param>
    /// <param name="arterialContent">The arterial oxygen content.</param>
    /// <param name="venousContent">The venous oxygen content.</param>
    /// <returns>The oxygen consumption.</returns>
    public static double OxygenConsumption(double cardiacOutput, double arterialContent, double venousContent) =>
        cardiacOutput * (arterialContent - venousContent);
}
