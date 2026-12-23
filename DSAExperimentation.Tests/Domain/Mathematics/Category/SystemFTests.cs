using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

// System F type checking: polymorphic identity, type application and rejection of ill-typed terms.
public sealed class SystemFTests
{
    [Fact]
    public void SystemF_TypesPolymorphicIdentityAndInstantiatesIt()
    {
        var typeA = new PolyVariable("A");
        var identity = new PolyTypeAbs("A", new PolyAbs("x", typeA, new PolyVar("x")));
        var typeOfIdentity = SystemF.Infer(new Dictionary<string, PolyType>(), identity);

        Assert.Equal(new PolyForall("A", new PolyArrow(typeA, typeA)), typeOfIdentity);

        var instantiated = new PolyTypeApp(identity, new PolyConstant("Int"));
        Assert.Equal(
            new PolyArrow(new PolyConstant("Int"), new PolyConstant("Int")),
            SystemF.Infer(new Dictionary<string, PolyType>(), instantiated));
    }

    [Fact]
    public void SystemF_RejectsIllTypedApplication()
    {
        var term = new PolyAbs("x", new PolyConstant("A"), new PolyApp(new PolyVar("x"), new PolyVar("x")));

        Assert.Throws<InvalidOperationException>(() =>
            SystemF.Infer(new Dictionary<string, PolyType>(), term));
    }
}
