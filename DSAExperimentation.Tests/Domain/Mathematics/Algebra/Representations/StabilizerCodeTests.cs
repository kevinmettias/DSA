using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class StabilizerCodeTests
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

    // The generators must have a common eigenvector to encode in, so they commute; one that is a product of the others
    // checks nothing new.
    [Fact]
    public void Generators_MustCommuteAndBeIndependent()
    {
        PauliString x = new([PauliOperator.X, PauliOperator.Identity]);
        PauliString z = new([PauliOperator.Z, PauliOperator.Identity]);
        PauliString xx = new([PauliOperator.X, PauliOperator.X]);
        PauliString zz = new([PauliOperator.Z, PauliOperator.Z]);
        PauliString yy = new([PauliOperator.Y, PauliOperator.Y]);

        Assert.Throws<ArgumentException>(() => new StabilizerCode(2, [x, z]));
        Assert.Throws<ArgumentException>(() => new StabilizerCode(2, [xx, zz, yy]));
        Assert.Throws<ArgumentException>(() => new StabilizerCode(2, [PauliString.IdentityString(2)]));
        Assert.Equal(2, new StabilizerCode(2, [xx, zz]).GeneratorCount);
    }

    [Fact]
    public void PauliStrings_WithTheSameOperators_AreEqual()
    {
        Assert.Equal(PauliString.Single(3, 1, PauliOperator.X), PauliString.Single(3, 1, PauliOperator.X));
        Assert.NotEqual(PauliString.Single(3, 1, PauliOperator.X), PauliString.Single(3, 1, PauliOperator.Y));
        Assert.Single(new HashSet<PauliString> { PauliString.IdentityString(2), PauliString.IdentityString(2) });
    }
}
