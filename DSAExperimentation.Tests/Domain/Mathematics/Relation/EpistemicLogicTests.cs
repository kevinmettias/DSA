using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

public sealed class EpistemicLogicTests
{
    [Fact]
    public void EpistemicLogic_EvaluatesS5KnowledgeAndCommonKnowledge()
    {
        bool[][] s5 =
        [
            [true, true, false],
            [true, true, false],
            [false, false, true],
        ];
        bool[] proposition = [true, true, false];

        Assert.True(EpistemicLogic.IsS5(s5));
        Assert.True(EpistemicLogic.Knows(s5, proposition, 0));
        Assert.True(EpistemicLogic.CommonKnowledge(s5, proposition, 0));
        Assert.False(EpistemicLogic.Knows(s5, proposition, 2));
        Assert.False(EpistemicLogic.CommonKnowledge(s5, proposition, 2));
    }
}
