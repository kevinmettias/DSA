using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.Frontiers;

// The frontier configurations, each running ParetoFrontierContractTests (program S): the scanned list under the
// minimize-both order, and the staircase that order allows.
public static partial class ParetoFrontierContracts
{
    /// <summary>The scanned list under the minimize-both order.</summary>
    public sealed class ScannedList : ParetoFrontierContractTests<ParetoFrontier<(int X, int Y), MinimizeBothOrder>>
    {
        protected override ParetoFrontier<(int X, int Y), MinimizeBothOrder> Create() => new();
    }

    /// <summary>The staircase sorted by X.</summary>
    public sealed class Staircase : ParetoFrontierContractTests<StaircaseFrontier>
    {
        protected override StaircaseFrontier Create() => new();
    }
}
