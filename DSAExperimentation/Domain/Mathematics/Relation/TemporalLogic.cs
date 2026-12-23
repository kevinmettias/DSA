namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>Finite-trace linear temporal logic operations.</summary>
public static class TemporalLogic
{
    /// <summary>Next-time operator X φ.</summary>
    /// <param name="trace">The finite trace.</param>
    /// <param name="index">The current time index.</param>
    /// <returns>The truth of φ at index + 1.</returns>
    public static bool Next(IReadOnlyList<bool> trace, int index)
    {
        ValidateIndex(trace, index);
        if (index + 1 >= trace.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index), "Next has no successor at the final trace position.");
        }

        return trace[index + 1];
    }

    /// <summary>Eventually operator F φ over the suffix from index.</summary>
    /// <param name="trace">The finite trace.</param>
    /// <param name="index">The current time index.</param>
    /// <returns>True when φ holds at some time at or after index.</returns>
    public static bool Eventually(IReadOnlyList<bool> trace, int index)
    {
        ValidateIndex(trace, index);
        for (var position = index; position < trace.Count; position++)
        {
            if (trace[position])
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Always operator G φ over the suffix from index.</summary>
    /// <param name="trace">The finite trace.</param>
    /// <param name="index">The current time index.</param>
    /// <returns>True when φ holds at every time at or after index.</returns>
    public static bool Always(IReadOnlyList<bool> trace, int index)
    {
        ValidateIndex(trace, index);
        for (var position = index; position < trace.Count; position++)
        {
            if (!trace[position])
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Until operator φ U ψ over the finite trace.</summary>
    /// <param name="left">The φ valuation per time.</param>
    /// <param name="right">The ψ valuation per time.</param>
    /// <param name="index">The current time index.</param>
    /// <returns>True when ψ holds at some j ≥ index and φ holds throughout index..j−1.</returns>
    public static bool Until(IReadOnlyList<bool> left, IReadOnlyList<bool> right, int index)
    {
        ValidateIndex(left, index);
        if (left.Count != right.Count)
        {
            throw new ArgumentException("Until valuations must have equal length.");
        }

        for (var position = index; position < left.Count; position++)
        {
            if (right[position])
            {
                return true;
            }

            if (!left[position])
            {
                return false;
            }
        }

        return false;
    }

    private static void ValidateIndex(IReadOnlyList<bool> trace, int index)
    {
        ArgumentNullException.ThrowIfNull(trace);
        if (index < 0 || index >= trace.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
    }
}
