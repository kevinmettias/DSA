using DSAExperimentation.Relations.Graphs.Automata;

namespace DSAExperimentation.Tests.Relations.Graphs.Automata;

public sealed class ChomskyClassTests
{
    [Fact]
    public void ChomskyHierarchy_OrdersTheFourClasses()
    {
        Assert.True(FormalLanguageFacts.IsContainedIn(ChomskyClass.Regular, ChomskyClass.ContextFree));
        Assert.True(FormalLanguageFacts.IsContainedIn(ChomskyClass.ContextFree, ChomskyClass.ContextSensitive));
        Assert.False(FormalLanguageFacts.IsContainedIn(ChomskyClass.ContextSensitive, ChomskyClass.ContextFree));
    }
}
