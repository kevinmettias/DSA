namespace DSAExperimentation.Relations.Graphs.Acyclic.Circuits;

/// <summary>High-level synthesis: turns an arithmetic description into a circuit that computes it.</summary>
public static class HighLevelSynthesis
{
    /// <summary>Lowers an expression to gates. An expression that occurs twice gets one set of gates.</summary>
    /// <param name="expression">The expression, with at least one variable.</param>
    /// <param name="bits">The width of every word, from 1 to 64. Arithmetic is modulo two to this power.</param>
    /// <returns>
    /// The circuit. Bit i of variable v is input v·bits + i, and output i is bit i of the result, lowest first.
    /// </returns>
    public static BooleanCircuit Lower(ArithmeticExpression expression, int bits)
    {
        ArgumentNullException.ThrowIfNull(expression);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bits);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(bits, 64);
        var words = VariableCount(expression);

        if (words == 0)
        {
            throw new ArgumentException("The expression must read a variable.", nameof(expression));
        }

        var lowering = new Lowering(words * bits, bits);
        return lowering.Build(lowering.Word(expression));
    }

    private static int VariableCount(ArithmeticExpression expression) => expression switch
    {
        ArithmeticExpression.Variable { Index: >= 0 } variable => variable.Index + 1,
        ArithmeticExpression.Constant => 0,
        ArithmeticExpression.Sum(var left, var right) => Math.Max(VariableCount(left), VariableCount(right)),
        ArithmeticExpression.Difference(var left, var right) => Math.Max(VariableCount(left), VariableCount(right)),
        ArithmeticExpression.Product(var left, var right) => Math.Max(VariableCount(left), VariableCount(right)),
        _ => throw new ArgumentException("The expression has a part that cannot be lowered.", nameof(expression)),
    };

    // A bit is the number of a circuit node, or one of two constants. Gates with a constant input are never built, so
    // multiplying by a constant costs only the additions for its set bits.
    private sealed class Lowering(int inputCount, int bits)
    {
        private const int Zero = -1;
        private const int One = -2;

        private readonly BooleanCircuit.Builder _builder = new(inputCount);
        private readonly Dictionary<ArithmeticExpression, int[]> _words = [];

        public int[] Word(ArithmeticExpression expression)
        {
            if (!_words.TryGetValue(expression, out var word))
            {
                word = expression switch
                {
                    ArithmeticExpression.Variable(var index) => Bits(bit => (index * bits) + bit),
                    ArithmeticExpression.Constant(var value) => Bits(bit => ((value >> bit) & 1) == 1 ? One : Zero),
                    ArithmeticExpression.Sum(var left, var right) => Add(Word(left), Word(right), Zero),

                    // In two's complement -y is the inverted bits of y plus one.
                    ArithmeticExpression.Difference(var left, var right) =>
                        Add(Word(left), [.. Word(right).Select(Not)], One),
                    ArithmeticExpression.Product(var left, var right) => Multiply(Word(left), Word(right)),
                    _ => throw new InvalidOperationException("Unknown expression."),
                };
                _words[expression] = word;
            }

            return word;
        }

        public BooleanCircuit Build(int[] word)
        {
            // An output has to be a node, so a constant one is made from an input.
            var zero = word.Any(bit => bit < 0) ? _builder.Add(LogicGate.Xor, 0, 0) : Zero;
            var one = word.Contains(One) ? _builder.Add(LogicGate.Not, zero) : One;
            return _builder.Build([.. word.Select(bit => bit == Zero ? zero : bit == One ? one : bit)]);
        }

        private int[] Add(int[] left, int[] right, int carry)
        {
            var sum = new int[bits];

            for (var bit = 0; bit < bits; bit++)
            {
                var half = Xor(left[bit], right[bit]);
                sum[bit] = Xor(half, carry);

                // The carry out of the highest bit is dropped.
                if (bit < bits - 1)
                {
                    carry = Or(And(left[bit], right[bit]), And(half, carry));
                }
            }

            return sum;
        }

        private int[] Multiply(int[] left, int[] right)
        {
            var total = Bits(_ => Zero);

            for (var shift = 0; shift < bits; shift++)
            {
                var row = shift;
                total = Add(total, Bits(bit => bit < row ? Zero : And(left[bit - row], right[row])), Zero);
            }

            return total;
        }

        private int[] Bits(Func<int, int> bit) => [.. Enumerable.Range(0, bits).Select(bit)];

        private int And(int left, int right) =>
            left == Zero || right == Zero ? Zero
            : left == One ? right
            : right == One ? left
            : _builder.Add(LogicGate.And, left, right);

        private int Or(int left, int right) =>
            left == One || right == One ? One
            : left == Zero ? right
            : right == Zero ? left
            : _builder.Add(LogicGate.Or, left, right);

        private int Xor(int left, int right) =>
            left == Zero ? right
            : right == Zero ? left
            : left == One ? Not(right)
            : right == One ? Not(left)
            : _builder.Add(LogicGate.Xor, left, right);

        private int Not(int bit) => bit switch
        {
            Zero => One,
            One => Zero,
            _ => _builder.Add(LogicGate.Not, bit),
        };
    }
}
