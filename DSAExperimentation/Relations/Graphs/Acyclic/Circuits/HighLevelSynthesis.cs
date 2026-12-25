using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Circuits;

// The numbers are machine words of a fixed width, and the circuit computes what evaluating the formula over WrappedInteger
// of that width does.
/// <summary>High-level synthesis: turns an arithmetic formula into a circuit that computes it.</summary>
public static class HighLevelSynthesis
{
    /// <summary>Lowers an expression to gates. An expression that occurs twice gets one set of gates.</summary>
    /// <param name="expression">The expression, with at least one variable.</param>
    /// <param name="bits">The width of every word, from 1 to 64. Arithmetic is modulo two to this power.</param>
    /// <returns>
    /// The circuit. Bit i of variable v is input v·bits + i, and output i is bit i of the result, lowest first. A circuit
    /// has an output for every input, so a quotient by 0 gives one too: −1, or 1 when the dividend is negative.
    /// </returns>
    public static BooleanCircuit Lower(ArithmeticExpression expression, int bits)
    {
        ArgumentNullException.ThrowIfNull(expression);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bits);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(bits, 64);
        var variables = expression.FreeNames();

        if (variables.Count == 0 || variables.Min() < 0)
        {
            throw new ArgumentException("The expression must read a variable, and each at a position from 0.", nameof(expression));
        }

        var lowering = new Lowering((variables.Max() + 1) * bits, bits);
        return lowering.Build(expression.Fold(lowering));
    }

    // Reads a formula as the word that carries its value. A bit is the number of a circuit node, or one of two constants.
    // Gates with a constant input are never built, so multiplying by a constant costs only the additions for its set bits.
    //
    // Building a gate changes the circuit, and a reading should have no effects. It has none that shows: asking for a gate
    // that is there already gives the same node, so the order of the fold decides how the gates are numbered and no more.
    private sealed class Lowering(int inputCount, int bits) : ArithmeticExpression.IReading<int[]>
    {
        private const int Zero = -1;
        private const int One = -2;

        private readonly BooleanCircuit.Builder _builder = new(inputCount);
        private readonly Dictionary<(LogicGate Kind, int Left, int Right), int> _gates = [];

        public int[] Variable(int index) => Bits(bit => (index * bits) + bit);

        public int[] Constant(long value) => Bits(bit => ((value >> bit) & 1) == 1 ? One : Zero);

        public int[] Sum(int[] left, int[] right) => Add(left, right, Zero);

        // In two's complement -y is the inverted bits of y plus one.
        public int[] Difference(int[] left, int[] right) => Add(left, [.. right.Select(Not)], One);

        public int[] Product(int[] left, int[] right)
        {
            var total = Bits(_ => Zero);

            for (var shift = 0; shift < bits; shift++)
            {
                var row = shift;
                total = Add(total, Bits(bit => bit < row ? Zero : And(left[bit - row], right[row])), Zero);
            }

            return total;
        }

        // Long division of the two sizes, one bit of the quotient at a time from the highest down. The remainder takes in
        // the next bit of the dividend, and the divisor is taken away when it fits, which the sign of the difference tells.
        // The difference has a bit more than a word, so that it has room for that sign. The remainder is smaller than the
        // divisor, a size of at most half the words, so its highest bit is free when it moves up.
        public int[] Quotient(int[] left, int[] right)
        {
            var (dividend, divisor) = (NegatedIf(left[^1], left), NegatedIf(right[^1], right));
            var remainder = Bits(_ => Zero);
            var quotient = new int[bits];

            for (var bit = bits - 1; bit >= 0; bit--)
            {
                var next = (int[])[dividend[bit], .. remainder[..^1]];
                var difference = Add([.. next, Zero], [.. divisor.Select(Not), One], One);
                var isTooSmall = difference[^1];
                var fits = Not(isTooSmall);
                quotient[bit] = fits;
                remainder = Bits(place => Or(And(fits, difference[place]), And(isTooSmall, next[place])));
            }

            return NegatedIf(Xor(left[^1], right[^1]), quotient);
        }

        public BooleanCircuit Build(int[] word)
        {
            // An output has to be a node, so a constant one is made from an input.
            var zero = word.Any(bit => bit < 0) ? Gate(LogicGate.Xor, 0, 0) : Zero;
            var one = word.Contains(One) ? Gate(LogicGate.Not, zero) : One;
            return _builder.Build([.. word.Select(bit => bit == Zero ? zero : bit == One ? one : bit)]);
        }

        // The opposite of a word where the condition is 1, and the word itself where it is 0.
        private int[] NegatedIf(int condition, int[] word) =>
            Add([.. word.Select(bit => Xor(bit, condition))], Bits(_ => Zero), condition);

        private int[] Add(int[] left, int[] right, int carry)
        {
            var sum = new int[left.Length];

            for (var bit = 0; bit < sum.Length; bit++)
            {
                var half = Xor(left[bit], right[bit]);
                sum[bit] = Xor(half, carry);

                // The carry out of the highest bit is dropped.
                if (bit < sum.Length - 1)
                {
                    carry = Or(And(left[bit], right[bit]), And(half, carry));
                }
            }

            return sum;
        }

        private int[] Bits(Func<int, int> bit) => [.. Enumerable.Range(0, bits).Select(bit)];

        private int And(int left, int right) =>
            left == Zero || right == Zero ? Zero
            : left == One ? right
            : right == One ? left
            : Gate(LogicGate.And, left, right);

        private int Or(int left, int right) =>
            left == One || right == One ? One
            : left == Zero ? right
            : right == Zero ? left
            : Gate(LogicGate.Or, left, right);

        private int Xor(int left, int right) =>
            left == Zero ? right
            : right == Zero ? left
            : left == One ? Not(right)
            : right == One ? Not(left)
            : Gate(LogicGate.Xor, left, right);

        private int Not(int bit) => bit switch
        {
            Zero => One,
            One => Zero,
            _ => Gate(LogicGate.Not, bit),
        };

        // The node of a gate, which is built the first time it is asked for. A negation has no second input.
        private int Gate(LogicGate kind, int left, int? right = null)
        {
            var gate = (kind, left, right ?? Zero);
            if (!_gates.TryGetValue(gate, out var node))
            {
                node = right is { } second ? _builder.Add(kind, left, second) : _builder.Add(kind, left);
                _gates[gate] = node;
            }

            return node;
        }
    }
}
