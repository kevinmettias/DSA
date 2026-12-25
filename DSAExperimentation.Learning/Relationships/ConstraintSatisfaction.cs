using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Relations.Constraints;

namespace DSAExperimentation.Learning.Relationships;

// The constraint-satisfaction family's curation (ARCHITECTURE 21.4): the one refinement in it, the
// exact-cover search refining general backtracking once the constraints are cover constraints and
// the state is the links matrix. The source is the plan the specialization reads from.
internal static class ConstraintSatisfactionRelationships
{
    private const string ExactCoverSource =
        "DSAExperimentation/Relations/Constraints/ExactCovers/AlgorithmX.cs";

    private const string AllDifferentFolder = "DSAExperimentation/Relations/Constraints/";
    private const string PairwiseAllDifferentSource = $"{AllDifferentFolder}PairwiseAllDifferent.cs";
    private const string SortedAllDifferentSource = $"{AllDifferentFolder}SortedAllDifferent.cs";
    private const string HashedAllDifferentSource = $"{AllDifferentFolder}HashedAllDifferent.cs";
    private const string PairwiseMaximumMultiplicitySource = $"{AllDifferentFolder}PairwiseMaximumMultiplicity.cs";
    private const string SortedMaximumMultiplicitySource = $"{AllDifferentFolder}SortedMaximumMultiplicity.cs";
    private const string HashedMaximumMultiplicitySource = $"{AllDifferentFolder}HashedMaximumMultiplicity.cs";

    internal static IReadOnlyList<Relationship> All { get; } =
    [
        Relationship.Refines(typeof(ExactCoverSearch), typeof(BacktrackingSearch), ExactCoverSource),

        // The constraint rules' strategies, all in Relations/Constraints.
        Relationship.Implements(typeof(PairwiseAllDifferent<>), typeof(ConstraintRule), PairwiseAllDifferentSource),
        Relationship.Implements(typeof(SortedAllDifferent<>), typeof(ConstraintRule), SortedAllDifferentSource),
        Relationship.Implements(typeof(HashedAllDifferent<>), typeof(ConstraintRule), HashedAllDifferentSource),
        Relationship.Implements(
            typeof(PairwiseMaximumMultiplicity<>), typeof(ConstraintRule), PairwiseMaximumMultiplicitySource),
        Relationship.Implements(typeof(SortedMaximumMultiplicity<>), typeof(ConstraintRule), SortedMaximumMultiplicitySource),
        Relationship.Implements(typeof(HashedMaximumMultiplicity<>), typeof(ConstraintRule), HashedMaximumMultiplicitySource),
    ];
}
