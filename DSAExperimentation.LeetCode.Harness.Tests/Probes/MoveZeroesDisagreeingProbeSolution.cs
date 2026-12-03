namespace DSAExperimentation.LeetCode.Harness.Tests.Probes;

// Two strategies that agree everywhere but the unrecorded case whose input is [1], where the second
// writes [2]: the disagreement must fail that case for both groups (CatalogVerification), and the
// recorded examples stay judged because the difference is confined to the dataset's case.
[LeetCodeQuestion("move-zeroes", LeetCodeAnswerOrder.AsWritten, AnswersInPlace = true)]
internal sealed class MoveZeroesDisagreeingProbeSolution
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

    public static void MoveByWrongOnOne(int[] numbers)
    {
        MoveByStableCompaction(numbers);

        if (numbers is [1])
        {
            numbers[0] = 2;
        }
    }
}
