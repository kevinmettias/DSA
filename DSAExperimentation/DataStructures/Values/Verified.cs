namespace DSAExperimentation.DataStructures.Values;

// A value that has passed a property's check, with the check recorded in its type (program Y, proof F). It is one
// of the five ways a guarantee is obtained: checked once and kept, as against checked on every use, established
// by construction, maintained through every change, or promised.
//
// There is no public constructor, so the only way in is through the check. What a struct cannot refuse is its
// default, whose value is the value type's own default and may well not have the property - an empty array is
// sorted, but zero is not positive - so Value on a default instance throws rather than handing back a value the
// type would be vouching for falsely. A struct it is anyway, because the witnesses that consume such values take
// them as struct type arguments.
//
// It verifies and does not copy. For a value type that is the whole story; for an array or a list the caller
// still holds a reference and can write through it afterwards, and no C# type can prevent that. A guarantee over
// data the caller can still change must therefore be held by a type that owns or copies its data - which is what
// SortedRun does and this cannot.
/// <summary>A value whose property has been checked, carrying that check in its type.</summary>
/// <typeparam name="TValue">The value type.</typeparam>
/// <typeparam name="TProperty">The property that was checked.</typeparam>
public readonly struct Verified<TValue, TProperty>
    where TProperty : struct, IValueProperty<TValue>
{
    private readonly TValue? _value;
    private readonly bool _checked;

    private Verified(TValue value)
    {
        _value = value;
        _checked = true;
    }

    /// <summary>The value, which has the property.</summary>
    /// <exception cref="InvalidOperationException">This is a default instance, which was never checked.</exception>
    public TValue Value => _checked
        ? _value!
        : throw new InvalidOperationException(
            $"A default Verified carries no checked value, so nothing here holds that {TProperty.Statement}.");

    /// <summary>Whether this instance carries a checked value at all.</summary>
    public bool IsChecked => _checked;

    /// <summary>Checks a value against the property, refusing it when the property does not hold.</summary>
    /// <param name="value">The value to check.</param>
    /// <returns>The value with its check recorded.</returns>
    /// <exception cref="ArgumentException">The property does not hold of the value.</exception>
    public static Verified<TValue, TProperty> Of(TValue value) =>
        TryOf(value, out var verified)
            ? verified
            : throw new ArgumentException($"The value does not hold that {TProperty.Statement}.", nameof(value));

    /// <summary>Checks a value against the property, reporting rather than throwing when it does not hold.</summary>
    /// <param name="value">The value to check.</param>
    /// <param name="verified">The value with its check recorded, or a default instance.</param>
    /// <returns>Whether the property holds of the value.</returns>
    public static bool TryOf(TValue value, out Verified<TValue, TProperty> verified)
    {
        if (!TProperty.Holds(value))
        {
            verified = default;
            return false;
        }

        verified = new Verified<TValue, TProperty>(value);
        return true;
    }
}
