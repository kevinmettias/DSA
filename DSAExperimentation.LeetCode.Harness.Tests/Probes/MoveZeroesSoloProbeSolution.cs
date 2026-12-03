namespace DSAExperimentation.LeetCode.Harness.Tests.Probes;

// One strategy of Move Zeroes: an unrecorded case has no other eligible strategy to agree with, so its
// verdict is execution-only rather than differential (CatalogVerification).
[LeetCodeQuestion("move-zeroes", LeetCodeAnswerOrder.AsWritten, AnswersInPlace = true)]
internal sealed class MoveZeroesSoloProbeSolution
{
    public static void MoveByStableCompaction(int[] numbers)
    {
        var written = 0;

        foreach (var number in numbers)
        {
            if (number != 0)
            {
                numbers[written++] = number;
            }
        }

        while (written < numbers.Length)
        {
            numbers[written++] = 0;
        }
    }
}
