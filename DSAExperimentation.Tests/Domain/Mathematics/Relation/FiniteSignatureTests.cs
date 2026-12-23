using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

public sealed class FiniteSignatureTests
{
    [Fact]
    public void FiniteSignature_NamesItsRelations()
    {
        ISignature signature = new FiniteSignature("R", "S");

        Assert.Equal(["R", "S"], signature.RelationNames);
    }
}
