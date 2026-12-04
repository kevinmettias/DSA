namespace DSAExperimentation.LeetCode.Solutions.ChalkboardXorGame;

// The domain both subset recursions of Chalkboard XOR Game support: a board whose elements an unsigned
// 64-bit remaining-elements mask can address. The bound is ChalkboardXorGameSolution's one declaration,
// read here and by the strategy's own refusal, and Reason is the message that refusal throws, so the
// domain, the guarantee and the exception cannot say different things.
internal static class ChalkboardXorGameDomain
{
    internal const string Reason = "The subset enumeration's 64-bit mask reaches 63 elements at most.";

    public static bool IsInDomain(int[] nums) =>
        nums.Length <= ChalkboardXorGameSolution.LargestMaskableElementCount;
}
