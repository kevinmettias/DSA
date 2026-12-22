using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// Tree path traversal: one of the direct computations recorded beside the core concept families.
internal sealed record TreePathTraversal : Concept
{
    public override string Title => "Tree path traversal";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.StructuredDataManipulation];

    public static Variation AncestorPathDirections { get; } = new()
    {
        Concept = typeof(TreePathTraversal),
        Title = "Ancestor-path directions",
        Change = "root-to-node paths locate the lowest common ancestor, and directions from start up to it then down to destination form the route",
    };

    public static Variation RootPathSumSearch { get; } = new()
    {
        Concept = typeof(TreePathTraversal),
        Title = "Root-path sum search",
        Change = "a depth-first walk carries the remaining target sum from the root and accepts a leaf whose path sum reaches zero",
    };
}
