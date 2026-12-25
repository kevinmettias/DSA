namespace DSAExperimentation.Transformations.RealFunctions.Quadrature;

// Two answers from the same looks tell how far off they are without anything being known of the function.
/// <summary>A rule some of whose places make a second, coarser rule.</summary>
public interface INestedQuadratureRule : IQuadratureRule
{
    /// <summary>What each place counts for in the coarser rule, 0 where it has none.</summary>
    ReadOnlySpan<double> CoarseWeights { get; }
}
