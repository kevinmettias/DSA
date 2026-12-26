using DSAExperimentation.Operations.Modules.Free;
using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Tests.Operations.Semirings.Rings;
using DSAExperimentation.Values.Numbers.Integers.ArithmeticFunctions;
using Dirichlet = DSAExperimentation.Operations.Modules.Free.CommutativeMonoidAlgebra<int, int,
    DSAExperimentation.Operations.Semirings.Rings.MultiplicativeCommutativeMonoid<DSAExperimentation.Operations.Semirings.Rings.CheckedInteger<int>, int>,
    DSAExperimentation.Operations.Semirings.Rings.CheckedInteger<int>>;

namespace DSAExperimentation.Tests.Values.Numbers.Integers.ArithmeticFunctions;

// A function on the positive whole numbers is a sum over them, and Dirichlet's product of two functions is the product of the
// monoid algebra of the numbers under multiplication.
public sealed class DirichletRingLawTests
{
    [Fact]
    public void ArithmeticFunctions_HoldTheCommutativeRingLaws() => RingLaws.HoldAndCommute<FormalSum<int, int>, Dirichlet>(
        [Dirichlet.Identity, Dirichlet.One, Function((2, 1), (3, 2), (5, 4)), Function((1, 2), (4, 3))]);

    [Fact]
    public void DivisorFunction_IsTheConvolutionOfOneWithOne()
    {
        var divisor = Dirichlet.Multiply(One(12), One(12));

        Assert.All(Enumerable.Range(1, 12), argument =>
            Assert.Equal(Enumerable.Range(1, argument).Count(factor => argument % factor == 0), divisor.Terms[argument]));
    }

    [Fact]
    public void MobiusConvolvedWithOne_IsEpsilonOnTheCheckedRange()
    {
        var mobius = Function([.. Enumerable.Range(1, 8).Select(argument => (Mobius.Value(argument), argument))]);
        var product = Dirichlet.Multiply(mobius, One(8));

        Assert.Equal([1], product.Terms.Keys.Where(argument => argument <= 8));
        Assert.Equal(1, product.Terms[1]);
        Assert.Equal([1, -1, -1, 0], Enumerable.Range(1, 4).Select(Mobius.Value));
    }

    [Fact]
    public void Mobius_OfPrimesWhoseSquareIsPastAnInt_IsMinusOne()
    {
        Assert.Equal(-1, Mobius.Value(int.MaxValue));
        Assert.Equal(-1, Mobius.Value(65_537));
        Assert.Equal(0, Mobius.Value(46_337 * 46_337));
        Assert.Equal(1, Mobius.Value(2 * 1_073_741_789));
    }

    [Fact]
    public void Multiply_ArgumentsPastTheRange_IsRefusedAndNotWrapped() =>
        Assert.Throws<OverflowException>(() => Dirichlet.Multiply(Function((1, 65_536)), Function((1, 65_536))));

    // A function that is given a 0 is the same function as one that leaves it out.
    [Fact]
    public void AFunctionGivenAZero_IsTheOneWithoutIt()
    {
        Assert.Equal(Function((2, 1)), Function((2, 1), (0, 3)));
        Assert.False(Function((2, 1), (0, 3)).Terms.ContainsKey(3));
    }

    private static FormalSum<int, int> One(int limit) => Function([.. Enumerable.Range(1, limit).Select(argument => (1, argument))]);

    private static FormalSum<int, int> Function(params (int Value, int Argument)[] values) => FreeModule<int, int, CheckedInteger<int>>.Sum(values);
}
