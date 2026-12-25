using DSAExperimentation.Values.Numbers.Integers.PrimeNumbers;

namespace DSAExperimentation.LeetCode.Solutions.MaximumPrimeDifference;

// LC 3115's promise about its input: the input is generated so that nums holds at least one prime
// number, so a first and a last prime index always exist. LeetCode's judge never poses an input
// that breaks it. Generated cases do not always keep it - some hold no prime at all, where the
// reference found no endpoints and returned None - so a harness that runs them asks this first.
internal static class MaximumPrimeDifferencePromise
{
    public static bool IsKeptBy(int[] nums) => nums.Any(IsPrime);

    private static bool IsPrime(int value)
    {
        if (value < Primes.Smallest)
        {
            return false;
        }

        for (var divisor = Primes.Smallest; divisor * divisor <= value; divisor++)
        {
            if (value % divisor == 0)
            {
                return false;
            }
        }

        return true;
    }
}
