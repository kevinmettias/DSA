using DSAExperimentation.Relations.Orders.FixedPoints;
using DSAExperimentation.Relations.Orders.Lattices;

namespace DSAExperimentation.Tests.Relations.Orders.FixedPoints;

// Abstract interpretation as alpha/gamma plus Kleene iteration, and Hoare weakest preconditions.
public sealed class ProgramSemanticsTests
{
    [Fact]
    public void IntervalAbstraction_IsAGaloisConnectionOnTheFiniteUniverse()
    {
        int[][] sets = [[], [1], [0, 3], [2, 5]];
        Interval[] abstracts = [Interval.Empty, Interval.Of(0, 2), Interval.Of(2, 4), Interval.Of(0, 5)];

        foreach (var set in sets)
        {
            var alpha = IntervalAbstraction.Alpha(set);
            Assert.All(set, value => Assert.True(alpha.Contains(value)));

            foreach (var candidate in abstracts)
            {
                var left = alpha.IsSubsetOf(candidate);
                var right = set.All(value => candidate.Contains(value));
                var gamma = IntervalAbstraction.Gamma(candidate, 0, 5);
                Assert.Equal(left, right);
                Assert.Equal(Enumerable.Range(0, 6).Where(value => candidate.Contains(value)), gamma);
            }
        }
    }

    [Fact]
    public void KleeneIteration_ReachesTheBoundedFixedPoint()
    {
        var fixedPoint = IntervalAbstraction.LeastFixedPoint(
            Interval.Singleton(0),
            current => Interval.Meet(
                Interval.Add(current, Interval.Singleton(1)),
                Interval.Of(0, 10)));

        Assert.Equal(Interval.Of(0, 10), fixedPoint);
    }

    [Fact]
    public void WeakestPrecondition_AndExecutionAgreeOnASequenceAndBranch()
    {
        var increment = new Assign("x", state => state["x"] + 1);
        var doubleY = new Assign("y", state => state["x"] * 2);
        var sequence = new Sequence(increment, doubleY);
        var post = (IReadOnlyDictionary<string, int> state) => state["y"] == 8;
        var weakest = HoareLogic.WeakestPrecondition(sequence, post);

        Assert.True(weakest(new Dictionary<string, int> { ["x"] = 3, ["y"] = 0 }));
        Assert.False(weakest(new Dictionary<string, int> { ["x"] = 4, ["y"] = 0 }));

        var branch = new If(
            state => state["x"] < 5,
            increment,
            new Assign("x", state => 0));
        var states = Enumerable.Range(-5, 15)
            .Select(value => (IReadOnlyDictionary<string, int>)new Dictionary<string, int> { ["x"] = value })
            .ToArray();
        Assert.True(HoareLogic.IsValid(
            branch,
            state => state["x"] >= 0 && state["x"] < 5,
            state => state["x"] >= 1 && state["x"] <= 5,
            states));

        var loop = new While(
            state => state["x"] < 3,
            increment);
        var result = HoareLogic.Execute(loop, new Dictionary<string, int> { ["x"] = 0 });
        Assert.Equal(3, result["x"]);
        Assert.Throws<NotSupportedException>(() => HoareLogic.WeakestPrecondition(loop, post));
    }

    [Fact(Timeout = 10_000)]
    public async Task Gamma_UpToTheLargestInt_Ends()
    {
        var values = await Task.Run(() => IntervalAbstraction.Gamma(
            Interval.Of(int.MaxValue - 1.0, int.MaxValue), int.MaxValue - 3, int.MaxValue));

        Assert.Equal([int.MaxValue - 1, int.MaxValue], values);
    }
}
