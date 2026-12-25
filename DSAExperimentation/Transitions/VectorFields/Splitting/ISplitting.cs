namespace DSAExperimentation.Transitions.VectorFields.Splitting;

/// <summary>The lengths of the drifts and kicks that make a step.</summary>
public interface ISplitting
{
    /// <summary>The order: with half the step the error of a whole journey falls by 2 to that power.</summary>
    static abstract int Order { get; }

    /// <summary>The parts of the step the position drifts for; together 1.</summary>
    static abstract ReadOnlySpan<double> Drifts { get; }

    /// <summary>The parts of the step the momentum is kicked for, each after its drift; together 1.</summary>
    static abstract ReadOnlySpan<double> Kicks { get; }
}
