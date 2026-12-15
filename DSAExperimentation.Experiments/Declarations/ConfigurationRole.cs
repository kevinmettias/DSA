namespace DSAExperimentation.Experiments.Declarations;

// The part a configuration plays in its family's comparisons (IMPROVEMENT-WORKLIST, P5.1): the dedicated implementation,
// a general one closed over its components, one partly bound, or the problem-minimal arm that does only what the
// workload needs.
/// <summary>The part a configuration plays in its family's comparisons.</summary>
public enum ConfigurationRole
{
    /// <summary>The family's dedicated implementation, every dimension written in.</summary>
    Dedicated,

    /// <summary>A general implementation closed over chosen components.</summary>
    General,

    /// <summary>An implementation with some dimensions bound and others open.</summary>
    PartiallyBound,

    /// <summary>The arm that does only what the workload needs.</summary>
    ProblemMinimal,
}
