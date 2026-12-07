using DSAExperimentation.DataStructures.Graphs.Properties;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Properties;

// The identity witnesses (program B's first item): over a record type, structural identity makes equal
// values one vertex and reference identity keeps each object its own, in the hashed set and the hashed map
// alike, and each witness hashes consistently with its own sameness.
public sealed class VertexIdentityTests
{
    [Fact]
    public void EqualRecords_AreOneVertexStructurally_AndTwoByReference()
    {
        var first = new Point(1, 2);
        var second = new Point(1, 2);

        var structural = new HashVertexSet<Point, StructuralIdentity<Point>>();
        var byReference = new HashVertexSet<Point, ReferenceIdentity<Point>>();

        Assert.True(structural.Add(first));
        Assert.False(structural.Add(second));
        Assert.True(byReference.Add(first));
        Assert.True(byReference.Add(second));
        Assert.True(byReference.Contains(first));
        Assert.False(byReference.Contains(new Point(1, 2)));
    }

    [Fact]
    public void EqualRecords_ShareAValueStructurally_AndKeepTheirOwnByReference()
    {
        var first = new Point(3, 4);
        var second = new Point(3, 4);

        var structural = new HashVertexMap<Point, string, StructuralIdentity<Point>>();
        var byReference = new HashVertexMap<Point, string, ReferenceIdentity<Point>>();

        structural.Set(first, "first");
        structural.Set(second, "second");
        byReference.Set(first, "first");
        byReference.Set(second, "second");

        Assert.True(structural.TryGetValue(first, out var shared));
        Assert.Equal("second", shared);
        Assert.True(byReference.TryGetValue(first, out var own));
        Assert.Equal("first", own);
        Assert.True(byReference.TryGetValue(second, out own));
        Assert.Equal("second", own);
    }

    [Fact]
    public void EachWitness_HashesConsistentlyWithItsSameness()
    {
        var first = new Point(5, 6);
        var second = new Point(5, 6);

        Assert.True(StructuralIdentity<Point>.Same(first, second));
        Assert.Equal(StructuralIdentity<Point>.HashOf(first), StructuralIdentity<Point>.HashOf(second));
        Assert.False(ReferenceIdentity<Point>.Same(first, second));
        Assert.True(ReferenceIdentity<Point>.Same(first, first));
        Assert.Equal(ReferenceIdentity<Point>.HashOf(first), ReferenceIdentity<Point>.HashOf(first));
    }

    private sealed record Point(int X, int Y);
}
