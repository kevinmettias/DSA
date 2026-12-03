namespace DSAExperimentation.LeetCode.Harness.Tests.Probes;

// One strategy of Wiggle Sort II, whose question has an answer check and whose dataset cases record no
// output: an unrecorded case is execution-only, since equal verdict texts from an answer check prove
// nothing and the check lets several answers stand (CatalogVerification).
[LeetCodeQuestion("wiggle-sort-ii", LeetCodeAnswerOrder.AsWritten, AnswersInPlace = true,
    AnswerCheck = typeof(WiggleSortProbeAnswerCheck))]
internal sealed class WiggleSortProbeSolution
{
    public static void WiggleBySortedInterleave(int[] numbers)
    {
        var sorted = numbers.OrderBy(number => number).ToArray();
        var lower = (numbers.Length + 1) / 2;
        var upper = numbers.Length;

        for (var index = 0; index < numbers.Length; index++)
        {
            numbers[index] = index % 2 == 0 ? sorted[--lower] : sorted[--upper];
        }
    }
}
