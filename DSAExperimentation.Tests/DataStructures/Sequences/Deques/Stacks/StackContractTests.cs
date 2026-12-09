using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;
using LifoModel = System.Collections.Generic.Stack<int>;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques.Stacks;

// The stack laws (IStack; program S), held by every implementation - the array, linked and bounded stacks and any
// deque restricted to a stack - over seeded random scripts of pushes and pops checked against the BCL's stack
// after every step: the count, the top a peek reads without removing it, and the element a pop removes, last in
// first out; an empty stack's try-forms answer false.
public abstract class StackContractTests<TStack>
    where TStack : IStack<int>
{
    [Fact]
    public void Script_OfPushesAndPops_AgreesWithALifoModel() =>
        SeededScripts.Run<TStack, LifoModel>(Create, () => new LifoModel(), StepAndCompare);

    [Fact]
    public void TryPop_AnEmptyStack_AnswersFalse() => Assert.False(Create().TryPop(out _));

    [Fact]
    public void TryPeek_AnEmptyStack_AnswersFalse() => Assert.False(Create().TryPeek(out _));

    [Fact]
    public void TryPeek_ReadsTheTopWithoutRemovingIt()
    {
        var stack = Create();
        stack.Push(1);
        stack.Push(2);

        Assert.True(stack.TryPeek(out var top));
        Assert.Equal((2, 2), (top, stack.Count));
    }

    // The implementation under test, empty, with room for a whole script.
    protected abstract TStack Create();

    // One step, then the count and the top compared.
    private static void StepAndCompare(Random random, ref TStack stack, LifoModel model)
    {
        Apply(random, ref stack, model);
        Assert.Equal(model.Count, stack.Count);
        Assert.Equal(model.TryPeek(out var expected), stack.TryPeek(out var actual));
        Assert.Equal(expected, actual);
    }

    // A push three times in five, otherwise a pop, applied to both.
    private static void Apply(Random random, ref TStack stack, LifoModel model)
    {
        if (random.Next(5) < 3)
        {
            var item = random.Next();
            stack.Push(item);
            model.Push(item);
            return;
        }

        Assert.Equal(model.TryPop(out var expected), stack.TryPop(out var actual));
        Assert.Equal(expected, actual);
    }
}
