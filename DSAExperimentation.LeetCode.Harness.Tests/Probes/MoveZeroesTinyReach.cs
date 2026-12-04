namespace DSAExperimentation.LeetCode.Harness.Tests.Probes;

// Keeps only inputs of two elements or fewer, inside the short domain's three.
internal static class MoveZeroesTinyReach
{
    public static bool IsWithin(int[] numbers) => numbers.Length <= 2;
}
