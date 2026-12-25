using DSAExperimentation.DataStructures;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.Learning.Index;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Algorithms.Graphs.Reducing;

namespace DSAExperimentation.Learning.Tests;

// The represents relationship as the library declares it (ARCHITECTURE 21.4; O4): a witness's
// RepresentsAttribute becomes one Declared row from the witness to the structure, with the
// interpretation preserved in the row's source. A declaration that names no interpretation, names a
// structure outside the library, or repeats one the witness already made is refused rather than
// indexed. A row states the claimed relationship, not its mathematical correctness.
public sealed class RepresentsDeclarationsTests
{
    private const string FenwickTree = "DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests.FenwickTree`2";
    private const string QueryForest = "query forest";
    private const string UpdateForest = "update forest";

    [Fact]
    public void OfLibrary_StatesARepresentationFromTheWitnessToTheStructure()
    {
        var expected = new IndexRow(
            new IndexEnds("DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests.FenwickQueryTreeSuccessors", FenwickTree),
            RelationshipKind.Represents,
            EvidenceClass.Declared,
            DeclaredRelationships.RepresentsSourcePrefix + QueryForest);

        Assert.Contains(expected, LibraryRows());
    }

    [Fact]
    public void OfLibrary_NeverStatesARepresentationFromTheStructureToItsWitness() =>
        Assert.DoesNotContain(LibraryRows(), row => row.Kind == RelationshipKind.Represents && row.From == FenwickTree);

    [Fact]
    public void OfLibrary_KeepsEachInterpretation_SoTwoWitnessesOfOneStructureStayApart()
    {
        var interpretations = LibraryRows()
            .Where(row => row.Kind == RelationshipKind.Represents && row.To == FenwickTree)
            .Select(row => row.Source[DeclaredRelationships.RepresentsSourcePrefix.Length..])
            .ToHashSet();

        Assert.Equal([QueryForest, UpdateForest], interpretations.Order());
    }

    [Fact]
    public void OfLibrary_StatesAnInternalWitness_WithoutWideningIt() =>
        Assert.Contains(
            LibraryRows(),
            row => row.Kind == RelationshipKind.Represents
                && row.From == "DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.HeapArraySuccessors`1");

    [Fact]
    public void RepresentationsOf_MultipleDeclarations_GiveOneRowEach()
    {
        var rows = DeclaredRelationships.RepresentationsOf(typeof(FenwickQueryTreeSuccessors)).ToList();

        Assert.Equal(
            [
                "DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests.FenwickTree`2",
                "DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests.PrefixFenwickTree`2",
            ],
            rows.Select(row => row.To).Order());
    }

    [Fact]
    public void RepresentationsOf_ARepeatedDeclaration_IsRefused() =>
        Assert.Throws<InvalidOperationException>(
            () => DeclaredRelationships.RepresentationsOf(typeof(RepeatedDeclaration)).ToList());

    [Fact]
    public void RepresentationsOf_ADeclarationWithNoInterpretation_IsRefused() =>
        Assert.Throws<InvalidOperationException>(
            () => DeclaredRelationships.RepresentationsOf(typeof(UnnamedInterpretation)).ToList());

    [Fact]
    public void RepresentationsOf_AStructureOutsideTheLibrary_IsRefused() =>
        Assert.Throws<InvalidOperationException>(
            () => DeclaredRelationships.RepresentationsOf(typeof(OutsideStructure)).ToList());

    [Fact]
    public void RepresentationsOf_ATypeThatDeclaresNothing_GivesNoRow() =>
        Assert.Empty(DeclaredRelationships.RepresentationsOf(typeof(FenwickTree<,>)));

    private static List<IndexRow> LibraryRows() => DeclaredRelationships.OfLibrary(typeof(Reduce).Assembly).ToList();

    [Represents(typeof(FenwickTree<,>), QueryForest)]
    [Represents(typeof(FenwickTree<,>), QueryForest)]
    private readonly struct RepeatedDeclaration;

    [Represents(typeof(FenwickTree<,>), " ")]
    private readonly struct UnnamedInterpretation;

    [Represents(typeof(List<>), "sequence")]
    private readonly struct OutsideStructure;
}
