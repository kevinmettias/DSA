using DSAExperimentation.Domain.Mathematics.Categories;

namespace DSAExperimentation.Tests.Domain.Mathematics.Categories;

// OptionMonad<Option<int>, int> satisfies the left identity, right identity and associativity
// monad laws on Some and None; FiniteSetCategory's tensor is a functor with unit 1 (pointwise
// functoriality on finite functions).
public sealed class MonadLawTests
{
    private static readonly Func<int, Option<int>> First = value => Option<int>.Some(value + 1);
    private static readonly Func<int, Option<int>> Second = value => Option<int>.Some(value * 2);

    [Fact]
    public void OptionMonad_SatisfiesTheThreeMonadLaws()
    {
        var some = Option<int>.Some(3);
        var none = Option<int>.None;

        Assert.Equal(First(3), OptionMonad<int>.Bind(OptionMonad<int>.Return(3), First));
        Assert.Equal(some, OptionMonad<int>.Bind(some, OptionMonad<int>.Return));
        Assert.Equal(none, OptionMonad<int>.Bind(none, OptionMonad<int>.Return));
        Assert.Equal(
            OptionMonad<int>.Bind(OptionMonad<int>.Bind(some, First), Second),
            OptionMonad<int>.Bind(some, value => OptionMonad<int>.Bind(First(value), Second)));
        Assert.Equal(none, OptionMonad<int>.Bind(OptionMonad<int>.Bind(none, First), Second));
    }

    [Fact]
    public void FiniteSetCategory_TensorIsFunctorial()
    {
        var first = new FiniteFunction(2, 3, value => value == 0 ? 2 : 0);
        var second = new FiniteFunction(3, 2, value => value == 0 ? 1 : 0);
        var third = new FiniteFunction(2, 2, value => 1 - value);
        var fourth = new FiniteFunction(2, 3, value => value + 1);

        var composed = FiniteSetCategory.TensorMorphism(
            FiniteSetCategory.Compose(second, first),
            FiniteSetCategory.Compose(fourth, third));
        var tensorThenCompose = FiniteSetCategory.Compose(
            FiniteSetCategory.TensorMorphism(second, fourth),
            FiniteSetCategory.TensorMorphism(first, third));

        Assert.Equal(composed.SourceSize, tensorThenCompose.SourceSize);
        Assert.Equal(composed.TargetSize, tensorThenCompose.TargetSize);

        for (var input = 0; input < composed.SourceSize; input++)
        {
            Assert.Equal(composed.Apply(input), tensorThenCompose.Apply(input));
        }

        Assert.Equal(1, FiniteSetCategory.Unit);
    }
}
