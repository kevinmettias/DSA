using DSAExperimentation.Domain.Computing.Circuits;
using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Relations.Graphs.Acyclic.Circuits;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;
using DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;
using DSAExperimentation.Values.Numbers.ComplexNumbers;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Circuits;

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

    private static readonly ArithmeticExpression X = new ArithmeticExpression.Variable(0);
    private static readonly ArithmeticExpression Y = new ArithmeticExpression.Variable(1);
    private static readonly ArithmeticExpression Z = new ArithmeticExpression.Variable(2);

    public static TheoryData<ArithmeticExpression, Func<int, int, int, int>> Descriptions => new()
    {
        { X + Y, (x, y, _) => x + y },
        { X - Y, (x, y, _) => x - y },
        { X * Y, (x, y, _) => x * y },
        { (X * Y) + Z, (x, y, z) => (x * y) + z },
        { (X - Y) * (X + Y), (x, y, _) => (x * x) - (y * y) },
        { (Number(5) * X) - Number(3), (x, _, _) => (5 * x) - 3 },
        { Number(-1) * Z, (_, _, z) => -z },
        { X - X, (_, _, _) => 0 },
        { (Number(0) * X) + Number(6), (_, _, _) => 6 },
        { X / Number(3), (x, _, _) => Signed(x) / 3 },
        { (X * Y) / Number(-2), (x, y, _) => Signed(x * y) / -2 },
    };

    // The circuit has to compute what the description says on every input, here for all words of four bits.
    [Theory]
    [MemberData(nameof(Descriptions))]
    public void HighLevelSynthesis_ComputesTheDescription(
        ArithmeticExpression description, Func<int, int, int, int> meaning)
    {
        var circuit = HighLevelSynthesis.Lower(description, 4);

        for (var assignment = 0; assignment < 1 << 12; assignment++)
        {
            var input = Enumerable.Range(0, circuit.InputCount).Select(bit => ((assignment >> bit) & 1) != 0).ToArray();
            var output = circuit.Evaluate(input).Select((bit, index) => bit ? 1 << index : 0).Sum();

            Assert.Equal(meaning(assignment & 15, (assignment >> 4) & 15, assignment >> 8) & 15, output);
        }
    }

    // The same formula evaluated and turned into gates, for every formula of one operation over words of four bits and of
    // two over words of three, on every input. Where the evaluation divides by 0 it has no value to compare.
    [Fact]
    public void HighLevelSynthesis_AgreesWithTheEvaluationOnEveryInput()
    {
        AssertAgrees<FourBits>(ArithmeticFormulas.WithOperations(1, X, Y, Number(-3)));
        AssertAgrees<ThreeBits>(ArithmeticFormulas.WithOperations(2, X, Y, Number(-3)));
    }

    // −1 for a dividend that is not negative and 1 for one that is.
    [Fact]
    public void HighLevelSynthesis_AQuotientByZero_HasTheOutputThatIsDocumented()
    {
        var circuit = HighLevelSynthesis.Lower(X / Number(0), 4);

        Assert.All(Enumerable.Range(-8, 16), x => Assert.Equal(x < 0 ? 1 : -1, Signed(Output(circuit, x & 15))));
    }

    // Multiplying by four only moves the wires, and the two empty places share one gate that gives zero. A product
    // that is used twice is built once, so squaring it costs one more multiplier and not two.
    [Fact]
    public void HighLevelSynthesis_BuildsNoGatesItDoesNotNeed()
    {
        var multiplier = HighLevelSynthesis.Lower(X * Y, 6).GateCount;

        Assert.Equal(1, HighLevelSynthesis.Lower(Number(4) * X, 6).GateCount);
        Assert.InRange(HighLevelSynthesis.Lower((X * Y) * (X * Y), 6).GateCount, multiplier + 1, 2 * multiplier);
        Assert.InRange(HighLevelSynthesis.Lower((X * Y) * (Y * X), 6).GateCount, (2 * multiplier) + 1, 3 * multiplier);
        Assert.Throws<ArgumentException>(() => HighLevelSynthesis.Lower(Number(4), 6));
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

    private static ArithmeticExpression Number(long value) => new ArithmeticExpression.Constant(value);

    private static void AssertAgrees<TWidth>(IReadOnlyList<ArithmeticExpression> formulas)
        where TWidth : struct, IWordWidth
    {
        foreach (var formula in formulas.Where(formula => formula.FreeNames().Count > 0))
        {
            var circuit = HighLevelSynthesis.Lower(formula, TWidth.Bits);
            for (var assignment = 0; assignment < 1 << (2 * TWidth.Bits); assignment++)
            {
                long[] inputs = [WrappedInteger<TWidth>.FromInteger(assignment), WrappedInteger<TWidth>.FromInteger(assignment >> TWidth.Bits)];
                try
                {
                    var value = formula.Fold(new Evaluation<WrappedInteger<TWidth>, long>(inputs));
                    Assert.Equal(value, WrappedInteger<TWidth>.FromInteger(Output(circuit, assignment)));
                }
                catch (DivideByZeroException)
                {
                }
            }
        }
    }

    // The output word of a circuit whose input words are the bits of one number.
    private static int Output(BooleanCircuit circuit, int assignment) => circuit
        .Evaluate([.. Enumerable.Range(0, circuit.InputCount).Select(bit => ((assignment >> bit) & 1) != 0)])
        .Select((bit, index) => bit ? 1 << index : 0).Sum();

    // The number that a word of four bits stands for.
    private static int Signed(int word) => (int)WrappedInteger<FourBits>.FromInteger(word);

    private readonly struct ThreeBits : IWordWidth
    {
        public static int Bits => 3;
    }

    private readonly struct FourBits : IWordWidth
    {
        public static int Bits => 4;
    }
}
