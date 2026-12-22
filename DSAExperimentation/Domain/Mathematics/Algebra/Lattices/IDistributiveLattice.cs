namespace DSAExperimentation.Domain.Mathematics.Algebra.Lattices;

// A lattice where meet distributes over join and join over meet. It adds only those two laws to
// ILattice and no member.
/// <summary>A lattice in which meet and join distribute over each other.</summary>
/// <typeparam name="Element">The lattice's value type.</typeparam>
public interface IDistributiveLattice<Element> : ILattice<Element>;
