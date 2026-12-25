using DSAExperimentation.Relations.Orders.Lattices;

namespace DSAExperimentation.Tests.Relations.Orders.Lattices;

public sealed class FormalContextTests
{
    [Fact]
    public void FormalConceptLattice_ClosesObjectsAndAttributes()
    {
        var context = new FormalContext(3, 3, [0b011, 0b110, 0b111]);
        var concepts = context.Concepts();

        Assert.Equal(4, concepts.Count);
        Assert.Contains(concepts, concept => concept.Extent == 0b100 && concept.Intent == 0b111);
        Assert.Contains(concepts, concept => concept.Extent == 0b111 && concept.Intent == 0b010);
        Assert.Equal(context.Close(0b101), context.Close(context.Close(0b101)));
    }
}
