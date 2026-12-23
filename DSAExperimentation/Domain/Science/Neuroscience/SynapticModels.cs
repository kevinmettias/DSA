namespace DSAExperimentation.Domain.Science.Neuroscience;

/// <summary>Finite Hebbian and Oja synaptic-plasticity updates.</summary>
public static class SynapticModels
{
    /// <summary>Hebbian weight update w ← w + η xy − λ w.</summary>
    /// <param name="weight">The current synaptic weight.</param>
    /// <param name="presynaptic">The presynaptic activity.</param>
    /// <param name="postsynaptic">The postsynaptic activity.</param>
    /// <param name="learningRate">The learning rate.</param>
    /// <param name="decay">The weight decay.</param>
    /// <returns>The updated weight.</returns>
    public static double HebbianUpdate(
        double weight, double presynaptic, double postsynaptic, double learningRate, double decay = 0)
    {
        ValidateNonNegativeRates(learningRate, decay);

        return weight + (learningRate * presynaptic * postsynaptic) - (decay * weight);
    }

    /// <summary>Oja weight update w ← w + η(xy − y² w).</summary>
    /// <param name="weight">The current synaptic weight.</param>
    /// <param name="presynaptic">The presynaptic activity.</param>
    /// <param name="postsynaptic">The postsynaptic activity.</param>
    /// <param name="learningRate">The learning rate.</param>
    /// <param name="output">The linear output y.</param>
    /// <returns>The updated weight.</returns>
    public static double OjaUpdate(
        double weight, double presynaptic, double postsynaptic, double learningRate, double output)
    {
        ValidateNonNegativeRate(learningRate);

        return weight + (learningRate * ((presynaptic * postsynaptic) - (output * output * weight)));
    }

    /// <summary>Guards the Hebbian rates, each throwing for its own parameter.</summary>
    private static void ValidateNonNegativeRates(double learningRate, double decay)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(learningRate);
        ArgumentOutOfRangeException.ThrowIfNegative(decay);
    }

    /// <summary>Guards the Oja learning rate.</summary>
    private static void ValidateNonNegativeRate(double learningRate)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(learningRate);
    }
}
