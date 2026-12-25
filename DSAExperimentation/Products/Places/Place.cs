using System.Diagnostics.CodeAnalysis;

namespace DSAExperimentation.Products.Places;

// A product has parts, and a record's `with` changes one of them. For a part of a part of a part it takes one `with` for
// each level, and the way down is written once for reading and again for changing. Here the way is said once, by how one
// level is read and how it is changed, and a longer way is two shorter ones put together.
//
// Reading and replacing have to belong together, which is three laws: what was put is what is read, putting back what was
// read changes nothing, and of two puts the second is all that counts. They hold for a parameter of a record whose
// constructor stores it as it is, and they pass on to ways put together. Whoever writes a place by hand answers for them.
/// <summary>A part that every value of a type has: how to read it, and how to make the same value with another one.</summary>
/// <typeparam name="TWhole">The type of the value.</typeparam>
/// <typeparam name="TPart">The type of the part.</typeparam>
public sealed class Place<TWhole, TPart>
{
    private readonly Func<TWhole, TPart> _read;
    private readonly Func<TWhole, Func<TPart, TPart>, TWhole> _change;

    /// <summary>Describes a place.</summary>
    /// <param name="read">Reads the part.</param>
    /// <param name="replace">Makes the value with another part and everything else as it was.</param>
    public Place(Func<TWhole, TPart> read, Func<TWhole, TPart, TWhole> replace)
    {
        ArgumentNullException.ThrowIfNull(read);
        ArgumentNullException.ThrowIfNull(replace);
        _read = read;
        _change = (whole, change) => replace(whole, change(read(whole)));
    }

    // Changing goes down once and up once, however many places were put together. Replacing written as reading each level
    // anew would go down once for every level.
    private Place(Func<TWhole, TPart> read, Func<TWhole, Func<TPart, TPart>, TWhole> change) => (_read, _change) = (read, change);

    /// <summary>Reads the part.</summary>
    /// <param name="whole">The value.</param>
    /// <returns>The part of it at this place.</returns>
    public TPart Read(TWhole whole) => _read(whole);

    /// <summary>Makes the value with another part.</summary>
    /// <param name="whole">The value.</param>
    /// <param name="part">The new part.</param>
    /// <returns>A value that differs at this place only.</returns>
    public TWhole Replace(TWhole whole, TPart part) => _change(whole, _ => part);

    /// <summary>Makes the value with another part, and a way to take that back.</summary>
    /// <param name="whole">The value.</param>
    /// <param name="part">The new part.</param>
    /// <param name="undo">Puts the earlier part back into any later value and leaves what changed elsewhere since.</param>
    /// <returns>A value that differs at this place only.</returns>
    public TWhole Replace(TWhole whole, TPart part, out Func<TWhole, TWhole> undo)
    {
        var before = Read(whole);
        undo = later => Replace(later, before);
        return Replace(whole, part);
    }

    /// <summary>Makes the value with its part changed.</summary>
    /// <param name="whole">The value.</param>
    /// <param name="change">What the part becomes.</param>
    /// <returns>A value that differs at this place only.</returns>
    public TWhole Change(TWhole whole, Func<TPart, TPart> change)
    {
        ArgumentNullException.ThrowIfNull(change);
        return _change(whole, change);
    }

    /// <summary>Goes on to a place inside the part.</summary>
    /// <typeparam name="TInner">The type of what is there.</typeparam>
    /// <param name="inner">The place inside the part.</param>
    /// <returns>That place, seen from the whole value.</returns>
    public Place<TWhole, TInner> Then<TInner>(Place<TPart, TInner> inner)
    {
        ArgumentNullException.ThrowIfNull(inner);
        return new(whole => inner.Read(_read(whole)), (whole, change) => _change(whole, part => inner.Change(part, change)));
    }

    /// <summary>Goes on to a place that the part may not have.</summary>
    /// <typeparam name="TInner">The type of what is there.</typeparam>
    /// <param name="inner">The place inside the part.</param>
    /// <returns>That place, seen from the whole value, which may not have it either.</returns>
    public OptionalPlace<TWhole, TInner> Then<TInner>(OptionalPlace<TPart, TInner> inner) => AsOptional().Then(inner);

    /// <summary>Forgets that the part is always there.</summary>
    /// <returns>The same place among those that may be absent.</returns>
    public OptionalPlace<TWhole, TPart> AsOptional() => OptionalPlace<TWhole, TPart>.Changing(
        (TWhole whole, [MaybeNullWhen(false)] out TPart part) =>
        {
            part = _read(whole);
            return true;
        },
        _change);
}
