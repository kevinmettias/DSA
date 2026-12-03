namespace DSAExperimentation.LeetCode.Harness.Tests.Probes;

// The shape Wiggle Sort II's statement accepts (nums[0] < nums[1] > nums[2] < nums[3] ...), for the probe
// that needs a question with an answer check and cases recording no output.
internal static class WiggleSortProbeAnswerCheck
{
    public static bool IsAccepted(int[] numbers, int[] answer, int[] recorded) =>
        answer.Order().SequenceEqual(numbers.Order()) && answer.Skip(1).Select((_, step) => step).All(step => IsWiggleStep(answer, step + 1));

    private static bool IsWiggleStep(int[] values, int index)
    {
        var fromAnEvenPosition = index % 2 == 1;

        return fromAnEvenPosition ? values[index - 1] < values[index] : values[index - 1] > values[index];
    }
}
