using DSAExperimentation.Domain.Science.Biology;

namespace DSAExperimentation.Tests.Domain.Science.Biology;

public sealed class RepressilatorTests
{
    [Fact]
    public void Step_OfThreeGenes_ComesBackAfterSix()
    {
        bool[] start = [true, false, false];
        Assert.Equal([true, false, true], Repressilator.Step(start));

        var state = start;
        for (var step = 1; step <= 6; step++)
        {
            state = Repressilator.Step(state);
            Assert.Equal(step == 6, state.SequenceEqual(start));
        }
    }

    [Fact]
    public void Step_OfTwoGenes_Throws() => Assert.Throws<ArgumentException>(() => Repressilator.Step([true, false]));
}
