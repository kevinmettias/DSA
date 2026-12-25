namespace DSAExperimentation.Operations.Measures.Hypotheses;

/// <summary>Finite identification-in-the-limit criterion kinds.</summary>
public enum InferenceCriterion
{
    /// <summary>Explanation-by-convergence: eventually one correct hypothesis forever.</summary>
    Ex,

    /// <summary>Behaviourally correct: eventually every guess is correct (may keep changing).</summary>
    Bc,

    /// <summary>Finite identification: a bounded number of mind changes ending at a correct guess.</summary>
    Fin,
}

/// <summary>The identification-in-the-limit criteria on a finite hypothesis stream, and its mind changes.</summary>
public static class IdentificationInTheLimit
{
    /// <summary>Checks whether a finite hypothesis stream satisfies an inference criterion.</summary>
    /// <param name="hypotheses">The sequence of hypotheses (null = no guess).</param>
    /// <param name="correctHypotheses">The set of indices considered correct for the target.</param>
    /// <param name="criterion">The criterion.</param>
    /// <param name="maximumMindChanges">The Fin mind-change bound; ignored for Ex/Bc.</param>
    /// <param name="stabilizationStart">The first index of the required stabilizing suffix for Ex/Bc.</param>
    /// <returns>True when the finite stream meets the criterion.</returns>
    public static bool Satisfies(
        IReadOnlyList<int?> hypotheses,
        IReadOnlySet<int> correctHypotheses,
        InferenceCriterion criterion,
        int maximumMindChanges = int.MaxValue,
        int stabilizationStart = 0)
    {
        ArgumentNullException.ThrowIfNull(hypotheses);
        ArgumentNullException.ThrowIfNull(correctHypotheses);
        if (hypotheses.Count == 0 || stabilizationStart < 0 || stabilizationStart >= hypotheses.Count)
        {
            return false;
        }

        return criterion switch
        {
            InferenceCriterion.Ex => SatisfiesEx(hypotheses, correctHypotheses, stabilizationStart),
            InferenceCriterion.Bc => SatisfiesBc(hypotheses, correctHypotheses, stabilizationStart),
            InferenceCriterion.Fin => MindChanges(hypotheses) <= maximumMindChanges
                && hypotheses[^1] is { } last && correctHypotheses.Contains(last),
            _ => false,
        };
    }

    /// <summary>Counts changes between consecutive non-null guesses.</summary>
    /// <param name="hypotheses">The hypothesis stream.</param>
    /// <returns>The number of mind changes.</returns>
    public static int MindChanges(IReadOnlyList<int?> hypotheses)
    {
        ArgumentNullException.ThrowIfNull(hypotheses);
        var changes = 0;
        int? previous = null;
        foreach (var guess in hypotheses)
        {
            if (guess is null)
            {
                continue;
            }

            if (previous.HasValue && previous.Value != guess.Value)
            {
                changes++;
            }

            previous = guess;
        }

        return changes;
    }

    private static bool SatisfiesEx(
        IReadOnlyList<int?> hypotheses, IReadOnlySet<int> correct, int start)
    {
        var candidate = hypotheses[start];
        if (candidate is null || !correct.Contains(candidate.Value))
        {
            return false;
        }

        for (var index = start; index < hypotheses.Count; index++)
        {
            if (hypotheses[index] != candidate)
            {
                return false;
            }
        }

        return true;
    }

    private static bool SatisfiesBc(
        IReadOnlyList<int?> hypotheses, IReadOnlySet<int> correct, int start)
    {
        for (var index = start; index < hypotheses.Count; index++)
        {
            if (hypotheses[index] is not { } guess || !correct.Contains(guess))
            {
                return false;
            }
        }

        return true;
    }
}
