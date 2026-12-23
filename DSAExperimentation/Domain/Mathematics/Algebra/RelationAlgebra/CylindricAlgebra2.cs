namespace DSAExperimentation.Domain.Mathematics.Algebra.RelationAlgebra;

/// <summary>The two-variable cylindric Boolean algebra over the four assignments of two Booleans.</summary>
public readonly struct CylindricAlgebra2 : ICylindricAlgebra<int>
{
    /// <inheritdoc/>
    public static int Top => 0b1111;

    /// <inheritdoc/>
    public static int Bottom => 0;

    /// <inheritdoc/>
    public static int Meet(int left, int right) => left & right;

    /// <inheritdoc/>
    public static int Join(int left, int right) => left | right;

    /// <inheritdoc/>
    public static int Complement(int value) => (~value) & Top;

    /// <inheritdoc/>
    public static int Exists(int variable, int value)
    {
        var result = 0;

        for (var assignment = 0; assignment < 4; assignment++)
        {
            if ((value & (1 << assignment)) == 0)
            {
                continue;
            }

            var variableZero = assignment & 1;
            var variableOne = (assignment >> 1) & 1;

            for (var other = 0; other < 4; other++)
            {
                var otherZero = other & 1;
                var otherOne = (other >> 1) & 1;
                var same = variable == 0
                    ? variableOne == otherOne
                    : variableZero == otherZero;

                if (same)
                {
                    result |= 1 << other;
                }
            }
        }

        return result;
    }
}
