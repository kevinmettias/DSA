using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class StabilizerCodesTests
{
    [Fact]
    public void BitFlipCode_SyndromesAndCorrectsSingleXErrors()
    {
        var code = StabilizerCode.BitFlipThreeQubit();

        Assert.Equal([1, 0], code.Syndrome(PauliString.Single(3, 0, PauliOperator.X)));
        Assert.Equal([1, 1], code.Syndrome(PauliString.Single(3, 1, PauliOperator.X)));
        Assert.Equal([0, 1], code.Syndrome(PauliString.Single(3, 2, PauliOperator.X)));

        for (var qubit = 0; qubit < 3; qubit++)
        {
            var error = PauliString.Single(3, qubit, PauliOperator.X);
            var correction = code.FindSingleQubitCorrection(error);
            Assert.NotNull(correction);
            Assert.Equal(error.Operators, correction!.Operators.ToArray());
        }
    }

    [Fact]
    public void PhaseFlipCode_SyndromesAndCorrectsSingleZErrors()
    {
        var code = StabilizerCode.PhaseFlipThreeQubit();

        Assert.Equal([1, 0], code.Syndrome(PauliString.Single(3, 0, PauliOperator.Z)));
        Assert.Equal([1, 1], code.Syndrome(PauliString.Single(3, 1, PauliOperator.Z)));
        Assert.Equal([0, 1], code.Syndrome(PauliString.Single(3, 2, PauliOperator.Z)));

        var correction = code.FindSingleQubitCorrection(PauliString.Single(3, 1, PauliOperator.Z));
        Assert.NotNull(correction);
        Assert.Equal(PauliOperator.Z, correction!.Operators[1]);
        Assert.True(code.FindSingleQubitCorrection(PauliString.IdentityString(3))!.IsIdentity);
    }
}
