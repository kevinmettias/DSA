using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Tests.Experiments;

// The representation-by-algorithm specialization matrices (ARCHITECTURE 21.10): the worked binary-tree
// matrix and the six major-family matrices, each relation typed by its kind so representation and
// alternative relationships are not flattened into refinement, and each cell either naming its
// experiment configuration or recording a legal combination not yet configured.
public sealed class SpecializationMatrixDeclarationsTests
{
    [Fact]
    public void Findings_AreEmpty() =>
        Assert.Empty(SpecializationMatrixDeclarations.Findings(FamilyDeclarations.All));

    [Fact]
    public void TheMatrices_CoverTheWorkedExampleAndTheMajorFamilies()
    {
        var names = SpecializationMatrixDeclarations.Matrices.Select(matrix => matrix.Name).ToList();

        Assert.Equal(
            ["BinaryTree", "Sequences", "RootedTree", "SearchTrees", "PrefixTries", "SegmentTrees", "FenwickTrees"],
            names);
    }

    [Fact]
    public void TheBinaryTreeMatrix_IsTheWorkedExampleWithEveryCellConfigured()
    {
        var matrix = SpecializationMatrixDeclarations.MatrixNamed("BinaryTree");

        Assert.Equal(
            [
                ("General graph", "Graph walk"),
                ("Validated DAG", "Graph walk"),
                ("Validated DAG", "DAG fold"),
                ("Validated tree", "Graph walk"),
                ("Validated tree", "DAG fold"),
                ("Validated tree", "Tree fold"),
                ("Binary tree", "Graph walk"),
                ("Binary tree", "DAG fold"),
                ("Binary tree", "Tree fold"),
                ("Binary tree", "Binary-slot fold"),
            ],
            matrix.Cells.Select(cell => (cell.Representation, cell.Algorithm)));
        Assert.All(matrix.Cells, cell => Assert.NotNull(cell.Experiment));
    }

    [Fact]
    public void NotEveryRelation_IsAStrictRefinement()
    {
        var relations = SpecializationMatrixDeclarations.Matrices.SelectMany(matrix => matrix.Relations).ToList();

        Assert.Contains(relations, relation => relation.Kind == SpecializationRelationKind.Representation);
        Assert.Contains(relations, relation => relation.Kind == SpecializationRelationKind.AlternativeImplementation);
        Assert.Contains(relations, relation => relation.Kind == SpecializationRelationKind.Composition);
        Assert.Contains(
            SpecializationMatrixDeclarations.MatrixNamed("Sequences").Relations,
            relation => relation is { From: "Queue", To: "Stack", Kind: SpecializationRelationKind.AlternativeImplementation });
        Assert.Contains(
            SpecializationMatrixDeclarations.MatrixNamed("PrefixTries").Relations,
            relation => relation is { From: "Trie", To: "Radix trie", Kind: SpecializationRelationKind.Representation });
    }

    // The claim that a tier is stricter is run, not read: Findings holds the instances' own answers, and this one names
    // the relation that fails.
    [Fact]
    public void EveryStrictRelation_ShowsAnInstanceThatOnlyTheGeneralTierTakes()
    {
        var relations = SpecializationMatrixDeclarations.Matrices.SelectMany(matrix => matrix.Relations).ToList();

        Assert.All(
            relations.Where(relation => relation.Kind is SpecializationRelationKind.Refinement or SpecializationRelationKind.Restriction),
            relation =>
            {
                Assert.NotEmpty(relation.Separations);
                Assert.All(relation.Separations, separation => Assert.True(separation.GeneralTakes(), separation.Instance));
                Assert.All(relation.Separations, separation => Assert.False(separation.SpecializedTakes(), separation.Instance));
            });
    }

    // The matrix once said that a DAG adds unique ancestry. The diamond is what a DAG allows and a tree does not,
    // so it separates those two and may never be claimed one tier earlier.
    [Fact]
    public void TheDiamond_SeparatesTheDagFromTheTree()
    {
        var relations = SpecializationMatrixDeclarations.MatrixNamed("BinaryTree").Relations;
        var toTree = relations.Single(relation => relation.To == "Validated tree");
        var toDag = relations.Single(relation => relation.To == "Validated DAG");

        Assert.Equal(2, toTree.Separations.Count);
        Assert.Contains(toTree.Separations, separation => separation.Instance.Contains("diamond", StringComparison.Ordinal));
        Assert.DoesNotContain("ancest", toDag.Reason, StringComparison.Ordinal);
    }

    [Fact]
    public void EveryMatrixCell_IsConfigured()
    {
        var unconfigured = SpecializationMatrixDeclarations.Matrices
            .SelectMany(matrix => matrix.Cells
                .Where(cell => cell.Experiment is null)
                .Select(cell => $"{matrix.Name}:{cell.Representation} x {cell.Algorithm}"))
            .ToList();

        Assert.Empty(unconfigured);
    }
}
