namespace DSAExperimentation.Domain.Mathematics.Algebra.Lattices;

// A complete lattice: every subset has a meet and a join. For finite order-theoretic lattices this is
// represented by the greatest element Top and least element Bottom with the inherited meet/join laws;
// Top is Meet's identity and Bottom is Join's identity, and every pair meets below both and joins above
// them. The order lies in Top, Bottom, Meet and Join, while the iteration engine for monotone maps lives
// in Algorithms/FixedPoints.
/// <summary>A lattice with greatest and least elements, the finite complete-lattice contract.</summary>
/// <typeparam name="Element">The lattice's value type.</typeparam>
public interface ICompleteLattice<Element> : ILattice<Element>
{
    /// <summary>The greatest element, the identity of Meet.</summary>
    static abstract Element Top { get; }

    /// <summary>The least element, the identity of Join.</summary>
    static abstract Element Bottom { get; }
}
