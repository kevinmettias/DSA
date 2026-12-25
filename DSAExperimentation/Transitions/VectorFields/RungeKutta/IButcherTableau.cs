namespace DSAExperimentation.Transitions.VectorFields.RungeKutta;

// Butcher's way (1964) of writing down any explicit method of one step: every stage looks at the field where a
// mix of the earlier looks leads, and the step is a mix of them all. The order is how fast the error of a whole
// journey falls: with half the step, 2 to that power.
/// <summary>The numbers of an explicit Runge-Kutta method.</summary>
public interface IButcherTableau
{
    /// <summary>The order of the method.</summary>
    static abstract int Order { get; }

    /// <summary>At which part of the step each stage looks; the first at its beginning.</summary>
    static abstract ReadOnlySpan<double> Times { get; }

    /// <summary>What each stage takes from the stages before it: nothing for the first, one number for the second, and so on.</summary>
    static abstract ReadOnlySpan<double> Shares { get; }

    /// <summary>What the step takes from each stage; together 1.</summary>
    static abstract ReadOnlySpan<double> Weights { get; }

    /// <summary>Whether the last stage looks exactly where the step ends, so that the next step has its first look for nothing.</summary>
    static abstract bool EndsWhereTheNextBegins { get; }
}
