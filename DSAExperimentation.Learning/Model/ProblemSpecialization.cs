using DSAExperimentation.LeetCode.Solutions.BalancedBinaryTree;
using DSAExperimentation.LeetCode.Solutions.BinaryTreeMaximumPathSum;
using DSAExperimentation.LeetCode.Solutions.DiameterOfBinaryTree;
using DSAExperimentation.LeetCode.Solutions.HouseRobberIII;
using DSAExperimentation.LeetCode.Solutions.MaximumDepthOfBinaryTree;
using DSAExperimentation.LeetCode.Solutions.MinimumDepthOfBinaryTree;

namespace DSAExperimentation.Learning.Model;

// A problem as a specialization of one computation (ARCHITECTURE 21.4): the shared chain levels -
// computational model, mathematical operation, structural restriction, further restriction,
// representation, evaluation strategy, eliminated machinery, interview implementation and
// complexity - are stated once for the computation, and each problem records its algebra and the
// single change it makes from the shared computation. The fold series is the first chain modeled;
// the structure is the pattern every major family's problems can take.
internal sealed record SpecializationStage(string Level, string Value);

internal sealed record ProblemSpecialization(
    Type Solution,
    string SharedComputation,
    string ComputationalModel,
    string MathematicalOperation,
    string StructuralRestriction,
    string FurtherRestriction,
    string Algebra,
    string Representation,
    string EvaluationStrategy,
    string EliminatedMachinery,
    string InterviewImplementation,
    string Complexity,
    string ChangeFromSharedComputation)
{
    internal IReadOnlyList<SpecializationStage> Stages =>
    [
        new("Computational model", ComputationalModel),
        new("Mathematical operation", MathematicalOperation),
        new("Structural restriction", StructuralRestriction),
        new("Further restriction", FurtherRestriction),
        new("Algebra", Algebra),
        new("Representation", Representation),
        new("Evaluation strategy", EvaluationStrategy),
        new("Eliminated machinery", EliminatedMachinery),
        new("Interview implementation", InterviewImplementation),
        new("Complexity", Complexity),
    ];
}

internal static class ProblemSpecializations
{
    private const string BinaryTreeFoldOnLinkedNodes =
        "Binary-tree structural fold over linked binary nodes";

    private const string ComputationalModel = "Dependency evaluation";
    private const string MathematicalOperation = "Structural fold";
    private const string StructuralRestriction = "Rooted acyclic tree";
    private const string FurtherRestriction = "Binary arity";
    private const string Representation = "Linked binary nodes";
    private const string EvaluationStrategy = "Post-order recursion";
    private const string EliminatedMachinery = "Memo table, cycle guard, generic child enumeration";
    private const string InterviewImplementation = "Direct recursive function";
    private const string Complexity = "O(n) time, O(h) auxiliary space";

    internal static IReadOnlyList<ProblemSpecialization> All { get; } =
    [
        Entry(
            typeof(MaximumDepthOfBinaryTreeSolution),
            "Maximum child height plus one",
            "Return height"),
        Entry(
            typeof(MinimumDepthOfBinaryTreeSolution),
            "Missing-child semantics and minimum combine",
            "Change missing-child semantics and combine operation"),
        Entry(
            typeof(BalancedBinaryTreeSolution),
            "Height plus balance predicate",
            "Add a balance predicate"),
        Entry(
            typeof(DiameterOfBinaryTreeSolution),
            "Height and best diameter",
            "Return height and best diameter"),
        Entry(
            typeof(BinaryTreeMaximumPathSumSolution),
            "Weighted gain and best path",
            "Return weighted gain and best path"),
        Entry(
            typeof(HouseRobberIIISolution),
            "Include/exclude optimal values",
            "Return include/exclude optimal values"),
    ];

    internal static ProblemSpecialization? Of(Type solutionType) =>
        All.FirstOrDefault(specialization => specialization.Solution == solutionType);

    private static ProblemSpecialization Entry(Type solutionType, string algebra, string change) =>
        new(
            solutionType,
            BinaryTreeFoldOnLinkedNodes,
            ComputationalModel,
            MathematicalOperation,
            StructuralRestriction,
            FurtherRestriction,
            algebra,
            Representation,
            EvaluationStrategy,
            EliminatedMachinery,
            InterviewImplementation,
            Complexity,
            change);
}
