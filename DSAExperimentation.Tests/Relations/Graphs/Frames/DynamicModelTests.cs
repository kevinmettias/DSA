using DSAExperimentation.Relations.Graphs.Frames;
using DSAExperimentation.Relations.Orders.FixedPoints;

namespace DSAExperimentation.Tests.Relations.Graphs.Frames;

public sealed class DynamicModelTests
{
    private static readonly DynamicFormula P = new DynamicAtom("p");

    // The ends of a program are found here by composing, joining and closing the relations themselves.
    [Fact]
    public void Ends_RandomPrograms_AreThoseOfTheRelations()
    {
        var random = new Random(31);
        var several = 0;

        for (var round = 0; round < 400; round++)
        {
            var size = random.Next(1, 6);
            var steps = new[] { "a", "b" }.ToDictionary(name => name, _ => Enumerable.Range(0, size)
                .Select(_ => Enumerable.Range(0, size).Where(_ => random.Next(3) == 0).ToArray()).ToArray());
            var facts = new Dictionary<string, bool[]> { ["p"] = [.. Enumerable.Range(0, size).Select(_ => random.Next(2) == 0)] };
            var model = new DynamicModel(size, steps, facts);
            var program = RandomProgram(random, 4);
            var relation = Relation(program);

            Assert.All(Enumerable.Range(0, size), start => Assert.Equal(relation.Where(pair => pair.From == start).Select(pair => pair.To).Order(), model.Ends(program, start)));
            Assert.Equal(
                Enumerable.Range(0, size).Select(state => relation.Where(pair => pair.From == state).All(pair => facts["p"][pair.To])),
                model.Holds(new DynamicBox(program, P)));
            several += relation.Count > size ? 1 : 0;

            HashSet<(int From, int To)> Relation(DynamicProgram part)
            {
                switch (part)
                {
                    case StepProgram step:
                        return [.. steps[step.Name].SelectMany((ends, start) => ends.Select(end => (start, end)))];
                    case SequenceProgram sequence:
                        return Then(Relation(sequence.First), Relation(sequence.Second));
                    case ChoiceProgram choice:
                        return [.. Relation(choice.First), .. Relation(choice.Second)];
                    case TestProgram:
                        return [.. Enumerable.Range(0, size).Where(state => facts["p"][state]).Select(state => (state, state))];
                    default:
                        var body = Relation(((RepeatProgram)part).Body);
                        HashSet<(int From, int To)> closed = [.. Enumerable.Range(0, size).Select(state => (state, state))];
                        for (var step = 0; step < size; step++)
                        {
                            closed.UnionWith(Then(closed, body));
                        }

                        return closed;
                }
            }
        }

        Assert.True(several > 100);
        static HashSet<(int From, int To)> Then(HashSet<(int From, int To)> first, HashSet<(int From, int To)> second) =>
            [.. from left in first from right in second where left.To == right.From select (left.From, right.To)];
    }

    // The states are the pairs of numbers up to 8. Taking the smaller from the larger until they are equal leaves the greatest
    // common divisor in both, whatever they were.
    [Fact]
    public void While_SubtractingTheSmallerFromTheLarger_EndsAtTheGreatestCommonDivisor()
    {
        const int Size = 9;
        (int X, int Y)[] states = [.. Enumerable.Range(0, Size * Size).Select(state => (state / Size, state % Size))];
        int[][] Steps(Func<(int X, int Y), (int X, int Y)?> step) =>
            [.. states.Select(state => step(state) is { } next ? (int[])[(next.X * Size) + next.Y] : [])];
        var model = new DynamicModel(
            states.Length,
            new Dictionary<string, int[][]>
            {
                ["x -= y"] = Steps(state => state.X > state.Y ? (state.X - state.Y, state.Y) : null),
                ["y -= x"] = Steps(state => state.Y > state.X ? (state.X, state.Y - state.X) : null),
            },
            new Dictionary<string, bool[]> { ["x = y"] = [.. states.Select(state => state.X == state.Y)] });
        var euclid = DynamicProgram.While(new DynamicNot(new DynamicAtom("x = y")), new ChoiceProgram(new StepProgram("x -= y"), new StepProgram("y -= x")));

        foreach (var (x, y) in states.Where(state => state is { X: > 0, Y: > 0 }))
        {
            var divisor = (int)System.Numerics.BigInteger.GreatestCommonDivisor(x, y);
            Assert.Equal([(divisor * Size) + divisor], model.Ends(euclid, (x * Size) + y));
        }

        // Subtracting 0 changes nothing, so from (5, 0) the loop never ends, and [euclid]φ holds there for every φ.
        Assert.Empty(model.Ends(euclid, 5 * Size));
        Assert.True(model.Holds(new DynamicBox(euclid, new DynamicNot(new DynamicAtom("x = y"))))[5 * Size]);
    }

    private static DynamicProgram RandomProgram(Random random, int depth) => (depth == 0 ? random.Next(3) : random.Next(9)) switch
    {
        0 => new StepProgram("a"),
        1 => new StepProgram("b"),
        2 => new TestProgram(P),
        3 or 4 => new SequenceProgram(RandomProgram(random, depth - 1), RandomProgram(random, depth - 1)),
        5 or 6 => new ChoiceProgram(RandomProgram(random, depth - 1), RandomProgram(random, depth - 1)),
        _ => new RepeatProgram(RandomProgram(random, depth - 1)),
    };
}
