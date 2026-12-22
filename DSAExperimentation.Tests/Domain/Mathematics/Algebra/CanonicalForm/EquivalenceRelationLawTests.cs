using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;
using DSAExperimentation.Domain.Mathematics.Algebra.CanonicalForm;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.CanonicalForm;

// The review's symmetry capabilities as laws (the architecture review of 2026-12-04, its Domain
// passage): a permutation equivalence is an equivalence relation - reflexive, symmetric and
// transitive - and the conjugate one agrees with both canonical-form strategies, which must return
// the same representative for every member of a class. The sample is twenty seeded permutations of
// degree five, plus the identity, so triples exercise transitive chains rather than only pairs.
public sealed partial class EquivalenceRelationLawTests
{
    private const int Degree = 5;

    private const int SampleCount = 20;

    private static readonly Lazy<IReadOnlyList<Permutation>> Sample = new(SamplePermutations);

    [Fact]
    public void EveryRelation_HoldsTheEquivalenceLaws()
    {
        foreach (var relation in Relations())
        {
            AssertEquivalenceLaws(relation, Sample.Value);
        }
    }

    [Fact]
    public void TheConjugateRelation_AgreesWithBothCanonicalForms()
    {
        var relation = new ConjugatePermutationEquivalence();
        var forms = new IPermutationCanonicalForm[]
        {
            new CycleTypeCanonicalForm(),
            new CycleRelabellingCanonicalForm(),
        };

        foreach (var form in forms)
        {
            foreach (var permutation in Sample.Value)
            {
                Assert.True(relation.AreEquivalent(permutation, form.Canonical(permutation)));
            }

            foreach (var left in Sample.Value)
            {
                foreach (var right in Sample.Value)
                {
                    Assert.Equal(
                        relation.AreEquivalent(left, right),
                        form.Canonical(left).Equals(form.Canonical(right)));
                }
            }
        }
    }

    private static IPermutationEquivalence[] Relations() =>
        [new ExactPermutationEquivalence(), new ConjugatePermutationEquivalence()];

    private static void AssertEquivalenceLaws(IPermutationEquivalence relation, IReadOnlyList<Permutation> sample)
    {
        foreach (var element in sample)
        {
            Assert.True(relation.AreEquivalent(element, element));
        }

        foreach (var left in sample)
        {
            foreach (var right in sample)
            {
                Assert.Equal(relation.AreEquivalent(left, right), relation.AreEquivalent(right, left));
            }
        }

        foreach (var first in sample)
        {
            foreach (var second in sample)
            {
                AssertTransitiveThrough(relation, first, second, sample);
            }
        }
    }

    // The transitive step, one pair of a chain at a time: when the first two are equivalent, every
    // third equivalent to the second must be equivalent to the first.
    private static void AssertTransitiveThrough(
        IPermutationEquivalence relation,
        Permutation first,
        Permutation second,
        IReadOnlyList<Permutation> sample)
    {
        if (!relation.AreEquivalent(first, second))
        {
            return;
        }

        foreach (var third in sample)
        {
            if (relation.AreEquivalent(second, third))
            {
                Assert.True(relation.AreEquivalent(first, third));
            }
        }
    }

    private static IReadOnlyList<Permutation> SamplePermutations()
    {
        var random = new Random(31415);
        var permutations = new List<Permutation> { Permutation.Identity(Degree) };

        for (var sample = 0; sample < SampleCount; sample++)
        {
            var images = Enumerable.Range(0, Degree).ToArray();

            for (var index = images.Length - 1; index > 0; index--)
            {
                var swap = random.Next(index + 1);
                (images[index], images[swap]) = (images[swap], images[index]);
            }

            permutations.Add(Permutation.FromImages(images));
        }

        return permutations;
    }
}
