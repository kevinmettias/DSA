using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Practice;

namespace DSAExperimentation.Learning.Tests;

// What to study next, worked out from a practice log. Each log line is a date, a concept and the answers
// to: model right, solved alone, invariant, generality, complexity, transfer.
public sealed class StudyPlanTests
{
    [Fact]
    public void WithoutPractice_ThePlanStartsWhereMostOthersWait()
    {
        var plan = Plan();

        Assert.Equal(typeof(GraphFold), plan.Start?.Concept);
        Assert.Equal(1, plan.Start?.NextRung?.Number);
        Assert.Empty(plan.Reviews());
        Assert.Equal(FamilySet.All().Count, plan.Families.Count);
    }

    [Fact]
    public void MasteringAConcept_OpensTheOnesThatWaitedForIt()
    {
        var before = Plan();
        var after = Plan("2026-12-01 GraphFold ++++++", "2026-12-02 GraphFold ++++++");

        Assert.Equal([typeof(GraphFold)], before.StandingOf(typeof(DagFold)).WaitsFor);
        Assert.False(before.StandingOf(typeof(DagFold)).IsReady);
        Assert.True(after.StandingOf(typeof(GraphFold)).IsMastered);
        Assert.True(after.StandingOf(typeof(DagFold)).IsReady);
        Assert.Equal([typeof(DagFold)], after.StandingOf(typeof(TreeFold)).WaitsFor);
        Assert.Equal(typeof(DagFold), after.Start?.Concept);
    }

    [Fact]
    public void AFailedReview_ClosesThemAgain()
    {
        var plan = Plan("2026-12-01 GraphFold ++++++", "2026-12-02 GraphFold ++++++", "2026-12-08 GraphFold ------");

        Assert.False(plan.StandingOf(typeof(GraphFold)).IsMastered);
        Assert.Equal([typeof(GraphFold)], plan.StandingOf(typeof(DagFold)).WaitsFor);
        Assert.Equal(new DateOnly(2026, 12, 9), plan.StandingOf(typeof(GraphFold)).Due);
        Assert.Equal(typeof(GraphFold), plan.Start?.Concept);
    }

    // Mastered takes two passes in a row on different days, the last graded 4 or better.
    [Theory]
    [InlineData(false, "2026-12-01 GraphFold ++++++")]
    [InlineData(false, "2026-12-01 GraphFold ++++++", "2026-12-01 GraphFold ++++++")]
    [InlineData(false, "2026-12-01 GraphFold ++++++", "2026-12-02 GraphFold ++----")]
    [InlineData(true, "2026-12-01 GraphFold ++----", "2026-12-02 GraphFold +++---")]
    [InlineData(false, "2026-12-01 GraphFold ++++++", "2026-12-02 GraphFold -+++++", "2026-12-03 GraphFold ++++++")]
    [InlineData(false, "2026-12-02 GraphFold ++++++", "2026-12-03 GraphFold ++++++", "2026-12-03 GraphFold ------")]
    [InlineData(true, "2026-12-03 GraphFold ++++++", "2026-12-02 GraphFold ++++++", "2026-12-01 GraphFold ------")]
    public void Mastery_TakesTwoGoodDaysInARow(bool isMastered, params string[] log) =>
        Assert.Equal(isMastered, Plan(log).StandingOf(typeof(GraphFold)).IsMastered);

    // 1 day after the first pass, 6 after the second. Three days later is too early to show more, so the
    // date stays; a failure then does count.
    [Theory]
    [InlineData("2026-12-02", "2026-12-01 GraphFold +++---")]
    [InlineData("2026-12-08", "2026-12-01 GraphFold +++---", "2026-12-02 GraphFold +++---")]
    [InlineData("2026-12-08", "2026-12-01 GraphFold +++---", "2026-12-02 GraphFold +++---", "2026-12-05 GraphFold ++++++")]
    [InlineData("2026-12-06", "2026-12-01 GraphFold +++---", "2026-12-02 GraphFold +++---", "2026-12-05 GraphFold ------")]
    [InlineData("2026-12-25", "2026-12-01 GraphFold +++---", "2026-12-02 GraphFold +++---", "2026-12-10 GraphFold +++---")]
    [InlineData("9999-12-31", "9999-12-31 GraphFold +++---")]
    public void AConcept_ComesBackWhenTheReviewRuleSaysSo(string expected, params string[] log) =>
        Assert.Equal(DateOnly.Parse(expected), Plan(log).StandingOf(typeof(GraphFold)).Due);

    [Fact]
    public void ReviewsDue_ComeLongestOverdueFirst()
    {
        var plan = Plan(
            "2026-12-05 GraphFold ++++++",
            "2026-12-03 PriorityQueue ++++++",
            "2026-12-04 OrderedSet ++++++");

        Assert.Equal([typeof(PriorityQueue), typeof(OrderedSet), typeof(GraphFold)], plan.Reviews().Select(review => review.Concept));
        Assert.Equal([typeof(PriorityQueue), typeof(OrderedSet)], plan.DueBy(new(2026, 12, 5)).Select(review => review.Concept));
        Assert.Empty(plan.DueBy(new(2026, 12, 3)));
    }

    // One answer missing at a time, then two, then none.
    [Theory]
    [InlineData(1, "++-+++")]
    [InlineData(2, "++++-+")]
    [InlineData(3, "+++-++")]
    [InlineData(4, "-+++++")]
    [InlineData(5, "+-++++")]
    [InlineData(6, "+++++-")]
    [InlineData(2, "+-++-+")]
    [InlineData(null, "++++++")]
    public void TheNextRung_IsTheLowestTheLastDayDidNotShow(int? expected, string answers)
    {
        var plan = Plan("2026-12-01 GraphFold ------", $"2026-12-02 GraphFold {answers}");

        Assert.Equal(expected, plan.StandingOf(typeof(GraphFold)).NextRung?.Number);
    }

    [Fact]
    public void AFamily_IsOfferedItsFirstReadyConcept()
    {
        var recursive = Step(Plan(), ConceptFamily.RecursiveDecomposition);
        var games = Step(Plan(), ConceptFamily.AdversarialSearch);
        var ordering = Step(
            Plan("2026-12-01 BisectionSearch ++++++", "2026-12-02 BisectionSearch ++++++"), ConceptFamily.OrderingAndSelection);

        Assert.Equal((typeof(GraphFold), true), (recursive?.Concept, recursive?.IsReady));

        // Every game concept waits, so the first is named with what it waits for.
        Assert.Equal((typeof(AdversarialSearch), false), (games?.Concept, games?.IsReady));
        Assert.Equal([typeof(MemoizedRecurrence)], games?.WaitsFor);
        Assert.Equal(typeof(ComparisonSorting), ordering?.Concept);
    }

    // A concept that waits does not hold up a later one of its family that is ready.
    [Fact]
    public void AReadyConcept_GoesBeforeAnEarlierOneThatWaits()
    {
        var plan = StudyPlan.Of(
            [], [new DagsBeforeGraphs()], ConceptPrerequisites.Of([typeof(GraphFold), typeof(DagFold)], CuratedRelationships.All));

        Assert.False(plan.StandingOf(typeof(DagFold)).IsReady);
        Assert.Equal(typeof(GraphFold), Assert.Single(plan.Families).Concept?.Concept);
    }

    [Fact]
    public void AFamilyWithEverythingMastered_HasNoNextStep()
    {
        var plan = Plan("2026-12-01 CandidateDominance ++++++", "2026-12-02 CandidateDominance ++++++");

        Assert.Null(Step(plan, ConceptFamily.CandidateDominance));
    }

    [Fact]
    public void ALineWithoutADate_IsLeftOutAndReported()
    {
        var plan = Plan("2026-12-01 GraphFold ++++++", "soon GraphFold ++++++", "soon NotAConcept ++++++");

        Assert.Equal([3], plan.UndatedLines);
        Assert.Equal(1, plan.StandingOf(typeof(GraphFold)).Memory.Passes);
    }

    private static ConceptStanding? Step(StudyPlan plan, ConceptFamily family) =>
        plan.Families.Single(step => step.Family.Family == family).Concept;

    private static StudyPlan Plan(params string[] log) =>
        StudyPlan.Of(ProgressLog.Parse(StudyLog.Of(log)), FamilySet.All(), ConceptPrerequisites.Curated());

    private sealed record DagsBeforeGraphs : FamilyDefinition
    {
        public override ConceptFamily Family => ConceptFamily.RecursiveDecomposition;

        public override string Title => "Dags before graphs";

        public override IReadOnlyList<Type> StudyOrder => [typeof(DagFold), typeof(GraphFold)];
    }
}
