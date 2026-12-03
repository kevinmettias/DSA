namespace DSAExperimentation.LeetCode.Solutions.MaximumAndSumOfArray;

// LC 2172's promise about its input: there are no more numbers than the slots can hold, two apiece. The
// statement gives nums "length n" and numSlots "such that 2 * numSlots >= n", and states "n ==
// nums.length" and "1 <= n <= 2 * numSlots". LeetCode's judge never poses more. Eight of the dataset's
// cases hold more numbers than two per slot - cases 20, 22, 30, 46 and 60 with 15 numbers in 7 slots,
// case 25 with 19 in 9, case 36 with 18 in 8 and case 68 with 15 in 5 - and neither strategy can place
// every number in such an input. A harness that runs them asks this first.
internal static class MaximumAndSumOfArrayPromise
{
    public static bool IsKeptBy(int[] nums, int numSlots) =>
        nums.Length >= 1 && nums.Length <= 2 * numSlots;
}
