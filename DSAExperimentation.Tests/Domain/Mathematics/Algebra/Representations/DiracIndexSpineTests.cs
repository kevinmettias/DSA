using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class DiracIndexSpineTests
{
    [Fact]
    public void DiracIndexSpine_EqualsTheEulerCharacteristic()
    {
        var interval = DiracIndexSpine.Compute(2, [(0, 1)]);
        Assert.Equal(1, interval.DiracIndex);
        Assert.Equal(1, interval.EulerCharacteristic);
        var cycle = DiracIndexSpine.Compute(3, [(0, 1), (1, 2), (2, 0)]);
        Assert.Equal(0, cycle.DiracIndex);
        Assert.Equal(0, cycle.EulerCharacteristic);
        var matrix = DiracIndexSpine.DiracMatrix(2, [(0, 1)]);
        Assert.Equal(3, matrix.GetLength(0));

        (int First, int Second)[] tetrahedronEdges =
        [
            (0, 1), (0, 2), (0, 3), (1, 2), (1, 3), (2, 3),
        ];
        (int A, int B, int C)[] tetrahedronFaces =
        [
            (0, 1, 2), (0, 1, 3), (0, 2, 3), (1, 2, 3),
        ];
        var sphere = DiracIndexSpine.ComputeSimplicial(4, tetrahedronEdges, tetrahedronFaces);
        Assert.Equal(2, sphere.DiracIndex);
        Assert.Equal(2, sphere.EulerCharacteristic);
    }
}
