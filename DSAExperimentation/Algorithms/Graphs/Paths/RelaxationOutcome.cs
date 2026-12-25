namespace DSAExperimentation.Algorithms.Graphs.Paths;

// What rounds of relaxation can end in. With exact arithmetic there are two endings, because a round that still
// improves a value after as many rounds as there are vertices proves that a cycle improves a path. Where extending a
// path rounds, it proves nothing: a cycle worth exactly nothing can gain a last digit on every round. That is the
// third ending, and it comes first here so that a value nobody set claims nothing.
/// <summary>How a relaxation in rounds ended.</summary>
public enum RelaxationOutcome
{
    /// <summary>
    /// Values still improve, and rounding alone could be the cause. They are the best values up to rounding if no
    /// cycle improves a path, and mean nothing if one does.
    /// </summary>
    Undecided,

    /// <summary>
    /// No edge improves a value any more, so the values are final. Where extending a path rounds, a cycle may still
    /// improve one by less than the rounding of its value.
    /// </summary>
    Settled,

    /// <summary>A cycle the source reaches improves a path without end, so there is no best value. The values are not final.</summary>
    CycleImproves,
}
