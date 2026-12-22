using DSAExperimentation.Domain.Mathematics.Categories;

namespace DSAExperimentation.Tests.Domain.Mathematics.Categories;

// The finite-set topos has pullbacks of maps into a shared codomain and a two-element subobject
// classifier: the characteristic morphism of subset {0,2} of a three-element set classifies
// exactly {0,2} as true, and its pullback of truth is that subset.
public sealed class FiniteSetToposTests
{
    [Fact]
    public void SubobjectClassifier_ClassifiesSubsets()
    {
        var characteristic = FiniteSetTopos.CharacteristicMorphism(3, [0, 2]);

        Assert.Equal(FiniteSetTopos.SubobjectClassifier, characteristic.TargetSize);
        Assert.Equal([1, 0, 1], Enumerable.Range(0, 3).Select(characteristic.Apply));
        Assert.Equal([0, 2], FiniteSetTopos.SubobjectFromCharacteristic(characteristic));
        Assert.Equal(1, FiniteSetTopos.TruthMorphism.Apply(0));
    }

    [Fact]
    public void Pullback_ContainsExactlyMatchingPairs()
    {
        var left = new FiniteFunction(2, 2, value => value);
        var right = new FiniteFunction(3, 2, value => value == 2 ? 0 : value);
        var pullback = FiniteSetTopos.Pullback(left, right);

        Assert.Equal([(0, 0), (0, 2), (1, 1)], pullback);
        Assert.Equal(6, FiniteSetTopos.Product(2, 3));
        Assert.Equal(1, FiniteSetTopos.TerminalObject);
    }
}
