namespace DSAExperimentation.Domain.Mathematics.Probability;

// A finite-horizon martingale process over a filtration: ValueAt(time, atom) gives the process value
// on that history, and the martingale law is E[X_{t+1} | F_t] = X_t on every history atom. The law is
// checked by Algorithms/Probability/Martingales; optional stopping for a bounded stopping time is the
// expectation of the stopped process, equal to the initial value.
/// <summary>A process on a finite filtration, subject to the martingale conditional-expectation law.</summary>
/// <typeparam name="TFilter">The history/atom type.</typeparam>
/// <typeparam name="TValue">The process value type.</typeparam>
public interface IMartingale<TFilter, TValue>
    where TValue : notnull
{
    /// <summary>The process value on a history atom at a time.</summary>
    /// <param name="time">The observation time.</param>
    /// <param name="atom">The history atom.</param>
    /// <returns>The process value.</returns>
    TValue ValueAt(int time, TFilter atom);
}
