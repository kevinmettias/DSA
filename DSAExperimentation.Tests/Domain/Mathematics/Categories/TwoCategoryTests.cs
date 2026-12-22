using DSAExperimentation.Domain.Mathematics.Categories;

namespace DSAExperimentation.Tests.Domain.Mathematics.Categories;

// In the locally posetal 2-category of natural numbers, 1-morphisms compose by addition, 2-cells
// n⇒m exist for n≤m, vertical identities and composition hold, and vertical/horizontal
// composition satisfy the interchange law on all small 2-cells.
public sealed class TwoCategoryTests
{
    [Fact]
    public void VerticalAndHorizontalComposition_SatisfyInterchange()
    {
        MonotoneCell[] cells = [];

        for (var source = 0; source <= 2; source++)
        {
            for (var target = source; target <= 2; target++)
            {
                cells = [.. cells, new MonotoneCell(source, target)];
            }
        }

        foreach (var first in cells)
        {
            Assert.Equal(first, NaturalNumberTwoCategory.VerticalCompose(
                first, NaturalNumberTwoCategory.TwoIdentity(first.Source)));
            Assert.Equal(first, NaturalNumberTwoCategory.VerticalCompose(
                NaturalNumberTwoCategory.TwoIdentity(first.Target), first));

            foreach (var second in cells)
            {
                if (first.Target != second.Source)
                {
                    continue;
                }

                var vertical = NaturalNumberTwoCategory.VerticalCompose(second, first);
                Assert.Equal(first.Source, vertical.Source);
                Assert.Equal(second.Target, vertical.Target);

                foreach (var third in cells)
                {
                    if (second.Target != third.Source)
                    {
                        continue;
                    }

                    var leftAssociative = NaturalNumberTwoCategory.VerticalCompose(
                        third,
                        NaturalNumberTwoCategory.VerticalCompose(second, first));
                    var rightAssociative = NaturalNumberTwoCategory.VerticalCompose(
                        NaturalNumberTwoCategory.VerticalCompose(third, second),
                        first);
                    Assert.Equal(leftAssociative, rightAssociative);
                }
            }
        }

        var alpha = new MonotoneCell(0, 1);
        var beta = new MonotoneCell(1, 2);
        var gamma = new MonotoneCell(0, 1);
        var delta = new MonotoneCell(1, 2);

        var interchangeLeft = NaturalNumberTwoCategory.HorizontalCompose(
            NaturalNumberTwoCategory.VerticalCompose(beta, alpha),
            NaturalNumberTwoCategory.VerticalCompose(delta, gamma));
        var interchangeRight = NaturalNumberTwoCategory.VerticalCompose(
            NaturalNumberTwoCategory.HorizontalCompose(beta, delta),
            NaturalNumberTwoCategory.HorizontalCompose(alpha, gamma));
        Assert.Equal(interchangeLeft, interchangeRight);
    }

    [Fact]
    public void OneMorphismComposition_IsAssociativeWithIdentity()
    {
        Assert.Equal(0, NaturalNumberTwoCategory.OneIdentity(0));
        Assert.Equal(5, NaturalNumberTwoCategory.ComposeOne(2, 3));
        Assert.Equal(
            NaturalNumberTwoCategory.ComposeOne(1, NaturalNumberTwoCategory.ComposeOne(2, 3)),
            NaturalNumberTwoCategory.ComposeOne(NaturalNumberTwoCategory.ComposeOne(1, 2), 3));
    }
}
