namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>The lexicographic product of two partial orders: compare the first component, then the second when first components are equivalent.</summary>
public interface ILexicographicOrder<TFirst, TSecond, TFirstOrder, TSecondOrder>
    : IPartialOrder<(TFirst First, TSecond Second)>
    where TFirstOrder : struct, IPartialOrder<TFirst>
    where TSecondOrder : struct, IPartialOrder<TSecond>;

/// <summary>A witness of the lexicographic product of two partial orders.</summary>
public readonly struct LexicographicOrder<TFirst, TSecond, TFirstOrder, TSecondOrder>
    : ILexicographicOrder<TFirst, TSecond, TFirstOrder, TSecondOrder>
    where TFirstOrder : struct, IPartialOrder<TFirst>
    where TSecondOrder : struct, IPartialOrder<TSecond>
{
    /// <inheritdoc/>
    public static bool LessThanOrEqual((TFirst First, TSecond Second) left, (TFirst First, TSecond Second) right)
    {
        if (TFirstOrder.LessThanOrEqual(left.First, right.First)
            && !TFirstOrder.LessThanOrEqual(right.First, left.First))
        {
            return true;
        }

        return TFirstOrder.LessThanOrEqual(left.First, right.First)
            && TFirstOrder.LessThanOrEqual(right.First, left.First)
            && TSecondOrder.LessThanOrEqual(left.Second, right.Second);
    }
}
