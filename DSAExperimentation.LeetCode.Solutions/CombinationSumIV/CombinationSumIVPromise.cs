namespace DSAExperimentation.LeetCode.Solutions.CombinationSumIV;

// LC 377's promise about its input: the constraints hold and the answer fits a 32-bit integer.
// LeetCode's judge never poses another. A generated case can count more ordered combinations than
// that - the reference's unbounded Python integers answer what the int strategies wrap - so a
// harness that runs them asks this first.
internal static class CombinationSumIVPromise
{
    private const int MostNumbers = 200;
    private const int LargestNumber = 1000;
    private const int LargestTarget = 1000;

    // One past the largest count a signed int holds, so a saturated count stays exact under
    // addition.
    private const long PastInt = int.MaxValue + 1L;

    public static bool IsKeptBy(int[] nums, int target)
    {
        if (!IsWithinStatedBounds(nums, target))
        {
            return false;
        }

        var counts = new long[target + 1];
        counts[0] = 1;

        for (var reached = 1; reached <= target; reached++)
        {
            long total = 0;

            foreach (var num in nums)
            {
                if (num <= reached)
                {
                    total = Math.Min(PastInt, total + counts[reached - num]);
                }
            }

            counts[reached] = total;
        }

        return counts[target] < PastInt;
    }

    // The statement's "1 <= nums.length <= 200", "1 <= nums[i] <= 1000" and "1 <= target <= 1000".
    private static bool IsWithinStatedBounds(int[] nums, int target) =>
        nums.Length >= 1 && nums.Length <= MostNumbers
            && target >= 1 && target <= LargestTarget
            && nums.All(num => num >= 1 && num <= LargestNumber);
}
