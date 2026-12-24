using DSAExperimentation.Domain.Mathematics.Algebra.Lie;
using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class StandardModelTests
{
    // [iT₁, iT₂] = −iT₃ and so on in a circle, and Y commutes with all.
    [Fact]
    public void ElectroweakGenerators_AreSu2AndACommutingFourth()
    {
        var generators = StandardModel.ElectroweakGenerators;
        Rational[] Bracket(int left, int right) => MatrixLieAlgebra<Rational, Rational>.Bracket(generators[left], generators[right], 4);

        for (var first = 0; first < 3; first++)
        {
            Assert.Equal(generators[(first + 2) % 3].Select(entry => -entry), Bracket(first, (first + 1) % 3));
            Assert.All(Bracket(first, 3), entry => Assert.Equal(0, entry));
        }
    }

    [Fact]
    public void UnbrokenGenerators_IsTheElectricChargeAlone() =>
        Assert.Equal([0, 0, 1, 1], Assert.Single(StandardModel.UnbrokenGenerators()));

    // With g = 3 and g′ = 4: the W has g²/4, the Z has (g² + g′²)/4 and the photon nothing, so M_W/M_Z is g/√(g² + g′²).
    [Fact]
    public void SquaredMasses_AreThoseOfWZAndPhoton()
    {
        var masses = StandardModel.SquaredMasses(3, 4);
        Rational[] On(params Rational[] fields) => [.. masses.Select(row => row.Zip(fields, (entry, field) => entry * field).Aggregate((sum, term) => sum + term))];

        Assert.Equal([new(9, 4), 0, 0, 0], On(1, 0, 0, 0));
        Assert.Equal([0, new(9, 4), 0, 0], On(0, 1, 0, 0));
        Assert.Equal([0, 0, new(75, 4), -25], On(0, 0, 3, -4));
        Assert.Equal([0, 0, 0, 0], On(0, 0, 4, 3));
    }

    // Rotations of space that keep one direction are those around it, and of n dimensions those of the other n − 1.
    [Theory]
    [InlineData(3)]
    [InlineData(5)]
    public void StabilizerOf_ADirection_IsTheRotationsOfTheRest(int size)
    {
        Rational[][] rotations =
        [
            .. from first in Enumerable.Range(0, size)
               from second in Enumerable.Range(first + 1, size - first - 1)
               select Enumerable.Range(0, size * size).Select(place =>
                   (Rational)(place == (first * size) + second ? 1 : place == (second * size) + first ? -1 : 0)).ToArray(),
        ];
        Rational[] direction = [.. Enumerable.Range(1, size).Select(entry => (Rational)entry)];

        Assert.Equal((size - 1) * (size - 2) / 2, MatrixLieAlgebra<Rational, Rational>.StabilizerOf(rotations, direction).Count);
    }
}
