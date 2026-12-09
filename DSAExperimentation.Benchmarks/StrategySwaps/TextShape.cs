namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The two texts the common-prefix experiment runs (program S): random letters, whose suffixes share a few
// characters, and a period repeated, whose suffixes share long runs - the direct comparison's worst case.
/// <summary>The shape of a common-prefix workload's text.</summary>
public enum TextShape
{
    /// <summary>Letters drawn at random from four.</summary>
    Random,

    /// <summary>A seven-letter period repeated.</summary>
    Periodic,
}
