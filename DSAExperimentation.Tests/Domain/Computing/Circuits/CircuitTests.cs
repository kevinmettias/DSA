using DSAExperimentation.Domain.Computing.Circuits;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Computing.Circuits;

// Structural Boolean circuits: adders and depth, HLS lowering, BDD equivalence, Quine-McCluskey,
// analogue nodal analysis, Möbius transforms and symmetrical components.
public sealed class CircuitTests
{
    [Fact]
    public void Adders_ComputeTheirTruthTablesAndLookaheadAgreesWithRipple()
    {
        var half = BooleanCircuit.HalfAdder();
        for (var assignment = 0; assignment < 4; assignment++)
        {
            bool[] input = [(assignment & 1) != 0, (assignment & 2) != 0];
            var output = half.Evaluate(input);
            Assert.Equal(input[0] ^ input[1], output[0]);
            Assert.Equal(input[0] && input[1], output[1]);
        }

        var ripple = BooleanCircuit.RippleCarryAdder(4);
        var lookahead = BooleanCircuit.CarryLookaheadAdder(4);

        for (var assignment = 0; assignment < 512; assignment++)
        {
            var input = new bool[9];
            for (var bit = 0; bit < 9; bit++)
            {
                input[bit] = (assignment & (1 << bit)) != 0;
            }

            Assert.Equal(ripple.Evaluate(input), lookahead.Evaluate(input));
        }
    }

    [Fact]
    public void HighLevelSynthesis_LowersAdditionToItsDeclaredFunction()
    {
        var circuit = HighLevelSynthesis.LowerAddition(3);

        for (var a = 0; a < 8; a++)
        {
            for (var b = 0; b < 8; b++)
            {
                for (var carry = 0; carry < 2; carry++)
                {
                    var input = new bool[7];
                    for (var bit = 0; bit < 3; bit++)
                    {
                        input[bit] = ((a >> bit) & 1) != 0;
                        input[3 + bit] = ((b >> bit) & 1) != 0;
                    }

                    input[6] = carry != 0;
                    var output = circuit.Evaluate(input);
                    var value = (a + b + carry);
                    for (var bit = 0; bit < 3; bit++)
                    {
                        Assert.Equal(((value >> bit) & 1) != 0, output[bit]);
                    }

                    Assert.Equal(value >= 8, output[3]);
                }
            }
        }
    }

    [Fact]
    public void Bdd_IsCanonicalAndObeysDeMorgan()
    {
        var manager = new BddManager();
        var x = manager.Variable(0);
        var y = manager.Variable(1);

        Assert.Equal(manager.And(x, y), manager.And(y, x));
        Assert.Equal(manager.Not(manager.And(x, y)), manager.Or(manager.Not(x), manager.Not(y)));
        Assert.True(manager.Evaluate(manager.Xor(x, y), [true, false]));
        Assert.False(manager.Evaluate(manager.Xor(x, y), [true, true]));
    }

    [Fact]
    public void QuineMcCluskey_CoversTheOnSetWithAPrimeImplicantCover()
    {
        var cover = QuineMcCluskey.Minimize(2, [1, 2, 3]);

        Assert.Equal(2, cover.Count);
        Assert.All(new[] { 1, 2, 3 }, minterm => Assert.Contains(cover, implicant => implicant.Covers(minterm)));
        Assert.All(cover, implicant => Assert.False(implicant.Covers(0)));

        var all = QuineMcCluskey.Minimize(2, [0, 1, 2, 3]);
        Assert.Equal(new Implicant(0, 0), Assert.Single(all));
    }

    [Fact]
    public void AnalogFacts_SolveNodalCircuitApplyMobiusAndTransformSequences()
    {
        var voltages = NodalAnalysis.SolveVoltages(
            3,
            [(0, 1, 1.0), (1, 2, 1.0), (2, 0, 1.0)],
            [0.0, 1.0, 0.0],
            ground: 0);

        Assert.Equal(0.0, voltages[0], 12);
        Assert.Equal(2.0 / 3.0, voltages[1], 12);
        Assert.Equal(1.0 / 3.0, voltages[2], 12);

        var point = new Complex(1.0, 1.0);
        Assert.Equal(point, MobiusTransform.Apply(point, Complex.One, Complex.Zero, Complex.Zero, Complex.One));
        var inverted = MobiusTransform.Apply(point, Complex.Zero, Complex.One, Complex.One, Complex.Zero);
        Assert.Equal(0.5, inverted.Real, 12);
        Assert.Equal(-0.5, inverted.Imaginary, 12);

        Complex[][] identity =
        [
            [Complex.One, Complex.Zero],
            [Complex.Zero, Complex.One],
        ];
        Complex[][] matrix =
        [
            [new Complex(1.0, 1.0), new Complex(2.0, 0.0)],
            [new Complex(0.0, -1.0), new Complex(3.0, 0.0)],
        ];
        var cascade = TransferMatrixCascade.Multiply(matrix, identity);
        Assert.Equal(matrix[0][0], cascade[0][0]);
        Assert.Equal(matrix[1][1], cascade[1][1]);

        var a = new Complex(-0.5, Math.Sqrt(3.0) / 2.0);
        var components = SymmetricalComponents.Transform([Complex.One, a * a, a]);
        Assert.Equal(0.0, components[0].Magnitude, 9);
        Assert.Equal(1.0, components[1].Magnitude, 9);
        Assert.Equal(0.0, components[2].Magnitude, 9);
    }
}
