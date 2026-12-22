using DSAExperimentation.Domain.Mathematics.Complexity;

namespace DSAExperimentation.Algorithms.Complexity;

// Finite verification of many-one reductions: on every supplied source instance the reduction's
// image must have the target's yes/no answer exactly matching the source's answer. This checks a
// small domain witness, not the asymptotic polynomial-time and correctness statement.
/// <summary>Checks a many-one reduction on a finite sample domain.</summary>
public static class ReductionVerification
{
    /// <summary>Returns true when source and target answers agree on every mapped sample.</summary>
    /// <typeparam name="TSource">The source instance type.</typeparam>
    /// <typeparam name="TTarget">The target instance type.</typeparam>
    /// <param name="source">The source decision problem.</param>
    /// <param name="target">The target decision problem.</param>
    /// <param name="reduction">The many-one reduction.</param>
    /// <param name="samples">The source samples.</param>
    /// <returns>True when every sample preserves yes and no.</returns>
    public static bool IsValid<TSource, TTarget>(
        IDecisionProblem<TSource> source,
        IDecisionProblem<TTarget> target,
        IReduction<TSource, TTarget> reduction,
        IReadOnlyList<TSource> samples)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(reduction);
        ArgumentNullException.ThrowIfNull(samples);

        foreach (var sample in samples)
        {
            if (source.IsYes(sample) != target.IsYes(reduction.Reduce(sample)))
            {
                return false;
            }
        }

        return true;
    }
}
