namespace DSAExperimentation.Domain.Mathematics.Algebra.RelationAlgebra;

/// <summary>The relation algebra on the three-element carrier {0,1,2} encoded as a nine-bit mask.</summary>
public readonly struct FiniteRelationAlgebra3 : IRelationAlgebra<uint>
{
    private const int CarrierSize = 3;
    private const uint FullMask = (1u << (CarrierSize * CarrierSize)) - 1u;

    /// <inheritdoc/>
    public static uint Identity => (1u << 0) | (1u << 4) | (1u << 8);

    /// <inheritdoc/>
    public static uint Compose(uint left, uint right)
    {
        uint result = 0;

        for (var x = 0; x < CarrierSize; x++)
        {
            for (var y = 0; y < CarrierSize; y++)
            {
                if ((left & Bit(x, y)) == 0)
                {
                    continue;
                }

                for (var z = 0; z < CarrierSize; z++)
                {
                    if ((right & Bit(y, z)) != 0)
                    {
                        result |= Bit(x, z);
                    }
                }
            }
        }

        return result;
    }

    /// <inheritdoc/>
    public static uint Converse(uint value)
    {
        uint result = 0;

        for (var x = 0; x < CarrierSize; x++)
        {
            for (var y = 0; y < CarrierSize; y++)
            {
                if ((value & Bit(x, y)) != 0)
                {
                    result |= Bit(y, x);
                }
            }
        }

        return result;
    }

    /// <inheritdoc/>
    public static uint Union(uint left, uint right) => left | right;

    /// <inheritdoc/>
    public static uint Intersect(uint left, uint right) => left & right;

    /// <inheritdoc/>
    public static uint Complement(uint value) => (~value) & FullMask;

    private static uint Bit(int x, int y) => 1u << ((x * CarrierSize) + y);
}
