using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class EntanglementTests
{
    [Fact]
    public void Entanglement_ConcurrenceSeparatesBellFromProduct()
    {
        var root = 1.0 / Math.Sqrt(2);
        Complex[] bell = [new(root, 0), Complex.Zero, Complex.Zero, new(root, 0)];
        Complex[] product = [Complex.One, Complex.Zero, Complex.Zero, Complex.Zero];

        Assert.Equal(1, Entanglement.PureConcurrence(bell), 12);
        Assert.Equal(0, Entanglement.PureConcurrence(product), 12);
    }
}
