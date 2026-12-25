namespace DSAExperimentation.Transformations.RealFunctions.Quadrature;

/// <summary>Where to look at a function between -1 and 1, and how much each look counts, to have its integral.</summary>
public interface IQuadratureRule
{
    /// <summary>The places.</summary>
    ReadOnlySpan<double> Nodes { get; }

    /// <summary>What the value at each place counts for; together they add up to 2.</summary>
    ReadOnlySpan<double> Weights { get; }
}
