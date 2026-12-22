using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Modules;

// A module over a scalar ring: an abelian group (Identity zero, Combine addition, Invert negation)
// with a scalar action Scale. The laws are the action's own: it distributes over element addition,
// distributes over scalar addition, respects scalar multiplication as multiplication of actions, and
// sends an element by the scalar one to itself and by the scalar zero to the additive identity. The
// scalar ring's operations are what the witness's TScalar denotes; the interface states the action's
// laws without fixing one scalar representation, and the law suites hold each witness to them.
/// <summary>An abelian group with an associative, distributing scalar action.</summary>
/// <typeparam name="Element">The module's element type.</typeparam>
/// <typeparam name="Scalar">The scalar ring's value type.</typeparam>
public interface IModule<Element, Scalar> : IAbelianGroup<Element>
{
    /// <summary>Multiplies an element by a scalar from the scalar ring.</summary>
    /// <param name="value">The element acted on.</param>
    /// <param name="scalar">The scalar acting on it.</param>
    /// <returns>The scaled element.</returns>
    static abstract Element Scale(Element value, Scalar scalar);
}
