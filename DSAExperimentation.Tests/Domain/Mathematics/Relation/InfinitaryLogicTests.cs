using DSAExperimentation.Domain.Mathematics.Relation;
using static DSAExperimentation.Domain.Mathematics.Relation.InfinitaryDerivation;
using static DSAExperimentation.Domain.Mathematics.Relation.InfinitaryFormula;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

public sealed class InfinitaryLogicTests
{
    // For every n there is an m with m > n.
    private static readonly InfinitaryFormula Unbounded = new Every(n => new Some(m => new Atom(m > n)));

    private static readonly InfinitaryFormula AllBelowFive = new Every(n => new Atom(n < 5));

    [Fact]
    public void Search_RefutesConjunctionsAndConfirmsDisjunctionsOnly()
    {
        var three = new Some(n => new Atom(n == 3));

        Assert.Null(InfinitaryLogic.Search(AllBelowFive, 5));
        Assert.False(InfinitaryLogic.Search(AllBelowFive, 6));
        Assert.Null(InfinitaryLogic.Search(three, 3));
        Assert.True(InfinitaryLogic.Search(three, 4));
        Assert.Null(InfinitaryLogic.Search(Unbounded, 20));
    }

    // Search never settles this sentence, but the proof that answers n with n + 1 does.
    [Fact]
    public void OmegaRule_NeedsACorrectPremiseForEveryNumber()
    {
        Assert.True(InfinitaryLogic.Proves(new Omega(n => new Witness(n + 1, new Evident())), Unbounded, 50));
        Assert.False(InfinitaryLogic.Proves(new Omega(n => new Witness(n, new Evident())), Unbounded, 50));
        Assert.False(InfinitaryLogic.Proves(new Omega(_ => new Witness(10, new Evident())), Unbounded, 50));
    }

    // The first bad premise is the sixth.
    [Fact]
    public void Proof_IsCheckedAsFarAsAsked()
    {
        var proof = new Omega(_ => new Evident());

        Assert.True(InfinitaryLogic.Proves(proof, AllBelowFive, 5));
        Assert.False(InfinitaryLogic.Proves(proof, AllBelowFive, 6));
    }

    [Fact]
    public void Rule_MustFitTheSentence()
    {
        Assert.False(InfinitaryLogic.Proves(new Evident(), AllBelowFive, 1));
        Assert.False(InfinitaryLogic.Proves(new Omega(_ => new Evident()), new Some(_ => new Atom(true)), 1));
        Assert.False(InfinitaryLogic.Proves(new Evident(), new Atom(false), 1));
    }
}
