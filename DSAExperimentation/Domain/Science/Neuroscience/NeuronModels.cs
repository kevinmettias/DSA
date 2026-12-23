namespace DSAExperimentation.Domain.Science.Neuroscience;

/// <summary>A leaky integrate-and-fire neuron step model.</summary>
public static class LeakyIntegrateAndFire
{
    /// <summary>Advances the normalized membrane potential by one Euler step and reports a spike.</summary>
    /// <param name="potential">The current membrane potential.</param>
    /// <param name="inputCurrent">The injected current.</param>
    /// <param name="timeConstant">The positive membrane time constant.</param>
    /// <param name="threshold">The positive spike threshold.</param>
    /// <param name="deltaTime">The positive step size.</param>
    /// <returns>The next potential and whether a spike occurred (potential resets to zero).</returns>
    public static (double Potential, bool Spiked) Step(
        double potential, double inputCurrent, double timeConstant, double threshold, double deltaTime)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(timeConstant);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(threshold);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(deltaTime);
        var next = potential + (deltaTime * ((-potential / timeConstant) + inputCurrent));

        return next >= threshold ? (0.0, true) : (next, false);
    }
}

/// <summary>Discrete SIR epidemic dynamics.</summary>
public static class SirModel
{
    /// <summary>Advances the SIR compartments by one explicit Euler step.</summary>
    /// <param name="susceptible">The susceptible fraction.</param>
    /// <param name="infected">The infected fraction.</param>
    /// <param name="recovered">The recovered fraction.</param>
    /// <param name="transmission">The transmission rate β.</param>
    /// <param name="recovery">The recovery rate γ.</param>
    /// <param name="deltaTime">The positive step size.</param>
    /// <returns>The next (susceptible, infected, recovered).</returns>
    public static (double Susceptible, double Infected, double Recovered) Step(
        double susceptible, double infected, double recovered, double transmission, double recovery, double deltaTime)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(susceptible);
        ArgumentOutOfRangeException.ThrowIfNegative(infected);
        ArgumentOutOfRangeException.ThrowIfNegative(recovered);
        ArgumentOutOfRangeException.ThrowIfNegative(transmission);
        ArgumentOutOfRangeException.ThrowIfNegative(recovery);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(deltaTime);
        var infections = transmission * susceptible * infected * deltaTime;
        var recoveries = recovery * infected * deltaTime;
        return (susceptible - infections, infected + infections - recoveries, recovered + recoveries);
    }
}
