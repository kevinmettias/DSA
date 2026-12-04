using DSAExperimentation.Learning.Index;

namespace DSAExperimentation.Learning.Tests;

// A strategy's index identity (P1.2): its solution type's full name and its method, joined by a dot.
public sealed partial class StrategyIdentityTests
{
    [Fact]
    public void Of_JoinsTheSolutionTypeAndMethod() =>
        Assert.Equal("System.String.Length", StrategyIdentity.Of(typeof(string), "Length"));
}
