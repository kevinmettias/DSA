using DSAExperimentation.Domain.Mathematics.Algebra.Homology;
using DSAExperimentation.Tests.Domain.Mathematics.Algebra.Homology.Fixtures;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Homology;

// The boundary of a 2-simplex is a circle S^1 with Betti numbers [1,1]; filling the 2-simplex
// gives a disk with [1,0,0]; and the downward closure contains all seven nonempty faces.
public sealed class SimplicialComplexTests
{
    [Fact]
    public void BoundaryOfTriangle_IsCircleWithBettiOneAndOne()
    {
        var circle = FiniteSimplicialComplex.FromMaximalFaces([[0, 1], [1, 2], [0, 2]]);

        Assert.Equal([1, 1], SimplicialHomology.BettiNumbers<ModuloThree>(circle));
        Assert.Equal([1, 1], SimplicialHomology.BettiNumbers<ModuloSeven>(circle));
    }

    [Fact]
    public void FilledTriangle_HasBettiOneZeroZero()
    {
        var disk = FiniteSimplicialComplex.FromMaximalFaces([[0, 1, 2]]);

        Assert.Equal([1, 0, 0], SimplicialHomology.BettiNumbers<ModuloTwo>(disk));
        Assert.Equal([1, 0, 0], SimplicialHomology.BettiNumbers<ModuloSeven>(disk));
    }

    [Fact]
    public void DownwardClosure_ContainsVerticesEdgesAndFace()
    {
        var disk = FiniteSimplicialComplex.FromMaximalFaces([[0, 1, 2]]);

        Assert.Equal(7, disk.Faces.Count);
        Assert.True(disk.ContainsFace([0]));
        Assert.True(disk.ContainsFace([1, 2]));
        Assert.True(disk.ContainsFace([0, 1, 2]));
        Assert.False(disk.ContainsFace([0, 1, 3]));
        Assert.False(disk.ContainsFace([0, 0]));
    }

    [Fact]
    public void FromMaximalFaces_AFaceWithTooManySubsets_IsRefused()
        => Assert.Throws<ArgumentException>(() => FiniteSimplicialComplex.FromMaximalFaces([[.. Enumerable.Range(0, 32)]]));
}
