using System.Globalization;
using System.Text;
using DSAExperimentation.Learning.Pages;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;
using DSAExperimentation.Transformations.LinearMaps.Fourier;

namespace DSAExperimentation.Learning.Specializations;

using Halves = SplitTransform<
    FormulaArithmetic, ArithmeticExpression, TwoPointTransform<FormulaArithmetic, ArithmeticExpression>, TwoPointTransform<FormulaArithmetic, ArithmeticExpression>>;

// A type parameter cannot take a loop out, so a transform that is written out for one length is text. This writes the text,
// and it knows nothing about transforms: it runs the general one on formulas, and writes down what that did. So there is
// one algorithm in the library and not a second one here, and a change of the general form changes what is written.
/// <summary>The transforms of the library that are written out for one length, worked out from the general transform.</summary>
internal static class FixedTransformSources
{
    /// <summary>What writes the files again.</summary>
    public const string RefreshCommand = "dotnet run --project DSAExperimentation.Learning -- specialize";

    private const string Folder = "DSAExperimentation/Transformations/LinearMaps/Fourier/";

    private static readonly (string Name, int Length)[] Written = [("EightPointTransform", 8), ("SixteenPointTransform", 16)];

    /// <summary>Works out every file.</summary>
    /// <returns>The files, by their place in the repository.</returns>
    public static IReadOnlyList<GeneratedPage> Render() =>
        [.. Written.Select(written => new GeneratedPage($"{Folder}{written.Name}.cs", SourceOf(written.Name, written.Length, ProgramOf(written.Length))))];

    /// <summary>Finds the steps that the general transform takes for one length.</summary>
    /// <param name="length">The length, a power of two.</param>
    /// <returns>The steps. The inputs are the values and then the powers of the root, the power 0 left out because it is 1.</returns>
    internal static StraightLineProgram ProgramOf(int length)
    {
        ArithmeticExpression[] values = [.. Enumerable.Range(0, length).Select(place => new ArithmeticExpression.Variable(place))];
        ArithmeticExpression[] roots = [FormulaArithmetic.One, .. Enumerable.Range(1, length - 1).Select(power => new ArithmeticExpression.Variable(length + power))];
        var results = new ArithmeticExpression[length];

        Halves.Transform(values, 1, roots, 1, results);
        return StraightLineProgram.Of(results);
    }

    private static string SourceOf(string name, int length, StraightLineProgram program)
    {
        var writing = new Writing(length);
        var results = program.Read(writing);
        var stores = string.Concat(results.Select((result, place) => string.Create(CultureInfo.InvariantCulture, $"        output[{place}] = {result};\n")));

        return $$"""
            using DSAExperimentation.Operations.Semirings;

            namespace DSAExperimentation.Transformations.LinearMaps.Fourier;

            // Not written by hand: {{RefreshCommand}}
            // It is what SplitTransform does with {{length}} values and TwoPointTransform for both of its parts. The transform was run on
            // formulas, what came out more than once is worked out once, and the products by 1 are left out.
            /// <summary>The transform of {{length}} values written out, with {{writing.Sums}} sums and differences and {{writing.Products}} products.</summary>
            /// <typeparam name="TArithmetic">The operations on the values.</typeparam>
            /// <typeparam name="TValue">The type of the values.</typeparam>
            public readonly struct {{name}}<TArithmetic, TValue> : IFixedFourierTransform<TValue>
                where TArithmetic : struct, IArithmetic<TValue>
            {
                /// <inheritdoc/>
                public static int Length => {{length}};

                /// <inheritdoc/>
                public static bool Takes(int length) => length == Length;

                /// <inheritdoc/>
                public static void Transform(ReadOnlySpan<TValue> input, int inputStep, ReadOnlySpan<TValue> roots, int rootStep, Span<TValue> output)
                {

            """ + writing.Text + "\n" + stores + "    }\n}\n";
    }

    // Writes one line for each step, and names the value that the line gives.
    private sealed class Writing(int length) : ArithmeticExpression.IReading<string>
    {
        private readonly StringBuilder _text = new();
        private int _inputs;

        public string Text => _text.ToString();

        public int Sums { get; private set; }

        public int Products { get; private set; }

        public string Variable(int index)
        {
            _inputs++;
            return index < length ? Line($"value{index}", Element("input", index, "inputStep")) : Line($"root{index - length}", Element("roots", index - length, "rootStep"));
        }

        public string Constant(long value) => throw new InvalidOperationException($"The constant {value} is left in the transform.");

        public string Sum(string left, string right) => Line($"sum{++Sums}", $"TArithmetic.Add({left}, {right})");

        public string Difference(string left, string right) => Line($"sum{++Sums}", $"TArithmetic.Subtract({left}, {right})");

        public string Product(string left, string right) => Line($"product{++Products}", $"TArithmetic.Multiply({left}, {right})");

        public string Quotient(string left, string right) => throw new InvalidOperationException("A transform divides nothing.");

        private static string Element(string line, int place, string step) =>
            place switch { 0 => $"{line}[0]", 1 => $"{line}[{step}]", _ => $"{line}[{place} * {step}]" };

        private string Line(string name, string value)
        {
            _text.Append(CultureInfo.InvariantCulture, $"        var {name} = {value};\n");
            return name;
        }
    }
}
