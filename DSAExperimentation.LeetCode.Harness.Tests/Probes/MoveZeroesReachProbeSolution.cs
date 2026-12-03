namespace DSAExperimentation.LeetCode.Harness.Tests.Probes;

// Two agreeing strategies where one carries a reach that keeps only short inputs: on a long unrecorded
// case the reached strategy is skipped and never compared, so the other strategy has no finisher to agree
// with and its verdict is execution-only rather than differential (CatalogVerification).
[LeetCodeQuestion("move-zeroes", LeetCodeAnswerOrder.AsWritten, AnswersInPlace = true)]
internal sealed class MoveZeroesReachProbeSolution
{
    [LeetCodeReach(typeof(MoveZeroesShortReach))]
    public static void MoveByStableCompaction(int[] numbers) => MoveZeroesProbeSolution.MoveByStableCompaction(numbers);

    public static void MoveBySwaps(int[] numbers) => MoveZeroesProbeSolution.MoveBySwaps(numbers);
}

// Keeps only inputs of three elements or fewer.
internal static class MoveZeroesShortReach
{
    public static bool IsWithin(int[] numbers) => numbers.Length <= 3;
}
