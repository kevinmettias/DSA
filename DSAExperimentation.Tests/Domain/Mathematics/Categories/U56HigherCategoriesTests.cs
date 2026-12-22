using DSAExperimentation.Domain.Mathematics.Categories;

namespace DSAExperimentation.Tests.Domain.Mathematics.Categories;

// U56: strict 2-category interchange, the weak Z2-cocycle bicategory and its pentagonator,
// the monoidal-category-as-one-object-bicategory correspondence, and the square double category.
public sealed class U56HigherCategoriesTests
{
    [Fact]
    public void StrictTwoCategory_InterchangeLawHolds()
    {
        var alpha = new MonotoneCell(0, 1);
        var beta = new MonotoneCell(1, 2);
        var gamma = new MonotoneCell(0, 1);
        var delta = new MonotoneCell(1, 2);

        var left = NaturalNumberTwoCategory.HorizontalCompose(
            NaturalNumberTwoCategory.VerticalCompose(beta, alpha),
            NaturalNumberTwoCategory.VerticalCompose(delta, gamma));
        var right = NaturalNumberTwoCategory.VerticalCompose(
            NaturalNumberTwoCategory.HorizontalCompose(beta, delta),
            NaturalNumberTwoCategory.HorizontalCompose(alpha, gamma));

        Assert.Equal(left, right);
        Assert.Equal(new MonotoneCell(0, 4), left);
    }

    [Fact]
    public void Bicategory_PentagonatorCoherenceHoldsForZ2Cocycle()
    {
        Assert.True(BicategoryLaws.SatisfiesLaws<Z2CocycleBicategory, OneObject, int, Z2TwoCell>([0, 1]));
        Assert.Equal(1, Z2CocycleBicategory.Associator(1, 1, 1).Parity);
    }

    [Fact]
    public void MonoidalCategoryAsOneObjectBicategory_PreservesTensorAndCoherence()
    {
        var comparer = new FiniteFunctionComparer();

        Assert.True(BicategoryLaws.SatisfiesLaws<
            MonoidalCategoryAsBicategory<FiniteSetCategory, int, FiniteFunction>,
            OneObject,
            int,
            FiniteFunction>([1, 2, 3], comparer));
        Assert.Equal(6, MonoidalCategoryAsBicategory<FiniteSetCategory, int, FiniteFunction>.ComposeOne(2, 3));
        Assert.Equal(1, MonoidalCategoryAsBicategory<FiniteSetCategory, int, FiniteFunction>.OneIdentity(default));
    }

    [Fact]
    public void DoubleCategory_HorizontalAndVerticalCompositionsAgree()
    {
        var translation = new FiniteFunction(3, 3, element => (element + 1) % 3);
        var reflection = new FiniteFunction(3, 3, element => (2 * element) % 3);
        var identity = FiniteFunctionDoubleCategory.HorizontalIdentity(3);
        var composed = FiniteSetCategory.Compose(translation, reflection);
        var inverseTranslation = new FiniteFunction(3, 3, element => (element + 2) % 3);

        var topLeft = FiniteFunctionDoubleCategory.Square(reflection, translation, identity, composed);
        var topRight = FiniteFunctionDoubleCategory.Square(composed, identity, composed, identity);
        var bottomLeft = FiniteFunctionDoubleCategory.Square(translation, identity, identity, inverseTranslation);
        var bottomRight = FiniteFunctionDoubleCategory.Square(identity, translation, inverseTranslation, identity);

        var horizontalTop = FiniteFunctionDoubleCategory.HorizontalCellCompose(topLeft, topRight);
        var horizontalBottom = FiniteFunctionDoubleCategory.HorizontalCellCompose(bottomLeft, bottomRight);
        var verticalAfterHorizontal = FiniteFunctionDoubleCategory.VerticalCellCompose(horizontalTop, horizontalBottom);

        var verticalLeft = FiniteFunctionDoubleCategory.VerticalCellCompose(topLeft, bottomLeft);
        var verticalRight = FiniteFunctionDoubleCategory.VerticalCellCompose(topRight, bottomRight);
        var horizontalAfterVertical = FiniteFunctionDoubleCategory.HorizontalCellCompose(verticalLeft, verticalRight);

        Assert.True(FiniteFunctionDoubleCategory.SameSquare(verticalAfterHorizontal, horizontalAfterVertical));
        Assert.True(FiniteFunctionDoubleCategory.SameFunction(translation, FiniteFunctionDoubleCategory.CellTop(verticalAfterHorizontal)));
        Assert.Equal(1, FiniteFunctionDoubleCategory.CellTop(verticalAfterHorizontal).Apply(0));
    }

    private sealed class FiniteFunctionComparer : IEqualityComparer<FiniteFunction>
    {
        public bool Equals(FiniteFunction? left, FiniteFunction? right)
        {
            if (left is null || right is null)
            {
                return ReferenceEquals(left, right);
            }

            return FiniteFunctionDoubleCategory.SameFunction(left, right);
        }

        public int GetHashCode(FiniteFunction obj) => HashCode.Combine(obj.SourceSize, obj.TargetSize);
    }
}