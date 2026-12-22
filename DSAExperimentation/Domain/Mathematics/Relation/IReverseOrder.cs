namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>The reverse of an order: left ≤ right exactly when the underlying order has right ≤ left.</summary>
/// <typeparam name="T">The ordered value type.</typeparam>
/// <typeparam name="TOrder">The underlying partial order.</typeparam>
public interface IReverseOrder<T, TOrder> : IPartialOrder<T>
    where TOrder : struct, IPartialOrder<T>;

/// <summary>A witness reversing any partial order.</summary>
public readonly struct ReverseOrder<T, TOrder> : IReverseOrder<T, TOrder>
    where TOrder : struct, IPartialOrder<T>
{
    /// <inheritdoc/>
    public static bool LessThanOrEqual(T left, T right) => TOrder.LessThanOrEqual(right, left);
}
