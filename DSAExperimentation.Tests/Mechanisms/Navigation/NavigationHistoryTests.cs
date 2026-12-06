using DSAExperimentation.Mechanisms.Navigation;
using DSAExperimentation.DataStructures.Sequences.Cursors;

namespace DSAExperimentation.Tests.Mechanisms.Navigation;

// Navigation over both cursor-sequence witnesses against a list-and-index model: under random visits and
// back and forward walks of any length, the current item and the counts behind and ahead agree with the
// model, and the two witnesses agree with each other - they differ in cost, never in answer.
public sealed class NavigationHistoryTests
{
    private const int Operations = 3000;
    private const int MaxSteps = 6;
    private const int OperationKinds = 3;
    private const int Seed = 2026;

    [Fact]
    public void BothSequences_UnderRandomNavigation_AnswerAsTheListModel()
    {
        AssertFollowsModel(new NavigationHistory<int, CursorSequence<int>>(new CursorSequence<int>(), 0));
        AssertFollowsModel(new NavigationHistory<int, ArrayCursorSequence<int>>(new ArrayCursorSequence<int>(), 0));
    }

    [Fact]
    public void Visit_AfterGoingBack_DiscardsTheForwardItems()
    {
        var history = new NavigationHistory<string, CursorSequence<string>>(new CursorSequence<string>(), "home");
        history.Visit("a");
        history.Visit("b");
        history.Back(1);

        history.Visit("c");

        Assert.Equal("c", history.Current);
        Assert.Equal(0, history.ForwardCount);
        Assert.Equal("a", history.Back(1));
        Assert.Equal("home", history.Back(5));
        Assert.Equal("c", history.Forward(5));
    }

    [Fact]
    public void Construct_OverANonEmptySequence_Throws()
    {
        var sequence = new ArrayCursorSequence<int>();
        sequence.InsertBeforeCursor(1);

        Assert.Throws<ArgumentException>(() => new NavigationHistory<int, ArrayCursorSequence<int>>(sequence, 0));
    }

    private static void AssertFollowsModel<TSequence>(NavigationHistory<int, TSequence> history)
        where TSequence : class, ICursorSequence<int>
    {
        var random = new Random(Seed);
        var items = new List<int> { 0 };
        var current = 0;

        for (var operation = 1; operation <= Operations; operation++)
        {
            var steps = random.Next(MaxSteps + 1);

            switch (random.Next(OperationKinds))
            {
                case 0:
                    items.RemoveRange(current + 1, items.Count - current - 1);
                    items.Add(operation);
                    current++;
                    history.Visit(operation);
                    break;
                case 1:
                    current = Math.Max(0, current - steps);
                    Assert.Equal(items[current], history.Back(steps));
                    break;
                default:
                    current = Math.Min(items.Count - 1, current + steps);
                    Assert.Equal(items[current], history.Forward(steps));
                    break;
            }

            Assert.Equal(items[current], history.Current);
            Assert.Equal(current, history.BackCount);
            Assert.Equal(items.Count - 1 - current, history.ForwardCount);
        }
    }
}
