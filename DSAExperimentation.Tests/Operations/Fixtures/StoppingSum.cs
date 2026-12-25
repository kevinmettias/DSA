using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Tests.Operations.Fixtures;

// A sum that stops at 100 and at -100. It has the operations and not the law: (90 + 90) - 90 is 10, and 90 + (90 - 90)
// is 90. So it may claim no more than the operations.
internal readonly struct StoppingSum : IUnitalMagma<long>, ISemiringOperations<long>
{
    private const long Limit = 100;

    public static long Identity => 0;

    public static long Zero => 0;

    public static long One => 1;

    public static long Combine(long left, long right) => Math.Clamp(left + right, -Limit, Limit);

    public static long Add(long left, long right) => Combine(left, right);

    public static long Multiply(long left, long right) => Math.Clamp(left * right, -Limit, Limit);
}
