using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

namespace DSAExperimentation.Learning.Specializations;

using Program = Transitions.Machines.OracleDecisionTree<int, System.Collections.Immutable.ImmutableArray<Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic.ArithmeticExpression>>;

/// <summary>How the fold's surroundings are written: the vertex, its places, and the call that goes further down.</summary>
/// <param name="IsTaken">Whether a place is taken.</param>
/// <param name="Below">The fold's result at a place that is taken.</param>
/// <param name="Weight">The weight of the vertex.</param>
/// <param name="Words">How each part of the result writes its operations.</param>
/// <param name="Parts">The names of the parts, or none when the result is one value.</param>
/// <param name="Together">The parts of a result as one value.</param>
/// <param name="TakesNothing">Whether the fold itself answers for a vertex that is not there, so that nobody has to ask first.</param>
internal sealed record FoldSurroundings(
    Func<int, string> IsTaken, Func<int, string> Below, string Weight, ImmutableArray<SemiringWords> Words, ImmutableArray<string> Parts,
    Func<IReadOnlyList<string>, string> Together, bool TakesNothing = false)
{
    /// <summary>The value that stands for a result where nothing is.</summary>
    public string Absent(FoldResidual residual) =>
        Together([.. residual.WhenAbsent.Select((value, part) => value == FormulaArithmetic.One ? Words[part].One : Words[part].Zero)]);
}

/// <summary>Writes what is left of a fold as the statements of a method.</summary>
/// <param name="surroundings">How the vertex and the recursion are written.</param>
internal sealed class FoldText(FoldSurroundings surroundings)
{
    private const int Indentation = 4;
    private readonly StringBuilder _text = new();

    /// <summary>The name of the result at a place.</summary>
    public static string NameOf(int slot) => slot == 0 ? "left" : "right";

    /// <summary>The statements of the method's body.</summary>
    /// <param name="residual">What is left of the fold.</param>
    /// <param name="surroundings">How the vertex and the recursion are written.</param>
    public static string Of(FoldResidual residual, FoldSurroundings surroundings)
    {
        const int bodyDepth = 2;
        var writing = new FoldText(surroundings);
        writing.Write(residual.Program, residual, bodyDepth, []);
        return writing._text.ToString();
    }

    private void Write(Program program, FoldResidual residual, int depth, ImmutableHashSet<int> taken)
    {
        if (program is Program.Leaf(var results))
        {
            WriteResult(results, residual, depth, taken);
            return;
        }

        var (slot, whenEmpty, whenTaken) = (Program.Query)program;
        Space();
        Line(depth, $"if ({surroundings.IsTaken(slot)})");
        Line(depth, "{");
        if (!surroundings.TakesNothing)
        {
            Line(depth + 1, $"var {NameOf(slot)} = {surroundings.Below(slot)};");
        }

        Write(whenTaken, residual, depth + 1, taken.Add(slot));
        Line(depth, "}");
        Write(whenEmpty, residual, depth, taken);
    }

    private void WriteResult(ImmutableArray<ArithmeticExpression> results, FoldResidual residual, int depth, ImmutableHashSet<int> taken)
    {
        var places = results.SelectMany(result => result.FreeNames()).Where(input => input != FoldResidual.Weight)
            .Select(input => FoldResidual.PlaceOf(input).Slot).Distinct().Order();

        foreach (var slot in places.Where(slot => !IsInPlace && (surroundings.TakesNothing || !taken.Contains(slot))))
        {
            var below = surroundings.TakesNothing ? surroundings.Below(slot) : $"{surroundings.IsTaken(slot)} ? {surroundings.Below(slot)} : {surroundings.Absent(residual)}";
            Line(depth, $"var {NameOf(slot)} = {below};");
        }

        // What stands in several places is worked out once, also when two parts of the result have it. Parts in different
        // semirings have nothing in common, though their formulas may look alike.
        var shared = 0;
        string[] texts = surroundings.Words.All(words => words == surroundings.Words[0])
            ? [.. Read(results, 0)]
            : [.. results.SelectMany((result, part) => Read([result], part))];

        Space();
        Line(depth, $"return {surroundings.Together(texts)};");

        IEnumerable<string> Read(IReadOnlyList<ArithmeticExpression> formulas, int part)
        {
            var steps = StraightLineProgram.Of(formulas);
            return steps.Read(new Reading(surroundings, part, IsInPlace, UsesIn(steps), Share)).Select(written => written.Text);
        }

        string Share(string text)
        {
            Line(depth, $"var shared{++shared} = {text};");
            return $"shared{shared}";
        }
    }

    // A result with one part is used once at each place, so the call can stand where its result is used.
    private bool IsInPlace => surroundings.TakesNothing && surroundings.Parts.IsEmpty;

    private static int[] UsesIn(StraightLineProgram program)
    {
        var uses = new int[program.Steps.Length];

        foreach (var step in program.Steps.Where(step => step.Operation is not (ArithmeticOperation.Input or ArithmeticOperation.Constant)))
        {
            uses[step.First]++;
            uses[step.Second]++;
        }

        return uses;
    }

    // An empty line between two statements, and none at the start of a block.
    private void Space()
    {
        if (_text.Length > 0 && !_text.ToString().EndsWith("{\n", StringComparison.Ordinal))
        {
            _text.Append('\n');
        }
    }

    private void Line(int depth, string text) => _text.Append(CultureInfo.InvariantCulture, $"{new string(' ', depth * Indentation)}{text}\n");

    // A straight-line program is read one step after another, so the number of the call is the number of the step.
    private sealed class Reading(FoldSurroundings surroundings, int part, bool isInPlace, int[] uses, Func<string, string> share) : ArithmeticExpression.IReading<WrittenPart>
    {
        private const int Name = 2;

        private readonly SemiringWords _words = surroundings.Words[part];
        private int _step;

        public WrittenPart Variable(int index)
        {
            _step++;
            if (index == FoldResidual.Weight)
            {
                return new(surroundings.Weight, Name);
            }

            var (slot, own) = FoldResidual.PlaceOf(index);
            var name = isInPlace ? surroundings.Below(slot) : NameOf(slot);
            return new(surroundings.Parts.IsEmpty ? name : $"{name}.{surroundings.Parts[own]}", Name);
        }

        public WrittenPart Constant(long value)
        {
            _step++;
            return new(value == 0 ? _words.Zero : _words.One, Name);
        }

        public WrittenPart Sum(WrittenPart left, WrittenPart right) => Once(_words.Add(left, right));

        public WrittenPart Difference(WrittenPart left, WrittenPart right) => throw new InvalidOperationException("A semiring takes nothing away.");

        public WrittenPart Product(WrittenPart left, WrittenPart right) => Once(_words.Multiply(left, right));

        public WrittenPart Quotient(WrittenPart left, WrittenPart right) => throw new InvalidOperationException("A semiring divides nothing.");

        private WrittenPart Once(WrittenPart written) => uses[_step++] > 1 ? new(share(written.Text), Name) : written;
    }
}
