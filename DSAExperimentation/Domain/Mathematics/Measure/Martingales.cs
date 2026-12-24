namespace DSAExperimentation.Domain.Mathematics.Measure;

// The finite martingale law and bounded optional stopping over a finite filtration tree: for each
// time before the horizon and each history atom, the probability-weighted average of the children's
// next value equals the current value; a bounded stopping time stops at a history and contributes its
// probability times the current value, with the terminal horizon treated as stopping. All sums are
// over finite path trees, no continuous-time martingale or general optional-sampling theorem.
/// <summary>Finite-filtration martingale law and bounded optional-stopping expectation.</summary>
public static class Martingales
{
    private const double Tolerance = 1e-9;

    /// <summary>Checks E[X_{t+1} | F_t] = X_t on every history at every time before the horizon.</summary>
    /// <typeparam name="TFilter">The history type.</typeparam>
    /// <param name="filtration">The finite filtration.</param>
    /// <param name="process">The real-valued process.</param>
    /// <returns>True when the conditional expectation equals the current value everywhere.</returns>
    public static bool IsMartingale<TFilter>(
        IFiniteFiltration<TFilter> filtration,
        IMartingale<TFilter, double> process)
    {
        ArgumentNullException.ThrowIfNull(filtration);
        ArgumentNullException.ThrowIfNull(process);
        var frontier = new List<TFilter> { filtration.Root };

        for (var time = 0; time + 1 < filtration.TimeCount; time++)
        {
            var next = new List<TFilter>();

            foreach (var atom in frontier)
            {
                var expected = 0.0;
                var size = 0.0;

                foreach (var child in filtration.ChildrenOf(atom))
                {
                    var term = filtration.TransitionProbability(atom, child) * process.ValueAt(time + 1, child);
                    expected += term;
                    size += Math.Abs(term);
                    next.Add(child);
                }

                // A billionth of the terms that were added, and a value that is not a number fails.
                if (!(Math.Abs(expected - process.ValueAt(time, atom)) <= Tolerance * size))
                {
                    return false;
                }
            }

            frontier = next;
        }

        return true;
    }

    /// <summary>Computes the expected value of the process at a bounded stopping time.</summary>
    /// <typeparam name="TFilter">The history type.</typeparam>
    /// <param name="filtration">The finite filtration.</param>
    /// <param name="process">The real-valued process.</param>
    /// <param name="stop">Whether the history stops the process at that time.</param>
    /// <returns>The stopped expectation.</returns>
    public static double OptionalStoppingValue<TFilter>(
        IFiniteFiltration<TFilter> filtration,
        IMartingale<TFilter, double> process,
        Func<int, TFilter, bool> stop)
    {
        ArgumentNullException.ThrowIfNull(filtration);
        ArgumentNullException.ThrowIfNull(process);
        ArgumentNullException.ThrowIfNull(stop);
        return Walk(filtration, process, stop, 0, filtration.Root, 1.0);
    }

    private static double Walk<TFilter>(
        IFiniteFiltration<TFilter> filtration,
        IMartingale<TFilter, double> process,
        Func<int, TFilter, bool> stop,
        int time,
        TFilter atom,
        double probability)
    {
        if (stop(time, atom) || time + 1 >= filtration.TimeCount)
        {
            return probability * process.ValueAt(time, atom);
        }

        var total = 0.0;

        foreach (var child in filtration.ChildrenOf(atom))
        {
            total += Walk(
                filtration,
                process,
                stop,
                time + 1,
                child,
                probability * filtration.TransitionProbability(atom, child));
        }

        return total;
    }
}
