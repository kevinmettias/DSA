using DSAExperimentation.Learning.Index;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Relations.Graphs.Reducing;

namespace DSAExperimentation.Learning.Tests;

// What the library itself declares (P1.2): the interfaces its types implement and the constraints its
// generic types and algorithms put on their parameters, both as Declared evidence.
public sealed partial class DeclaredRelationshipsTests
{
    [Fact]
    public void OfLibrary_StatesAnImplementedInterface()
    {
        var rows = DeclaredRelationships.OfLibrary(typeof(Reduce).Assembly).ToList();
        var expected = new IndexRow(
            new IndexEnds("DSAExperimentation.Relations.Constraints.ExactCovers.CoverCount", "DSAExperimentation.Relations.Constraints.ExactCovers.ICoverVisitor"),
            RelationshipKind.Implements,
            EvidenceClass.Declared,
            DeclaredRelationships.InterfaceSource);

        Assert.Contains(expected, rows);
    }

    [Fact]
    public void OfLibrary_StatesAGenericConstraint()
    {
        var rows = DeclaredRelationships.OfLibrary(typeof(Reduce).Assembly).ToList();
        var expected = new IndexRow(
            new IndexEnds(
                "DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Ancestry.LowestCommonAncestor",
                "DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.ITreeTopology`2"),
            RelationshipKind.Requires,
            EvidenceClass.Declared,
            DeclaredRelationships.ConstraintSource);

        Assert.Contains(expected, rows);
    }

    [Fact]
    public void OfLibrary_StatesNothingButDeclaredEvidence() =>
        Assert.All(
            DeclaredRelationships.OfLibrary(typeof(Reduce).Assembly),
            row => Assert.Equal(EvidenceClass.Declared, row.Evidence));
}
