using DSAExperimentation.LeetCode.Solutions.FindMinimumTimeToFinishAllJobs;
using DSAExperimentation.LeetCode.Solutions.NumberOfIslands;
using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Relationships;

// The review's potential applicability (ARCHITECTURE 21.4): a question the library could answer
// through a concept whose code no strategy uses for it. The pair is Proposed, so the index presents
// it as a reduction the code could add, never as one it has.
//
// The rule the rows obey is the review's own sense of "solvable by a concept no strategy uses": the
// question's solution must not already call the concept's library types. A question whose solution
// implements the concept - by hand or through its library - is not potential applicability, and
// proposing it would present the code's existing work as missing; the index test checks every row
// against the solution tier's IL reach for that reason.
internal static class ProposedApplications
{
    private const string IslandsSource =
        "DSAExperimentation.LeetCode.Solutions/NumberOfIslands/NumberOfIslandsSolution.cs";

    private const string MinimumTimeToFinishJobsSource =
        "DSAExperimentation.LeetCode.Solutions/FindMinimumTimeToFinishAllJobs/FindMinimumTimeToFinishAllJobsSolution.cs";

    internal static IReadOnlyList<Relationship> All { get; } =
    [
        // Number of Islands is solved here by connected components; a maintained partition - union
        // each land cell with its land neighbours and count the roots - is the concept it does not use.
        Relationship.ProposedReduction(
            typeof(NumberOfIslandsSolution),
            typeof(PartitionMaintenance),
            variation: null,
            IslandsSource),

        // The jobs question is solved here by a binary search over the makespan with a feasibility
        // search; branch and bound over the same assignment is the concept it does not use.
        Relationship.ProposedReduction(
            typeof(FindMinimumTimeToFinishAllJobsSolution),
            typeof(BoundedOptimization),
            variation: null,
            MinimumTimeToFinishJobsSource),
    ];
}
