using DSAExperimentation.Learning.Index;

namespace DSAExperimentation.Learning.Tests;

// A type's index identity (P1.2): its full name, and a refusal when it has none, since an identity
// the export cannot key on is a defect rather than a blank.
public sealed partial class TypeIdentityTests
{
    [Fact]
    public void Of_IsTheTypesFullName() => Assert.Equal("System.String", TypeIdentity.Of(typeof(string)));

    [Fact]
    public void Of_ATypeWithNoFullName_IsRefused() =>
        Assert.Throws<InvalidOperationException>(() => TypeIdentity.Of(GenericParameter()));

    // List<>'s parameter T: a type the index never lists and never names.
    private static Type GenericParameter() => typeof(List<>).GetGenericArguments()[0];
}
