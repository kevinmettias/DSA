using DSAExperimentation.LeetCode.Solutions.NumberOfIslands;
using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Relationships;

// The review's own example of potential applicability (the architecture review of 2026-12-04, its
// reduction discussion): Number of Islands is solvable by a maintained partition - union each land
// cell with its land neighbours and count the roots - where no strategy uses that concept. The row
// is Proposed, so the index presents it as an application the code could add, never as a solution it
// has; the concept page keeps it apart from the implemented problems.
internal static class ProposedApplications
{
    private const string IslandsSource =
        "DSAExperimentation.LeetCode.Solutions/NumberOfIslands/NumberOfIslandsSolution.cs";

    internal static IReadOnlyList<Relationship> All { get; } =
    [
        Relationship.ProposedReduction(
            typeof(NumberOfIslandsSolution),
            typeof(PartitionMaintenance),
            variation: null,
            IslandsSource),
    ];
}
