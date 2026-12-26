using DSAExperimentation.Learning.Specializations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

namespace DSAExperimentation.Learning.Tests.Specializations;

public sealed class LineWalkProgramTests
{
    private const int Longest = 4;

    // A weight is defined for steps from places that exist. So the first places go into the loop only where the steps that
    // would come from before the beginning weigh nothing.
    [Fact]
    public void NeedsItsBeginning_IsAboutTheWeightsThatWouldBeAskedFor()
    {
        foreach (var longest in Enumerable.Range(2, Longest - 1))
        {
            Assert.False(LineWalkProgram.Of(longest, _ => true).NeedsItsBeginning);
            Assert.True(LineWalkProgram.Of(longest, _ => false).NeedsItsBeginning);
            Assert.True(LineWalkProgram.Of(longest, length => length < longest).NeedsItsBeginning);
        }

        Assert.False(LineWalkProgram.Of(1, _ => false).NeedsItsBeginning);
    }

    [Fact]
    public void Later_ReadsEveryResultThatAStepCanComeFrom()
    {
        foreach (var longest in Enumerable.Range(1, Longest))
        {
            var lengths = Enumerable.Range(1, longest).ToArray();

            Assert.Equal(
                lengths.SelectMany(length => (int[])[LineWalkProgram.WeightOf(length), LineWalkProgram.ResultBack(length)]).Order(),
                LineWalkProgram.Of(longest, _ => false).Later.FreeNames().Order());
            Assert.Equal(lengths.Select(LineWalkProgram.ResultBack), LineWalkProgram.Of(longest, _ => true).Later.FreeNames().Order());
        }
    }
}
