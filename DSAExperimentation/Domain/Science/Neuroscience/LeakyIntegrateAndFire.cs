using DSAExperimentation.Domain.Science.Laws;
using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Domain.Science.Neuroscience;

// Between two spikes the voltage is drawn to the level at which the leak carries off all that comes in. That motion has a
// formula, so a step is exact however long it is. Only a spike in the middle of a step is seen at its end.
/// <summary>The simplest neuron: a leaky store of charge that empties itself when it is full.</summary>
public static class LeakyIntegrateAndFire
{
    /// <summary>Goes on for a time.</summary>
    /// <param name="voltage">The voltage above rest.</param>
    /// <param name="input">How fast the input alone would raise it.</param>
    /// <param name="timeConstant">How long the leak takes to leave a share of 1/e.</param>
    /// <param name="threshold">The voltage at which the neuron fires.</param>
    /// <param name="step">The time.</param>
    /// <returns>The voltage after it, which is back at rest when the neuron has fired.</returns>
    public static (Quantity<Voltage, double> Voltage, bool Fired) Step(
        Quantity<Voltage, double> voltage, Quantity<VoltageRate, double> input, Quantity<Duration, double> timeConstant,
        Quantity<Voltage, double> threshold, Quantity<Duration, double> step)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(timeConstant.Value, nameof(timeConstant));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(threshold.Value, nameof(threshold));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(step.Value, nameof(step));

        var next = ExponentialDecay.Toward(voltage, input * timeConstant, ExponentialDecay.Remaining(1.0 / timeConstant, step));
        return next >= threshold ? (default, true) : (next, false);
    }
}
