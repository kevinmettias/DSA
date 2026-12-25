using DSAExperimentation.Transitions.Scheduling;

namespace DSAExperimentation.Learning.Practice;

// Where the learner stands with one concept: what the review rule remembers, the grade of the last day
// it was practised and the day it is due again (both null before the first attempt), the lowest rung
// the last day did not show, and the concepts to master first.
internal sealed record ConceptStanding(
    Type Concept,
    SuperMemoTwoMemory Memory,
    int? LastGrade,
    DateOnly? Due,
    LadderRung? NextRung,
    IReadOnlyList<Type> WaitsFor)
{
    internal const int PassesToMaster = 2;
    internal const int GradeToMaster = 4;

    internal bool IsMastered => Memory.Passes >= PassesToMaster && LastGrade >= GradeToMaster;

    internal bool IsReady => !IsMastered && WaitsFor.Count == 0;
}
