using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

// F=dA equals B for the uniform magnetic connection and is gauge invariant.
public sealed class U1FieldStrengthTests
{
    [Fact]
    public void U1FieldStrength_FieldTensorIsGaugeInvariant()
    {
        var connection = U1FieldStrength.UniformMagnetic(1.5);
        var shifted = connection.GaugeShift((x, y) => 2.0 * x, (x, y) => 2.0 * y);

        Assert.Equal(1.5, U1FieldStrength.FieldTensor(connection, 0.3, 0.7), 4);
        Assert.Equal(
            U1FieldStrength.FieldTensor(connection, 0.3, 0.7),
            U1FieldStrength.FieldTensor(shifted, 0.3, 0.7),
            4);
    }
}
