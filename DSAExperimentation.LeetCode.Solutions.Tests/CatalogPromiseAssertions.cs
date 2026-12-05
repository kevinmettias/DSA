using System.Numerics;
using System.Text.Json.Nodes;
using DSAExperimentation.LeetCode.Catalog;

namespace DSAExperimentation.LeetCode.Solutions.Tests;

// The catalog-wide assertion the promise tests share: a question's promise keeps exactly the cases
// inside the guarantee its statement gives. `isInsideGuarantee` reads one case the way the promise
// does - the statement's input bounds and, where the statement bounds the answer, the answer its
// inputs produce. The catalog now holds cases whose inputs break the statement's bounds (P2.8a
// imports them, and the harness excludes them by asking the parsed bounds), so a promise that also
// states its input bounds drops more than the cases whose recorded answer alone leaves it.
internal static class CatalogPromiseAssertions
{
    public static void KeepsExactlyTheCasesInsideTheStatedGuarantee(
        IReadOnlyList<LeetCodeCase> cases,
        Func<LeetCodeCase, bool> isKept,
        int expectedDropped,
        Func<LeetCodeCase, bool> isInsideGuarantee)
    {
        var outcomes = cases.Select(testCase => (testCase, Kept: isKept(testCase))).ToList();

        Assert.Equal(expectedDropped, outcomes.Count(outcome => !outcome.Kept));
        Assert.All(outcomes.Where(outcome => !outcome.Kept), outcome => Assert.False(isInsideGuarantee(outcome.testCase)));
        Assert.All(outcomes.Where(outcome => outcome.Kept), outcome => Assert.True(isInsideGuarantee(outcome.testCase)));
    }

    // Whether a recorded scalar answer fits a signed 32-bit int: the guarantee the counted-answer
    // questions state, and the bound reverse-bits' signed return implies for its even inputs.
    public static bool IsASignedInt(string? answer)
    {
        if (answer is null)
        {
            return true;
        }

        var value = BigInteger.Parse(answer);
        return value >= int.MinValue && value <= int.MaxValue;
    }

    // Whether every element of a recorded sequence answer is at most `bound`.
    public static bool IsWithinBound(string? answer, int bound)
    {
        if (answer is null)
        {
            return true;
        }

        var recorded = JsonNode.Parse(answer) as JsonArray
            ?? throw new InvalidOperationException($"{answer} is not the sequence answer this question records.");

        return recorded.All(value => value is not null && BigInteger.Parse(value.ToJsonString()) <= bound);
    }
}
