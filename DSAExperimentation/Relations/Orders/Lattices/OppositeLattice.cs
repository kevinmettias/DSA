namespace DSAExperimentation.Relations.Orders.Lattices;

// Whatever is shown for every complete lattice holds here too, and read in the lattice itself it is the dual statement:
// the least fixed point here is the greatest one there.
/// <summary>A complete lattice read upside down.</summary>
/// <typeparam name="Element">The elements.</typeparam>
/// <typeparam name="TLattice">The lattice.</typeparam>
public readonly struct OppositeLattice<Element, TLattice> : ICompleteLattice<Element>
    where TLattice : struct, ICompleteLattice<Element>
{
    /// <inheritdoc/>
    public static Element Top => TLattice.Bottom;

    /// <inheritdoc/>
    public static Element Bottom => TLattice.Top;

    /// <inheritdoc/>
    public static Element Meet(Element left, Element right) => TLattice.Join(left, right);

    /// <inheritdoc/>
    public static Element Join(Element left, Element right) => TLattice.Meet(left, right);
}
