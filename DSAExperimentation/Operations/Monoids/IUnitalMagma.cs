namespace DSAExperimentation.Operations.Monoids;

// The value to begin with, and to answer with when there is nothing to combine. That it leaves every other value as it
// is, exactly, is the only promise here.
/// <summary>A way to combine two values, with a value that changes nothing.</summary>
/// <typeparam name="Element">The value combined.</typeparam>
public interface IUnitalMagma<Element> : IMagma<Element>
{
    /// <summary>The element that, combined with any element on either side, gives back that element.</summary>
    static abstract Element Identity { get; }
}
