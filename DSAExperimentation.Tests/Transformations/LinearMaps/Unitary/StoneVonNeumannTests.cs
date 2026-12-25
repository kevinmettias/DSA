using DSAExperimentation.Transformations.LinearMaps.Unitary;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Unitary;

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
