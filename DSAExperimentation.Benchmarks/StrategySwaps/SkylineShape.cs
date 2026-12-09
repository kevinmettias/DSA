namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The two point clouds the frontier experiment runs over (program S): independent coordinates, whose skyline stays a
// few dozen points, and anti-correlated ones - a point good in one objective is bad in the other - whose skyline holds
// a large share of every point offered.
/// <summary>How the two objectives of a skyline workload's points relate.</summary>
public enum SkylineShape
{
    /// <summary>Each coordinate drawn independently.</summary>
    Independent,

    /// <summary>The second coordinate falling as the first rises, with a little noise.</summary>
    AntiCorrelated,
}
