using DSAExperimentation.Learning.Practice;

namespace DSAExperimentation.Learning.Tests;

// How an attempt in the log becomes a grade from 0 to 5.
public sealed class AttemptGradeTests
{
    // The columns: model right, solved alone, invariant stated, generality explained, complexity predicted.
    [Theory]
    [InlineData("-----", 0)]
    [InlineData("--+++", 0)]
    [InlineData("-++++", 1)]
    [InlineData("+----", 2)]
    [InlineData("+-+++", 2)]
    [InlineData("++---", 3)]
    [InlineData("++-+-", 3)]
    [InlineData("+++--", 4)]
    [InlineData("++-++", 4)]
    [InlineData("+++++", 5)]
    public void Of_GradesWhatWasRecalledAndExplained(string columns, int expected) =>
        Assert.Equal(expected, AttemptGrade.Of(Attempt(columns)));

    [Fact]
    public void ABetterAttempt_IsNeverGradedLower()
    {
        for (var bits = 0; bits < 32; bits++)
        {
            for (var added = 0; added < 5; added++)
            {
                Assert.True(AttemptGrade.Of(Attempt(Columns(bits | (1 << added)))) >= AttemptGrade.Of(Attempt(Columns(bits))));
            }
        }
    }

    private static string Columns(int bits) =>
        string.Concat(Enumerable.Range(0, 5).Select(i => (bits >> i & 1) == 1 ? '+' : '-'));

    private static ProgressAttempt Attempt(string columns) => new(
        LineNumber: 2,
        Date: null,
        Model: "GraphFold",
        MinutesToName: null,
        ModelCorrect: columns[0] == '+',
        SolvedUnaided: columns[1] == '+',
        MinutesToSolve: null,
        StatedInvariant: columns[2] == '+',
        ExplainedGenerality: columns[3] == '+',
        PredictedComplexity: columns[4] == '+',
        Transfer: false);
}
