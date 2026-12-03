namespace DSAExperimentation.LeetCode.Harness.Tests.Probes;

// Two strategies that answer the question in place and agree, so a case with no recorded output is
// differential (CatalogVerification). Move Zeroes' dataset cases record no output, its published examples do.
[LeetCodeQuestion("move-zeroes", LeetCodeAnswerOrder.AsWritten, AnswersInPlace = true)]
internal sealed class MoveZeroesProbeSolution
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

    public static void MoveBySwaps(int[] numbers)
    {
        var written = 0;

        for (var read = 0; read < numbers.Length; read++)
        {
            if (numbers[read] != 0)
            {
                (numbers[written], numbers[read]) = (numbers[read], numbers[written]);
                written++;
            }
        }
    }
}
