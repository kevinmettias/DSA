using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Practice;

namespace DSAExperimentation.Learning.Tests;

// The progress summary (ARCHITECTURE 21.7, P1.6): over a sample log it medians only the non-empty
// values, takes each share over the attempts drawn from, counts an attempt under every family its
// concept declares, and reports a model that names no concept by line.
public sealed partial class ProgressSummaryTests
{
    [Fact]
    public void Of_ComputesMediansAndSharesOverTheNonEmptyValues()
    {
        var measures = MeasuresOf(typeof(MonotoneBoundarySearch));

        Assert.Equal(3, measures.Attempts);
        Assert.Equal(5.0, measures.MedianMinutesToName.GetValueOrDefault(), precision: 10);
        Assert.Equal(2.0 / 3.0, measures.ModelCorrectShare.GetValueOrDefault(), precision: 10);
        Assert.Equal(1.0 / 3.0, measures.SolvedUnaidedShare.GetValueOrDefault(), precision: 10);
        Assert.Equal(20.0, measures.MedianMinutesToSolve.GetValueOrDefault(), precision: 10);
        Assert.Equal(2.0 / 3.0, measures.StatedInvariantShare.GetValueOrDefault(), precision: 10);
        Assert.Equal(2.0 / 3.0, measures.ExplainedGeneralityShare.GetValueOrDefault(), precision: 10);
        Assert.Equal(1.0 / 3.0, measures.PredictedComplexityShare.GetValueOrDefault(), precision: 10);
        Assert.Equal(1.0 / 3.0, measures.TransferShare.GetValueOrDefault(), precision: 10);
    }

    [Fact]
    public void Of_CountsAnAttemptUnderEveryFamilyItsConceptDeclares()
    {
        var summary = Summary();

        Assert.Equal(3, summary.Families.Single(family => family.Family == ConceptFamily.BoundaryMaintenance).Measures.Attempts);
        Assert.Equal(1, summary.Families.Single(family => family.Family == ConceptFamily.DependencyEvaluation).Measures.Attempts);
        Assert.Equal(1, summary.Families.Single(family => family.Family == ConceptFamily.RecursiveDecomposition).Measures.Attempts);
    }

    [Fact]
    public void Of_ReportsAModelThatNamesNoConceptWithItsLine()
    {
        var unrecognized = Assert.Single(Summary().Unrecognized);

        Assert.Equal(5, unrecognized.LineNumber);
        Assert.Equal("NotAConcept", unrecognized.Model);
    }

    [Fact]
    public void Of_AConceptWithNoAttempt_StatesNoMeasure()
    {
        var measures = MeasuresOf(typeof(AnswerSearch));

        Assert.Equal(0, measures.Attempts);
        Assert.Null(measures.MedianMinutesToName);
        Assert.Null(measures.ModelCorrectShare);
    }

    [Fact]
    public void MeasuresOf_AnEvenCountMediansTheTwoMiddleValues()
    {
        ProgressAttempt[] attempts =
        [
            new(2, null, "MonotoneBoundarySearch", 4, ModelCorrect: true, SolvedUnaided: true, MinutesToSolve: null, StatedInvariant: false, ExplainedGenerality: false, PredictedComplexity: false, Transfer: false),
            new(3, null, "MonotoneBoundarySearch", 8, ModelCorrect: true, SolvedUnaided: true, MinutesToSolve: null, StatedInvariant: false, ExplainedGenerality: false, PredictedComplexity: false, Transfer: false),
        ];

        Assert.Equal(6.0, ProgressSummary.MeasuresOf(attempts).MedianMinutesToName.GetValueOrDefault(), precision: 10);
    }

    private static ProgressMeasures MeasuresOf(Type conceptType) =>
        Summary().Concepts.Single(concept => concept.ConceptType == conceptType).Measures;

    private static ProgressSummary Summary() =>
        ProgressSummary.Of(ProgressLog.Parse(SampleLog()), ConceptSet.TypesIn(typeof(Concept).Assembly));

    // The header, three monotone attempts, one row whose model names no concept at line five, and one
    // DAG fold attempt, which counts under both families that concept declares.
    private static string SampleLog() =>
        string.Join('\n', new[]
        {
            ProgressLog.Header,
            Row("2026-12-01", "koko-eating-bananas", "5", "MonotoneBoundarySearch", "yes", "yes", "20", "window stays feasible", "yes", "yes", "no"),
            Row("2026-12-02", "sqrtx", "7", "MonotoneBoundarySearch", "no", "no", "", "", "no", "no", "no"),
            Row("2026-12-03", "split-array-largest-sum", "3", "MonotoneBoundarySearch", "yes", "no", "", "greedy split", "yes", "no", "yes"),
            Row("2026-12-04", "search-insert-position", "5", "NotAConcept", "yes", "yes", "10", "", "no", "yes", "yes"),
            Row("2026-12-05", "course-schedule", "2", "DagFold", "yes", "no", "", "", "yes", "yes", "no"),
        });

    private static string Row(params string[] fields) => string.Join('\t', fields);
}
