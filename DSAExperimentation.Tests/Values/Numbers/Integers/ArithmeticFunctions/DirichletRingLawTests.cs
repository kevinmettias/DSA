using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Values.Numbers.Integers.ArithmeticFunctions;

namespace DSAExperimentation.Tests.Values.Numbers.Integers.ArithmeticFunctions;

// Arithmetic functions over the integer ring: pointwise addition and Dirichlet convolution satisfy
// the commutative-ring laws, the divisor function is 1 * 1, and the Mobius function satisfies
// mu * 1 = epsilon. The finite support keeps every law check exhaustive.
public sealed class DirichletRingLawTests
{
    private static readonly ArithmeticFunction<int, IntRing>[] Sample =
    [
        ArithmeticFunctionRing<int, IntRing>.Identity,
        ArithmeticFunctionRing<int, IntRing>.One,
        new ArithmeticFunction<int, IntRing>([new(1, 2), new(2, 3), new(4, 5)]),
        new ArithmeticFunction<int, IntRing>([new(2, 1), new(3, 4)]),
    ];

    [Fact]
    public void ArithmeticFunctions_HoldTheCommutativeRingLaws()
    {
        foreach (var left in Sample)
        {
            Assert.Equal(left, ArithmeticFunctionRing<int, IntRing>.Combine(left, ArithmeticFunctionRing<int, IntRing>.Identity));
            Assert.Equal(left, ArithmeticFunctionRing<int, IntRing>.Multiply(left, ArithmeticFunctionRing<int, IntRing>.One));
            Assert.Equal(ArithmeticFunctionRing<int, IntRing>.Identity, ArithmeticFunctionRing<int, IntRing>.Combine(left, ArithmeticFunctionRing<int, IntRing>.Invert(left)));

            foreach (var right in Sample)
            {
                Assert.Equal(ArithmeticFunctionRing<int, IntRing>.Combine(left, right), ArithmeticFunctionRing<int, IntRing>.Combine(right, left));
                Assert.Equal(ArithmeticFunctionRing<int, IntRing>.Multiply(left, right), ArithmeticFunctionRing<int, IntRing>.Multiply(right, left));

                foreach (var third in Sample)
                {
                    Assert.Equal(
                        ArithmeticFunctionRing<int, IntRing>.Combine(ArithmeticFunctionRing<int, IntRing>.Combine(left, right), third),
                        ArithmeticFunctionRing<int, IntRing>.Combine(left, ArithmeticFunctionRing<int, IntRing>.Combine(right, third)));
                    Assert.Equal(
                        ArithmeticFunctionRing<int, IntRing>.Multiply(ArithmeticFunctionRing<int, IntRing>.Multiply(left, right), third),
                        ArithmeticFunctionRing<int, IntRing>.Multiply(left, ArithmeticFunctionRing<int, IntRing>.Multiply(right, third)));
                    Assert.Equal(
                        ArithmeticFunctionRing<int, IntRing>.Multiply(left, ArithmeticFunctionRing<int, IntRing>.Combine(right, third)),
                        ArithmeticFunctionRing<int, IntRing>.Combine(ArithmeticFunctionRing<int, IntRing>.Multiply(left, right), ArithmeticFunctionRing<int, IntRing>.Multiply(left, third)));
                }
            }
        }
    }

    [Fact]
    public void DivisorFunction_IsTheConvolutionOfOneWithOne()
    {
        var divisor = ArithmeticFunctionRing<int, IntRing>.Multiply(ConstantFunction(1, 4), ConstantFunction(1, 4));

        Assert.Equal(1, Value(divisor, 1));
        Assert.Equal(2, Value(divisor, 2));
        Assert.Equal(2, Value(divisor, 3));
        Assert.Equal(3, Value(divisor, 4));
    }

    [Fact]
    public void MobiusConvolvedWithOne_IsEpsilonOnTheCheckedRange()
    {
        var mobius = new ArithmeticFunction<int, IntRing>(
            Enumerable.Range(1, 8).Select(argument => new KeyValuePair<int, int>(argument, Mobius.Value(argument))));
        var product = ArithmeticFunctionRing<int, IntRing>.Multiply(mobius, ConstantFunction(1, 8));

        for (var argument = 1; argument <= 8; argument++)
        {
            Assert.Equal(argument == 1 ? 1 : 0, Value(product, argument));
        }

        Assert.Equal([1, -1, -1, 0], Enumerable.Range(1, 4).Select(Mobius.Value).ToArray());
    }

    private static ArithmeticFunction<int, IntRing> ConstantFunction(int value, int limit) =>
        new(Enumerable.Range(1, limit).Select(argument => new KeyValuePair<int, int>(argument, value)));

    private static int Value(ArithmeticFunction<int, IntRing> function, int argument) =>
        function.TryGet(argument, out var value) ? value : 0;

    private readonly struct IntRing : ICommutativeRing<int>
    {
        public static int Identity => 0;

        public static int One => 1;

        public static int Combine(int left, int right) => left + right;

        public static int Invert(int value) => -value;

        public static int Multiply(int left, int right) => left * right;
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
    public void Multiply_ArgumentsPastTheRange_IsRefusedAndNotWrapped()
    {
        var far = new ArithmeticFunction<int, IntRing>([new(65_536, 1)]);

        Assert.Throws<OverflowException>(() => ArithmeticFunctionRing<int, IntRing>.Multiply(far, far));
    }

    // A function that stores a 0 is the same function as one that leaves it out.
    [Fact]
    public void Combine_AFunctionThatStoresAZero_StillHasTheZeroFunctionAsIdentity()
    {
        var stored = new ArithmeticFunction<int, IntRing>([new(1, 2), new(3, 0)]);

        Assert.Equal(stored, ArithmeticFunctionRing<int, IntRing>.Multiply(stored, ArithmeticFunctionRing<int, IntRing>.One));
        Assert.Equal(new ArithmeticFunction<int, IntRing>([new(1, 2)]), stored);
        Assert.False(stored.TryGet(3, out _));
    }
}
