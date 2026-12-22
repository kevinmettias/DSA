using DSAExperimentation.DataStructures.Sequences.Text;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Text;

// W18: BWT LF-mapping reconstructs the original text, FM-index backward search counts pattern
// occurrences, and the de Bruijn graph assembles a small k-mer path through Eulerian walk.
public sealed class W18BioinformaticsTests
{
    [Fact]
    public void BurrowsWheeler_FmIndexAndReconstruction()
    {
        const string text = "banana$";
        var (last, primary) = BurrowsWheeler.Transform(text);
        var index = new FmIndex(text);

        Assert.Equal(text, BurrowsWheeler.Inverse(last, primary));
        Assert.Equal(text, index.Reconstruct());
        Assert.Equal(2, index.Count("ana"));
        Assert.Equal(1, index.Count("banana"));
        Assert.Equal(0, index.Count("xyz"));
    }

    [Fact]
    public void DeBruijnAssembly_AssemblesKnownWalk()
    {
        Assert.Equal("ATGGTA", DeBruijnAssembly.Assemble(["ATG", "TGG", "GGT", "GTA"]));
        Assert.Null(DeBruijnAssembly.Assemble(["ATG", "TGG", "GTA", "TAC"]));
    }
}
