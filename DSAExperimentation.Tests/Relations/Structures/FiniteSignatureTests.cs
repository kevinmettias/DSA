using DSAExperimentation.Relations.Structures;

namespace DSAExperimentation.Tests.Relations.Structures;

public sealed class FiniteSignatureTests
{
    [Fact]
    public void FiniteSignature_NamesItsRelations()
    {
        ISignature signature = new FiniteSignature("R", "S");

        Assert.Equal(["R", "S"], signature.RelationNames);
    }
}
