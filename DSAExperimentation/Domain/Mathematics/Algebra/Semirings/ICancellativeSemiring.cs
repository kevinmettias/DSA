namespace DSAExperimentation.Domain.Mathematics.Algebra.Semirings;

// A semiring in which a step can be taken back: if a and b extended by the same step give the same result, and that
// result is not Zero, then a and b were equal. The same holds for a step put in front. Two different values therefore
// stay different however they are extended, unless both end at Zero, and a decision that rests on them being different
// stays right.
//
// Min-plus has it, because a sum that is not Zero is exact: x + c = y + c gives x = y. Or-and has it, because only true
// can come out as true. Max-min does not: paths of width 3 and 2 are both of width 1 after a step of width 1. An exact
// semiring can therefore lack it, and rounding always loses it.
// It adds only the law, as ISelectiveSemiring does.
/// <summary>A semiring whose Multiply keeps different values different, unless the result is Zero.</summary>
/// <typeparam name="Element">The value combined.</typeparam>
public interface ICancellativeSemiring<Element> : ISemiring<Element>;
