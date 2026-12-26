using System.Globalization;
using System.Text;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

namespace DSAExperimentation.Learning.Specializations;

/// <summary>Shows how the loop with two or three variables follows from the sum over the walks of any graph.</summary>
internal static class LineWalkPage
{
    /// <summary>The page, from the folder of the generated pages.</summary>
    public const string LinkFromGeneratedRoot = "Derivations/WalksAlongALine.md";

    private static readonly string[] Numbers = ["here", "one", "two", "three"];

    /// <summary>The page.</summary>
    public static string Render()
    {
        var text = new StringBuilder(
            $$"""
            # From the walks of any graph to a loop with two variables

            Not written by hand: `{{SpecializedSources.RefreshCommand}}`. Everything below comes out of running the general recurrence.

            `WalkSumRecurrence` adds up all walks from a vertex, each with the product of its weights. It is told a graph, where a walk
            may end and a semiring, and it is handed the recursion. Much of what is called dynamic programming in one dimension is this sum
            over a line, where an edge is a step from a place one, two or a few places back:

            | problem | semiring | steps | weight of a step |
            |---|---|---|---|
            | 70 Climbing Stairs | plus and times | 1, 2 | 1 |
            | 509 Fibonacci Number | plus and times | 1, 2 | 1, and the place asked for is one before |
            | 1137 N-th Tribonacci Number | plus and times | 1, 2, 3 | 1, and the place asked for is one before |
            | 91 Decode Ways | plus and times | 1, 2 | 1 if the digits passed over are a letter, else 0 |
            | 746 Min Cost Climbing Stairs | minimum and plus | 1, 2 | the cost of the stair it leaves |
            | 198 House Robber | maximum and plus | 1, 2 | 0 for passing a house, its value for robbing it and passing the next |

            Every row of the next table can be used in place of every other, wherever its last column holds. The tests hold them all
            to the list of all walks.

            | program | what is fixed | what stays open | what falls away | why it may |
            |---|---|---|---|---|
            | `WalkSumRecurrence`, handed to itself | no cycle | graph, semiring, weights | | |
            | the same under `Memoizer` | | graph, semiring, weights | working a vertex out again | its result is the same every time |
            | `LineWalks.To` | a line | the longest step, semiring, weights | the call stack, and all results but the last few | places come in order, and no step reaches further back |
            | `ShortStepWalks` | the longest step | semiring, weights | the edges, the loop over them, the ring of results | each place has as many steps to it as the longest is long, but for the first few |
            | `WrittenOutWalks` | semiring and weights | nothing | the calls to the semiring and the weights, and where no weight is asked for the first few places too | see below |

            The last two are worked out here. The general recurrence runs at one place after another. The weights of the steps and
            the results at earlier places are names: `w1` is the weight of a step of one, and `one` the result one place back. `0` is
            "no way" and `1` "the empty way" of the semiring.


            """);

        foreach (var (name, reach, longest) in LineWalkSources.Reaches)
        {
            Append(text, $"`ShortStepWalks.{name}`", $"Steps reach back {reach} at most, and nothing is known of their weights.", LineWalkSources.ReachAlone(longest));
        }

        foreach (var walk in ClosedWalk.All)
        {
            Append(text, $"`WrittenOutWalks.{walk.Name}`", $"{walk.Gives} It is {walk.Sum}.", walk.Program);
            text.Append(CultureInfo.InvariantCulture, $"```csharp\n{walk.Method()}```\n\n");
        }

        return text.ToString().TrimEnd('\n') + "\n";
    }

    private static void Append(StringBuilder text, string name, string what, LineWalkProgram program)
    {
        text.Append(CultureInfo.InvariantCulture, $"## {name}\n\n{what}\n\n| place | what the recurrence gives |\n|---|---|\n");

        for (var place = 0; place < program.Longest; place++)
        {
            text.Append(CultureInfo.InvariantCulture, $"| {place} | `{Formula(program.First[place])}` |\n");
        }

        text.Append(CultureInfo.InvariantCulture, $"| {program.Longest} and every later one | `{Formula(program.Later)}` |\n\n");
        text.Append(program.NeedsItsBeginning
            ? "The first places keep formulas of their own, because the last formula asks for the weight of a step from before the beginning, and there is none.\n\n"
            : "The last formula does for all but the place 0, with `0` for the results before the beginning. That holds because adding 0 changes nothing.\n\n");
    }

    private static string Formula(ArithmeticExpression formula) => StraightLineProgram.Of([formula]).Read(new Reading())[0].Text;

    private sealed class Reading : ArithmeticExpression.IReading<WrittenPart>
    {
        private const int Name = 2;

        public WrittenPart Variable(int index)
        {
            var (length, isWeight) = LineWalkProgram.Meaning(index);
            return new(isWeight ? string.Create(CultureInfo.InvariantCulture, $"w{length}") : Numbers[length], Name);
        }

        public WrittenPart Constant(long value) => new(value.ToString(CultureInfo.InvariantCulture), Name);

        public WrittenPart Sum(WrittenPart left, WrittenPart right) => SemiringWords.PlusTimes.Add(left, right);

        public WrittenPart Difference(WrittenPart left, WrittenPart right) => throw new InvalidOperationException("A semiring takes nothing away.");

        public WrittenPart Product(WrittenPart left, WrittenPart right) => SemiringWords.PlusTimes.Multiply(left, right);

        public WrittenPart Quotient(WrittenPart left, WrittenPart right) => throw new InvalidOperationException("A semiring divides nothing.");
    }
}
