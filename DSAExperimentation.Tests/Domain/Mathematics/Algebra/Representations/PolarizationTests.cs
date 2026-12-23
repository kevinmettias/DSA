using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class PolarizationTests
{
    [Fact]
    public void Polarization_OrthogonalJonesVectorsHaveZeroInnerProduct()
    {
        var horizontal = Polarization.Linear(0.0);
        var vertical = Polarization.Linear(Math.PI / 2.0);

        Assert.Equal(1.0, QubitOperations.NormSquared(horizontal), 12);
        Assert.Equal(0.0, QubitOperations.InnerProduct(horizontal, vertical).Magnitude, 12);
        Assert.Equal(Complex.One, horizontal.First);
    }
}
