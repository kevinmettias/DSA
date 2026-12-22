namespace DSAExperimentation.Domain.Mathematics.Algebra.Grothendieck;

// The Grothendieck group of a commutative monoid: formal differences a - b, with addition adding
// positive and negative parts and inversion swapping them. Its universal property is a documented law:
// every monoid homomorphism into an abelian group factors uniquely through the completion, sending
// the class of a - b to f(a) - f(b). The interface is the contract marker; GrothendieckGroup below is
// the IAbelianGroup witness and EulerCharacteristic is the finite chain-complex K_0 witness.
/// <summary>The universal abelian group completion of a commutative monoid.</summary>
/// <typeparam name="TMonoid">The commutative monoid witness being completed.</typeparam>
public interface IGrothendieckGroup<TMonoid>;
