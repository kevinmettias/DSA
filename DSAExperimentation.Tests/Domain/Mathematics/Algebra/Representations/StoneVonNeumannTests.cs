using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class StoneVonNeumannTests
{
    [Fact]
    public void StoneVonNeumann_HasOneIrreducibleRepresentation()
    {
        Assert.True(StoneVonNeumann.UniqueIrreducibleRepresentationWitness());

        Assert.True(StoneVonNeumann.FiniteWeylUniquenessWitness(2));
        Assert.True(StoneVonNeumann.FiniteWeylUniquenessWitness(3));
        Assert.True(StoneVonNeumann.FiniteWeylUniquenessWitness(4));
    }
}
