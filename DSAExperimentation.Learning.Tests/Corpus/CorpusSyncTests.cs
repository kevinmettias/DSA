using System.Net;

using DSAExperimentation.Learning.Corpus;
using DSAExperimentation.Learning.Corpus.Sync;

namespace DSAExperimentation.Learning.Tests.Corpus;

// The sync on answers written for the test, in the shape each source uses. No test asks the network.
public sealed class CorpusSyncTests
{
    private const string Curves =
        """
        {"table": "av_fq_isog", "data": [
          {"id": 9, "label": "1.5.c", "q": 5, "poly": [1, 2, 5], "is_supersingular": false, "curve_counts": [8, 32], "jacobian_count": 2, "curves": ["y^2=x^3+4*x"]},
          {"id": 8, "label": "1.5.ac", "q": 5, "poly": [1, -2, 5], "is_supersingular": false, "curve_counts": [4, 32], "jacobian_count": 2, "curves": ["y^2=x^3+x+2"]}]}
        """;

    private const string Characters =
        """
        {"data": [
          {"group": "6.1", "group_order": 6, "label": "6.1.1a", "counter": 1, "cyclotomic_n": 1, "values": [[[1, 0]], [[1, 0]], [[1, 0]]]},
          {"group": "3.1", "group_order": 3, "label": "3.1.1b", "counter": 2, "cyclotomic_n": 3, "values": [[[1, 0]], [[-1, 0], [-1, 1]], [[1, 1]]]}]}
        """;

    private const string Triangles =
        "manifold_2_4_5_1=[[1,2,3],[1,2,4],[1,3,4],[2,3,4]]\n\nmanifold_2_6_12_1=[[1,2,3],[1,2,6],[1,3,5],[1,4,5],\n  [1,4,6],[2,3,4],[2,4,5],[2,5,6],[3,4,6],[3,5,6]]\n";

    private const string Homology = "manifold_2_4_5_1:  (1, 0, 1)\nmanifold_2_6_12_1:  (1, 0 + Z_2, 0)\n";
    private const string Types = "manifold_2_4_5_1:   ( + ; 0 ) = S^2\nmanifold_2_6_12_1:   ( - ; 1 )\n";

    private static readonly DateOnly Today = new(2026, 12, 24);

    [Fact]
    public void IsogenyClasses_AreReadInTheOrderOfTheirPointCounts()
    {
        var classes = LmfdbSource.IsogenyClasses(Curves);

        Assert.Equal(["1.5.ac", "1.5.c"], classes.Select(record => record.Label));
        Assert.Equal([1, -2, 5], classes[0].FrobeniusPolynomial);
        Assert.Equal([4L, 32L], classes[0].PointCounts);
        Assert.Equal(2, classes[0].CurveCount);
        Assert.Equal(["y^2=x^3+x+2"], classes[0].Curves);
    }

    // A hundred records are all an answer can hold, so the last field of a full one may lack some.
    [Fact]
    public void AFullAnswer_LosesItsLastField()
    {
        var full = $"{{\"data\": [{string.Join(',', Enumerable.Range(0, 100).Select(Record))}]}}";

        Assert.Equal(90, LmfdbSource.IsogenyClasses(full).Count);

        static string Record(int index) =>
            $"{{\"label\": \"{index}\", \"q\": {(index < 90 ? 5 : 7)}, \"poly\": [1], \"is_supersingular\": false, \"curve_counts\": [{index}], \"jacobian_count\": 1, \"curves\": []}}";
    }

    [Fact]
    public void Characters_AreSumsOfPowersOfARoot()
    {
        var characters = LmfdbSource.Characters(Characters);

        Assert.Equal(["3.1.1b", "6.1.1a"], characters.Select(record => record.Label));
        Assert.Equal(3, characters[0].RootOrder);
        Assert.Equal([new CyclotomicTerm(-1, 0), new CyclotomicTerm(-1, 1)], characters[0].Values[1]);
    }

    [Theory]
    [InlineData("""{"data": []}""")]
    [InlineData("""{"error": "too many requests"}""")]
    [InlineData("""{"data": [{"label": "1.5.a", "q": 5}]}""")]
    public void AnAnswerWithoutTheRecords_IsRefused(string answer) =>
        Assert.ThrowsAny<Exception>(() => LmfdbSource.IsogenyClasses(answer));

    [Fact]
    public void Surfaces_JoinTheThreeTablesOnTheirLabels()
    {
        var surfaces = ManifoldPageSource.Surfaces(Triangles, Homology, Types);

        Assert.Equal(["manifold_2_4_5_1", "manifold_2_6_12_1"], surfaces.Select(surface => surface.Label));
        Assert.Equal([[1, 2, 3], [1, 2, 4], [1, 3, 4], [2, 3, 4]], surfaces[0].Triangles);
        Assert.Equal((true, 0, "S^2"), (surfaces[0].IsOrientable, surfaces[0].Genus, surfaces[0].Name));
        Assert.Equal(10, surfaces[1].Triangles.Count);
        Assert.Equal((false, 1, null), (surfaces[1].IsOrientable, surfaces[1].Genus, surfaces[1].Name));
        Assert.Equal([1, 0, 0], surfaces[1].Homology.Select(group => group.Rank));
        Assert.Equal([[], [2], []], surfaces[1].Homology.Select(group => group.Torsion));
    }

    [Fact]
    public void TablesThatNameDifferentSurfaces_AreRefused() =>
        Assert.Throws<InvalidOperationException>(() => ManifoldPageSource.Surfaces(Triangles, Homology, string.Empty));

    [Fact]
    public async Task TheSync_AsksEachSourceOnceAndWritesWhatCanBeReadBack()
    {
        var root = Directory.CreateTempSubdirectory("dsa-corpus-").FullName;
        var source = new AnswersFromTheTest(Types);
        var pauses = new List<TimeSpan>();

        try
        {
            using var client = new HttpClient(source);
            var sync = new CorpusSync(client, pause =>
            {
                pauses.Add(pause);
                return Task.CompletedTask;
            });

            var report = await sync.RunAsync(root, Today);

            Assert.Equal(5, source.Requests.Distinct().Count());
            Assert.Equal(5, source.Requests.Count);
            Assert.Equal(3, pauses.Count);
            Assert.All(pauses, pause => Assert.True(pause >= TimeSpan.FromSeconds(30)));
            Assert.Equal(3, report.Count);

            var curves = SnapshotFile.Read<IsogenyClass>(root, InvariantCatalog.IsogenyClassesFile);
            Assert.Equal(Today, curves.Retrieved);
            Assert.Equal([source.Requests[0]], curves.Requests);
            Assert.Equal(2, curves.Records.Count);
            Assert.Equal(2, SnapshotFile.Read<GroupCharacter>(root, InvariantCatalog.GroupCharactersFile).Records.Count);
            Assert.Equal(2, SnapshotFile.Read<TriangulatedSurface>(root, InvariantCatalog.SurfacesFile).Records.Count);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task ASourceThatFails_LeavesEveryFileAsItWas()
    {
        var root = Directory.CreateTempSubdirectory("dsa-corpus-").FullName;

        try
        {
            using var client = new HttpClient(new AnswersFromTheTest(types: null));
            var sync = new CorpusSync(client, _ => Task.CompletedTask);

            await Assert.ThrowsAsync<HttpRequestException>(() => sync.RunAsync(root, Today));
            Assert.Empty(Directory.EnumerateFileSystemEntries(root));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    // Answers as the sources would; without a table of types it says that the file is missing.
    private sealed class AnswersFromTheTest(string? types) : HttpMessageHandler
    {
        internal List<string> Requests { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var address = request.RequestUri?.AbsoluteUri ?? string.Empty;
            Requests.Add(address);

            var answer = address switch
            {
                _ when address.Contains("av_fq_isog", StringComparison.Ordinal) => Curves,
                _ when address.Contains("gps_char", StringComparison.Ordinal) => Characters,
                _ when address.Contains("_hom", StringComparison.Ordinal) => Homology,
                _ when address.Contains("_type", StringComparison.Ordinal) => types,
                _ => Triangles,
            };

            return Task.FromResult(answer is null
                ? new HttpResponseMessage(HttpStatusCode.NotFound)
                : new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(answer) });
        }
    }
}
