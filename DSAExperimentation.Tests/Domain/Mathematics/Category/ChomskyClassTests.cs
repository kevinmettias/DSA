using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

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
