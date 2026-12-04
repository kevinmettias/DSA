using DSAExperimentation.Learning.Index;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Tests;

// What the catalog's verification proves (P1.2): a strategy with judged cases implements its question,
// and every row it states is Verified evidence.
public sealed partial class VerifiedRelationshipsTests
{
    [Fact]
    public void OfSolution_AKokosJudgedStrategy_ImplementsItsQuestion() =>
        Assert.Contains(
            VerifiedRelationships.OfSolution(Koko()),
            row => row.From.EndsWith(".MinEatingSpeedByPredicateSearch", StringComparison.Ordinal)
                && row.To == Koko().FullName
                && row.Kind == RelationshipKind.Implements
                && row.Evidence == EvidenceClass.Verified);

    [Fact]
    public void OfSolution_StatesOnlyVerifiedEvidence() =>
        Assert.All(
            VerifiedRelationships.OfSolution(Koko()),
            row => Assert.Equal(EvidenceClass.Verified, row.Evidence));

    private static Type Koko() =>
        EnrolledStrategies.Solutions().Single(solution => solution.Name == "KokoEatingBananasSolution");
}
