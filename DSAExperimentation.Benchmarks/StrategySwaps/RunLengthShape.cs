namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The two request mixes the contiguous allocation experiment runs (program S): small runs alone, which fragment the
// universe into many short free runs and make the run list long, and small runs with an occasional large one, which a
// first-fit scan must walk past every fragment to place and a size index finds at once.
/// <summary>The run lengths a memory workload requests.</summary>
public enum RunLengthShape
{
    /// <summary>Every request between 1 and 8 identities long.</summary>
    SmallRuns,

    /// <summary>Requests between 1 and 8 identities long, one in sixteen between 64 and 256.</summary>
    MixedRuns,
}
