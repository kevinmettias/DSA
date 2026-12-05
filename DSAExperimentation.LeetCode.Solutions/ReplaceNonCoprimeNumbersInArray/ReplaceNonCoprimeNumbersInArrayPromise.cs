namespace DSAExperimentation.LeetCode.Solutions.ReplaceNonCoprimeNumbersInArray;

// LC 2197's promise about its input: the constraints hold and the test cases are generated such
// that every value in the final array is at most 10^8. LeetCode's judge never poses another. A
// generated case can merge into values far past that - the reference's unbounded Python integers
// answer what the int strategies truncate - so a harness that runs them asks this first.
internal static class ReplaceNonCoprimeNumbersInArrayPromise
{
    private const int LongestArray = 100_000;
    private const int LargestInput = 100_000;
    private const int LargestFinalValue = 100_000_000;

    public static bool IsKeptBy(int[] nums)
    {
        if (nums.Length < 1 || nums.Length > LongestArray)
        {
            return false;
        }

        if (nums.Any(num => num < 1 || num > LargestInput))
        {
            return false;
        }

        // The merged prefix so far, as the stack strategy keeps it: the top is the only value a new
        // number can merge with, and a merge never shrinks a value, so one past the final bound
        // cannot come back inside it.
        var merged = new long[nums.Length];
        var size = 0;

        foreach (var num in nums)
        {
            var current = (long)num;

            while (size > 0)
            {
                var common = Gcd(merged[size - 1], current);

                if (common <= 1)
                {
                    break;
                }

                var leastCommonMultiple = (Int128)(merged[size - 1] / common) * current;

                if (leastCommonMultiple > LargestFinalValue)
                {
                    return false;
                }

                size--;
                current = (long)leastCommonMultiple;
            }

            merged[size] = current;
            size++;
        }

        return true;
    }

    private static long Gcd(long first, long second) => second == 0 ? first : Gcd(second, first % second);
}
