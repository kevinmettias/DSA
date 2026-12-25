using DSAExperimentation.Relations.Graphs.Acyclic;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic;

// A change to a computation is followed as far as it reaches, and what is read afterwards is what computing everything
// afresh would give.
public sealed class ComputationGraphTests
{
    [Fact]
    public void Set_EvaluatesWhatTheChangeReaches_EachOnceAndInOrder()
    {
        var graph = new ComputationGraph<double>();
        var first = graph.AddInput(1.0);
        var second = graph.AddInput(2.0);
        var sum = graph.AddNode([first, second], values => values[0] + values[1]);
        var twice = graph.AddNode([first], values => values[0] * 2.0);
        var both = graph.AddNode([sum, twice], values => values[0] + values[1]);

        Assert.Equal([3.0, 2.0, 5.0], [sum.Value, twice.Value, both.Value]);
        Assert.Equal([sum, twice, both], graph.Set(first, 3.0));
        Assert.Equal([5.0, 6.0, 11.0], [sum.Value, twice.Value, both.Value]);
        Assert.Equal([sum, both], graph.Set(second, 4.0));
        Assert.Equal([sum, twice, both], graph.Set([(first, 1.0), (second, 1.0)]));
        Assert.Equal(4.0, both.Value);
        Assert.Empty(graph.Set(first, 1.0));
    }

    [Fact]
    public void Set_StopsAtANodeThatComesOutTheSame()
    {
        var graph = new ComputationGraph<int>();
        var number = graph.AddInput(3);
        var isOdd = graph.AddNode([number], values => values[0] % 2);
        var after = graph.AddNode([isOdd], values => values[0] + 10);

        Assert.Equal([isOdd], graph.Set(number, 5));
        Assert.Equal([isOdd, after], graph.Set(number, 6));
        Assert.Equal(10, after.Value);
    }

    [Fact]
    public void Set_WhenAnEvaluationThrows_ChangesNothing()
    {
        var graph = new ComputationGraph<int>();
        var divisor = graph.AddInput(2);
        var next = graph.AddNode([divisor], values => values[0] + 1);
        var quotient = graph.AddNode([divisor, next], values => 12 / values[0]);

        Assert.Throws<DivideByZeroException>(() => graph.Set(divisor, 0));
        Assert.Equal([2, 3, 6], [divisor.Value, next.Value, quotient.Value]);
        graph.Set(divisor, 3);
        Assert.Equal([3, 4, 4], [divisor.Value, next.Value, quotient.Value]);
    }

    [Fact]
    public void Nodes_OfAnotherGraph_AreRefused()
    {
        var graph = new ComputationGraph<int>();
        var foreign = new ComputationGraph<int>().AddInput(1);

        Assert.Throws<ArgumentException>(() => graph.AddNode([foreign], values => values[0]));
        Assert.Throws<ArgumentException>(() => graph.Set(foreign, 2));
    }

    [Fact]
    public void Values_AfterManyChanges_AreWhatComputingEverythingAfreshGives()
    {
        const int Inputs = 6;
        const int Nodes = 60;
        var random = new Random(20261225);
        var graph = new ComputationGraph<int>();
        var values = Enumerable.Range(0, Inputs).Select(_ => random.Next(10)).ToArray();
        var inputs = values.Select(graph.AddInput).ToArray();
        var nodes = new List<ComputationGraph<int>.Node>(inputs);
        var reads = new List<int[]>();

        for (var node = 0; node < Nodes; node++)
        {
            int[] read = [.. Enumerable.Range(0, random.Next(1, 4)).Select(_ => random.Next(nodes.Count))];
            reads.Add(read);
            nodes.Add(graph.AddNode([.. read.Select(place => nodes[place])], Combine));
        }

        for (var change = 0; change < 200; change++)
        {
            var input = random.Next(Inputs);
            values[input] = random.Next(10);
            graph.Set(inputs[input], values[input]);

            var expected = values.ToList();
            expected.AddRange(Enumerable.Repeat(0, Nodes));

            for (var node = 0; node < Nodes; node++)
            {
                expected[Inputs + node] = Combine([.. reads[node].Select(place => expected[place])]);
            }

            Assert.Equal(expected, nodes.Select(node => node.Value));
        }

        static int Combine(IReadOnlyList<int> read) => read.Aggregate(1, (total, value) => ((total * 3) + value) % 7);
    }
}
