namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>The componentwise product of two partial orders on one value.</summary>
public interface ICompositeOrder<T, TFirst, TSecond> : IPartialOrder<T>
    where TFirst : struct, IPartialOrder<T>
    where TSecond : struct, IPartialOrder<T>;

/// <summary>A witness requiring both component orders to hold.</summary>
public readonly struct CompositeOrder<T, TFirst, TSecond> : ICompositeOrder<T, TFirst, TSecond>
    where TFirst : struct, IPartialOrder<T>
    where TSecond : struct, IPartialOrder<T>
{
    /// <inheritdoc/>
    public static bool LessThanOrEqual(T left, T right) =>
        TFirst.LessThanOrEqual(left, right) && TSecond.LessThanOrEqual(left, right);
}
