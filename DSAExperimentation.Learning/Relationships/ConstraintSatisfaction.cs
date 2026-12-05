using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Relationships;

// The constraint-satisfaction family's curation (ARCHITECTURE 21.4): the one refinement in it, the
// exact-cover search refining general backtracking once the constraints are cover constraints and
// the state is the links matrix. The source is the plan the specialization reads from.
internal static class ConstraintSatisfactionRelationships
{
    private const string ExactCoverSource =
        "DSAExperimentation/Algorithms/ExactCover/AlgorithmX.cs";

    internal static IReadOnlyList<Relationship> All { get; } =
    [
        Relationship.Refines(typeof(ExactCoverSearch), typeof(BacktrackingSearch), ExactCoverSource),
    ];
}
