using System.Diagnostics.CodeAnalysis;

namespace DSAExperimentation.Products.Places;

// A value that is one of several cases has the parts of its own case only. So a place in it can be absent, and its type
// says so: there is no Read, only TryRead. Replacing at an absent place changes nothing, and then the law that what was put
// is what is read speaks only of values that have the place. The other two laws hold as they are.
/// <summary>A part that a value of a type may have: how to read it when it is there, and how to replace it then.</summary>
/// <typeparam name="TWhole">The type of the value.</typeparam>
/// <typeparam name="TPart">The type of the part.</typeparam>
public sealed class OptionalPlace<TWhole, TPart>
{
    private readonly TryReading _tryRead;
    private readonly Func<TWhole, Func<TPart, TPart>, TWhole> _change;

    /// <summary>Describes a place.</summary>
    /// <param name="tryRead">Reads the part and says whether it is there.</param>
    /// <param name="replace">Makes the value with another part. It is asked only for a value that has the part.</param>
    public OptionalPlace(TryReading tryRead, Func<TWhole, TPart, TWhole> replace)
    {
        ArgumentNullException.ThrowIfNull(tryRead);
        ArgumentNullException.ThrowIfNull(replace);
        _tryRead = tryRead;
        _change = (whole, change) => tryRead(whole, out var part) ? replace(whole, change(part)) : whole;
    }

    private OptionalPlace(TryReading tryRead, Func<TWhole, Func<TPart, TPart>, TWhole> change) =>
        (_tryRead, _change) = (tryRead, change);

    /// <summary>Reads a part that may be absent.</summary>
    /// <param name="whole">The value.</param>
    /// <param name="part">The part, when it is there.</param>
    /// <returns>True when the value has the part.</returns>
    public delegate bool TryReading(TWhole whole, [MaybeNullWhen(false)] out TPart part);

    /// <summary>Reads the part, if the value has it.</summary>
    /// <param name="whole">The value.</param>
    /// <param name="part">The part of it at this place, when it is there.</param>
    /// <returns>True when the value has the part.</returns>
    public bool TryRead(TWhole whole, [MaybeNullWhen(false)] out TPart part) => _tryRead(whole, out part);

    /// <summary>Makes the value with another part, if it has one here.</summary>
    /// <param name="whole">The value.</param>
    /// <param name="part">The new part.</param>
    /// <returns>A value that differs at this place only, or an equal one when the place is absent.</returns>
    public TWhole Replace(TWhole whole, TPart part) => _change(whole, _ => part);

    /// <summary>Makes the value with another part, if it has one here, and a way to take that back.</summary>
    /// <param name="whole">The value.</param>
    /// <param name="part">The new part.</param>
    /// <param name="undo">Puts the earlier part back into any later value and leaves what changed elsewhere since.</param>
    /// <returns>A value that differs at this place only, or an equal one when the place is absent.</returns>
    public TWhole Replace(TWhole whole, TPart part, out Func<TWhole, TWhole> undo)
    {
        undo = _tryRead(whole, out var before) ? later => Replace(later, before) : later => later;
        return Replace(whole, part);
    }

    /// <summary>Makes the value with its part changed, if it has one here.</summary>
    /// <param name="whole">The value.</param>
    /// <param name="change">What the part becomes.</param>
    /// <returns>A value that differs at this place only, or an equal one when the place is absent.</returns>
    public TWhole Change(TWhole whole, Func<TPart, TPart> change)
    {
        ArgumentNullException.ThrowIfNull(change);
        return _change(whole, change);
    }

    // For a place whose change is known as a whole. It has to leave a value without the place as it is.
    internal static OptionalPlace<TWhole, TPart> Changing(TryReading tryRead, Func<TWhole, Func<TPart, TPart>, TWhole> change) =>
        new(tryRead, change);

    /// <summary>Goes on to a place inside the part.</summary>
    /// <typeparam name="TInner">The type of what is there.</typeparam>
    /// <param name="inner">The place inside the part.</param>
    /// <returns>That place, seen from the whole value.</returns>
    public OptionalPlace<TWhole, TInner> Then<TInner>(Place<TPart, TInner> inner)
    {
        ArgumentNullException.ThrowIfNull(inner);
        return Then(inner.AsOptional());
    }

    /// <summary>Goes on to a place that the part may not have.</summary>
    /// <typeparam name="TInner">The type of what is there.</typeparam>
    /// <param name="inner">The place inside the part.</param>
    /// <returns>That place, seen from the whole value. It is there when both are.</returns>
    public OptionalPlace<TWhole, TInner> Then<TInner>(OptionalPlace<TPart, TInner> inner)
    {
        ArgumentNullException.ThrowIfNull(inner);
        return OptionalPlace<TWhole, TInner>.Changing(
            (TWhole whole, [MaybeNullWhen(false)] out TInner found) =>
            {
                found = default;
                return _tryRead(whole, out var part) && inner.TryRead(part, out found);
            },
            (whole, change) => _change(whole, part => inner.Change(part, change)));
    }
}
