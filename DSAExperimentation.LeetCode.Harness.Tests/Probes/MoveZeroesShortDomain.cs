namespace DSAExperimentation.LeetCode.Harness.Tests.Probes;

// The domain MoveZeroesDomainProbeSolution's restricted strategy supports: inputs of three elements or
// fewer. It stands for a declared applicability bound, apart from the reach a strategy may also carry.
internal static class MoveZeroesShortDomain
{
    private const int MostElements = 3;

    public static bool IsInDomain(int[] numbers) => numbers.Length <= MostElements;
}
