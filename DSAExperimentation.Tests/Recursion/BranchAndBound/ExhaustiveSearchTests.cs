using BranchAndBoundSearch = DSAExperimentation.Recursion.BranchAndBound.BranchAndBound;
using DSAExperimentation.Recursion.BranchAndBound;

namespace DSAExperimentation.Tests.Recursion.BranchAndBound;

// Branch and bound's question answered with nothing pruned: the same answer when the bound is right, the right one when
// it is not, and each state valued once.
public sealed partial class ExhaustiveSearchTests
{
    private const int Stages = 12;

    [Fact]
    public void Search_ABoundThatOverestimates_StillFindsTheBest()
    {
        // From 0, 1 costs 5 and 2 costs 3; the bound claims that nothing below 7 comes of 2.
        var steps = new BranchAndBoundSteps<int, int>(
            IsComplete: state => state > 0,
            Evaluate: state => state == 1 ? 5 : 3,
            Bound: state => state == 2 ? 7 : 0,
            Expand: _ => [1, 2]);

        Assert.Equal(new(true, 5, 1), BranchAndBoundSearch.Search(0, steps));
        Assert.Equal(new(true, 3, 2), ExhaustiveSearch.Search(0, steps));
    }

    // Two ways into each next stage and one state in it: the ways double at every stage, the states do not.
    [Fact]
    public void Search_ManyWaysToOneState_ValuesItOnce()
    {
        var expanded = 0;
        var steps = new BranchAndBoundSteps<int, int>(
            IsComplete: stage => stage == Stages,
            Evaluate: stage => stage,
            Bound: _ => 0,
            Expand: stage =>
            {
                expanded++;
                return [stage + 1, stage + 1];
            });

        Assert.Equal(new(true, Stages, Stages), ExhaustiveSearch.Search(0, steps));
        Assert.Equal(Stages, expanded);
    }

    [Theory]
    [InlineData(4, 9, 4)]
    [InlineData(6, 1, 5)]
    [InlineData(5, 9, 5)]
    public void Search_AnInitialSolution_StandsUnlessBeaten(int initialCost, int expectedState, int expectedCost)
    {
        var steps = new BranchAndBoundSteps<int, int>(
            IsComplete: state => state > 0,
            Evaluate: state => state == 9 ? initialCost : 5,
            Bound: _ => 0,
            Expand: _ => [1])
        {
            InitialSolution = () => 9,
        };

        Assert.Equal(new(true, expectedCost, expectedState), ExhaustiveSearch.Search(0, steps));
        Assert.Equal(new(true, expectedCost, expectedState), BranchAndBoundSearch.Search(0, steps));
    }

    [Fact]
    public void Search_NothingComplete_FindsNothing()
    {
        var steps = new BranchAndBoundSteps<int, int>(_ => false, _ => 0, _ => 0, state => state == 0 ? [1] : []);

        Assert.False(ExhaustiveSearch.Search(0, steps).Found);
    }

    [Fact]
    public void Search_AnInitialSolutionThatIsNotComplete_IsRefused()
    {
        var steps = new BranchAndBoundSteps<int, int>(state => state > 0, _ => 0, _ => 0, _ => [1]) { InitialSolution = () => 0 };

        Assert.Throws<ArgumentException>(() => ExhaustiveSearch.Search(0, steps));
    }
}
