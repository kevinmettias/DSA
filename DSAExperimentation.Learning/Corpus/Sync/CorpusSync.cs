namespace DSAExperimentation.Learning.Corpus.Sync;

// The one writer of the corpus, run by hand as `sync-corpus`. It asks each source once for what it needs,
// waits between two requests to one site, and writes a file only when its answers could be read. Nothing
// runs it on a schedule: the objects do not change, only a source's corrections do.
internal sealed class CorpusSync(HttpClient client, Func<TimeSpan, Task> pause)
{
    private const string AgentHeader = "User-Agent";
    private const string Agent = "invariant-catalog-sync/1.0";

    // LMFDB asks machines to wait this long between requests.
    internal static readonly TimeSpan BetweenRequests = TimeSpan.FromSeconds(30);

    private readonly HashSet<string> _asked = [];

    internal async Task<IReadOnlyList<string>> RunAsync(string root, DateOnly today)
    {
        // Everything is read before anything is written, so a source that fails leaves the files as they were.
        var classes = LmfdbSource.IsogenyClasses(await AskAsync(LmfdbSource.IsogenyClassesRequest));
        var characters = LmfdbSource.Characters(await AskAsync(LmfdbSource.CharactersRequest));
        var tables = new List<string>();

        foreach (var request in ManifoldPageSource.Requests)
        {
            tables.Add(await AskAsync(request));
        }

        var surfaces = ManifoldPageSource.Surfaces(tables[0], tables[1], tables[2]);

        return
        [
            Write(InvariantCatalog.IsogenyClassesFile, LmfdbSource.Citation, LmfdbSource.License, [LmfdbSource.IsogenyClassesRequest], classes),
            Write(InvariantCatalog.GroupCharactersFile, LmfdbSource.Citation, LmfdbSource.License, [LmfdbSource.CharactersRequest], characters),
            Write(InvariantCatalog.SurfacesFile, ManifoldPageSource.Citation, ManifoldPageSource.License, ManifoldPageSource.Requests, surfaces),
        ];

        string Write<TRecord>(string fileName, string source, string license, IReadOnlyList<Uri> requests, IReadOnlyList<TRecord> records)
        {
            SnapshotFile.Write(
                root,
                fileName,
                new InvariantSnapshot<TRecord>(source, license, [.. requests.Select(request => request.AbsoluteUri)], today, records));
            return $"{SnapshotFile.RelativePath(fileName)}: {records.Count} records";
        }
    }

    private async Task<string> AskAsync(Uri request)
    {
        if (!_asked.Add(request.Host))
        {
            await pause(BetweenRequests);
        }

        using var message = new HttpRequestMessage(HttpMethod.Get, request);
        message.Headers.Add(AgentHeader, Agent);
        using var answer = await client.SendAsync(message);

        answer.EnsureSuccessStatusCode();
        return await answer.Content.ReadAsStringAsync();
    }
}
