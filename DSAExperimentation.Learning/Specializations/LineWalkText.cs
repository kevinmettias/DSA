using System.Globalization;
using System.Text;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

namespace DSAExperimentation.Learning.Specializations;

/// <summary>Writes the sum over the walks along a line as the statements of a method, with a variable for each result still needed.</summary>
/// <param name="program">What the general recurrence does at each place.</param>
/// <param name="words">How the operations of the semiring are written.</param>
/// <param name="weight">How the weight of a step is written, from the place it leads to and its length.</param>
/// <param name="place">The name of the place the walks lead to.</param>
/// <param name="nearest">The first place that is ever asked for.</param>
internal sealed class LineWalkText(LineWalkProgram program, SemiringWords words, Func<string, int, string> weight, string place, int nearest)
{
    private const string Next = "next";
    private static readonly string[] Numbers = ["here", "oneBack", "twoBack", "threeBack", "fourBack"];

    /// <summary>The statements of the method's body.</summary>
    public string Write()
    {
        var text = new StringBuilder();
        var begins = program.NeedsItsBeginning ? program.Longest : 1;

        if (program.NeedsItsBeginning)
        {
            AppendBeginning(text);
        }
        else
        {
            text.Append(CultureInfo.InvariantCulture, $"        var ({Results(program.Longest)}) = ({string.Join(", ", Enumerable.Range(0, program.Longest).Select(back => back == 0 ? words.One : words.Zero))});\n");
        }

        text.Append(CultureInfo.InvariantCulture, $$"""

                    for (var {{Next}} = {{begins}}; {{Next}} <= {{place}}; {{Next}}++)
                    {
                        ({{Results(program.Longest)}}) = ({{Written(program.Later, Next, 0)}}, {{Results(program.Longest - 1)}});
                    }

                    return {{Numbers[1]}};

            """);
        return text.ToString();
    }

    // Each of the first places keeps its result in the variable where the loop will look for it.
    private void AppendBeginning(StringBuilder text)
    {
        for (var first = 0; first < program.Longest; first++)
        {
            var name = Numbers[program.Longest - first];
            text.Append(CultureInfo.InvariantCulture, $"        var {name} = {Written(program.First[first], first.ToString(CultureInfo.InvariantCulture), program.Longest - first)};\n");

            if (first >= nearest && first < program.Longest - 1)
            {
                text.Append(CultureInfo.InvariantCulture, $"\n        if ({place} == {first})\n        {{\n            return {name};\n        }}\n\n");
            }
        }
    }

    private static string Results(int last) => string.Join(", ", Numbers[1..(last + 1)]);

    private string Written(ArithmeticExpression formula, string at, int shift) =>
        StraightLineProgram.Of([formula]).Read(new Reading(words, length => weight(at, length), shift))[0].Text;

    private sealed class Reading(SemiringWords words, Func<int, string> weight, int shift) : ArithmeticExpression.IReading<WrittenPart>
    {
        private const int Name = 2;

        public WrittenPart Variable(int index)
        {
            var (length, isWeight) = LineWalkProgram.Meaning(index);
            return new(isWeight ? weight(length) : Numbers[length + shift], Name);
        }

        public WrittenPart Constant(long value) => new(value == 0 ? words.Zero : words.One, Name);

        public WrittenPart Sum(WrittenPart left, WrittenPart right) => words.Add(left, right);

        public WrittenPart Difference(WrittenPart left, WrittenPart right) => throw new InvalidOperationException("A semiring takes nothing away.");

        public WrittenPart Product(WrittenPart left, WrittenPart right) => words.Multiply(left, right);

        public WrittenPart Quotient(WrittenPart left, WrittenPart right) => throw new InvalidOperationException("A semiring divides nothing.");
    }
}
