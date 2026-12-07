using DSAExperimentation.Domain.Computing.Paths;

namespace DSAExperimentation.Tests.Domain.Computing.Paths;

// Java package names are a domain name written root first: a subpackage lies inside its package, a
// package whose name only begins the same way does not, and the domain-name reading of the same text
// gives the opposite answer.
public sealed partial class JavaPackageNamesTests
{
    [Fact]
    public void Notation_IsDotsRootFirst()
    {
        Assert.Equal('.', JavaPackageNames.Separator);
        Assert.True(JavaPackageNames.IsRootFirst);
    }

    [Theory]
    [InlineData("com.example", "com.example.app", true)]
    [InlineData("com", "com.example.app.ui", true)]
    [InlineData("com.example", "com.examples", false)]
    [InlineData("com.example", "com.example", false)]
    [InlineData("com.example.app", "com.example", false)]
    public void HasInside_IsASubpackage(string package, string name, bool expected) =>
        Assert.Equal(expected, new NamePath<JavaPackageNames>(package).HasInside(name));

    [Fact]
    public void HasInside_ReadsTheOtherWayFromADomainName()
    {
        Assert.True(new NamePath<JavaPackageNames>("com.example").HasInside("com.example.app"));
        Assert.False(new NamePath<DomainNames>("com.example").HasInside("com.example.app"));
        Assert.True(new NamePath<DomainNames>("example.com").HasInside("app.example.com"));
    }
}
