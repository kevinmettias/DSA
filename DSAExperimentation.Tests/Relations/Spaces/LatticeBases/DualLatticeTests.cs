using DSAExperimentation.Relations.Spaces.LatticeBases;

namespace DSAExperimentation.Tests.Relations.Spaces.LatticeBases;

public sealed class DualLatticeTests
{
    // The dual of the dual is the lattice itself, and a lattice stretched along an axis has a dual squeezed along it.
    [Fact]
    public void Of_TwiceOverIsTheLatticeItself()
    {
        double[][] stretched = [[2, 0, 0], [0, 1, 0], [0, 0, 0.5]];

        Assert.Equal([[Math.PI, 0, 0], [0, 2 * Math.PI, 0], [0, 0, 4 * Math.PI]], DualLattice.Of(stretched), Close);
        Assert.Equal(stretched, DualLattice.Of(DualLattice.Of(stretched)), Close);
        Assert.Equal<double[][]>([[1, 0], [0, 1]], DualLattice.Of([[1, 0], [0, 1]], turn: 1), Close);
    }

    // The dual of the face-centred cubic lattice is the body-centred one of side 4π/a, and the other way round.
    [Fact]
    public void Of_TheFaceCentredLattice_IsTheBodyCentredOne()
    {
        double[][] faceCentred = [[0, 0.5, 0.5], [0.5, 0, 0.5], [0.5, 0.5, 0]];
        double[][] bodyCentred = [[-1, 1, 1], [1, -1, 1], [1, 1, -1]];

        Assert.Equal([.. bodyCentred.Select(step => step.Select(value => 2 * Math.PI * value).ToArray())], DualLattice.Of(faceCentred), Close);
        // The body-centred lattice of side 1 has the vectors of bodyCentred halved, and its dual is face-centred of side 4π.
        Assert.Equal(
            [.. faceCentred.Select(step => step.Select(value => 4 * Math.PI * value).ToArray())],
            DualLattice.Of([.. bodyCentred.Select(step => step.Select(value => value / 2).ToArray())]),
            Close);
    }

    // A point of the dual gives a character that is 1 at every point of the lattice; half of such a point does not.
    [Fact]
    public void Contains_OnlyTheVectorsWhoseCharacterIsOneOnTheWholeLattice()
    {
        double[][] basis = [[1, 1, 0], [0, 1, 1], [1, 0, 1]];
        var dual = DualLattice.Of(basis);

        Assert.All(dual, step => Assert.True(DualLattice.Contains(basis, step)));
        Assert.All(dual, step => Assert.False(DualLattice.Contains(basis, [.. step.Select(value => value / 2)])));
        Assert.True(DualLattice.Contains(basis, [.. dual[0].Zip(dual[2], (own, other) => own - (3 * other))]));
        Assert.False(DualLattice.Contains(basis, [1, 0, 0]));
        Assert.Throws<ArgumentException>(() => DualLattice.Contains(basis, [1, 0]));
    }

    [Fact]
    public void Of_WhatIsNoBasis_IsRefused()
    {
        Assert.Throws<ArgumentException>(() => DualLattice.Of([]));
        Assert.Throws<ArgumentException>(() => DualLattice.Of([[1, 0]]));
        Assert.Throws<ArgumentException>(() => DualLattice.Of([[1, 2], [2, 4]]));
    }

    private static bool Close(double[][] expected, double[][] actual) =>
        expected.Length == actual.Length
        && expected.Zip(actual).All(pair => pair.First.Zip(pair.Second, (own, other) => Math.Abs(own - other)).Max() < 1e-9);
}
