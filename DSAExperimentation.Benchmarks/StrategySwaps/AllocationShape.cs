namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The two release patterns the smallest-free experiment runs (program S): one hole at a time, which keeps the released
// structure all but empty and leaves the scan's walk to the hole as the whole cost, and half the held numbers released at
// once, which fills the released structure and makes every allocation a minimum taken from it.
/// <summary>How a seat-manager workload releases its held numbers.</summary>
public enum AllocationShape
{
    /// <summary>One held number released at random, then reserved straight back.</summary>
    SingleHole,

    /// <summary>A random half of the held numbers released, then all of them reserved back.</summary>
    HalfReleased,
}
