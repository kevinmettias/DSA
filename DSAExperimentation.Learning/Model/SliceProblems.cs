using DSAExperimentation.LeetCode.Solutions.BalancedBinaryTree;
using DSAExperimentation.LeetCode.Solutions.BinaryTreeMaximumPathSum;
using DSAExperimentation.LeetCode.Solutions.CapacityToShipPackagesWithinDDays;
using DSAExperimentation.LeetCode.Solutions.DiameterOfBinaryTree;
using DSAExperimentation.LeetCode.Solutions.FindFirstAndLastPositionOfElementInSortedArray;
using DSAExperimentation.LeetCode.Solutions.FirstBadVersion;
using DSAExperimentation.LeetCode.Solutions.KokoEatingBananas;
using DSAExperimentation.LeetCode.Solutions.MaximumDepthOfBinaryTree;
using DSAExperimentation.LeetCode.Solutions.MinimumDepthOfBinaryTree;
using DSAExperimentation.LeetCode.Solutions.SearchInsertPosition;
using DSAExperimentation.LeetCode.Solutions.SplitArrayLargestSum;
using DSAExperimentation.LeetCode.Solutions.SqrtX;

namespace DSAExperimentation.Learning.Model;

// The problems the two curated slices cover (ARCHITECTURE 21.4, P1.3): the monotone boundary search's
// seven problems and the folds' five. Naming the problems is what a slice is; the strategies inside
// each are discovered from its solution type (StrategySet), never listed here.
internal static class SliceProblems
{
    internal static IReadOnlyList<Type> All { get; } =
    [
        typeof(SearchInsertPositionSolution),
        typeof(FindFirstAndLastPositionOfElementInSortedArraySolution),
        typeof(SqrtXSolution),
        typeof(FirstBadVersionSolution),
        typeof(KokoEatingBananasSolution),
        typeof(CapacityToShipPackagesWithinDDaysSolution),
        typeof(SplitArrayLargestSumSolution),
        typeof(MaximumDepthOfBinaryTreeSolution),
        typeof(BalancedBinaryTreeSolution),
        typeof(MinimumDepthOfBinaryTreeSolution),
        typeof(BinaryTreeMaximumPathSumSolution),
        typeof(DiameterOfBinaryTreeSolution),
    ];
}
