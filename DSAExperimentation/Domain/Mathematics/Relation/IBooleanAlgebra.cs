namespace DSAExperimentation.Domain.Mathematics.Relation;

// A bounded distributive lattice with a complement: Meet has identity Top and Join has identity
// Bottom, Complement is involutive, and every element with its complement joins to Top and meets to
// Bottom. It adds Top, Bottom and Complement to IDistributiveLattice; the lattice and distributivity
// laws are inherited.
// algebra-dimension: a Boolean algebra is also an idempotent commutative ring — Join is +,
// Meet is ·, Complement is 1−x; the ring laws follow from the lattice laws.
/// <summary>A distributive lattice with bottom, top and an involutive complement.</summary>
/// <typeparam name="Element">The Boolean algebra's value type.</typeparam>
public interface IBooleanAlgebra<Element> : IDistributiveLattice<Element>
{
    /// <summary>The greatest element, the identity of Meet.</summary>
    static abstract Element Top { get; }

    /// <summary>The least element, the identity of Join.</summary>
    static abstract Element Bottom { get; }

    /// <summary>The complement of an element.</summary>
    /// <param name="value">The element to complement.</param>
    /// <returns>The element whose meet and join with it are Bottom and Top.</returns>
    static abstract Element Complement(Element value);
}
