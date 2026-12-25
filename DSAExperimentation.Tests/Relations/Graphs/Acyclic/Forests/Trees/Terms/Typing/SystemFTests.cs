using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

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

    [Fact]
    public void Infer_TheTypeArgumentIsFreeElsewhereInTheBody_LeavesThatOccurrenceAlone()
    {
        var typeY = new PolyVariable("Y");
        var environment = new Dictionary<string, PolyType> { ["y"] = typeY };
        var constant = new PolyTypeAbs("X", new PolyAbs("x", new PolyVariable("X"), new PolyVar("y")));

        Assert.Equal(new PolyArrow(typeY, typeY), SystemF.Infer(environment, new PolyTypeApp(constant, typeY)));
    }

    // (forall X. forall Y. X -> Y -> X) @ Y is forall Z. Y -> Z -> Y: the argument's Y must not become the bound one.
    [Fact]
    public void Infer_TheTypeArgumentIsNamedLikeAnInnerBinder_RenamesTheBinder()
    {
        var typeX = new PolyVariable("X");
        var typeY = new PolyVariable("Y");
        var first = new PolyTypeAbs("X", new PolyTypeAbs("Y", new PolyAbs(
            "x", typeX, new PolyAbs("y", typeY, new PolyVar("x")))));

        var instantiated = Assert.IsType<PolyForall>(
            SystemF.Infer(new Dictionary<string, PolyType>(), new PolyTypeApp(first, typeY)));

        var bound = new PolyVariable(instantiated.Variable);
        Assert.NotEqual(typeY, bound);
        Assert.Equal(new PolyArrow(typeY, new PolyArrow(bound, typeY)), instantiated.Body);
    }

    // With x : X, the term ΛX. x is not of type ∀X. X, which would turn x into a value of every type. Its binder is
    // another variable that happens to have the same name.
    [Fact]
    public void Infer_ATypeAbstractionNamedLikeAFreeTypeVariable_DoesNotGeneralizeIt()
    {
        var typeX = new PolyVariable("X");
        var integer = new PolyConstant("Int");
        var environment = new Dictionary<string, PolyType> { ["x"] = typeX };

        Assert.Equal(typeX, SystemF.Infer(
            environment, new PolyTypeApp(new PolyTypeAbs("X", new PolyVar("x")), integer)));
        Assert.Equal(new PolyArrow(integer, typeX), SystemF.Infer(
            environment,
            new PolyTypeApp(new PolyTypeAbs("X", new PolyAbs("y", typeX, new PolyVar("x"))), integer)));
    }

    // λx : X. ΛX. ΛX'. λy : X. λz : X'. y has the type X -> ∀A. ∀B. A -> B -> A.
    [Fact]
    public void Infer_ARenamedTypeAbstraction_KeepsClearOfTheBindersInside()
    {
        var (typeX, prime) = (new PolyVariable("X"), new PolyVariable("X'"));
        var term = new PolyAbs("x", typeX, new PolyTypeAbs("X", new PolyTypeAbs("X'", new PolyAbs(
            "y", typeX, new PolyAbs("z", prime, new PolyVar("y"))))));
        var (first, second) = (new PolyConstant("A"), new PolyConstant("B"));
        var environment = new Dictionary<string, PolyType> { ["x"] = typeX };

        var type = SystemF.Infer(
            environment, new PolyTypeApp(new PolyTypeApp(new PolyApp(term, new PolyVar("x")), first), second));

        Assert.Equal(new PolyArrow(first, new PolyArrow(second, first)), type);
    }

    // ΛX. identity @X, where a variable in scope has a type that mentions another X. The X that identity is applied to
    // belongs to the binder, so it is renamed with it.
    [Fact]
    public void Infer_ARenamedTypeAbstraction_RenamesTheTypeArgumentsInside()
    {
        var integer = new PolyConstant("Int");
        var environment = new Dictionary<string, PolyType> { ["x"] = new PolyVariable("X"), ["identity"] = IdentityType("A") };
        var term = new PolyTypeAbs("X", new PolyTypeApp(new PolyVar("identity"), new PolyVariable("X")));

        Assert.Equal(new PolyArrow(integer, integer), SystemF.Infer(environment, new PolyTypeApp(term, integer)));
    }

    [Fact]
    public void Infer_AnArgumentTypeThatDiffersOnlyInItsBoundName_IsAccepted()
    {
        var integer = new PolyConstant("Int");
        var environment = new Dictionary<string, PolyType>
        {
            ["use"] = new PolyArrow(IdentityType("A"), integer),
            ["identity"] = IdentityType("B"),
            ["constant"] = new PolyForall("B", new PolyArrow(new PolyVariable("B"), new PolyVariable("A"))),
        };

        Assert.Equal(integer, SystemF.Infer(environment, new PolyApp(new PolyVar("use"), new PolyVar("identity"))));
        Assert.Throws<InvalidOperationException>(() =>
            SystemF.Infer(environment, new PolyApp(new PolyVar("use"), new PolyVar("constant"))));
    }

    private static PolyForall IdentityType(string variable) =>
        new(variable, new PolyArrow(new PolyVariable(variable), new PolyVariable(variable)));
}
