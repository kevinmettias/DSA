using DSAExperimentation.Transitions.Machines;

namespace DSAExperimentation.Tests.Transitions.Machines;

public sealed class OracleDecisionTreeTests
{
    private const int Values = 4;

    [Fact]
    public void Decide_FollowsTheAnswers()
    {
        var isOdd = OracleDecisionTree<int, bool>.Of(oracle => oracle(0) != oracle(1));

        Assert.True(isOdd.Decide(index => index == 1));
        Assert.True(isOdd.Decide(index => index == 0));
        Assert.False(isOdd.Decide(_ => true));
        Assert.False(isOdd.Decide(_ => false));
    }

    // The next question may depend on the answers before it, and the tree has it only where it is asked.
    [Fact]
    public void Of_AProgram_AsksWhatTheProgramAsks()
    {
        var tree = OracleDecisionTree<string, int>.Of(oracle => oracle("is there one") ? oracle("is it large") ? 2 : 1 : 0);

        Assert.Equal((2, 3), (tree.Depth, tree.Outcomes));
        var first = Assert.IsType<OracleDecisionTree<string, int>.Query>(tree);
        Assert.Equal("is there one", first.Question);
        Assert.Equal(0, Assert.IsType<OracleDecisionTree<string, int>.Leaf>(first.WhenFalse).Value);
        Assert.Equal("is it large", Assert.IsType<OracleDecisionTree<string, int>.Query>(first.WhenTrue).Question);
    }

    [Fact]
    public void Of_AQuestionAskedAgain_HasTheAnswerItHad()
    {
        var tree = OracleDecisionTree<int, int>.Of(oracle => Enumerable.Range(0, 10).Count(turn => oracle(turn % 2)));

        Assert.Equal((2, 4), (tree.Depth, tree.Outcomes));
        Assert.Equal(5, tree.Decide(index => index == 1));
    }

    // Insertion sort of n values comes to an end in each of their n! orders. In the worst case it compares every pair.
    [Fact]
    public void Of_AComparisonSort_HasAnOutcomeForEveryOrder()
    {
        var tree = OracleDecisionTree<(int Left, int Right), string>.Of(isAbove =>
        {
            var order = new List<int>();
            for (var value = 0; value < Values; value++)
            {
                var place = order.Count;
                while (place > 0 && isAbove((order[place - 1], value)))
                {
                    place--;
                }

                order.Insert(place, value);
            }

            return string.Concat(order);
        });

        Assert.Equal((24, 6), (tree.Outcomes, tree.Depth));
        Assert.Equal(24, tree.Fold<IEnumerable<string>>(order => [order], (_, no, yes) => no.Concat(yes)).Distinct().Count());
    }
}
